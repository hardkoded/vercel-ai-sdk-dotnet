// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http.Headers;
using System.Text;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI;

/// <summary>One HTTP round-trip, including response headers.</summary>
internal sealed class ProviderExchangeResult
{
    /// <summary>Creates a completed exchange.</summary>
    public ProviderExchangeResult(
        string body,
        byte[] bytes,
        IReadOnlyDictionary<string, string> headers
    )
    {
        Body = body ?? string.Empty;
        Bytes = bytes ?? Array.Empty<byte>();
        Headers = headers ?? new Dictionary<string, string>();
    }

    /// <summary>Response body decoded as UTF-8.</summary>
    public string Body { get; }

    /// <summary>Raw response bytes.</summary>
    public byte[] Bytes { get; }

    /// <summary>Response headers, including content headers.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }

    /// <summary>HTTP status code of the response. A successful exchange is usually 200.</summary>
    public int StatusCode { get; init; } = 200;

    /// <summary>URL of the request, for the error of a body that is not JSON.</summary>
    public string Url { get; init; } = string.Empty;

    /// <summary>Request body values of the call, for the error of a body that is not JSON. Read only when that error is built.</summary>
    public Func<object?>? RequestBodyValues { get; init; }

    /// <summary>Runs <paramref name="read"/>, and gives an <see cref="ApiException"/> it throws the request body values.</summary>
    internal T Read<T>(Func<T> read) => RequestBodies.Read(RequestBodyValues, read);
}

/// <summary>Sends one provider request and keeps the response headers.</summary>
internal static class ProviderExchange
{
    private const long MaxErrorBodyBytes = 1024 * 1024;
    private const int MaxRedirects = 10;
    private const string CallerTokenName = "Vercel.AI.CallerToken";
#if NET
    private static readonly HttpRequestOptionsKey<CancellationToken> CallerTokenKey = new(
        CallerTokenName
    );
#endif

    private static readonly Lazy<HttpClient> NoRedirectClient = new Lazy<HttpClient>(() =>
        new HttpClient(new GlobalFetchHandler(allowAutoRedirect: false))
    );

    /// <summary>
    /// Returns the caller's own token that <see cref="GetResponseUrlAsync"/> stored on <paramref name="request"/>.
    /// <c>HttpClient</c> hands a message handler a linked token, so this is how a handler sees the identity of the
    /// caller's token, which upstream exposes as <c>init.signal</c>.
    /// </summary>
    internal static CancellationToken? GetCallerToken(HttpRequestMessage request)
    {
#if NET
        return request.Options.TryGetValue(CallerTokenKey, out var token) ? token : null;
#else
        return request.Properties.TryGetValue(CallerTokenName, out var token)
            ? (CancellationToken)token
            : null;
#endif
    }

    private static void SetCallerToken(HttpRequestMessage request, CancellationToken token)
    {
#if NET
        request.Options.Set(CallerTokenKey, token);
#else
        request.Properties[CallerTokenName] = token;
#endif
    }

