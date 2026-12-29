// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net.Http;
using System.Text;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Util;

/// <summary>Failure while downloading a URL.</summary>
public sealed class DownloadError : AiSdkError
{
    /// <summary>Marker for <see cref="IsInstance(object)"/>.</summary>
    public const string ErrorMarker = "vercel.ai.error.AI_DownloadError";

    /// <summary>Creates a download error.</summary>
    public DownloadError(
        string url,
        string message,
        int? statusCode = null,
        string? statusText = null,
        Exception? cause = null
    )
        : base("AI_DownloadError", message, cause)
    {
        Url = url;
        StatusCode = statusCode;
        StatusText = statusText;
        SetMarker(ErrorMarker, true);
    }

    /// <summary>URL that failed.</summary>
    public string Url { get; }

    /// <summary>HTTP status, when the response was received.</summary>
    public int? StatusCode { get; }

    /// <summary>HTTP status text, when the response was received.</summary>
    public string? StatusText { get; }

    /// <summary>Returns whether <paramref name="error"/> carries this error's marker.</summary>
    public static new bool IsInstance(object? error)
    {
        return HasMarker(error, ErrorMarker);
    }

    /// <summary>Builds the message used for a non-success HTTP response.</summary>
    public static DownloadError FromStatus(string url, int statusCode, string statusText)
    {
        return new DownloadError(
            url,
            "Failed to download " + url + ": " + statusCode + " " + statusText,
            statusCode,
            statusText
        );
    }

    /// <summary>Builds the message used when the transport throws.</summary>
    public static DownloadError FromCause(string url, Exception cause)
    {
        return new DownloadError(url, "Failed to download " + url + ": " + cause, cause: cause);
    }
}

/// <summary>Bytes and media type returned by <c>Download.GetAsync</c>.</summary>
public sealed class DownloadResult
{
    /// <summary>Creates a download result.</summary>
    public DownloadResult(byte[]? data, string? mediaType)
    {
        Data = data ?? Array.Empty<byte>();
        MediaType = mediaType;
    }

    /// <summary>Response body.</summary>
    public byte[] Data { get; }

    /// <summary>Content-Type header, when present.</summary>
    public string? MediaType { get; }
}

/// <summary>Options passed to a download fetch implementation.</summary>
public sealed class DownloadRequest
{
    /// <summary>Creates the request.</summary>
    public DownloadRequest(
        HeaderCollection? headers,
        CancellationToken abortSignal,
        string redirect
    )
    {
        Headers = headers ?? new HeaderCollection();
        AbortSignal = abortSignal;
        Redirect = redirect;
    }

    /// <summary>Request headers.</summary>
    public HeaderCollection Headers { get; }

    /// <summary>Cancellation signal for the attempt.</summary>
    public CancellationToken AbortSignal { get; }

    /// <summary><c>manual</c>, <c>follow</c>, or <c>error</c>.</summary>
    public string Redirect { get; }

    /// <summary>HTTP method. Defaults to <c>GET</c>.</summary>
    public string Method { get; set; } = "GET";

    /// <summary>Request body, or <c>null</c> for none.</summary>
    public byte[]? Body { get; set; }

    /// <summary>Largest body the fetch may read. The default fetch stops reading past it.</summary>
    public long MaxBytes { get; set; } = Download.DefaultMaxBytes;

    /// <summary>
    /// True for a developer-configured origin, such as a provider base URL. The default fetch skips the resolved-address check
    /// for it, because such an origin may legitimately resolve to a private address.
    /// </summary>
    internal bool IsTrustedOrigin { get; set; }

    /// <summary>
    /// True when the default fetch must also read the body of a non-success response. A caller that parses an error body,
    /// such as an OAuth token endpoint, sets it.
    /// </summary>
    internal bool ReadErrorBody { get; set; }
}

/// <summary>One HTTP response seen by <see cref="Download"/>.</summary>
public sealed class DownloadResponse
{
    /// <summary>Creates a response.</summary>
    public DownloadResponse(
        int status,
        string? statusText,
        HeaderCollection? headers,
        byte[]? body,
        string? type = "basic"
    )
    {
        Status = status;
        StatusText = statusText ?? string.Empty;
        Headers = headers ?? new HeaderCollection();
        Body = body;
        Type = type ?? "basic";
    }

    /// <summary>HTTP status.</summary>
    public int Status { get; }

    /// <summary>HTTP status text.</summary>
    public string StatusText { get; }

    /// <summary>Response headers.</summary>
    public HeaderCollection Headers { get; }

    /// <summary>Response body. May be null.</summary>
    public byte[]? Body { get; }

    /// <summary><c>basic</c> or <c>opaqueredirect</c>.</summary>
    public string Type { get; }

    /// <summary>Whether the status is 200-299.</summary>
    public bool Ok
    {
        get { return Status >= 200 && Status <= 299; }
    }

    /// <summary>Called when the body is cancelled.</summary>
    public Action? OnCancel { get; set; }

    /// <summary>Whether <see cref="Cancel"/> has run.</summary>
    public bool Cancelled { get; private set; }

    /// <summary>Releases the body. Failures are ignored.</summary>
    public void Cancel()
    {
        try
        {
            Cancelled = true;
            var onCancel = OnCancel;
            if (onCancel != null)
            {
                onCancel();
            }
        }
        catch (Exception) { }
    }

