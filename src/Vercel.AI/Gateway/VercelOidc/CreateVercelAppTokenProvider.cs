// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Gateway.VercelOidc;

/// <summary>
/// Maps to <c>VercelAppTokenProviderOptions</c>. Set exactly one of <see cref="OidcToken"/>,
/// <see cref="GetOidcToken"/> and <see cref="ClientSecret"/>. The first two are upstream's <c>oidcToken</c>, which is a
/// string or a function.
/// </summary>
internal sealed class VercelAppTokenProviderOptions
{
    /// <summary>The client ID (<c>cl_*</c>) of the Vercel App.</summary>
    public string ClientId { get; set; } = "";

    /// <summary>
    /// The team ID (<c>team_*</c>) that the token is limited to. Defaults to the <c>owner_id</c> claim of a Vercel
    /// OIDC token.
    /// </summary>
    public string? TeamId { get; set; }

    /// <summary>The workload's OIDC token, sent unchanged on every refresh.</summary>
    public string? OidcToken { get; set; }

    /// <summary>Returns the workload's OIDC token, for example <see cref="OidcTokenFile.OidcTokenFromFile"/>.</summary>
    public Func<Task<string>>? GetOidcToken { get; set; }

    /// <summary>The client secret of the Vercel App, sent in the request body (<c>client_secret_post</c>).</summary>
    public string? ClientSecret { get; set; }

    /// <summary>
    /// Get a new token when the cached one expires within this time, in milliseconds. Limited to half of the token's
    /// lifetime. Defaults to 60000.
    /// </summary>
    public double? ExpirationBufferMs { get; set; }
}

/// <summary>Maps to <c>create-vercel-app-token-provider.ts</c> in <c>@vercel/oidc</c>.</summary>
internal static class VercelAppToken
{
    // Also the default audience that the endpoint accepts on the workload's OIDC token.
    private const string TokenEndpoint = "https://api.vercel.com/login/oauth/token";
    private const string OidcBearerAssertionType =
        "urn:vercel:params:oauth:client-assertion-type:oidc-bearer";
    private const string VercelOidcIssuer = "https://oidc.vercel.com";
    private const double DefaultExpirationBufferMs = 60_000;

    // Callers share one refresh, so a refresh that hangs must not block all of them for long.
    private const int RequestTimeoutMs = 30_000;

    // The wait after a failed refresh: it starts at RetryDelayMs, doubles up to MaxRetryDelayMs, and is multiplied by
    // a random factor from 0.5 to 1.5. A longer Retry-After time replaces it, up to MaxRetryAfterMs.
    private const double RetryDelayMs = 5_000;
    private const double MaxRetryDelayMs = 30_000;
    private const double MaxRetryAfterMs = 300_000;