    /// <summary>Sends <paramref name="content"/> and returns the body when the status is successful.</summary>
    public static async Task<ProviderExchangeResult> SendAsync(
        HttpClient httpClient,
        HttpMethod method,
        Uri uri,
        HttpContent? content,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken,
        Func<int, string, ApiException>? failedResponseHandler = null,
        ResponseHandler<Exception>? errorResponseHandler = null,
        object? requestBodyValues = null
    )
    {
        using (var request = new HttpRequestMessage(method, uri))
        {
            Apply(request, headers);
            request.Content = content;
            var bodyValues = requestBodyValues is { } given
                ? () => given
                : await RequestBodies.CaptureAsync(content).ConfigureAwait(false);

            HttpResponseMessage response;
            try
            {
                response = await httpClient
                    .SendAsync(request, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (OperationCanceledException exception)
                when (cancellationToken.IsCancellationRequested)
            {
                throw new ApiUserAbortException(exception, cancellationToken);
            }

            try
            {
                var bytes =
                    response.Content == null
                        ? Array.Empty<byte>()
                        : await CancellableReads
                            .ReadAsByteArrayAsync(response.Content, cancellationToken)
                            .ConfigureAwait(false);
                var body = Encoding.UTF8.GetString(bytes);
                if (!response.IsSuccessStatusCode)
                {
                    var errorBodyValues = bodyValues();
                    if (errorResponseHandler != null)
                    {
                        var error = await errorResponseHandler(
                                response,
                                uri.AbsoluteUri,
                                errorBodyValues,
                                cancellationToken
                            )
                            .ConfigureAwait(false);
                        (error as ApiException)?.SetRequestBodyValues(errorBodyValues);
                        throw error;
                    }

                    var failure =
                        failedResponseHandler != null
                            ? failedResponseHandler((int)response.StatusCode, body)
                            : ProviderHttp.MapStatus((int)response.StatusCode, body);
                    failure.SetRequestBodyValues(errorBodyValues);
                    throw failure;
                }

                return new ProviderExchangeResult(body, bytes, Copy(response))
                {
                    StatusCode = (int)response.StatusCode,
                    Url = uri.ToString(),
                    RequestBodyValues = bodyValues,
                };
            }
            finally
            {
                response.Dispose();
            }
        }
    }

    /// <summary>
    /// Gets a URL that came from response text. Redirects are followed here, one hop at a time. A hop off <paramref name="trustedOrigin"/>
    /// must pass <paramref name="validateUrl"/> before it is requested, and gets <paramref name="untrustedHeaders"/> instead of <paramref name="trustedHeaders"/> (none by default).
    /// Hops off the trusted origin use <paramref name="downloadClient"/> (null uses <paramref name="httpClient"/>); it should not follow redirects.
    /// When a client follows one anyway, the final URL is checked too. The body is read in chunks and stops at the download size limit.
    /// </summary>
    public static async Task<ProviderExchangeResult> GetResponseUrlAsync(
        HttpClient httpClient,
        string url,
        string? trustedOrigin,
        Action<string> validateUrl,
        IReadOnlyDictionary<string, string?>? trustedHeaders,
        CancellationToken cancellationToken,
        HttpClient? downloadClient = null,
        IReadOnlyDictionary<string, string?>? untrustedHeaders = null,
        Vercel.AI.Util.DownloadFetch? downloadFetch = null,
        Func<int, string, ApiException>? failedResponseHandler = null,
        long? maxPendingBodyBytes = null,
        long? maxBytes = null,
        CancellationToken? bodyCancellationToken = null,
        ResponseHandler<Exception>? errorResponseHandler = null
    )
    {
        // Once the response headers are in, the body is read under this token. Without it the same token as the request.
        var bodyToken = bodyCancellationToken ?? cancellationToken;
        if (downloadFetch != null)
        {
            return await GetResponseUrlThroughFetchAsync(
                    url,
                    trustedOrigin,
                    trustedHeaders,
                    untrustedHeaders,
                    downloadFetch,
                    cancellationToken
                )
                .ConfigureAwait(false);
        }

        var current = new Uri(url);
        for (var redirectCount = 0; redirectCount <= MaxRedirects; redirectCount++)
        {
            var trusted =
                trustedOrigin != null
                && ProviderValues.IsSameOrigin(current.AbsoluteUri, trustedOrigin);
            if (!trusted)
            {
                validateUrl(current.AbsoluteUri);
            }

            using (var request = new HttpRequestMessage(HttpMethod.Get, current))
            {
                SetCallerToken(request, cancellationToken);
                Apply(request, trusted ? trustedHeaders : untrustedHeaders);
                var client = trusted ? httpClient : downloadClient ?? httpClient;
                using (
                    var response = await client
                        .SendAsync(
                            request,
                            HttpCompletionOption.ResponseHeadersRead,
                            cancellationToken
                        )
                        .ConfigureAwait(false)
                )
                {
                    var location = response.Headers.Location;
                    if (IsRedirect(response.StatusCode) && location != null)
                    {
                        current = new Uri(current, location);
                        continue;
                    }

                    var finalUri = response.RequestMessage?.RequestUri;
                    if (
                        finalUri != null
                        && finalUri != current
                        && (
                            trustedOrigin == null
                            || !ProviderValues.IsSameOrigin(finalUri.AbsoluteUri, trustedOrigin)
                        )
                    )
                    {
                        validateUrl(finalUri.AbsoluteUri);
                    }

                    if (!response.IsSuccessStatusCode)
                    {
                        if (errorResponseHandler != null)
                        {
                            throw await errorResponseHandler(response, url, null, bodyToken)
                                .ConfigureAwait(false);
                        }

                        var errorBody = string.Empty;
                        try
                        {
                            errorBody = Encoding.UTF8.GetString(
                                await ResponseBodies
                                    .ReadResponseWithSizeLimitAsync(
                                        response,
                                        url,
                                        MaxErrorBodyBytes,
                                        bodyToken
                                    )
                                    .ConfigureAwait(false)
                            );
                        }
                        catch (DownloadError)
                        {
                            // An oversized error body is dropped. The status is the error.
                        }

                        var failure =
                            failedResponseHandler != null
                                ? failedResponseHandler((int)response.StatusCode, errorBody)
                                : ProviderHttp.MapStatusWithHeaders(
                                    (int)response.StatusCode,
                                    JsonValues.ExtractErrorMessage(
                                        errorBody,
                                        (int)response.StatusCode
                                    ),
                                    errorBody,
                                    null,
                                    url
                                );
                        // A GET reports an empty body, as getFromApi does.
                        failure.SetRequestBodyValues(RequestBodies.FromJson(null));
                        throw failure;
                    }

                    // A 202 body is bounded like upstream's readPendingBody.
                    byte[] bytes;
                    if (maxPendingBodyBytes is { } pendingLimit && (int)response.StatusCode == 202)
                    {
                        try
                        {
                            bytes = await ResponseBodies
                                .ReadResponseWithSizeLimitAsync(
                                    response,
                                    url,
                                    pendingLimit,
                                    bodyToken
                                )
                                .ConfigureAwait(false);
                        }
                        catch (DownloadError)
                        {
                            throw new ApiException(
                                "xAI video status response exceeded " + pendingLimit + " bytes",
                                202,
                                null
                            )
                            {
                                Url = url,
                            };
                        }
                    }
                    else
                    {
                        bytes = await ResponseBodies
                            .ReadResponseWithSizeLimitAsync(response, url, maxBytes, bodyToken)
                            .ConfigureAwait(false);
                    }

                    return new ProviderExchangeResult(
                        Encoding.UTF8.GetString(bytes),
                        bytes,
                        Copy(response)
                    )
                    {
                        StatusCode = (int)response.StatusCode,
                        Url = url,
                        RequestBodyValues = static () => RequestBodies.FromJson(null),
                    };
                }
            }
        }

        throw new DownloadError(url, "Too many redirects (max " + MaxRedirects + ")");
    }

    /// <summary>
    /// Gets a URL through a fetch, like upstream's <c>getFromApi</c>: every hop is validated, and a browser's opaque redirect is retried
    /// with the native <c>follow</c> mode. Credentials go only to the first hop when it is on <paramref name="trustedOrigin"/>.
    /// </summary>
    private static async Task<ProviderExchangeResult> GetResponseUrlThroughFetchAsync(
        string url,
        string? trustedOrigin,
        IReadOnlyDictionary<string, string?>? trustedHeaders,
        IReadOnlyDictionary<string, string?>? untrustedHeaders,
        Vercel.AI.Util.DownloadFetch fetch,
        CancellationToken cancellationToken
    )
    {
        var trusted = trustedOrigin != null && ProviderValues.IsSameOrigin(url, trustedOrigin);
        var headers = new Vercel.AI.Util.HeaderCollection();
        foreach (
            var pair in (trusted ? trustedHeaders : untrustedHeaders)
                ?? new Dictionary<string, string?>()
        )
        {
            if (pair.Value != null)
            {
                headers.Add(pair.Key, pair.Value);
            }
        }

        var response = await Vercel
            .AI.Util.Download.FetchWithValidatedRedirectsAsync(
                url,
                headers,
                cancellationToken,
                MaxRedirects,
                fetch,
                trustedOrigin
            )
            .ConfigureAwait(false);
        var bytes = response.Body ?? Array.Empty<byte>();
        if (!response.Ok)
        {
            response.Cancel();
            var errorBody =
                bytes.LongLength > MaxErrorBodyBytes
                    ? string.Empty
                    : Encoding.UTF8.GetString(bytes);
            var failure = ProviderHttp.MapStatusWithHeaders(
                response.Status,
                JsonValues.ExtractErrorMessage(errorBody, response.Status),
                errorBody,
                null,
                url
            );
            failure.SetRequestBodyValues(RequestBodies.FromJson(null));
            throw failure;
        }

        if (bytes.LongLength > Vercel.AI.Util.Download.DefaultMaxBytes)
        {
            throw new DownloadError(
                url,
                "Download of "
                    + url
                    + " exceeded maximum size of "
                    + Vercel.AI.Util.Download.DefaultMaxBytes
                    + " bytes."
            );
        }

        var copied = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in response.Headers.Entries())
        {
            copied[header.Key] = header.Value;
        }

        return new ProviderExchangeResult(Encoding.UTF8.GetString(bytes), bytes, copied)
        {
            StatusCode = response.Status,
            Url = url,
            RequestBodyValues = static () => RequestBodies.FromJson(null),
        };
    }

    /// <summary>Client for hops off the provider origin: it never follows a redirect, so the loop can check each hop first.</summary>
    public static HttpClient DownloadClient(
        Vercel.AI.OpenAICompatible.OpenAICompatibleOptions options
    )
    {
        return options.DownloadHttpClient ?? NoRedirectClient.Value;
    }

    /// <summary>Returns <paramref name="configured"/>, or a client that does not follow redirects.</summary>
    public static HttpClient DownloadClient(HttpClient? configured)
    {
        return configured ?? NoRedirectClient.Value;
    }

    private static bool IsRedirect(System.Net.HttpStatusCode status)
    {
        var code = (int)status;
        return code == 301 || code == 302 || code == 303 || code == 307 || code == 308;
    }

    /// <summary>JSON content whose media type is <c>application/json</c> without a charset parameter.</summary>
    public static StringContent Json(string json)
    {
        var content = new JsonBodyContent(json ?? string.Empty);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        return content;
    }

    /// <summary>Copies the headers of one call into a request header map. A header whose value is <c>null</c> is left out.</summary>
    public static Dictionary<string, string>? ToRequestHeaders(
        IReadOnlyDictionary<string, string?>? headers
    )
    {
        if (headers == null)
        {
            return null;
        }

        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in headers)
        {
            if (pair.Value != null)
            {
                result[pair.Key] = pair.Value;
            }
        }

        return result;
    }

