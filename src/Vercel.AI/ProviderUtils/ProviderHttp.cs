// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace Vercel.AI.ProviderUtils;

/// <summary>
/// Sends JSON and SSE requests. Each request is sent once, as upstream's <c>postJsonToApi</c> does: the caller of the model retries
/// (<c>generateText</c>, <c>embed</c>, and the other functions). Pass a <see cref="RetryPolicy"/> to retry here.
/// </summary>
public sealed class ProviderHttp
{
    private readonly HttpClient _httpClient;
    private readonly RetryPolicy _retry;
    private readonly TimeSpan? _timeout;

    /// <summary>Provider hook that turns a failed response into the exception message. Maps to a provider's <c>failedResponseHandler</c>. Null uses the shared extraction.</summary>
    internal Func<int, string, string>? ErrorToMessage { get; set; }

    /// <summary>Provider hook that parses the failed response body into <see cref="ApiException.ErrorData"/>. Maps to the parsed <c>data</c> of a provider's <c>failedResponseHandler</c>. Null keeps no data.</summary>
    internal Func<string, object?>? ParseErrorData { get; set; }

    /// <summary>
    /// A model's own handler of a failed <see cref="SendJsonStringAsync"/> response, which then builds the exception from the whole response.
    /// Maps to the <c>failedResponseHandler</c> of <c>postJsonToApi</c>. Null uses the hooks above.
    /// </summary>
    private ResponseHandler<Exception>? FailedResponseHandler { get; init; }

    /// <summary>Provider hook that decides whether a failed status is retryable. Maps to a provider's <c>isRetryable</c> in its <c>failedResponseHandler</c>. Null uses <see cref="IsRetryable(int)"/>.</summary>
    internal Func<int, bool>? IsRetryableStatus { get; set; }

    /// <summary>
    /// Attaches the provider's telemetry view to a JSON request body before an error keeps it as <see cref="ApiException.RequestBodyValues"/>.
    /// Maps to a provider passing <c>withTelemetryRedaction</c> args to <c>postJsonToApi</c>. Null keeps the parsed body.
    /// </summary>
    internal Func<JsonElement, object>? AnnotateRequestBody { get; init; }

    /// <summary>
    /// Test hook, called once per attempt with the caller's token, before the request is sent. HttpClient hands the message
    /// handler a linked token it disposes when headers arrive, so a test cannot see the caller's token from the handler.
    /// .NET-only: stands in for upstream's check of <c>init.signal</c> on each fetch call.
    /// </summary>
    internal Action<CancellationToken>? OnRequest { get; set; }

    /// <summary>
    /// Test seam that replaces the <see cref="HttpClient"/> send. It receives the request and the token the send uses: the
    /// caller's own token when the client has no timeout, and a token that is not cancellable when the caller passed none.
    /// <see cref="HttpClient"/> wraps a handler exception in a <see cref="TaskCanceledException"/> and always passes a token,
    /// so tests use this to see the exact token and the exact exception. .NET-only: stands in for upstream's <c>fetch</c> config.
    /// </summary>
    internal Func<
        HttpRequestMessage,
        CancellationToken,
        Task<HttpResponseMessage>
    >? Fetch { get; set; }

    /// <summary>
    /// Rewrites a request just before each send, on every path of this client. Maps to a <c>config.fetch</c> that wraps the
    /// transport, such as <c>createSigV4FetchFunction</c>.
    /// </summary>
    internal Func<HttpRequestMessage, CancellationToken, Task>? PrepareRequest { get; set; }