    /// <summary>A successful body response.</summary>
    public static DownloadResponse Bytes(byte[]? body, string? mediaType, int status = 200)
    {
        var headers = new HeaderCollection();
        if (mediaType != null)
        {
            headers.Add("content-type", mediaType);
        }

        return new DownloadResponse(status, "OK", headers, body);
    }

    /// <summary>A successful UTF-8 text response.</summary>
    public static DownloadResponse Text(string? text, string? mediaType = "text/plain")
    {
        return Bytes(Encoding.UTF8.GetBytes(text ?? string.Empty), mediaType);
    }
}

/// <summary>Fetches one URL for <see cref="Download"/>.</summary>
public delegate Task<DownloadResponse> DownloadFetch(string url, DownloadRequest request);

/// <summary>
/// Download function created by <see cref="Download.CreateDownload"/>. C# has no callable overloads, so the two upstream call
/// signatures are <see cref="InvokeAsync(IReadOnlyList{DownloadRequestItem})"/> and <see cref="InvokeAsync(DownloadRequestItem)"/>.
/// </summary>
public sealed class CreatedDownload
{
    private readonly long? _maxBytes;
    private readonly DownloadFetch? _fetch;

    internal CreatedDownload(long? maxBytes, DownloadFetch? fetch)
    {
        _maxBytes = maxBytes;
        _fetch = fetch;
    }

    /// <summary>Downloads one request. This is the shape of the <c>Download</c> option of transcribe and generateVideo.</summary>
    public Task<DownloadResult> InvokeAsync(DownloadRequestItem request)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        return Download.GetAsync(request.Url, _maxBytes, request.AbortSignal, _fetch);
    }

    /// <summary>Downloads a batch. A URL the model supports is passed through as a null result.</summary>
    public async Task<IReadOnlyList<DownloadResult>> InvokeAsync(
        IReadOnlyList<DownloadRequestItem> requests
    )
    {
        if (requests == null)
        {
            throw new ArgumentNullException(nameof(requests));
        }

        var tasks = new Task<DownloadResult>[requests.Count];
        for (var i = 0; i < requests.Count; i++)
        {
            var item = requests[i];
            tasks[i] = item.IsUrlSupportedByModel
                ? Task.FromResult<DownloadResult>(null!)
                : InvokeAsync(item);
        }

        return await Task.WhenAll(tasks).ConfigureAwait(false);
    }

    /// <summary>Converts to the batch shape of <c>ExperimentalDownload</c>.</summary>
    public static implicit operator Func<
        IReadOnlyList<DownloadRequestItem>,
        Task<IReadOnlyList<DownloadResult>>
    >(CreatedDownload download)
    {
        return download.InvokeAsync;
    }

    /// <summary>Converts to the single-request shape of the <c>Download</c> option of transcribe and generateVideo.</summary>
    public static implicit operator Func<string, CancellationToken, Task<DownloadedMedia>>(
        CreatedDownload download
    )
    {
        return async (url, cancellationToken) =>
        {
            var result = await download
                .InvokeAsync(
                    new DownloadRequestItem(new Uri(url), false) { AbortSignal = cancellationToken }
                )
                .ConfigureAwait(false);
            return new DownloadedMedia(result.Data, result.MediaType);
        };
    }
}

/// <summary>Downloads a URL with SSRF checks on every redirect hop.</summary>
public static class Download
{
    /// <summary>Default maximum download size: 2 GiB.</summary>
    public const long DefaultMaxBytes = 2L * 1024L * 1024L * 1024L;

    private const int MaxRedirects = 10;

    private static readonly char[] C0ControlOrSpace =
    [
        .. Enumerable.Range(0, 0x21).Select(code => (char)code),
    ];

    private static readonly string[] SafeUntrustedFirstHopHeaders =
    [
        "accept",
        "accept-language",
        "baggage",
        "cache-control",
        "idempotency-key",
        "if-match",
        "if-modified-since",
        "if-none-match",
        "if-range",
        "if-unmodified-since",
        "pragma",
        "range",
        "traceparent",
        "tracestate",
        "user-agent",
        "x-correlation-id",
        "x-request-id",
    ];

    /// <summary>
    /// Fetch used when a call does not pass its own. Read on each download so a replacement is picked up immediately.
    /// </summary>
    public static DownloadFetch? Fetch { get; set; }

    /// <summary>
    /// When true, an opaque redirect is followed natively. Server runtimes leave this false and fail closed.
    /// </summary>
    public static bool IsBrowser { get; set; }

    /// <summary>User-Agent suffix sent on download requests.</summary>
    public static string? UserAgent { get; set; } = "ai-sdk/dotnet";

    /// <summary>
    /// Creates a download function with configurable options. Maps to <c>createDownload</c>. The result converts to the <c>Download</c> option of
    /// <see cref="Operations.DecideRequest"/>, <see cref="Operations.ExtractRequest"/>, <see cref="Operations.TranscribeRequest"/> and
    /// <see cref="Operations.GenerateVideoRequest"/>, and to <c>ExperimentalDownload</c>. A batch call passes through a URL the model supports
    /// (a null result) and downloads all others with <paramref name="fetch"/>. A single request downloads that URL.
    /// </summary>
    /// <param name="maxBytes">Maximum allowed download size in bytes. Default: 2 GiB.</param>
    /// <param name="fetch">Fetch transport, for example one that validates DNS at connection time.</param>
    public static CreatedDownload CreateDownload(long? maxBytes = null, DownloadFetch? fetch = null)
    {
        return new CreatedDownload(maxBytes, fetch);
    }