    /// <summary>Copies provider headers and lets the call override them.</summary>
    public static Dictionary<string, string?> Merge(
        IReadOnlyDictionary<string, string?>? providerHeaders,
        IEnumerable<KeyValuePair<string, string>>? requestHeaders
    )
    {
        var headers = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        if (providerHeaders != null)
        {
            foreach (var pair in providerHeaders)
            {
                headers[pair.Key] = pair.Value;
            }
        }

        if (requestHeaders != null)
        {
            foreach (var pair in requestHeaders)
            {
                headers[pair.Key] = pair.Value;
            }
        }

        return headers;
    }

    /// <summary>Reads <c>error.message</c> and <c>error.code</c>.</summary>
    public static bool TryParseError(string json, out string message, out int code)
    {
        message = string.Empty;
        code = 0;
        try
        {
            using (var document = SecureJson.ParseDocument(json))
            {
                if (
                    !document.RootElement.TryGetProperty("error", out var error)
                    || error.ValueKind != System.Text.Json.JsonValueKind.Object
                    || !error.TryGetProperty("message", out var messageValue)
                    || messageValue.ValueKind != System.Text.Json.JsonValueKind.String
                    || !error.TryGetProperty("code", out var codeValue)
                    || codeValue.ValueKind != System.Text.Json.JsonValueKind.Number
                )
                {
                    return false;
                }

                message = messageValue.GetStringValue() ?? string.Empty;
                code = codeValue.GetInt32();
                return true;
            }
        }
        catch (System.Text.Json.JsonException)
        {
            return false;
        }
    }

