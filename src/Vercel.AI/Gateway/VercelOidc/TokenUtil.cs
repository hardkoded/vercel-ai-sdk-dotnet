// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.Gateway.VercelCliConfig;
using Vercel.AI.Gateway.VercelCliExec;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Gateway.VercelOidc;

/// <summary>The claims of an OIDC token that <c>@vercel/oidc</c> reads.</summary>
internal sealed record TokenPayload(string? Sub, string? Name, double Exp);

/// <summary>The body the Vercel API returns for an OIDC token refresh. Keeps the whole object so it is cached as received.</summary>
internal sealed class VercelTokenResponse
{
    public VercelTokenResponse(string token, JsonObject raw)
    {
        Token = token;
        Raw = raw;
    }

    public string Token { get; }

    public JsonObject Raw { get; }
}

/// <summary>Project ids read from <c>.vercel/project.json</c>.</summary>
internal sealed record ProjectInfo(string? ProjectId, string? TeamId);

/// <summary>Maps to <c>token-util.ts</c> in <c>@vercel/oidc</c>.</summary>
internal static class TokenUtil
{
    /// <summary>
    /// Project and team IDs and slugs, such as <c>prj_abc</c>, <c>team_abc</c>, or <c>my-app</c>. They come from
    /// <c>.vercel/project.json</c>, which can arrive with a cloned repository, and are passed to the CLI as arguments.
    /// Anything else, such as <c>--api=https://example.com</c>, would be read by the CLI as an option.
    /// </summary>
    private static readonly Regex CliIdPattern = new(
        @"^[A-Za-z0-9][A-Za-z0-9._-]*\z",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    private static readonly AsyncLocal<Action<VercelTokenResponse, string>?> s_saveTokenOverride =
        new();

    /// <summary>Test seam that replaces <see cref="SaveToken"/>.</summary>
    internal static Action<VercelTokenResponse, string>? SaveTokenOverride
    {
        get => s_saveTokenOverride.Value;
        set => s_saveTokenOverride.Value = value;
    }

    /// <summary>Asks the Vercel CLI for a fresh OIDC token for the project.</summary>
    public static async Task<VercelTokenResponse> GetVercelOidcTokenFromCliAsync(
        string projectId,
        string? teamId,
        CancellationToken cancellationToken
    )
    {
        AssertCliId(projectId, "project");
        if (!string.IsNullOrEmpty(teamId))
        {
            AssertCliId(teamId!, "team");
        }

        List<string> args = ["project", "token", projectId, "--format=json"];
        if (!string.IsNullOrEmpty(teamId))
        {
            args.Add("--scope");
            args.Add(teamId!);
        }

        try
        {
            // A project-local CLI comes from the checkout, so it is not trusted here.
            var result = await Exec.ExecVercelCliAsync(args, cancellationToken)
                .ConfigureAwait(false);
            JsonNode? parsedOutput;
            try
            {
#pragma warning disable RS0030 // Upstream's @vercel/oidc uses JSON.parse.
                parsedOutput = JsonStrings.ParseNode(result.Stdout);
#pragma warning restore RS0030
            }
            catch (JsonException)
            {
                throw new VercelOidcTokenError(
                    "Failed to refresh OIDC token: `vercel project token` returned invalid JSON: "
                        + result.Stdout
                );
            }

            return AssertVercelOidcTokenResponse(parsedOutput);
        }
        catch (Exception error)
            when (error is not VercelOidcTokenError && !cancellationToken.IsCancellationRequested)
        {
            var message = error.Message;
            var stderr = (error as VercelCliError)?.Stderr?.Trim();
            if (!string.IsNullOrEmpty(stderr) && !message.Contains(stderr!))
            {
                message = $"{message}\n{stderr}".Trim();
            }

            throw new VercelOidcTokenError(
                message.Length == 0
                    ? "Failed to refresh OIDC token with the Vercel CLI"
                    : "Failed to refresh OIDC token with the Vercel CLI: " + message,
                error
            );
        }
    }

    /// <summary>Returns a valid Vercel CLI access token, refreshing it when it has expired.</summary>
    public static async Task<string> GetVercelTokenAsync(
        VercelOidcTokenOptions? options,
        CancellationToken cancellationToken
    )
    {
        var configDir = Paths.GetGlobalPathConfig();
        var authConfig = CliFiles.TryReadAuthConfig(configDir);
        if (
            authConfig is null
            || (
                string.IsNullOrEmpty(authConfig.Token)
                && string.IsNullOrEmpty(authConfig.RefreshToken)
            )
        )
        {
            throw new AccessTokenMissingError();
        }

        if (IsValidAccessToken(authConfig, options?.ExpirationBufferMs ?? 0))
        {
            return authConfig.Token!;
        }

        if (string.IsNullOrEmpty(authConfig.RefreshToken))
        {
            CliFiles.WriteAuthConfig(configDir, new AuthConfig());
            throw new RefreshAccessTokenFailedError("No refresh token available");
        }

        try
        {
            var tokenResponse = await OAuth
                .RefreshTokenRequestAsync(authConfig.RefreshToken!, cancellationToken)
                .ConfigureAwait(false);
            var (tokensError, tokens) = await OAuth
                .ProcessTokenResponseAsync(tokenResponse, cancellationToken)
                .ConfigureAwait(false);
            if (tokensError is not null || tokens is null)
            {
                CliFiles.WriteAuthConfig(configDir, new AuthConfig());
                throw new RefreshAccessTokenFailedError(tokensError);
            }

            // A refresh response can omit refresh_token (RFC 6749, section 6). Keep the
            // stored one then, because WriteAuthConfig replaces the file.
            var updatedConfig = new AuthConfig
            {
                Token = tokens.AccessToken,
                ExpiresAt =
                    Math.Floor((double)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000)
                    + tokens.ExpiresIn,
                RefreshToken = string.IsNullOrEmpty(tokens.RefreshToken)
                    ? authConfig.RefreshToken
                    : tokens.RefreshToken,
            };

            CliFiles.WriteAuthConfig(configDir, updatedConfig);
            return updatedConfig.Token;
        }
        catch (Exception error) when (!cancellationToken.IsCancellationRequested)
        {
            CliFiles.WriteAuthConfig(configDir, new AuthConfig());
            if (error is AccessTokenMissingError or RefreshAccessTokenFailedError)
            {
                throw;
            }

            throw new RefreshAccessTokenFailedError(error);
        }
    }

    /// <summary>Asks the Vercel API for a fresh OIDC token for the project.</summary>
    public static async Task<VercelTokenResponse> GetVercelOidcTokenAsync(
        string authToken,
        string projectId,
        string? teamId,
        CancellationToken cancellationToken
    )
    {
        var url =
            "https://api.vercel.com/v1/projects/"
            + Uri.EscapeDataString(projectId)
            + "/token?source=vercel-oidc-refresh"
            + (string.IsNullOrEmpty(teamId) ? "" : "&teamId=" + Uri.EscapeDataString(teamId!));
        using var client = OAuth.CreateHttpClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + authToken);
        using var response = await client
            .SendAsync(request, cancellationToken)
            .ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw new VercelOidcTokenError(
                "Failed to refresh OIDC token: " + response.ReasonPhrase
            );
        }

#if NET
        var text = await response
            .Content.ReadAsStringAsync(cancellationToken)
            .ConfigureAwait(false);
#else
        var text = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
#endif
#pragma warning disable RS0030 // Upstream's @vercel/oidc uses JSON.parse.
        return AssertVercelOidcTokenResponse(JsonStrings.ParseNode(text));
#pragma warning restore RS0030
    }

    /// <summary>Checks the shape of an OIDC token response.</summary>
    public static VercelTokenResponse AssertVercelOidcTokenResponse(JsonNode? response)
    {
        if (response is not JsonObject obj)
        {
            throw new InvalidDataException("Vercel OIDC token is malformed. Expected an object.");
        }

        if (obj["token"] is not JsonValue value || !value.TryGetValue<string>(out var token))
        {
            throw new InvalidDataException(
                "Vercel OIDC token is malformed. Expected a string-valued token property."
            );
        }

        return new VercelTokenResponse(token, obj);
    }

    /// <summary>Reads <c>.vercel/project.json</c> from the project root.</summary>
    public static ProjectInfo FindProjectInfo()
    {
        var dir = TokenIo.FindRootDir()
            ?? throw new VercelOidcTokenError(
                "Unable to find project root directory. Have you linked your project with `vc link?`"
            );
        var prjPath = Path.Combine(dir, ".vercel", "project.json");
        if (!File.Exists(prjPath))
        {
            throw new VercelOidcTokenError(
                "project.json not found, have you linked your project with `vc link?`"
            );
        }

#pragma warning disable RS0030 // Upstream's @vercel/oidc uses JSON.parse.
        var prj = JsonStrings.ParseNode(File.ReadAllText(prjPath)) as JsonObject;
#pragma warning restore RS0030
        var projectId = StringProperty(prj, "projectId");
        var orgId = StringProperty(prj, "orgId");
        if (projectId is null && orgId is null)
        {
            throw new InvalidDataException(
                "Expected a string-valued projectId property. Try running `vc link` to re-link your project."
            );
        }

        return new ProjectInfo(projectId, orgId);
    }

    /// <summary>Caches the OIDC token response for the project.</summary>
    public static void SaveToken(VercelTokenResponse token, string projectId)
    {
        var saveOverride = SaveTokenOverride;
        if (saveOverride is not null)
        {
            saveOverride(token, projectId);
            return;
        }

        var dir = TokenIo.GetUserDataDir()
            ?? throw new VercelOidcTokenError(
                "Unable to find user data directory. Please reach out to Vercel support."
            );
        var tokenPath = GetTokenCachePath(dir, projectId);
        var tokenDir = Path.GetDirectoryName(tokenPath)!;
        if (!Directory.Exists(tokenDir))
        {
            Directory.CreateDirectory(tokenDir);
            FileModes.RestrictDirectory(tokenDir);
        }

        FileModes.WriteRestricted(tokenPath, token.Raw.StringifyJson(), groupAccess: true);
    }

    /// <summary>Loads the cached OIDC token response for the project, or null when there is none.</summary>
    public static VercelTokenResponse? LoadToken(string projectId)
    {
        var dir = TokenIo.GetUserDataDir()
            ?? throw new VercelOidcTokenError(
                "Unable to find user data directory. Please reach out to Vercel support."
            );
        var tokenPath = GetTokenCachePath(dir, projectId);
        if (!File.Exists(tokenPath))
        {
            return null;
        }

#pragma warning disable RS0030 // Upstream's @vercel/oidc uses JSON.parse.
        return AssertVercelOidcTokenResponse(JsonStrings.ParseNode(File.ReadAllText(tokenPath)));
#pragma warning restore RS0030
    }

    /// <summary>Decodes the payload segment of a JWT.</summary>
    public static TokenPayload GetTokenPayload(string token)
    {
        var tokenParts = token.Split('.');
        if (tokenParts.Length != 3)
        {
            throw new VercelOidcTokenError("Invalid token.");
        }

        var base64 = tokenParts[1].Replace('-', '+').Replace('_', '/');
        var padded = base64.PadRight(base64.Length + ((4 - (base64.Length % 4)) % 4), '=');
#pragma warning disable RS0030 // Upstream's @vercel/oidc uses JSON.parse.
        var json = JsonStrings.ParseNode(Encoding.UTF8.GetString(Convert.FromBase64String(padded)));
#pragma warning restore RS0030
        if (json is not JsonObject obj)
        {
            throw new InvalidDataException("Invalid token payload.");
        }

        return new TokenPayload(
            StringProperty(obj, "sub"),
            StringProperty(obj, "name"),
            obj["exp"] is JsonValue exp && exp.TryGetValue<double>(out var e) ? e : double.NaN
        );
    }

    /// <summary>True when the token expires within the buffer. A token without an expiry never counts as expired, as in JS where <c>NaN</c> compares false.</summary>
    public static bool IsExpired(TokenPayload token, double bufferMs = 0) =>
        token.Exp * 1000 < DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + bufferMs;

    // A token without an expiry is valid: `--token` saves none.
    private static bool IsValidAccessToken(AuthConfig authConfig, double expirationBufferMs)
    {
        if (string.IsNullOrEmpty(authConfig.Token))
        {
            return false;
        }

        if (authConfig.ExpiresAt is not { } expiresAt)
        {
            return true;
        }

        var nowInSeconds = Math.Floor(
            (double)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000
        );
        var bufferInSeconds = expirationBufferMs / 1000;
        return expiresAt >= nowInSeconds + bufferInSeconds;
    }

    private static void AssertCliId(string value, string kind)
    {
        if (!CliIdPattern.IsMatch(value))
        {
            throw new VercelOidcTokenError(
                $"Failed to refresh OIDC token: {JsonValue.Create(value)!.StringifyJson()} is not a valid {kind} ID or name. Try re-linking your project with `vc link`"
            );
        }
    }

    private static string GetTokenCachePath(string dir, string projectId)
    {
        AssertCliId(projectId, "project");
        return Path.Combine(dir, "com.vercel.token", projectId + ".json");
    }

    private static string? StringProperty(JsonObject? obj, string name) =>
        obj?[name] is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
}