    /// <summary>
    /// Creates a function that returns a Vercel App token (<c>client_credentials</c> grant). The token is cached and
    /// replaced shortly before it expires: in the first half of the buffer in the background, in the second half the
    /// call waits for at most half of the time the cached token has left. Concurrent calls share one refresh, which
    /// has 30 seconds. The <see cref="CancellationToken"/> of a call ends only that call's wait.
    /// </summary>
    public static Func<CancellationToken, Task<string>> CreateVercelAppTokenProvider(
        VercelAppTokenProviderOptions options
    )
    {
        var clientId = options.ClientId;
        var teamId = options.TeamId;
        var oidcToken = options.OidcToken;
        var getOidcToken = options.GetOidcToken;
        var clientSecret = options.ClientSecret;
        if (string.IsNullOrEmpty(clientId))
        {
            throw new ArgumentException("`clientId` is required.");
        }

        var sources =
            (oidcToken is null ? 0 : 1)
            + (getOidcToken is null ? 0 : 1)
            + (clientSecret is null ? 0 : 1);
        if (sources != 1)
        {
            throw new ArgumentException("Pass exactly one of `oidcToken` or `clientSecret`.");
        }

        if (clientSecret is { Length: 0 })
        {
            throw new ArgumentException("`clientSecret` must not be empty.");
        }

        if (oidcToken is { Length: 0 })
        {
            throw new ArgumentException("`oidcToken` must not be empty.");
        }

        var bufferMs = options.ExpirationBufferMs ?? DefaultExpirationBufferMs;
        if (!(bufferMs >= 0))
        {
            throw new ArgumentException("`expirationBufferMs` must be 0 or more.");
        }

        var gate = new object();
        CachedToken? cached = null;
        Task<string>? pending = null;
        Failure? failure = null;
        // Failed refreshes since the last successful one.
        var failures = 0;

        async Task<string> GetNewTokenAsync()
        {
            try
            {
                // One deadline for the whole refresh, so that a read that never settles cannot keep `pending` set.
                using var deadline = OidcRuntime.Timeout(
                    TimeSpan.FromMilliseconds(RequestTimeoutMs)
                );
                CachedToken next;
                string accessToken;
                try
                {
                    var assertion = clientSecret is null
                        ? await UntilAbortedAsync(
                                ReadOidcTokenAsync(oidcToken, getOidcToken),
                                deadline.Token
                            )
                            .ConfigureAwait(false)
                        : null;
                    var requestedAt = OidcRuntime.Now();
                    (accessToken, var expiresIn) = await RequestVercelAppTokenAsync(
                            clientId,
                            !string.IsNullOrEmpty(teamId) ? teamId
                                : assertion is null ? null
                                : GetOwnerId(assertion),
                            clientSecret,
                            assertion,
                            deadline.Token
                        )
                        .ConfigureAwait(false);
                    var lifetimeMs = expiresIn * 1000;
                    var expiresAt = requestedAt + lifetimeMs;
                    // A buffer as long as the lifetime would get a new token on each call.
                    var refreshMs = Math.Min(bufferMs, lifetimeMs / 2);
                    next = new CachedToken(
                        accessToken,
                        expiresAt,
                        expiresAt - refreshMs,
                        expiresAt - (refreshMs / 2)
                    );
                }
                catch (OperationCanceledException error) when (deadline.IsCancellationRequested)
                {
                    throw new TimeoutException("The operation was aborted due to timeout", error);
                }

                lock (gate)
                {
                    cached = next;
                    failure = null;
                    failures = 0;
                    pending = null;
                }

                return accessToken;
            }
            catch (Exception error)
            {
                lock (gate)
                {
                    failures += 1;
                    // One faulted task for the whole wait: a new one per call would lengthen the stack trace of the
                    // same exception each time.
                    var rejected = Task.FromException<string>(error);
                    _ = rejected.Exception;
                    failure = new Failure(
                        rejected,
                        OidcRuntime.Now() + GetRetryDelayMs(failures, error)
                    );
                    pending = null;
                    // An early replacement failed, but the cached token is still valid.
                    if (cached is not null && OidcRuntime.Now() < cached.ExpiresAt)
                    {
                        return cached.Token;
                    }
                }

                throw;
            }
        }

        // Publishes the refresh in `pending` before it starts, so a refresh that fails at once cannot be left there.
        // It starts on the caller's thread, as upstream calls the OIDC token function before it returns.
        async Task RunRefreshAsync(TaskCompletionSource<string> refresh)
        {
            try
            {
                refresh.SetResult(await GetNewTokenAsync().ConfigureAwait(false));
            }
            catch (Exception error)
            {
                refresh.SetException(error);
                // A background refresh can fail with no caller that waits. `failure` keeps the error.
                _ = refresh.Task.Exception;
            }
        }

        return cancellationToken =>
        {
            long now;
            CachedToken? current;
            Task<string> refreshTask;
            TaskCompletionSource<string>? refresh = null;
            lock (gate)
            {
                now = OidcRuntime.Now();
                current = cached;
                if (current is not null && now < current.RefreshAt)
                {
                    return Task.FromResult(current.Token);
                }

                var validToken =
                    current is not null && now < current.ExpiresAt ? current.Token : null;
                // Shortly after a failed refresh, send no new request.
                if (pending is null && failure is not null && now < failure.RetryAt)
                {
                    return validToken is not null ? Task.FromResult(validToken) : failure.Rejected;
                }

                if (pending is null)
                {
                    refresh = new TaskCompletionSource<string>(
                        TaskCreationOptions.RunContinuationsAsynchronously
                    );
                    pending = refresh.Task;
                }

                refreshTask = pending;
            }

            if (refresh is not null)
            {
                _ = RunRefreshAsync(refresh);
            }

            if (current is null || now >= current.ExpiresAt)
            {
                return UntilAbortedAsync(refreshTask, cancellationToken);
            }

            // In the first half of the buffer, no call waits for the token endpoint.
            if (now < current.WaitAt)
            {
                return Task.FromResult(current.Token);
            }

            // In the second half, calls wait, so that a returned token stays valid for longer.
            return WaitAtMostAsync(
                refreshTask,
                TimeSpan.FromMilliseconds((current.ExpiresAt - now) / 2),
                current.Token,
                cancellationToken
            );
        };
    }