    /// <summary><c>ai-sdk/{provider}/{version}</c>.</summary>
    public static string UserAgent(string provider)
    {
        return "ai-sdk/" + provider + "/" + AiSdkVersion.Version;
    }

    /// <summary>The headers a hop off the provider origin may carry: only <c>User-Agent</c>, as upstream <c>getFromApi</c> keeps it when it drops the rest.</summary>
    public static Dictionary<string, string?> UserAgentOnly(
        IReadOnlyDictionary<string, string?>? headers
    )
    {
        var result = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        if (headers != null && headers.TryGetValue("User-Agent", out var userAgent))
        {
            result["User-Agent"] = userAgent;
        }

        return result;
    }

    /// <summary>Adds the SDK user agent when the caller did not set one.</summary>
    public static void AddUserAgent(IDictionary<string, string?> headers, string provider)
    {
        foreach (var key in headers.Keys)
        {
            if (string.Equals(key, "User-Agent", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
        }

        headers["User-Agent"] = UserAgent(provider);
    }

    private static void Apply(
        HttpRequestMessage request,
        IReadOnlyDictionary<string, string?>? headers
    )
    {
        if (headers == null)
        {
            return;
        }

        foreach (var pair in headers)
        {
            if (string.IsNullOrEmpty(pair.Value))
            {
                continue;
            }

            if (pair.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (pair.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
            {
                var value = pair.Value!;
                var space = value.IndexOf(' ');
                if (space > 0)
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue(
                        value.Substring(0, space),
                        value.Substring(space + 1)
                    );
                }
                else
                {
                    request.Headers.TryAddWithoutValidation("Authorization", value);
                }

                continue;
            }

            request.Headers.TryAddWithoutValidation(pair.Key, pair.Value);
        }
    }

    private static Dictionary<string, string> Copy(HttpResponseMessage response)
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in response.Headers)
        {
            headers[header.Key] = string.Join(",", header.Value);
        }

        if (response.Content != null)
        {
            foreach (var header in response.Content.Headers)
            {
                headers[header.Key] = string.Join(",", header.Value);
            }
        }

        return headers;
    }
}

/// <summary>
/// Transport of the default download client. It sends through <see cref="Vercel.AI.Util.Download.Fetch"/> when one is set,
/// like upstream's global <c>fetch</c>, and otherwise through a client that never follows a redirect.
/// </summary>
internal sealed class GlobalFetchHandler : DelegatingHandler
{
    public GlobalFetchHandler(bool allowAutoRedirect)
        : base(new HttpClientHandler { AllowAutoRedirect = allowAutoRedirect }) { }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        var fetch = Vercel.AI.Util.Download.Fetch;
        if (fetch == null)
        {
            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        var headers = new Vercel.AI.Util.HeaderCollection();
        foreach (var header in request.Headers)
        {
            headers.Add(header.Key, string.Join(",", header.Value));
        }

        byte[]? body = null;
        if (request.Content != null)
        {
            body = await request.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
            foreach (var header in request.Content.Headers)
            {
                headers.Add(header.Key, string.Join(",", header.Value));
            }
        }

        var redirect = ((HttpClientHandler)InnerHandler!).AllowAutoRedirect ? "follow" : "manual";
        var downloadRequest = new Vercel.AI.Util.DownloadRequest(
            headers,
            cancellationToken,
            redirect
        )
        {
            Method = request.Method.Method,
            Body = body,
        };
        var result = await fetch(request.RequestUri!.AbsoluteUri, downloadRequest)
            .ConfigureAwait(false);
        var message = new HttpResponseMessage((System.Net.HttpStatusCode)result.Status)
        {
            Content = new ByteArrayContent(result.Body ?? Array.Empty<byte>()),
            RequestMessage = request,
        };
        foreach (var header in result.Headers.Entries())
        {
            if (!message.Headers.TryAddWithoutValidation(header.Key, header.Value))
            {
                message.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }

        return message;
    }
}