    /// <summary>Creates a provider HTTP client. A null <paramref name="retry"/> means no retries.</summary>
    public ProviderHttp(HttpClient httpClient, RetryPolicy? retry = null, TimeSpan? timeout = null)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _retry = retry ?? new RetryPolicy { MaxRetries = 0 };
        _timeout = timeout;
    }

    /// <summary>The same client, with its retries and hooks, and a different <see cref="ParseErrorData"/>. Maps to a model passing its own <c>failedResponseHandler</c> to <c>postJsonToApi</c>.</summary>
    internal ProviderHttp WithErrorDataParser(Func<string, object?> parseErrorData) =>
        With(parseErrorData, AnnotateRequestBody);

    /// <summary>The same client with a different <see cref="FailedResponseHandler"/>, for one model of a provider that shares its client.</summary>
    internal ProviderHttp WithFailedResponseHandler(
        ResponseHandler<Exception> failedResponseHandler
    ) => With(ParseErrorData, AnnotateRequestBody, failedResponseHandler);

    /// <summary>The same client with a different <see cref="AnnotateRequestBody"/>, for one model of a provider that shares its client.</summary>
    internal ProviderHttp WithRequestBodyAnnotation(Func<JsonElement, object> annotate) =>
        With(ParseErrorData, annotate);

    private ProviderHttp With(
        Func<string, object?>? parseErrorData,
        Func<JsonElement, object>? annotate,
        ResponseHandler<Exception>? failedResponseHandler = null
    ) =>
        new(_httpClient, _retry, _timeout)
        {
            Fetch = Fetch,
            ParseErrorData = parseErrorData,
            ErrorToMessage = ErrorToMessage,
            IsRetryableStatus = IsRetryableStatus,
            OnRequest = OnRequest,
            PrepareRequest = PrepareRequest,
            AnnotateRequestBody = annotate,
            FailedResponseHandler = failedResponseHandler ?? FailedResponseHandler,
        };

    // Maps to the `body.values` of postJsonToApi, and to the `{}` of getFromApi for a request without a body.
    private object RequestBodyValues(string? jsonBody)
    {
        var values = RequestBodies.FromJson(jsonBody);
        return values is JsonElement element && jsonBody is not null
            ? AnnotateRequestBody?.Invoke(element) ?? values
            : values;
    }

    /// <summary>
    /// A <see cref="FetchFunction"/> that sends through this client's <see cref="HttpClient"/>, timeout, and test seams, with no retries.
    /// Maps to a provider's <c>config.fetch</c>, which a provider passes to <c>postJsonToApi</c>, <c>getFromApi</c>, and the other
    /// API functions. By default the send waits for the response body, so a body that stalls is bounded by the client's timeout. A cancel by
    /// the caller surfaces as <see cref="ApiUserAbortException"/>, a timeout as <see cref="ApiTimeoutException"/>.
    /// </summary>
    internal FetchFunction ToFetchFunction(
        HttpCompletionOption completionOption = HttpCompletionOption.ResponseContentRead
    ) =>
        async (url, init) =>
        {
            var content = init.Body;
            var headers = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            foreach (var header in init.Headers)
            {
                headers[header.Key] = header.Value;
            }

            return await SendRawAsync(
                    new HttpMethod(init.Method),
                    new Uri(url),
                    content,
                    headers,
                    init.Signal,
                    null,
                    0,
                    completionOption
                )
                .ConfigureAwait(false);
        };

    /// <summary>
    /// Sends one request and returns the response whatever its status. The caller reads the body and owns the response.
    /// Maps to calling the configured <c>fetch</c> directly.
    /// </summary>
    internal Task<HttpResponseMessage> SendUncheckedAsync(
        HttpMethod method,
        Uri uri,
        HttpContent? content,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken
    ) => SendRawAsync(method, uri, content, headers, cancellationToken, null, 0);

    /// <summary>Posts JSON and returns the parsed body.</summary>
    public async Task<JsonDocument> SendJsonAsync(
        HttpMethod method,
        Uri uri,
        string? jsonBody,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken
    )
    {
        using var response = await SendAsync(
                method,
                uri,
                jsonBody,
                "application/json",
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);
        var body = await ReadBodyAsync(
                response,
                CancellableReads.ReadAsStringAsync(response.Content, cancellationToken),
                uri,
                () => RequestBodyValues(jsonBody)
            )
            .ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw MapFailure(
                (int)response.StatusCode,
                ErrorMessage((int)response.StatusCode, body),
                body,
                CopyHeaders(response),
                RequestUrl(uri),
                RequestBodyValues(jsonBody)
            );
        }

        return ResponseHandlers.ParseJsonResponseDocument(
            body,
            (int)response.StatusCode,
            RequestUrl(uri),
            CopyHeaders(response),
            () => RequestBodyValues(jsonBody)
        );
    }

    /// <summary>Posts JSON and returns the response body text and headers.</summary>
    public async Task<ProviderTextResponse> SendJsonStringAsync(
        HttpMethod method,
        Uri uri,
        string? jsonBody,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken
    )
    {
        var response = await SendAsync(
                method,
                uri,
                jsonBody,
                "application/json",
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);
        if (!response.IsSuccessStatusCode && FailedResponseHandler is not null)
        {
            using (response)
            {
                throw await FailedResponseHandler(
                        response,
                        RequestUrl(uri),
                        RequestBodyValues(jsonBody),
                        cancellationToken
                    )
                    .ConfigureAwait(false);
            }
        }

        try
        {
            var body = await ReadBodyAsync(
                    response,
                    CancellableReads.ReadAsStringAsync(response.Content, cancellationToken),
                    uri,
                    () => RequestBodyValues(jsonBody)
                )
                .ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                throw MapFailure(
                    (int)response.StatusCode,
                    ErrorMessage((int)response.StatusCode, body),
                    body,
                    CopyHeaders(response),
                    RequestUrl(uri),
                    RequestBodyValues(jsonBody)
                );
            }

            return new ProviderTextResponse(body ?? string.Empty, CopyHeaders(response))
            {
                StatusCode = (int)response.StatusCode,
                Url = RequestUrl(uri),
                RequestBodyValues = () => RequestBodyValues(jsonBody),
            };
        }
        finally
        {
            response.Dispose();
        }
    }

    /// <summary>
    /// Posts JSON and reads the response with <see cref="JsonStreams.ReadJsonAsync"/>, so that large base64 strings at
    /// <paramref name="experimentalBinaryFields"/> are decoded while the body arrives.
    /// </summary>
    public async Task<JsonStreams.JsonBody> SendJsonResponseAsync(
        HttpMethod method,
        Uri uri,
        string? jsonBody,
        IReadOnlyDictionary<string, string?>? headers,
        IReadOnlyList<string>? experimentalBinaryFields,
        CancellationToken cancellationToken
    )
    {
        using var response = await SendAsync(
                method,
                uri,
                jsonBody,
                "application/json",
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            var body = await CancellableReads
                .ReadAsStringAsync(response.Content, cancellationToken)
                .ConfigureAwait(false);
            throw MapFailure(
                (int)response.StatusCode,
                ErrorMessage((int)response.StatusCode, body),
                body,
                CopyHeaders(response),
                RequestUrl(uri),
                RequestBodyValues(jsonBody)
            );
        }

        try
        {
            return await JsonStreams
                .ReadJsonAsync(response, null, cancellationToken, experimentalBinaryFields)
                .ConfigureAwait(false);
        }
        catch (JsonParseException error)
        {
            throw new ApiException(
                "Invalid JSON response",
                (int)response.StatusCode,
                error.Text,
                error
            )
            {
                Url = RequestUrl(uri),
                ResponseHeaders = CopyHeaders(response),
                RequestBodyValues = RequestBodyValues(jsonBody),
            };
        }
        catch (Exception error) when (error is not ApiException && !AbortErrors.IsAbortError(error))
        {
            throw new ApiException(
                "Failed to process successful response",
                (int)response.StatusCode,
                null,
                error
            )
            {
                Url = RequestUrl(uri),
                ResponseHeaders = CopyHeaders(response),
                RequestBodyValues = RequestBodyValues(jsonBody),
                IsRetryable = ResponseHandlers.IsReadFailure(error),
            };
        }
    }

    // Upstream's postToApi wraps a failure to read a successful body. A failed status keeps the read error as it is.
    private async Task<T> ReadBodyAsync<T>(
        HttpResponseMessage response,
        Task<T> read,
        Uri uri,
        Func<object?> requestBodyValues
    )
    {
        try
        {
            return await read.ConfigureAwait(false);
        }
        catch (Exception error)
            when (response.IsSuccessStatusCode && ResponseHandlers.IsReadFailure(error))
        {
            throw ResponseHandlers.ReadFailure(
                error,
                (int)response.StatusCode,
                RequestUrl(uri),
                requestBodyValues(),
                CopyHeaders(response)
            );
        }
    }

    /// <summary>Sends a request and returns the raw bytes.</summary>
    public async Task<byte[]> SendBytesAsync(
        HttpMethod method,
        Uri uri,
        HttpContent content,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken,
        bool replayableBody = true
    )
    {
        return (
            await SendBinaryAsync(method, uri, content, headers, cancellationToken, replayableBody)
                .ConfigureAwait(false)
        ).Body;
    }

    /// <summary>
    /// Sends a request and returns the raw bytes, headers, and media type. A null <paramref name="content"/> sends no body.
    /// With <paramref name="replayableBody"/> false the body is streamed to the request and never copied into a replay buffer
    /// (upstream's <c>postMultipartStreamToApi</c>). A stream cannot be rebuilt, so that send is not retried.
    /// </summary>
    internal async Task<ProviderBinaryResponse> SendBinaryAsync(
        HttpMethod method,
        Uri uri,
        HttpContent? content,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken,
        bool replayableBody = true,
        object? requestBodyValues = null
    )
    {
        var bodyValues = requestBodyValues is { } given
            ? () => given
            : await RequestBodies.CaptureAsync(content).ConfigureAwait(false);

        // A retry needs a fresh body, so keep the bytes and rebuild the content for each attempt.
        Func<HttpContent>? rebuild = null;
        var maxRetries = replayableBody || content is null ? _retry.MaxRetries : 0;
        if (content != null && replayableBody && _retry.MaxRetries > 0)
        {
            var body = await CancellableReads
                .ReadAsByteArrayAsync(content, cancellationToken)
                .ConfigureAwait(false);
            var contentHeaders = content.Headers.ToList();
            rebuild = () =>
            {
                var copy = new ByteArrayContent(body);
                foreach (var header in contentHeaders)
                {
                    copy.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }

                return copy;
            };
        }

        using var response = await SendRawAsync(
                method,
                uri,
                content,
                ApiCall.WithUserAgent(headers)!,
                cancellationToken,
                rebuild,
                maxRetries
            )
            .ConfigureAwait(false);
        var bytes = await ReadBodyAsync(
                response,
                CancellableReads.ReadAsByteArrayAsync(response.Content, cancellationToken),
                uri,
                bodyValues
            )
            .ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            var text = Encoding.UTF8.GetString(bytes);
            throw MapFailure(
                (int)response.StatusCode,
                ErrorMessage((int)response.StatusCode, text),
                text,
                CopyHeaders(response),
                RequestUrl(uri),
                bodyValues()
            );
        }

        return new ProviderBinaryResponse(
            bytes,
            CopyHeaders(response),
            response.Content.Headers.ContentType?.MediaType
        )
        {
            StatusCode = (int)response.StatusCode,
            Url = RequestUrl(uri),
            RequestBodyValues = bodyValues,
        };
    }

    /// <summary>
    /// Sends a request and returns the response body as a stream once the status is known. A failed response throws here.
    /// The returned stream owns the response and releases it when disposed, so a consumer that stops reading stops the transfer.
    /// </summary>
    internal async Task<ProviderStreamResponse> OpenBinaryStreamAsync(
        HttpMethod method,
        Uri uri,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken
    )
    {
        var response = await SendRawAsync(
                method,
                uri,
                null,
                ApiCall.WithUserAgent(headers)!,
                cancellationToken
            )
            .ConfigureAwait(false);
        try
        {
            if (!response.IsSuccessStatusCode)
            {
                var text = await CancellableReads
                    .ReadAsStringAsync(response.Content, cancellationToken)
                    .ConfigureAwait(false);
                throw MapFailure(
                    (int)response.StatusCode,
                    ErrorMessage((int)response.StatusCode, text),
                    text,
                    CopyHeaders(response),
                    RequestUrl(uri),
                    RequestBodyValues(null)
                );
            }

            ThrowIfNullBody(response, RequestUrl(uri), () => RequestBodyValues(null));

            var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
            var responseHeaders = CopyHeaders(response);
            var body = ResponseHandlers.WrapResponseBodyStream(
                stream,
                (int)response.StatusCode,
                RequestUrl(uri),
                () => RequestBodyValues(null),
                responseHeaders,
                cancellationToken
            );
            return new ProviderStreamResponse(
                new ResponseOwningStream(body, response, cancellationToken),
                responseHeaders
            );
        }
        catch
        {
            response.Dispose();
            throw;
        }
    }

    /// <summary>Posts JSON and yields SSE data payloads.</summary>
    public async IAsyncEnumerable<string> SendSseAsync(
        Uri uri,
        string jsonBody,
        IReadOnlyDictionary<string, string?>? headers,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        var events = await OpenSseAsync(uri, jsonBody, headers, cancellationToken)
            .ConfigureAwait(false);
        await foreach (var data in events.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            yield return data;
        }
    }

    /// <summary>
    /// Posts JSON and returns once the response status is known. A failed response throws here.
    /// The returned sequence yields SSE data payloads as they arrive. Enumerate it once: it disposes the response when it ends or the consumer stops.
    /// </summary>
    public async Task<IAsyncEnumerable<string>> OpenSseAsync(
        Uri uri,
        string jsonBody,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken
    )
    {
        return (
            await OpenSseWithResourceAsync(uri, jsonBody, headers, cancellationToken)
                .ConfigureAwait(false)
        ).Events;
    }

    /// <summary>
    /// Like <see cref="OpenSseAsync"/>, and also returns the response so a caller that never enumerates the events can release it.
    /// </summary>
    public async Task<(
        IAsyncEnumerable<string> Events,
        IDisposable Resource
    )> OpenSseWithResourceAsync(
        Uri uri,
        string jsonBody,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken
    )
    {
        var opened = await OpenSseResponseAsync(uri, jsonBody, headers, cancellationToken)
            .ConfigureAwait(false);
        return (opened.Events, opened.Resource);
    }

    /// <summary>
    /// Like <see cref="OpenSseWithResourceAsync"/>, and also returns the response headers.
    /// A failed response throws here.
    /// </summary>
    internal Task<ProviderSseResponse> OpenSseResponseAsync(
        Uri uri,
        string jsonBody,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken,
        int maxEventSize = JsonStreams.DefaultMaxEventSize,
        string? nullBodyMessage = null
    )
    {
        return OpenSseResponseAsync(
            HttpMethod.Post,
            uri,
            jsonBody,
            headers,
            cancellationToken,
            maxEventSize,
            nullBodyMessage
        );
    }

    /// <summary>
    /// Opens an SSE response with the method of your choice. A GET sends no body. <paramref name="nullBodyMessage"/> is for a
    /// caller whose upstream handler throws its own error on a response without a body.
    /// </summary>
    internal async Task<ProviderSseResponse> OpenSseResponseAsync(
        HttpMethod method,
        Uri uri,
        string? jsonBody,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken,
        int maxEventSize = JsonStreams.DefaultMaxEventSize,
        string? nullBodyMessage = null
    )
    {
        var response = await SendAsync(
                method,
                uri,
                jsonBody,
                "application/json",
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);
        try
        {
            if (!response.IsSuccessStatusCode)
            {
                var body = await CancellableReads
                    .ReadAsStringAsync(response.Content, cancellationToken)
                    .ConfigureAwait(false);
                throw MapFailure(
                    (int)response.StatusCode,
                    ErrorMessage((int)response.StatusCode, body),
                    body,
                    CopyHeaders(response),
                    RequestUrl(uri),
                    RequestBodyValues(jsonBody)
                );
            }

            if (nullBodyMessage is not null && ResponseHandlers.HasNullBody(response))
            {
                throw new ApiException(nullBodyMessage, (int)response.StatusCode, null)
                {
                    Url = RequestUrl(uri),
                    RequestBodyValues = RequestBodyValues(jsonBody),
                };
            }

            ThrowIfNullBody(response, RequestUrl(uri), () => RequestBodyValues(jsonBody));

            var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
            var responseHeaders = CopyHeaders(response);
            var url = RequestUrl(uri);
            Func<object?> bodyValues = () => RequestBodyValues(jsonBody);
            return new ProviderSseResponse(
                ResponseHandlers.WrapResponseBodyStream(
                    ReadSseAsync(response, stream, cancellationToken, maxEventSize),
                    (int)response.StatusCode,
                    url,
                    bodyValues,
                    responseHeaders,
                    cancellationToken
                ),
                response,
                responseHeaders
            )
            {
                Url = url,
                RequestBodyValues = bodyValues,
            };
        }
        catch
        {
            response.Dispose();
            throw;
        }
    }

    // Upstream's stream response handlers throw on a null body, and postToApi and getFromApi wrap it like this.
    internal static void ThrowIfNullBody(
        HttpResponseMessage response,
        string url,
        Func<object?> requestBodyValues
    )
    {
        if (!ResponseHandlers.HasNullBody(response))
        {
            return;
        }

        throw new ApiException(
            "Failed to process successful response",
            (int)response.StatusCode,
            null,
            new Util.EmptyResponseBodyError()
        )
        {
            Url = url,
            ResponseHeaders = CopyHeaders(response),
            RequestBodyValues = requestBodyValues(),
        };
    }

    private static async IAsyncEnumerable<string> ReadSseAsync(
        HttpResponseMessage response,
        Stream stream,
        [System.Runtime.CompilerServices.EnumeratorCancellation]
            CancellationToken cancellationToken,
        int maxEventSize
    )
    {
        using (response)
        using (stream)
        {
            await foreach (
                var data in SseParser
                    .ReadDataAsync(stream, cancellationToken, maxEventSize)
                    .ConfigureAwait(false)
            )
            {
                yield return data;
            }
        }
    }

    /// <summary>
    /// Sends a request and yields one JSON value per line of the response body.
    /// A row above <paramref name="maxLineBytes"/> UTF-8 bytes throws a <see cref="Util.DownloadError"/> and cancels the download.
    /// </summary>
    public async IAsyncEnumerable<JsonElement> SendJsonLinesAsync(
        HttpMethod method,
        Uri uri,
        string? jsonBody,
        IReadOnlyDictionary<string, string?>? headers,
        int? maxLineBytes,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        var lines = await OpenJsonLinesAsync(
                method,
                uri,
                jsonBody,
                headers,
                maxLineBytes,
                cancellationToken
            )
            .ConfigureAwait(false);
        await foreach (var value in lines.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            yield return value;
        }
    }

    /// <summary>
    /// Sends a request and returns once the response status is known. Failed responses throw here.
    /// The returned sequence reads one JSON value per line of the body. Enumerate it once: it disposes the response when it ends.
    /// A row above <paramref name="maxLineBytes"/> UTF-8 bytes throws a <see cref="Util.DownloadError"/> and cancels the download.
    /// </summary>
    public async Task<IAsyncEnumerable<JsonElement>> OpenJsonLinesAsync(
        HttpMethod method,
        Uri uri,
        string? jsonBody,
        IReadOnlyDictionary<string, string?>? headers,
        int? maxLineBytes,
        CancellationToken cancellationToken
    )
    {
        var limit = maxLineBytes ?? JsonStreams.DefaultMaxLineBytes;
        if (limit <= 0)
        {
            throw new Util.InvalidArgumentError(
                "maxLineBytes",
                limit,
                "maxLineBytes must be a positive safe integer."
            );
        }

        var response = await SendAsync(
                method,
                uri,
                jsonBody,
                "application/json",
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);
        try
        {
            if (!response.IsSuccessStatusCode)
            {
                var body = await CancellableReads
                    .ReadAsStringAsync(response.Content, cancellationToken)
                    .ConfigureAwait(false);
                throw MapFailure(
                    (int)response.StatusCode,
                    ErrorMessage((int)response.StatusCode, body),
                    body,
                    CopyHeaders(response),
                    RequestUrl(uri),
                    RequestBodyValues(jsonBody)
                );
            }

            ThrowIfNullBody(response, RequestUrl(uri), () => RequestBodyValues(jsonBody));

            var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
            // The iterator disposes the response when it ends. Cancelling one that was never read does it here.
            return new Util.CancelUnreadEnumerable<JsonElement>(
                ReadJsonLinesAsync(response, stream, limit, uri, cancellationToken),
                () =>
                {
                    response.Dispose();
                    return Task.CompletedTask;
                }
            );
        }
        catch
        {
            response.Dispose();
            throw;
        }
    }

    private static async IAsyncEnumerable<JsonElement> ReadJsonLinesAsync(
        HttpResponseMessage response,
        Stream stream,
        int maxLineBytes,
        Uri uri,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        using (response)
        using (stream)
        {
            await foreach (
                var value in JsonStreams
                    .ReadJsonLinesAsync(
                        stream,
                        null,
                        null,
                        cancellationToken,
                        maxLineBytes,
                        uri.ToString()
                    )
                    .ConfigureAwait(false)
            )
            {
                yield return value;
            }
        }
    }

    // A relative uri succeeds through the client's BaseAddress, so resolve it the way the client does instead of reading AbsoluteUri.
    private string RequestUrl(Uri uri)
    {
        if (uri.IsAbsoluteUri)
        {
            return uri.AbsoluteUri;
        }

        return _httpClient.BaseAddress is { } baseAddress
            ? new Uri(baseAddress, uri).AbsoluteUri
            : uri.OriginalString;
    }

    /// <summary>Maps an HTTP status onto the SDK exception hierarchy.</summary>
    public static ApiException MapStatus(int statusCode, string? body)
    {
        return MapStatus(statusCode, JsonValues.ExtractErrorMessage(body, statusCode), body);
    }

    /// <summary>Maps an HTTP status onto the SDK exception hierarchy with a provider-specific <paramref name="message"/>.</summary>
    public static ApiException MapStatus(int statusCode, string message, string? body)
    {
        return MapStatusWithHeaders(statusCode, message, body, null);
    }

    private ApiException MapFailure(
        int statusCode,
        string message,
        string? body,
        IReadOnlyDictionary<string, string>? responseHeaders,
        string? url,
        object? requestBodyValues
    )
    {
        var exception = MapStatusWithHeaders(
            statusCode,
            message,
            body,
            responseHeaders,
            url,
            requestBodyValues,
            isRetryable: IsRetryableStatus?.Invoke(statusCode)
        );
        if (ParseErrorData is not null && !string.IsNullOrWhiteSpace(body))
        {
            exception.SetErrorData(ParseErrorData(body!));
        }

        return exception;
    }

    private string ErrorMessage(int statusCode, string body)
    {
        return ErrorToMessage?.Invoke(statusCode, body)
            ?? JsonValues.ExtractErrorMessage(body, statusCode);
    }

    /// <summary>A copy of <paramref name="error"/> with a provider's <paramref name="message"/>, for a model that reads it from the body.</summary>
    internal static ApiException WithMessage(ApiException error, string message)
    {
        var copy = MapStatusWithHeaders(
            error.StatusCode,
            message,
            error.ResponseBody,
            error.ResponseHeaders,
            error.Url,
            error.RequestBodyValues,
            error.IsRetryable
        );
        copy.SetErrorData(error.ErrorData);
        return copy;
    }

    /// <summary>Like the public overloads, and keeps <paramref name="responseHeaders"/> on the exception.</summary>
    internal static ApiException MapStatusWithHeaders(
        int statusCode,
        string message,
        string? body,
        IReadOnlyDictionary<string, string>? responseHeaders,
        string? url = null,
        object? requestBodyValues = null,
        bool? isRetryable = null
    )
    {
        var retryable = isRetryable
            ?? Vercel.AI.Util.StreamProviderError.IsRetryableStatusCode(statusCode);
        return statusCode switch
        {
            400 => new BadRequestException(message, body)
            {
                ResponseHeaders = responseHeaders,
                Url = url,
                RequestBodyValues = requestBodyValues,
                IsRetryable = retryable,
            },
            401 => new AuthenticationException(message, body)
            {
                ResponseHeaders = responseHeaders,
                Url = url,
                RequestBodyValues = requestBodyValues,
                IsRetryable = retryable,
            },
            403 => new PermissionDeniedException(message, body)
            {
                ResponseHeaders = responseHeaders,
                Url = url,
                RequestBodyValues = requestBodyValues,
                IsRetryable = retryable,
            },
            404 => new NotFoundException(message, body)
            {
                ResponseHeaders = responseHeaders,
                Url = url,
                RequestBodyValues = requestBodyValues,
                IsRetryable = retryable,
            },
            422 => new UnprocessableEntityException(message, body)
            {
                ResponseHeaders = responseHeaders,
                Url = url,
                RequestBodyValues = requestBodyValues,
                IsRetryable = retryable,
            },
            429 => new RateLimitException(message, body)
            {
                ResponseHeaders = responseHeaders,
                Url = url,
                RequestBodyValues = requestBodyValues,
                IsRetryable = retryable,
            },
            >= 500 and <= 599 => new InternalServerException(message, statusCode, body)
            {
                ResponseHeaders = responseHeaders,
                Url = url,
                RequestBodyValues = requestBodyValues,
                IsRetryable = retryable,
            },
            _ => new ApiException(message, statusCode, body)
            {
                ResponseHeaders = responseHeaders,
                Url = url,
                RequestBodyValues = requestBodyValues,
                IsRetryable = retryable,
            },
        };
    }

    /// <summary>
    /// Builds a UTF-8 request body whose <c>content-type</c> is exactly the media type, like upstream's
    /// <c>content-type: application/json</c>. <see cref="StringContent"/> would append <c>; charset=utf-8</c>.
    /// </summary>
    internal static StringContent CreateStringContent(
        string? body,
        string mediaType = "application/json"
    )
    {
        var content = new JsonBodyContent(body ?? string.Empty);
        content.Headers.ContentType = new MediaTypeHeaderValue(mediaType);
        return content;
    }

    /// <summary>True for 408, 429, and 500–599.</summary>
    public static bool IsRetryable(int statusCode)
    {
        return statusCode == 408 || statusCode == 429 || (statusCode >= 500 && statusCode <= 599);
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        Uri uri,
        string? jsonBody,
        string mediaType,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken
    )
    {
        HttpContent Content()
        {
            return CreateStringContent(jsonBody, mediaType);
        }

        return await SendRawAsync(
                method,
                uri,
                jsonBody is null && method == HttpMethod.Get ? null : Content(),
                ApiCall.WithUserAgent(headers)!,
                cancellationToken,
                Content
            )
            .ConfigureAwait(false);
    }

    private async Task<HttpResponseMessage> SendRawAsync(
        HttpMethod method,
        Uri uri,
        HttpContent? content,
        IReadOnlyDictionary<string, string?>? headers,
        CancellationToken cancellationToken,
        Func<HttpContent>? rebuild = null,
        int? maxRetries = null,
        HttpCompletionOption completionOption = HttpCompletionOption.ResponseHeadersRead
    )
    {
        var retries = maxRetries ?? _retry.MaxRetries;
        Exception? last = null;
        for (var attempt = 0; ; attempt++)
        {
            using var timeout = CreateTimeout(cancellationToken);
            var token = timeout?.Token ?? cancellationToken;
            try
            {
                using var request = new HttpRequestMessage(method, uri);
                ApplyHeaders(request, headers);
                request.Content = attempt == 0 ? content : rebuild?.Invoke();
                OnRequest?.Invoke(cancellationToken);
                if (PrepareRequest is { } prepare)
                {
                    // A signature needs the absolute uri, which HttpClient resolves only when it sends.
                    request.RequestUri = new Uri(RequestUrl(uri));
                    await prepare(request, token).ConfigureAwait(false);
                }

                var response = await (
                    Fetch?.Invoke(request, token)
                    ?? _httpClient.SendAsync(request, completionOption, token)
                ).ConfigureAwait(false);
                if (
                    response.IsSuccessStatusCode
                    || !(
                        IsRetryableStatus?.Invoke((int)response.StatusCode)
                        ?? IsRetryable((int)response.StatusCode)
                    )
                    || attempt >= retries
                )
                {
                    return response;
                }

                var retryAfter = ReadRetryAfter(response);
                response.Dispose();
                await DelayAsync(_retry.GetDelay(attempt, retryAfter), cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (OperationCanceledException exception)
                when (cancellationToken.IsCancellationRequested)
            {
                throw new ApiUserAbortException(exception, cancellationToken);
            }
            catch (OperationCanceledException exception)
            {
                last = new ApiTimeoutException("The provider call timed out.", exception);
                if (attempt >= retries)
                {
                    throw (Exception)last;
                }

                await DelayAsync(_retry.GetDelay(attempt, null), cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (HttpRequestException exception)
            {
                last = new ApiConnectionException(
                    "The connection to the provider failed.",
                    exception
                );
                if (attempt >= retries)
                {
                    throw (Exception)last;
                }

                await DelayAsync(_retry.GetDelay(attempt, null), cancellationToken)
                    .ConfigureAwait(false);
            }
        }
    }

    private static async Task DelayAsync(TimeSpan delay, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException exception)
            when (cancellationToken.IsCancellationRequested)
        {
            throw new ApiUserAbortException(exception, cancellationToken);
        }
    }

    private CancellationTokenSource? CreateTimeout(CancellationToken cancellationToken)
    {
        if (_timeout is not { } timeout || timeout <= TimeSpan.Zero)
        {
            return null;
        }

        var source = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        source.CancelAfter(timeout);
        return source;
    }

    private static void ApplyHeaders(
        HttpRequestMessage request,
        IReadOnlyDictionary<string, string?>? headers
    )
    {
        if (headers is null)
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

    private static IReadOnlyDictionary<string, string> CopyHeaders(HttpResponseMessage response)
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

    private static TimeSpan? ReadRetryAfter(HttpResponseMessage response)
    {
        if (response.Headers.TryGetValues("retry-after-ms", out var millisecondsValues))
        {
            var raw = millisecondsValues.FirstOrDefault();
            if (
                int.TryParse(
                    raw,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out var milliseconds
                )
            )
            {
                return TimeSpan.FromMilliseconds(milliseconds);
            }
        }

        if (response.Headers.RetryAfter?.Delta is { } delta)
        {
            return delta;
        }

        return null;
    }
}

/// <summary>A successful JSON response body and its headers.</summary>
public sealed class ProviderTextResponse
{
    /// <summary>Creates a text response.</summary>
    public ProviderTextResponse(string body, IReadOnlyDictionary<string, string> headers)
    {
        Body = body ?? string.Empty;
        Headers = headers ?? new Dictionary<string, string>();
    }

    /// <summary>Response body.</summary>
    public string Body { get; }

    /// <summary>Response headers.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }

    /// <summary>HTTP status code of the response.</summary>
    internal int StatusCode { get; init; } = 200;

    /// <summary>URL of the request, for the error of a body that is not JSON.</summary>
    internal string Url { get; init; } = string.Empty;

    /// <summary>Request body values of the call, for the error of a body that is not JSON. Read only when that error is built.</summary>
    internal Func<object?>? RequestBodyValues { get; init; }

    /// <summary>Runs <paramref name="read"/>, and gives an <see cref="ApiException"/> it throws the request body values.</summary>
    internal T Read<T>(Func<T> read) => RequestBodies.Read(RequestBodyValues, read);
}

/// <summary>An open SSE response: the data payloads, the response headers, and the response to release.</summary>
internal sealed class ProviderSseResponse
{
    public ProviderSseResponse(
        IAsyncEnumerable<string> events,
        IDisposable resource,
        IReadOnlyDictionary<string, string> headers
    )
    {
        Events = events;
        Resource = resource;
        Headers = headers;
    }

    public IAsyncEnumerable<string> Events { get; }

    public IDisposable Resource { get; }

    public IReadOnlyDictionary<string, string> Headers { get; }

    /// <summary>URL of the request, for an error found in the events.</summary>
    internal string Url { get; init; } = string.Empty;

    /// <summary>Request body values of the call, for an error found in the events. Read only when that error is built.</summary>
    internal Func<object?>? RequestBodyValues { get; init; }

    /// <summary>
    /// Wraps the parts read from this response into a stream result with the request body and the response headers.
    /// The result releases the response when it is disposed or when the stream ends. The response is released here if building the result throws.
    /// </summary>
    public LanguageModelStreamResult ToStreamResult(
        IAsyncEnumerable<LanguageModelStreamPart> stream,
        string requestJson,
        Func<JsonElement, JsonElement>? redactRequestBody = null
    )
    {
        try
        {
            var request = LanguageModelStreamRequest.FromJson(requestJson);
            return new LanguageModelStreamResult(
                new ReleasingAsyncEnumerable<LanguageModelStreamPart>(stream, Resource),
                redactRequestBody == null
                    ? request
                    : new LanguageModelStreamRequest(request.Body)
                    {
                        Url = request.Url,
                        RedactBody = redactRequestBody,
                    },
                new LanguageModelStreamResponse(Headers),
                Resource
            );
        }
        catch
        {
            Resource.Dispose();
            throw;
        }
    }
}

/// <summary>Response body bytes, headers, and media type.</summary>
internal sealed class ProviderBinaryResponse
{
    public ProviderBinaryResponse(
        byte[] body,
        IReadOnlyDictionary<string, string> headers,
        string? mediaType
    )
    {
        Body = body;
        Headers = headers;
        MediaType = mediaType;
    }

    public byte[] Body { get; }

    public IReadOnlyDictionary<string, string> Headers { get; }

    public string? MediaType { get; }

    /// <summary>HTTP status code of the response.</summary>
    internal int StatusCode { get; init; } = 200;

    /// <summary>URL of the request, for the error of a body that cannot be read.</summary>
    internal string Url { get; init; } = string.Empty;

    /// <summary>Request body values of the call, for the error of a body that cannot be read. Read only when that error is built.</summary>
    internal Func<object?>? RequestBodyValues { get; init; }

    /// <summary>Runs <paramref name="read"/>, and gives an <see cref="ApiException"/> it throws the request body values.</summary>
    internal T Read<T>(Func<T> read) => RequestBodies.Read(RequestBodyValues, read);
}

internal sealed class ProviderStreamResponse
{
    public ProviderStreamResponse(Stream body, IReadOnlyDictionary<string, string> headers)
    {
        Body = body;
        Headers = headers;
    }

    public Stream Body { get; }

    public IReadOnlyDictionary<string, string> Headers { get; }
}

/// <summary>A read-only stream that disposes the HTTP response with it.</summary>
internal sealed class ResponseOwningStream : Stream
{
    private readonly Stream _inner;
    private readonly HttpResponseMessage _response;
    private readonly CancellationToken _callToken;

    public ResponseOwningStream(
        Stream inner,
        HttpResponseMessage response,
        CancellationToken callToken
    )
    {
        _inner = inner;
        _response = response;
        _callToken = callToken;
    }

    public override bool CanRead => _inner.CanRead;

    public override bool CanSeek => false;

    public override bool CanWrite => false;

    public override long Length => throw new NotSupportedException();

    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override void Flush() { }

    public override int Read(byte[] buffer, int offset, int count)
    {
        return _inner.Read(buffer, offset, count);
    }

    public override async Task<int> ReadAsync(
        byte[] buffer,
        int offset,
        int count,
        CancellationToken cancellationToken
    )
    {
        // The call token that opened the response also cancels body reads.
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(
            _callToken,
            cancellationToken
        );
        try
        {
            return await _inner
                .ReadAsync(buffer, offset, count, linked.Token)
                .ConfigureAwait(false);
        }
        catch (OperationCanceledException)
            when (_callToken.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            throw new OperationCanceledException(_callToken);
        }
    }

#if NET
    public override async ValueTask<int> ReadAsync(
        Memory<byte> buffer,
        CancellationToken cancellationToken = default
    )
    {
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(
            _callToken,
            cancellationToken
        );
        try
        {
            return await _inner.ReadAsync(buffer, linked.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
            when (_callToken.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            throw new OperationCanceledException(_callToken);
        }
    }
#endif

    public override long Seek(long offset, SeekOrigin origin)
    {
        throw new NotSupportedException();
    }

    public override void SetLength(long value)
    {
        throw new NotSupportedException();
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        throw new NotSupportedException();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            try
            {
                _inner.Dispose();
            }
            finally
            {
                _response.Dispose();
            }
        }

        base.Dispose(disposing);
    }
}