    /// <summary>
    /// Returns a function that builds the auth headers of a Vercel API request with a Vercel App token. The method and
    /// URL are unused, as upstream: a DPoP proof would be signed for them.
    /// </summary>
    public static Func<
        string,
        string,
        CancellationToken,
        Task<IReadOnlyDictionary<string, string>>
    > CreateVercelAppAuthHeaders(VercelAppTokenProviderOptions options)
    {
        var getVercelAppToken = CreateVercelAppTokenProvider(options);
        return async (_, _, cancellationToken) =>
            new Dictionary<string, string>
            {
                ["authorization"] =
                    "Bearer " + await getVercelAppToken(cancellationToken).ConfigureAwait(false),
            };
    }

    private static double GetRetryDelayMs(int failures, Exception error)
    {
        var backoffMs =
            Math.Min(RetryDelayMs * Math.Pow(2, failures - 1), MaxRetryDelayMs)
            * (0.5 + OidcRuntime.NextRandom());
        var retryAfterMs = error is VercelAppTokenError { RetryAfterMs: { } wait }
            ? Math.Min(wait, MaxRetryAfterMs)
            : 0;
        return Math.Max(backoffMs, retryAfterMs);
    }

    // A number of seconds or an HTTP date.
    private static double? ParseRetryAfterMs(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        if (
            double.TryParse(
                value,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var seconds
            )
            && !double.IsNaN(seconds)
            && !double.IsInfinity(seconds)
        )
        {
            return Math.Max(0, seconds * 1000);
        }

        return DateTimeOffset.TryParse(
            value,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal,
            out var date
        )
            ? Math.Max(0, date.ToUnixTimeMilliseconds() - OidcRuntime.Now())
            : null;
    }

    // The ID of the team that owns the project. Ignores other issuers and non-team IDs, so an external OIDC token with
    // its own `owner_id` claim does not send an invalid `team_id`.
    private static string? GetOwnerId(string oidcToken)
    {
        var parts = oidcToken.Split('.');
        if (parts.Length < 2 || parts[1].Length == 0)
        {
            return null;
        }

        try
        {
            var base64 = parts[1].Replace('-', '+').Replace('_', '/');
            var padded = base64.PadRight(base64.Length + ((4 - (base64.Length % 4)) % 4), '=');
            var claims =
                SecureJson.ParseNode(Encoding.UTF8.GetString(Convert.FromBase64String(padded)))
                as JsonObject;
            var issuer = AsString(claims?["iss"]);
            if (
                issuer != VercelOidcIssuer
                && issuer?.StartsWith(VercelOidcIssuer + "/", StringComparison.Ordinal) != true
            )
            {
                return null;
            }

            var ownerId = AsString(claims?["owner_id"]);
            return ownerId?.StartsWith("team_", StringComparison.Ordinal) == true ? ownerId : null;
        }
        catch (Exception error) when (error is FormatException or JsonException)
        {
            // Not a JWT. The token endpoint rejects the token with its own error.
            return null;
        }
    }

    // Settles like `task`, or cancels when the token is cancelled first.
    private static async Task<T> UntilAbortedAsync<T>(
        Task<T> task,
        CancellationToken cancellationToken
    )
    {
        var aborted = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        using (cancellationToken.Register(() => aborted.TrySetResult(true)))
        {
            if (
                cancellationToken.IsCancellationRequested
                || await Task.WhenAny(task, aborted.Task).ConfigureAwait(false) != task
            )
            {
                // The task runs on. Observe its failure.
                _ = task.ContinueWith(
                    static t => _ = t.Exception,
                    CancellationToken.None,
                    TaskContinuationOptions.OnlyOnFaulted,
                    TaskScheduler.Default
                );
                throw new OperationCanceledException(cancellationToken);
            }
        }

        return await task.ConfigureAwait(false);
    }

    // Settles like `task`, or returns `fallback` when `task` has not settled after `wait`.
    private static async Task<T> WaitAtMostAsync<T>(
        Task<T> task,
        TimeSpan wait,
        T fallback,
        CancellationToken cancellationToken
    )
    {
        using var timer = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var delay = OidcRuntime.Delay(wait, timer.Token);
        if (await Task.WhenAny(task, delay).ConfigureAwait(false) != task)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return fallback;
        }