    /// <summary>Downloads <paramref name="url"/>.</summary>
    public static Task<DownloadResult> GetAsync(
        Uri url,
        long? maxBytes = null,
        CancellationToken abortSignal = default,
        DownloadFetch? fetch = null
    )
    {
        if (url == null)
        {
            throw new ArgumentNullException(nameof(url));
        }

        var urlText = string.Equals(url.Scheme, "data", StringComparison.OrdinalIgnoreCase)
            ? url.OriginalString
            : url.AbsoluteUri;
        return GetAsync(urlText, maxBytes ?? DefaultMaxBytes, abortSignal, fetch);
    }

    /// <summary>Throws <see cref="DownloadError"/> when <paramref name="url"/> is not safe to request.</summary>
    public static void ValidateDownloadUrl(string url)
    {
        Uri parsed;
        try
        {
            parsed = new Uri(url, UriKind.Absolute);
        }
        catch (Exception)
        {
            throw new DownloadError(url, "Invalid URL: " + url);
        }

        if (string.Equals(parsed.Scheme, "data", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (
            !string.Equals(parsed.Scheme, "http", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(parsed.Scheme, "https", StringComparison.OrdinalIgnoreCase)
        )
        {
            throw new DownloadError(
                url,
                "URL scheme must be http, https, or data, got " + parsed.Scheme + ":"
            );
        }

        var hostname = (parsed.Host ?? string.Empty).ToLowerInvariant().TrimEnd('.');
        if (
            hostname.StartsWith("[", StringComparison.Ordinal)
            && hostname.EndsWith("]", StringComparison.Ordinal)
        )
        {
            hostname = hostname.Substring(1, hostname.Length - 2);
        }

        if (hostname.Length == 0)
        {
            throw new DownloadError(url, "URL must have a hostname");
        }

        if (
            hostname == "localhost"
            || hostname.EndsWith(".local", StringComparison.Ordinal)
            || hostname.EndsWith(".localhost", StringComparison.Ordinal)
            || hostname.EndsWith(".internal", StringComparison.Ordinal)
        )
        {
            throw new DownloadError(url, "URL with hostname " + hostname + " is not allowed");
        }

        if (parsed.HostNameType == UriHostNameType.IPv6 || hostname.IndexOf(':') >= 0)
        {
            if (IsPrivateIPv6(hostname))
            {
                throw new DownloadError(
                    url,
                    "URL with IPv6 address " + parsed.Host + " is not allowed"
                );
            }

            return;
        }

        if (IsIPv4(hostname) && IsPrivateIPv4(hostname))
        {
            throw new DownloadError(url, "URL with IP address " + hostname + " is not allowed");
        }
    }

    internal static async Task<DownloadResult> GetAsync(
        string urlText,
        long maxBytes,
        CancellationToken abortSignal,
        DownloadFetch? fetch
    )
    {
        try
        {
            if (urlText.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                ValidateDownloadUrl(urlText);
                return DecodeDataUrl(urlText, maxBytes);
            }

            var headers = new HeaderCollection();
            headers.Add("user-agent", UserAgent ?? "ai-sdk/dotnet");
            var response = await FetchWithValidatedRedirectsAsync(
                    urlText,
                    maxBytes,
                    headers,
                    abortSignal,
                    MaxRedirects,
                    fetch,
                    null
                )
                .ConfigureAwait(false);
            if (!response.Ok)
            {
                response.Cancel();
                throw DownloadError.FromStatus(urlText, response.Status, response.StatusText);
            }

            var data = ReadWithLimit(response, urlText, maxBytes);
            var mediaType = response.Headers.Get("content-type");
            return new DownloadResult(data, mediaType);
        }
        catch (DownloadError)
        {
            throw;
        }
        catch (Exception error)
        {
            throw DownloadError.FromCause(urlText, error);
        }
    }

    /// <summary>
    /// Fetches a URL and validates every hop with <see cref="ValidateDownloadUrl(string)"/> before it is requested.
    /// Redirects are followed one hop at a time. All caller headers except <c>user-agent</c> are dropped on a redirect that
    /// crosses origin. Each hop gets its own copy of the headers.
    /// </summary>
    /// <param name="url">First URL to request.</param>
    /// <param name="headers">Request headers, or <c>null</c> to send none.</param>
    /// <param name="abortSignal">Cancellation signal passed to every hop.</param>
    /// <param name="maxRedirects">Largest number of redirects to follow.</param>
    /// <param name="fetch">Fetch used for every hop. Defaults to <see cref="Fetch"/>, then the built-in fetch.</param>
    /// <param name="trustedOrigin">
    /// A developer-configured origin, such as a provider base URL, whose hops skip validation. Never derive it from response data.
    /// </param>
    /// <returns>The final response. The caller checks <see cref="DownloadResponse.Ok"/> and reads the body.</returns>
    /// <exception cref="DownloadError">A hop is unsafe, the redirect limit is exceeded, or a redirect cannot be validated.</exception>
    public static Task<DownloadResponse> FetchWithValidatedRedirectsAsync(
        string url,
        HeaderCollection? headers = null,
        CancellationToken abortSignal = default,
        int maxRedirects = MaxRedirects,
        DownloadFetch? fetch = null,
        string? trustedOrigin = null
    )
    {
        return FetchWithValidatedRedirectsAsync(
            url,
            DefaultMaxBytes,
            headers,
            abortSignal,
            maxRedirects,
            fetch,
            trustedOrigin
        );
    }

    /// <summary>
    /// Fetches an untrusted URL with first-hop credential isolation and validated redirects. Maps to <c>fetchUntrustedUrl</c>.
    /// Without a matching <paramref name="credentialedOrigin"/> (or <paramref name="trustedOrigin"/> when it is omitted), only
    /// allowlisted request metadata is sent on the first hop. Proxy, metadata, cookie, and hop-by-hop headers are sanitized even
    /// for a matching origin. Inject <see cref="GuardedFetch"/> for connect-time DNS validation.
    /// </summary>
    /// <param name="url">First URL to request.</param>
    /// <param name="headers">Request headers, or <c>null</c> to send none.</param>
    /// <param name="credentialedOrigin">
    /// The developer-configured origin allowed to receive arbitrary caller headers on the first hop. Defaults to
    /// <paramref name="trustedOrigin"/>. An explicit value takes precedence and does not exempt the URL from validation.
    /// </param>
    /// <param name="untrustedFirstHopHeaders">
    /// Additional header names, matched case-insensitively, that are safe to disclose to an untrusted first hop. Use only for
    /// non-credential protocol metadata.
    /// </param>
    /// <param name="abortSignal">Cancellation signal passed to every hop.</param>
    /// <param name="maxRedirects">Largest number of redirects to follow.</param>
    /// <param name="fetch">Fetch used for every hop. Defaults to <see cref="Fetch"/>, then the built-in fetch.</param>
    /// <param name="trustedOrigin">
    /// A developer-configured origin whose hops skip validation. Both origin options must come from developer configuration,
    /// never from response data.
    /// </param>
    /// <returns>The final response. The caller checks <see cref="DownloadResponse.Ok"/> and reads the body.</returns>
    /// <exception cref="DownloadError">A hop is unsafe, the redirect limit is exceeded, or a redirect cannot be validated.</exception>
    public static Task<DownloadResponse> FetchUntrustedUrlAsync(
        string url,
        HeaderCollection? headers = null,
        string? credentialedOrigin = null,
        IEnumerable<string>? untrustedFirstHopHeaders = null,
        CancellationToken abortSignal = default,
        int maxRedirects = MaxRedirects,
        DownloadFetch? fetch = null,
        string? trustedOrigin = null
    )
    {
        HeaderCollection? firstHopHeaders = null;
        if (headers != null)
        {
            firstHopHeaders = RequestHeaders.SanitizeRequestHeaders(headers);
            var origin = credentialedOrigin ?? trustedOrigin;
            if (origin == null || !ProviderValues.IsSameOrigin(url, origin))
            {
                var allowed = new HashSet<string>(
                    SafeUntrustedFirstHopHeaders,
                    StringComparer.OrdinalIgnoreCase
                );
                foreach (var name in untrustedFirstHopHeaders ?? [])
                {
                    allowed.Add(name);
                }

                firstHopHeaders = new HeaderCollection(
                    firstHopHeaders.Entries().Where(header => allowed.Contains(header.Key))
                );
            }
        }

        return FetchWithValidatedRedirectsAsync(
            url,
            firstHopHeaders,
            abortSignal,
            maxRedirects,
            fetch,
            trustedOrigin
        );
    }

    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<
        DownloadFetch,
        object?
    > s_nativeDefaults = new();

    // Marks a fetch that wraps a plain client, so it counts as the native default and not as a custom fetch.
    internal static void MarkNativeDefault(DownloadFetch fetch) =>
        s_nativeDefaults.Add(fetch, null);

    private static bool IsNativeDefault(DownloadFetch fetch) =>
        s_nativeDefaults.TryGetValue(fetch, out _);

    /// <summary>
    /// Fetches one validated URL without following redirects. A redirect is rejected by default (<c>error</c>). A caller that passes
    /// <c>manual</c> must validate the <c>Location</c> target before it requests another URL.
    /// </summary>
    /// <param name="url">URL to request.</param>
    /// <param name="request">Method, headers, body, and cancellation signal. Its <see cref="DownloadRequest.Redirect"/> is replaced by <paramref name="redirect"/>.</param>
    /// <param name="fetch">Fetch used for the request. Defaults to <see cref="Fetch"/>, then the built-in fetch.</param>
    /// <param name="trustedOrigin">A developer-configured origin whose requests skip validation. Never derive it from response data.</param>
    /// <param name="redirect"><c>error</c> or <c>manual</c>.</param>
    /// <param name="requireDnsValidation">
    /// Reject untrusted URLs on server runtimes unless an explicit custom <paramref name="fetch"/> provides connect-time DNS
    /// validation and connection pinning. The runtime's default fetch, including <see cref="Fetch"/>, does not satisfy this requirement.
    /// </param>
    /// <exception cref="DownloadError">The URL is unsafe, or <paramref name="requireDnsValidation"/> is set and no custom fetch was passed.</exception>
    public static async Task<DownloadResponse> FetchWithValidatedEndpointAsync(
        string url,
        DownloadRequest? request = null,
        DownloadFetch? fetch = null,
        string? trustedOrigin = null,
        string redirect = "error",
        bool requireDnsValidation = false
    )
    {
        var isTrusted = trustedOrigin != null && ProviderValues.IsSameOrigin(url, trustedOrigin);
        if (!isTrusted)
        {
            ValidateDownloadUrl(url);

            if (
                requireDnsValidation
                && (fetch == null || fetch == Fetch || IsNativeDefault(fetch))
                && !IsBrowser
            )
            {
                throw new DownloadError(
                    url,
                    "This server runtime requires a custom fetch with connect-time DNS validation for untrusted URLs"
                );
            }
        }

        var init = new DownloadRequest(
            request == null ? null : new HeaderCollection(request.Headers.Entries()),
            request?.AbortSignal ?? default,
            redirect
        )
        {
            Method = request?.Method ?? "GET",
            Body = request?.Body,
            MaxBytes = request?.MaxBytes ?? DefaultMaxBytes,
            IsTrustedOrigin = isTrusted,
            ReadErrorBody = request?.ReadErrorBody ?? false,
        };
        return await (fetch ?? Fetch ?? DefaultFetchAsync)(url, init).ConfigureAwait(false);
    }

    private static async Task<DownloadResponse> FetchWithValidatedRedirectsAsync(
        string url,
        long maxBytes,
        HeaderCollection? headers,
        CancellationToken abortSignal,
        int maxRedirects,
        DownloadFetch? fetch,
        string? trustedOrigin
    )
    {
        var currentHeaders =
            headers == null ? null : RequestHeaders.SanitizeRequestHeaders(headers);

        // Snapshot per hop: an injected fetch may defer, and hops between credential drops would otherwise share one instance.
        DownloadRequest PerHopInit(string redirect, bool isTrustedHop)
        {
            return new DownloadRequest(
                currentHeaders == null ? null : new HeaderCollection(currentHeaders.Entries()),
                abortSignal,
                redirect
            )
            {
                MaxBytes = maxBytes,
                IsTrustedOrigin = isTrustedHop,
            };
        }

        var currentUrl = url;
        for (var redirectCount = 0; redirectCount <= maxRedirects; redirectCount++)
        {
            var isTrustedHop =
                trustedOrigin != null && ProviderValues.IsSameOrigin(currentUrl, trustedOrigin);
            if (!isTrustedHop)
            {
                ValidateDownloadUrl(currentUrl);
            }

            var currentFetch = fetch ?? Fetch ?? DefaultFetchAsync;
            var response = await currentFetch(currentUrl, PerHopInit("manual", isTrustedHop))
                .ConfigureAwait(false);
            if (string.Equals(response.Type, "opaqueredirect", StringComparison.Ordinal))
            {
                if (!IsBrowser)
                {
                    throw new DownloadError(
                        url,
                        "Redirect from " + currentUrl + " could not be validated and was blocked"
                    );
                }

                return await currentFetch(currentUrl, PerHopInit("follow", isTrustedHop))
                    .ConfigureAwait(false);
            }

            var location = response.Headers.Get("location");
            if (IsRedirectStatus(response.Status) && !string.IsNullOrEmpty(location))
            {
                // Start releasing the redirect response's connection before the next hop. Do not wait for it: a cancel that stays
                // pending must not hold up the redirect.
                _ = Task.Run(response.Cancel);
                var next = new Uri(new Uri(currentUrl), location);
                if (
                    string.Equals(
                        new Uri(currentUrl).Scheme,
                        "https",
                        StringComparison.OrdinalIgnoreCase
                    ) && string.Equals(next.Scheme, "http", StringComparison.OrdinalIgnoreCase)
                )
                {
                    throw new DownloadError(url, "Redirect from HTTPS to HTTP was blocked");
                }

                if (
                    currentHeaders != null
                    && !ProviderValues.IsSameOrigin(next.AbsoluteUri, currentUrl)
                )
                {
                    var userAgent = currentHeaders.Get("user-agent");
                    currentHeaders = new HeaderCollection();
                    if (userAgent != null)
                    {
                        currentHeaders.Add("user-agent", userAgent);
                    }
                }

                currentUrl = next.AbsoluteUri;
                continue;
            }

            return response;
        }

        throw new DownloadError(url, "Too many redirects (max " + maxRedirects + ")");
    }

    private static byte[] ReadWithLimit(DownloadResponse response, string url, long maxBytes)
    {
        var contentLength = response.Headers.Get("content-length");
        if (!string.IsNullOrEmpty(contentLength))
        {
            long length;
            if (
                long.TryParse(
                    contentLength,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out length
                )
                && length > maxBytes
            )
            {
                response.Cancel();
                throw new DownloadError(
                    url,
                    "Download of "
                        + url
                        + " exceeded maximum size of "
                        + maxBytes
                        + " bytes (Content-Length: "
                        + length
                        + ")."
                );
            }
        }

        var body = response.Body ?? Array.Empty<byte>();
        if (body.LongLength > maxBytes)
        {
            response.Cancel();
            throw new DownloadError(
                url,
                "Download of " + url + " exceeded maximum size of " + maxBytes + " bytes."
            );
        }

        return body;
    }

    // The `data:` URL processor of `fetch` (https://fetch.spec.whatwg.org/#data-url-processor).
    private static DownloadResult DecodeDataUrl(string urlText, long maxBytes)
    {
        // The URL parser drops tabs, newlines, and surrounding spaces and controls. `fetch` also drops the fragment.
        var url = urlText
            .Replace("\t", "")
            .Replace("\n", "")
            .Replace("\r", "")
            .Trim(C0ControlOrSpace);
        var fragment = url.IndexOf('#');
        if (fragment >= 0)
        {
            url = url.Substring(0, fragment);
        }

        var comma = url.IndexOf(',');
        if (comma < 0)
        {
            throw new FormatException("A data URL needs a comma before its data.");
        }

        var start = "data:".Length;
        var mimeType = PercentEncodeNonPrintable(url.Substring(start, comma - start)).Trim(' ');
        var data = PercentDecode(url.Substring(comma + 1));

        // Only a last `;base64`, with optional spaces after the semicolon, marks base64 data.
        if (mimeType.EndsWith("base64", StringComparison.OrdinalIgnoreCase))
        {
            var rest = mimeType.Substring(0, mimeType.Length - "base64".Length).TrimEnd(' ');
            if (rest.EndsWith(";", StringComparison.Ordinal))
            {
                mimeType = rest.Substring(0, rest.Length - 1);
                data = ByteEncoding.Atob(new string(Array.ConvertAll(data, value => (char)value)));
            }
        }

        if (data.LongLength > maxBytes)
        {
            throw new DownloadError(
                urlText,
                "Download of " + urlText + " exceeded maximum size of " + maxBytes + " bytes."
            );
        }

        if (mimeType.StartsWith(";", StringComparison.Ordinal))
        {
            mimeType = "text/plain" + mimeType;
        }

        return new DownloadResult(
            data,
            SerializeMimeType(mimeType) ?? "text/plain;charset=US-ASCII"
        );
    }

    // The URL parser percent-encodes controls and non-ASCII characters.
    private static string PercentEncodeNonPrintable(string text)
    {
        var result = new StringBuilder();
        foreach (var b in Encoding.UTF8.GetBytes(text))
        {
            if (b is >= 0x20 and <= 0x7e)
            {
                result.Append((char)b);
            }
            else
            {
                result.Append('%').Append(b.ToString("X2", CultureInfo.InvariantCulture));
            }
        }

        return result.ToString();
    }

    // Percent-decodes to bytes. A `%` without two hex digits stays as it is.
    private static byte[] PercentDecode(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        var length = 0;
        for (var i = 0; i < bytes.Length; i++)
        {
            if (
                bytes[i] == '%'
                && i + 2 < bytes.Length
                && Uri.IsHexDigit((char)bytes[i + 1])
                && Uri.IsHexDigit((char)bytes[i + 2])
            )
            {
                bytes[length++] = (byte)(
                    (Uri.FromHex((char)bytes[i + 1]) << 4) | Uri.FromHex((char)bytes[i + 2])
                );
                i += 2;
            }
            else
            {
                bytes[length++] = bytes[i];
            }
        }

        Array.Resize(ref bytes, length);
        return bytes;
    }

    // Parses and serializes a MIME type (https://mimesniff.spec.whatwg.org/#parsing-a-mime-type),
    // or returns null when it is not one.
    private static string? SerializeMimeType(string input)
    {
        input = input.Trim(' ');
        var slash = input.IndexOf('/');
        if (slash < 0)
        {
            return null;
        }

        var position = IndexOfOrEnd(input, ';', slash + 1);
        var type = input.Substring(0, slash);
        var subtype = input.Substring(slash + 1, position - slash - 1).TrimEnd(' ');
        if (!IsHttpToken(type) || !IsHttpToken(subtype))
        {
            return null;
        }

        var result = new StringBuilder((type + "/" + subtype).ToLowerInvariant());
        var names = new HashSet<string>(StringComparer.Ordinal);
        while (position < input.Length)
        {
            position++;
            while (position < input.Length && input[position] == ' ')
            {
                position++;
            }

            var nameStart = position;
            while (position < input.Length && input[position] != ';' && input[position] != '=')
            {
                position++;
            }

            var name = input.Substring(nameStart, position - nameStart).ToLowerInvariant();
            if (position >= input.Length)
            {
                break;
            }

            if (input[position] == ';')
            {
                continue;
            }

            // Skip the `=`.
            if (++position >= input.Length)
            {
                break;
            }

            string value;
            if (input[position] == '"')
            {
                var quoted = new StringBuilder();
                for (position++; position < input.Length && input[position] != '"'; position++)
                {
                    if (input[position] == '\\' && position + 1 < input.Length)
                    {
                        position++;
                    }

                    quoted.Append(input[position]);
                }

                value = quoted.ToString();
                position = IndexOfOrEnd(input, ';', position);
            }
            else
            {
                var valueStart = position;
                position = IndexOfOrEnd(input, ';', position);
                value = input.Substring(valueStart, position - valueStart).TrimEnd(' ');
                if (value.Length == 0)
                {
                    continue;
                }
            }

            if (!IsHttpToken(name) || !value.All(IsQuotedStringCharacter) || !names.Add(name))
            {
                continue;
            }

            if (!IsHttpToken(value))
            {
                value = "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
            }

            result.Append(';').Append(name).Append('=').Append(value);
        }

        return result.ToString();
    }

    private static int IndexOfOrEnd(string text, char value, int start)
    {
        var index = start < text.Length ? text.IndexOf(value, start) : -1;
        return index < 0 ? text.Length : index;
    }

    private static bool IsHttpToken(string text)
    {
        return text.Length > 0
            && text.All(c =>
                c is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9'
                || "!#$%&'*+-.^_`|~".IndexOf(c) >= 0
            );
    }

    private static bool IsQuotedStringCharacter(char c)
    {
        return c is '\t' or >= ' ' and <= '~';
    }

    private static bool IsRedirectStatus(int status)
    {
        return status == 301 || status == 302 || status == 303 || status == 307 || status == 308;
    }

    internal static Task<DownloadResponse> DefaultFetchAsync(string url, DownloadRequest request)
    {
        return DefaultFetchCoreAsync(url, request);
    }

    private static async Task<DownloadResponse> DefaultFetchCoreAsync(
        string url,
        DownloadRequest request
    )
    {
        // The default fetch uses the runtime transport. It does not validate resolved DNS addresses or pin connections. An
        // application that downloads untrusted URLs passes a DNS-validating fetch (see GuardedFetch) instead.
        using (var handler = new HttpClientHandler { AllowAutoRedirect = false })
        using (var client = new HttpClient(handler))
        {
            return await SendAsync(client, url, request).ConfigureAwait(false);
        }
    }

    internal static async Task<DownloadResponse> SendAsync(
        HttpClient client,
        string url,
        DownloadRequest request
    )
    {
        using (var message = new HttpRequestMessage(new HttpMethod(request.Method), url))
        {
            if (request.Body != null)
            {
                message.Content = new ByteArrayContent(request.Body);
            }

            foreach (var header in request.Headers.Entries())
            {
                if (!message.Headers.TryAddWithoutValidation(header.Key, header.Value))
                {
                    message.Content?.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            using (
                var response = await client
                    .SendAsync(
                        message,
                        HttpCompletionOption.ResponseHeadersRead,
                        request.AbortSignal
                    )
                    .ConfigureAwait(false)
            )
            {
                if (
                    string.Equals(request.Redirect, "error", StringComparison.Ordinal)
                    && IsRedirectStatus((int)response.StatusCode)
                )
                {
                    throw new DownloadError(url, "Redirect from " + url + " was blocked");
                }

                var headers = new HeaderCollection();
                foreach (var header in response.Headers)
                {
                    foreach (var value in header.Value)
                    {
                        headers.Add(header.Key, value);
                    }
                }

                foreach (var header in response.Content.Headers)
                {
                    foreach (var value in header.Value)
                    {
                        headers.Add(header.Key, value);
                    }
                }

                // Only a successful body is read, unless the caller parses error bodies. It is read in chunks, so the size limit stops the transfer.
                var body =
                    response.IsSuccessStatusCode || request.ReadErrorBody
                        ? await ResponseBodies
                            .ReadResponseWithSizeLimitAsync(
                                response,
                                url,
                                request.MaxBytes,
                                request.AbortSignal
                            )
                            .ConfigureAwait(false)
                        : null;
                return new DownloadResponse(
                    (int)response.StatusCode,
                    response.ReasonPhrase,
                    headers,
                    body
                );
            }
        }
    }

    internal static bool IsIPv4(string hostname)
    {
        var parts = hostname.Split('.');
        if (parts.Length != 4)
        {
            return false;
        }

        for (var i = 0; i < parts.Length; i++)
        {
            int number;
            if (
                !int.TryParse(parts[i], NumberStyles.None, CultureInfo.InvariantCulture, out number)
                || number < 0
                || number > 255
                || number.ToString(CultureInfo.InvariantCulture) != parts[i]
            )
            {
                return false;
            }
        }

        return true;
    }

    internal static bool IsPrivateIPv4(string ip)
    {
        var parts = ip.Split('.');
        var a = int.Parse(parts[0], CultureInfo.InvariantCulture);
        var b = int.Parse(parts[1], CultureInfo.InvariantCulture);
        var c = int.Parse(parts[2], CultureInfo.InvariantCulture);
        if (a == 0 || a == 10 || a == 127)
        {
            return true;
        }

        if (a == 100 && b >= 64 && b <= 127)
        {
            return true;
        }

        if (a == 169 && b == 254)
        {
            return true;
        }

        if (a == 172 && b >= 16 && b <= 31)
        {
            return true;
        }

        if (a == 192 && b == 0 && (c == 0 || c == 2))
        {
            return true;
        }

        if (a == 192 && b == 168)
        {
            return true;
        }

        if (a == 198 && (b == 18 || b == 19))
        {
            return true;
        }

        if (a == 198 && b == 51 && c == 100)
        {
            return true;
        }

        if (a == 203 && b == 0 && c == 113)
        {
            return true;
        }

        return a >= 224;
    }

    internal static bool IsPrivateIPv6(string ip)
    {
        var groups = ParseIPv6(ip);
        if (groups == null)
        {
            return true;
        }

        if (TopZero(groups, 7) && (groups[7] == 0 || groups[7] == 1))
        {
            return true;
        }

        if ((groups[0] & 0xfe00) == 0xfc00)
        {
            return true;
        }

        if (
            (groups[0] & 0xffc0) == 0xfe80
            || (groups[0] & 0xffc0) == 0xfec0
            || (groups[0] & 0xff00) == 0xff00
        )
        {
            return true;
        }

        if (groups[0] == 0x2001 && groups[1] == 0x0db8)
        {
            return true;
        }

        if (groups[0] == 0x3fff && (groups[1] & 0xf000) == 0)
        {
            return true;
        }

        var embeds =
            TopZero(groups, 6)
            || (TopZero(groups, 5) && groups[5] == 0xffff)
            || (TopZero(groups, 4) && groups[4] == 0xffff && groups[5] == 0)
            || (
                groups[0] == 0x0064
                && groups[1] == 0xff9b
                && groups[2] == 0
                && groups[3] == 0
                && groups[4] == 0
                && groups[5] == 0
            )
            || (groups[0] == 0x0064 && groups[1] == 0xff9b && groups[2] == 0x0001);
        if (!embeds)
        {
            return false;
        }

        var a = (groups[6] >> 8) & 0xff;
        var b = groups[6] & 0xff;
        var c = (groups[7] >> 8) & 0xff;
        var d = groups[7] & 0xff;
        return IsPrivateIPv4(a + "." + b + "." + c + "." + d);
    }

    private static bool TopZero(int[] groups, int count)
    {
        for (var i = 0; i < count; i++)
        {
            if (groups[i] != 0)
            {
                return false;
            }
        }

        return true;
    }

    private static int[]? ParseIPv6(string ip)
    {
        var address = ip.ToLowerInvariant();
        var zone = address.IndexOf('%');
        if (zone >= 0)
        {
            address = address.Substring(0, zone);
        }

        var halves = address.Split(new[] { "::" }, StringSplitOptions.None);
        if (halves.Length > 2)
        {
            return null;
        }

        var head = ParseIPv6Groups(halves[0]);
        if (head == null)
        {
            return null;
        }

        if (halves.Length == 2)
        {
            var tail = ParseIPv6Groups(halves[1]);
            if (tail == null)
            {
                return null;
            }

            var fill = 8 - head.Count - tail.Count;
            if (fill < 0)
            {
                return null;
            }

            var groups = new int[8];
            head.CopyTo(groups, 0);
            tail.CopyTo(groups, head.Count + fill);
            return groups;
        }

        return head.Count == 8 ? head.ToArray() : null;
    }

    private static List<int>? ParseIPv6Groups(string segment)
    {
        var groups = new List<int>();
        if (segment.Length == 0)
        {
            return groups;
        }

        var parts = segment.Split(':');
        for (var i = 0; i < parts.Length; i++)
        {
            var part = parts[i];
            if (part.IndexOf('.') >= 0)
            {
                if (i != parts.Length - 1 || !IsIPv4(part))
                {
                    return null;
                }

                var bytes = part.Split('.');
                var a = int.Parse(bytes[0], CultureInfo.InvariantCulture);
                var b = int.Parse(bytes[1], CultureInfo.InvariantCulture);
                var c = int.Parse(bytes[2], CultureInfo.InvariantCulture);
                var d = int.Parse(bytes[3], CultureInfo.InvariantCulture);
                groups.Add((a << 8) | b);
                groups.Add((c << 8) | d);
                continue;
            }

            if (part.Length == 0 || part.Length > 4)
            {
                return null;
            }

            int value;
            if (
                !int.TryParse(
                    part,
                    NumberStyles.AllowHexSpecifier,
                    CultureInfo.InvariantCulture,
                    out value
                )
            )
            {
                return null;
            }

            groups.Add(value);
        }

        return groups;
    }
}

/// <summary>Arguments passed to a single asset download.</summary>
public sealed class AssetDownloadCall
{
    /// <summary>Creates the call.</summary>
    public AssetDownloadCall(Uri url, bool isUrlSupportedByModel, CancellationToken abortSignal)
    {
        Url = url;
        IsUrlSupportedByModel = isUrlSupportedByModel;
        AbortSignal = abortSignal;
    }

    /// <summary>URL to download.</summary>
    public Uri Url { get; }

    /// <summary>Whether the model can read the URL itself.</summary>
    public bool IsUrlSupportedByModel { get; }

    /// <summary>Cancellation signal forwarded from the caller.</summary>
    public CancellationToken AbortSignal { get; }
}

/// <summary>Default download function: downloads URLs the model cannot fetch itself.</summary>
public static class DefaultDownloadFunction
{
    /// <summary>Creates a function that downloads each URL the model does not support.</summary>
    public static Func<
        IReadOnlyList<DownloadRequestItem>,
        Task<IReadOnlyList<DownloadResult>>
    > Create(
        Func<AssetDownloadCall, Task<DownloadResult>>? download = null,
        CancellationToken abortSignal = default
    )
    {
        return async delegate(IReadOnlyList<DownloadRequestItem> requested)
        {
            var tasks = new Task<DownloadResult>[requested.Count];
            for (var i = 0; i < requested.Count; i++)
            {
                var item = requested[i];
                if (item.IsUrlSupportedByModel)
                {
                    tasks[i] = Task.FromResult<DownloadResult>(null!);
                    continue;
                }

                var call = new AssetDownloadCall(item.Url, item.IsUrlSupportedByModel, abortSignal);
                tasks[i] =
                    download != null
                        ? download(call)
                        : Download.GetAsync(item.Url, null, abortSignal);
            }

            var completed = await Task.WhenAll(tasks).ConfigureAwait(false);
            return completed;
        };
    }
}

/// <summary>One URL passed to <see cref="DefaultDownloadFunction"/>.</summary>
public sealed class DownloadRequestItem
{
    /// <summary>Creates a request item.</summary>
    public DownloadRequestItem(Uri url, bool isUrlSupportedByModel)
    {
        Url = url;
        IsUrlSupportedByModel = isUrlSupportedByModel;
    }

    /// <summary>URL to download or pass through.</summary>
    public Uri Url { get; }

    /// <summary>Signal for cancellation and timeouts of the enclosing call.</summary>
    public CancellationToken AbortSignal { get; init; }

    /// <summary>When true, the model accepts the URL and the download function returns null.</summary>
    public bool IsUrlSupportedByModel { get; }
}