        timer.Cancel();
        return await task.ConfigureAwait(false);
    }

    private static async Task<string> ReadOidcTokenAsync(
        string? oidcToken,
        Func<Task<string>>? getOidcToken
    )
    {
        var token = getOidcToken is null ? oidcToken : await getOidcToken().ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new VercelAppTokenError("The OIDC token is empty.");
        }

        return token!.Trim();
    }

    private static async Task<(string AccessToken, double ExpiresIn)> RequestVercelAppTokenAsync(
        string clientId,
        string? teamId,
        string? clientSecret,
        string? oidcToken,
        CancellationToken cancellationToken
    )
    {
        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = clientId,
        };
        // The endpoint rejects a request with two client authentication methods, so send only one.
        if (clientSecret is not null)
        {
            form["client_secret"] = clientSecret;
        }
        else
        {
            form["client_assertion_type"] = OidcBearerAssertionType;
            form["client_assertion"] = oidcToken!;
        }

        if (!string.IsNullOrEmpty(teamId))
        {
            form["team_id"] = teamId!;
        }

        using var client = OAuth.CreateHttpClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, TokenEndpoint)
        {
            Content = new FormUrlEncodedContent(form),
        };
        request.Headers.TryAddWithoutValidation("Accept", "application/json");
        request.Headers.TryAddWithoutValidation(
            "User-Agent",
            "@vercel/oidc@" + Operations.AiSdkVersion.Version
        );
        using var response = await client
            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);

        JsonNode? data = null;
        try
        {
            data = SecureJson.ParseNode(
                await CancellableReads
                    .ReadAsStringAsync(response.Content, cancellationToken)
                    .ConfigureAwait(false)
            );
        }
        catch (Exception error)
            // A body that is not JSON is reported below. Other errors of a successful response, such as a timeout
            // while the body is read, are passed on.
            when (error is JsonException || !response.IsSuccessStatusCode) { }

        var status = (int)response.StatusCode;
        if (!response.IsSuccessStatusCode)
        {
            throw CreateErrorFromResponse(response, data);
        }

        if (data is not (JsonObject or JsonArray))
        {
            throw new VercelAppTokenError(
                "Failed to get a Vercel App token: response was not a JSON object",
                status: status
            );
        }

        var body = data as JsonObject;
        var accessToken = AsString(body?["access_token"]);
        if (string.IsNullOrEmpty(accessToken))
        {
            throw new VercelAppTokenError(
                "Failed to get a Vercel App token: response did not contain an access token",
                status: status
            );
        }

        if (
            !string.Equals(
                AsString(body?["token_type"]),
                "bearer",
                StringComparison.OrdinalIgnoreCase
            )
        )
        {
            throw new VercelAppTokenError(
                "Failed to get a Vercel App token: response did not contain a Bearer token",
                status: status
            );
        }

        // Without `expires_in` the token is not cached, so the next call gets a new one.
        var expiresIn =
            body?["expires_in"] is JsonValue value
            && value.TryGetValue<double>(out var seconds)
            && seconds > 0
            && !double.IsInfinity(seconds)
                ? seconds
                : 0;
        return (accessToken!, expiresIn);
    }

    // The token endpoint returns an OAuth error object. A rate-limited request gets the Vercel API error object
    // instead: `{ error: { code, message } }`.
    private static VercelAppTokenError CreateErrorFromResponse(
        HttpResponseMessage response,
        JsonNode? data
    )
    {
        var body = data as JsonObject;
        var apiError = body?["error"] as JsonObject;
        var code = AsString(body?["error"]) ?? AsString(apiError?["code"]);
        var description = AsString(body?["error_description"]) ?? AsString(apiError?["message"]);
        var reason = string.Join(
            ": ",
            new[] { code, description }.Where(part => !string.IsNullOrEmpty(part))
        );
        if (reason.Length == 0)
        {
            reason = string.IsNullOrEmpty(response.ReasonPhrase)
                ? "unknown error"
                : response.ReasonPhrase!;
        }

        var status = (int)response.StatusCode;
        return new VercelAppTokenError(
            $"Failed to get a Vercel App token (HTTP {status}): {reason}",
            code,
            status,
            ParseRetryAfterMs(
                response.Headers.TryGetValues("Retry-After", out var values)
                    ? string.Join(", ", values)
                    : null
            )
        );
    }

    private static string? AsString(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

    private sealed record CachedToken(
        string Token,
        double ExpiresAt,
        double RefreshAt,
        double WaitAt
    );

    private sealed record Failure(Task<string> Rejected, double RetryAt);
}
