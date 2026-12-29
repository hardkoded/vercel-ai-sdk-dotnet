// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenResponses;
using Vercel.AI.Provider;

namespace Vercel.AI.ProviderUtils;

/// <summary>A result whose value still reads from the response. .NET-only.</summary>
internal interface IOwnsResponse
{
    bool OwnsResponse { get; }
}

/// <summary>A handled response value with the response headers.</summary>
public sealed class ResponseHandlerResult<T> : IOwnsResponse
{
    /// <summary>Creates a result.</summary>
    public ResponseHandlerResult(T value, IReadOnlyDictionary<string, string> responseHeaders)
    {
        Value = value;
        ResponseHeaders = responseHeaders;
    }

    /// <summary>Handled value.</summary>
    public T Value { get; }

    /// <inheritdoc />
    bool IOwnsResponse.OwnsResponse => OwnsResponse;

    /// <summary>True when the value reads from the response later, so the value releases the response and <c>postToApi</c> must not. .NET-only: JavaScript has no response to release.</summary>
    internal bool OwnsResponse { get; init; }

    /// <summary>Response headers.</summary>
    public IReadOnlyDictionary<string, string> ResponseHeaders { get; }
}

/// <summary>A handled JSON value, the parsed body before validation, and the response headers.</summary>
public sealed class JsonResponseHandlerResult<T>
{
    /// <summary>Creates a result.</summary>
    public JsonResponseHandlerResult(
        T value,
        JsonElement rawValue,
        IReadOnlyDictionary<string, string> responseHeaders
    )
    {
        Value = value;
        RawValue = rawValue;
        ResponseHeaders = responseHeaders;
    }

    /// <summary>The validated value. It holds the decoded <see cref="byte"/> arrays at the binary fields.</summary>
    public T Value { get; }

    /// <summary>The parsed body. It holds a placeholder string in place of each decoded binary field.</summary>
    public JsonElement RawValue { get; }

    /// <summary>Response headers.</summary>
    public IReadOnlyDictionary<string, string> ResponseHeaders { get; }
}

/// <summary>
/// Handles a response. Maps to upstream's <c>ResponseHandler</c>. <typeparamref name="TResult"/> is the handled result, such as a
/// <see cref="ResponseHandlerResult{T}"/> or a <see cref="JsonResponseHandlerResult{T}"/>. A handler of failed responses returns the error to throw.
/// </summary>
public delegate Task<TResult> ResponseHandler<TResult>(
    HttpResponseMessage response,
    string url,
    object? requestBodyValues,
    CancellationToken cancellationToken
);

/// <summary>
/// Response handlers for binary, event stream, and error responses.
/// Maps to <c>createBinaryResponseHandler</c>, <c>createBinaryStreamResponseHandler</c>,
/// <c>createEventSourceResponseHandler</c>, <c>createJsonErrorResponseHandler</c>,
/// and <c>createStatusCodeErrorResponseHandler</c>.
/// </summary>
public static class ResponseHandlers
{
    // The Content type of a response that was given none, or null where Content stays null.
    private static readonly Type? s_unsetContentType = CreateUnsetContentType();

    /// <summary>
    /// Parses and validates a response body that was already read, for a provider with its own HTTP calls. A body
    /// that fails throws the <c>Invalid JSON response</c> error of <c>createJsonResponseHandler</c>.
    /// <paramref name="schema"/> throws <see cref="InvalidDataException"/> for a value it rejects. For a body that holds
    /// a credential, <paramref name="holdsSecret"/> keeps the body out of the cause, which <c>ToString()</c> prints.
    /// </summary>
    internal static T ParseJsonResponse<T>(
        string body,
        int statusCode,
        string url,
        IReadOnlyDictionary<string, string> responseHeaders,
        Func<JsonElement, T> schema,
        object? requestBodyValues = null,
        bool holdsSecret = false
    )
    {
        var parsed = JsonParsing.SafeParse(body);
        Exception cause;
        if (parsed.Success && parsed.RawValue is { } value)
        {
            try
            {
                return schema(value);
            }
            catch (InvalidDataException error)
            {
                cause = holdsSecret ? error : new TypeValidationException(value, error, null);
            }
        }
        else
        {
            cause = holdsSecret
                ? new JsonException("The response is not valid JSON.")
                : parsed.Error
                    ?? new JsonParseException(body, new JsonException("Invalid JSON response"));
        }

        throw InvalidJsonResponse(body, statusCode, url, responseHeaders, requestBodyValues, cause);
    }

    /// <summary>The <c>Invalid JSON response</c> error of <c>createJsonResponseHandler</c>.</summary>
    internal static ApiException InvalidJsonResponse(
        string body,
        int statusCode,
        string url,
        IReadOnlyDictionary<string, string>? responseHeaders,
        object? requestBodyValues,
        Exception cause
    ) =>
        new("Invalid JSON response", statusCode, body, cause)
        {
            Url = url,
            RequestBodyValues = requestBodyValues,
            ResponseHeaders = responseHeaders,
        };

    /// <summary>The <c>Invalid JSON response</c> error for a response that fails its schema while it is converted.</summary>
    internal static ApiException InvalidJsonResponse(
        ProviderTextResponse response,
        Exception cause
    ) =>
        InvalidJsonResponse(
            response.Body,
            response.StatusCode,
            response.Url,
            response.Headers,
            response.RequestBodyValues?.Invoke(),
            cause
        );

    /// <summary><see cref="ParseJsonResponse{T}(string, int, string, IReadOnlyDictionary{string, string}, Func{JsonElement, T}, object, bool)"/> for a response.</summary>
    internal static T ParseJsonResponse<T>(
        ProviderTextResponse response,
        Func<JsonElement, T> schema
    ) =>
        RequestBodies.Read(response.RequestBodyValues, () =>
            ParseJsonResponse(
                response.Body,
                response.StatusCode,
                response.Url,
                response.Headers,
                schema
            )
        );

    /// <summary><see cref="ParseJsonResponse{T}(string, int, string, IReadOnlyDictionary{string, string}, Func{JsonElement, T}, object, bool)"/> for a response.</summary>
    internal static T ParseJsonResponse<T>(
        ProviderExchangeResult response,
        Func<JsonElement, T> schema
    ) =>
        RequestBodies.Read(response.RequestBodyValues, () =>
            ParseJsonResponse(
                response.Body,
                response.StatusCode,
                response.Url,
                response.Headers,
                schema
            )
        );

    /// <summary>
    /// <see cref="ParseJsonResponse{T}(string, int, string, IReadOnlyDictionary{string, string}, Func{JsonElement, T}, object, bool)"/> without a schema, for a caller that reads the document and disposes it.
    /// </summary>
    internal static JsonDocument ParseJsonResponseDocument(
        string body,
        int statusCode,
        string url,
        IReadOnlyDictionary<string, string>? responseHeaders,
        Func<object?>? requestBodyValues
    )
    {
        try
        {
            return SecureJson.ParseDocument(body);
        }
        catch (JsonException error)
        {
            throw new ApiException(
                "Invalid JSON response",
                statusCode,
                body,
                new JsonParseException(body, error)
            )
            {
                Url = url,
                ResponseHeaders = responseHeaders,
                RequestBodyValues = requestBodyValues?.Invoke(),
            };
        }
    }

    /// <summary><see cref="ParseJsonResponseDocument(string, int, string, IReadOnlyDictionary{string, string}, Func{object})"/> for a response.</summary>
    internal static JsonDocument ParseJsonResponseDocument(ProviderTextResponse response) =>
        ParseJsonResponseDocument(
            response.Body,
            response.StatusCode,
            response.Url,
            response.Headers,
            response.RequestBodyValues
        );

    /// <summary><see cref="ParseJsonResponseDocument(string, int, string, IReadOnlyDictionary{string, string}, Func{object})"/> for a response.</summary>
    internal static JsonDocument ParseJsonResponseDocument(ProviderExchangeResult response) =>
        ParseJsonResponseDocument(
            response.Body,
            response.StatusCode,
            response.Url,
            response.Headers,
            response.RequestBodyValues
        );

    /// <summary>
    /// Creates a handler that parses a JSON body and validates it with <paramref name="validate"/>. Maps to <c>createJsonResponseHandler</c>.
    /// <paramref name="validate"/> receives the parsed body as <see cref="bool"/>, <see cref="double"/>, <see cref="string"/>,
    /// <see cref="List{T}"/> of objects, <see cref="Dictionary{TKey, TValue}"/> of objects, or <c>null</c>. With
    /// <paramref name="experimentalBinaryFields"/> it also holds the decoded <see cref="byte"/> arrays in place of their placeholders.
    /// A <paramref name="validate"/> of <c>null</c> returns that value as it is. When the validation fails, the error holds the placeholders, never the bytes.
    /// See <see cref="JsonStreams.ReadJsonAsync"/> for the paths.
    /// A body that is not valid JSON, or a validation that fails, throws an <see cref="ApiException"/> with the message
    /// <c>Invalid JSON response</c>, whose cause is a <see cref="JsonParseException"/> or a <see cref="TypeValidationException"/>.
    /// </summary>
    /// <exception cref="Util.InvalidArgumentError">A path in <paramref name="experimentalBinaryFields"/> is not valid.</exception>
    public static ResponseHandler<JsonResponseHandlerResult<T>> CreateJsonResponseHandler<T>(
        Func<object?, T>? validate = null,
        IReadOnlyList<string>? experimentalBinaryFields = null
    )
    {
        var binaryFieldPaths = experimentalBinaryFields is { Count: > 0 }
            ? JsonBinaryFieldScanner.CompileBinaryFieldPaths(experimentalBinaryFields)
            : null;
        return async (response, url, requestBodyValues, cancellationToken) =>
        {
            if (response is null)
            {
                throw new ArgumentNullException(nameof(response));
            }

            string text;
            IReadOnlyDictionary<string, byte[]> binaries = new Dictionary<string, byte[]>();
            if (binaryFieldPaths is null)
            {
                var bytes = await ResponseBodies
                    .ReadResponseWithSizeLimitAsync(
                        response,
                        url,
                        cancellationToken: cancellationToken
                    )
                    .ConfigureAwait(false);
                text = JsonStreams.ResponseEncoding(response).GetString(bytes).TrimStart('\uFEFF');
            }
            else
            {
                var scanner = new JsonBinaryFieldScanner(binaryFieldPaths);
                await ResponseBodies
                    .ReadResponseWithSizeLimitAsync(
                        response,
                        url,
                        cancellationToken: cancellationToken,
                        onChunk: scanner.Push
                    )
                    .ConfigureAwait(false);
                var scanned = scanner.Finish();
                text = scanned.Text.TrimStart('\uFEFF');
                binaries = scanned.Binaries;
            }

            var headers = JsonStreams.ExtractResponseHeaders(response);
            ApiException Invalid(Exception cause) =>
                new("Invalid JSON response", (int)response.StatusCode, text, cause)
                {
                    Url = url,
                    RequestBodyValues = requestBodyValues,
                    ResponseHeaders = headers,
                };

            var parsed = JsonParsing.SafeParse(text);
            if (!parsed.Success || parsed.RawValue is not { } rawValue)
            {
                throw Invalid(
                    parsed.Error
                        ?? new JsonParseException(text, new JsonException("Invalid JSON response"))
                );
            }

            var replaced = JsonBinaryFieldScanner.ReplaceBinaryFieldPlaceholders(
                rawValue,
                binaries
            );
            T value;
            try
            {
                value = validate is null ? (T)replaced! : validate(replaced);
            }
            catch (Exception error)
                when (error is not OperationCanceledException and not OutOfMemoryException)
            {
                // The error holds the parsed body with placeholders: the bytes never reach a message.
                throw Invalid(
                    new TypeValidationException(
                        rawValue,
                        JsonBinaryFieldScanner.RedactBinaryFields(error, binaries),
                        null
                    )
                );
            }

            return new JsonResponseHandlerResult<T>(value, rawValue, headers);
        };
    }

    /// <summary>
    /// <see cref="CreateJsonResponseHandler{T}"/> for a schema that reads the <see cref="JsonElement"/>.
    /// <paramref name="schema"/> throws <see cref="InvalidDataException"/> for a value it rejects. .NET-only.
    /// </summary>
    internal static ResponseHandler<JsonResponseHandlerResult<T>> CreateSchemaResponseHandler<T>(
        Func<JsonElement, T> schema
    ) =>
        async (response, url, requestBodyValues, cancellationToken) =>
        {
            var read = await CreateJsonResponseHandler<bool>(_ => true)(
                response,
                url,
                requestBodyValues,
                cancellationToken
            )
                .ConfigureAwait(false);
            var value = ParseJsonResponse(
                read.RawValue.SourceText(),
                (int)response.StatusCode,
                url,
                read.ResponseHeaders,
                schema,
                requestBodyValues
            );
            return new JsonResponseHandlerResult<T>(value, read.RawValue, read.ResponseHeaders);
        };

    /// <summary>Reads the body as bytes. Maps to <c>createBinaryResponseHandler</c>.</summary>
    /// <exception cref="ApiException">The response has no body.</exception>
    /// <exception cref="Util.DownloadError">The body is larger than <see cref="Util.Download.DefaultMaxBytes"/>.</exception>
    public static async Task<ResponseHandlerResult<byte[]>> CreateBinaryResponseAsync(
        HttpResponseMessage response,
        string url,
        object? requestBodyValues = null,
        CancellationToken cancellationToken = default
    )
    {
        if (response is null)
        {
            throw new ArgumentNullException(nameof(response));
        }

        var headers = JsonStreams.ExtractResponseHeaders(response);
        if (IsEmptyBody(response))
        {
            throw new ApiException("Response body is empty", (int)response.StatusCode, null)
            {
                Url = url,
                RequestBodyValues = requestBodyValues,
                ResponseHeaders = headers,
            };
        }

        var bytes = await ResponseBodies
            .ReadResponseWithSizeLimitAsync(response, url, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
        return new ResponseHandlerResult<byte[]>(bytes, headers);
    }

    /// <summary>
    /// Passes the body through as a stream. A read failure of the body is rethrown as a retryable
    /// <see cref="ApiException"/>. The stream owns the response and releases it when disposed.
    /// Maps to <c>createBinaryStreamResponseHandler</c>.
    /// </summary>
    /// <exception cref="InvalidOperationException">The response has no body.</exception>
    public static async Task<ResponseHandlerResult<Stream>> CreateBinaryStreamResponseAsync(
        HttpResponseMessage response
    )
    {
        if (response is null)
        {
            throw new ArgumentNullException(nameof(response));
        }

        var uri = response.RequestMessage?.RequestUri;
        return await CreateBinaryStreamResponseHandler()(
            response,
            uri is { IsAbsoluteUri: true } ? uri.AbsoluteUri : uri?.OriginalString ?? string.Empty,
            null,
            CancellationToken.None
        )
            .ConfigureAwait(false);
    }

    // The handler form of CreateBinaryStreamResponseAsync. Its cancellation token also cancels body reads.
    internal static ResponseHandler<
        ResponseHandlerResult<Stream>
    > CreateBinaryStreamResponseHandler() =>
        async (response, url, requestBodyValues, cancellationToken) =>
        {
            // Upstream throws only for a null body: an empty file still has one, so the length is not checked.
            if (HasNullBody(response))
            {
                throw new InvalidOperationException("Empty response body");
            }

            var stream = await CancellableReads
                .ReadAsStreamAsync(response.Content, cancellationToken)
                .ConfigureAwait(false);
            var headers = JsonStreams.ExtractResponseHeaders(response);
            var body = WrapResponseBodyStream(
                stream,
                (int)response.StatusCode,
                url,
                () => requestBodyValues,
                headers,
                cancellationToken
            );
            return new ResponseHandlerResult<Stream>(
                new ResponseOwningStream(body, response, cancellationToken),
                headers
            )
            {
                OwnsResponse = true,
            };
        };

    /// <summary>
    /// Parses a Server-Sent Event body into JSON values. A read failure on the successful response is
    /// rethrown as a retryable <see cref="ApiException"/> that keeps the status, URL, headers, and cause.
    /// An event larger than <paramref name="maxEventSize"/> characters fails the stream with a
    /// <see cref="ParseError"/> and releases the response.
    /// Maps to <c>createEventSourceResponseHandler</c>.
    /// </summary>
    /// <exception cref="InvalidOperationException">The response has no body.</exception>
    public static async Task<
        ResponseHandlerResult<IAsyncEnumerable<JsonParseResult>>
    > CreateEventSourceResponseAsync(
        HttpResponseMessage response,
        string url,
        object? requestBodyValues,
        JsonNode? schema,
        CancellationToken cancellationToken = default,
        int maxEventSize = JsonStreams.DefaultMaxEventSize
    )
    {
        if (response is null)
        {
            throw new ArgumentNullException(nameof(response));
        }

        if (IsEmptyBody(response))
        {
            throw new InvalidOperationException("Empty response body");
        }

        var headers = JsonStreams.ExtractResponseHeaders(response);
        var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
        return new ResponseHandlerResult<IAsyncEnumerable<JsonParseResult>>(
            ReadEvents(
                response,
                stream,
                schema,
                (int)response.StatusCode,
                url,
                requestBodyValues,
                headers,
                cancellationToken,
                maxEventSize
            ),
            headers
        )
        {
            OwnsResponse = true,
        };
    }

    /// <summary>Creates a handler of failed responses that builds the error with <see cref="CreateStatusCodeErrorResponseAsync"/>. Maps to <c>createStatusCodeErrorResponseHandler</c>.</summary>
    public static ResponseHandler<Exception> CreateStatusCodeErrorResponseHandler()
    {
        return async (response, url, requestBodyValues, cancellationToken) =>
            await CreateStatusCodeErrorResponseAsync(
                    response,
                    url,
                    requestBodyValues,
                    cancellationToken
                )
                .ConfigureAwait(false);
    }

    /// <summary>Creates a handler of failed responses that builds the error with <see cref="CreateJsonErrorResponseAsync"/>. Maps to <c>createJsonErrorResponseHandler</c>.</summary>
    public static ResponseHandler<Exception> CreateJsonErrorResponseHandler(
        JsonNode? errorSchema,
        Func<JsonElement, string> errorToMessage
    )
    {
        return async (response, url, requestBodyValues, cancellationToken) =>
            await CreateJsonErrorResponseAsync(
                    response,
                    url,
                    requestBodyValues,
                    errorSchema,
                    errorToMessage,
                    cancellationToken
                )
                .ConfigureAwait(false);
    }

    /// <summary>
    /// Builds an <see cref="ApiException"/> from an error response whose body is JSON.
    /// The message comes from <paramref name="errorToMessage"/>. When the body is not valid for the schema, the status text is used.
    /// Maps to <c>createJsonErrorResponseHandler</c>.
    /// </summary>
    /// <exception cref="Util.DownloadError">The body is larger than <see cref="Util.Download.DefaultMaxBytes"/>.</exception>
    public static async Task<ApiException> CreateJsonErrorResponseAsync(
        HttpResponseMessage response,
        string url,
        object? requestBodyValues,
        JsonNode? errorSchema,
        Func<JsonElement, string> errorToMessage,
        CancellationToken cancellationToken = default
    )
    {
        if (response is null)
        {
            throw new ArgumentNullException(nameof(response));
        }

        if (errorToMessage is null)
        {
            throw new ArgumentNullException(nameof(errorToMessage));
        }

        var body = await ReadTextAsync(response, url, cancellationToken).ConfigureAwait(false);
        var headers = JsonStreams.ExtractResponseHeaders(response);
        var statusCode = (int)response.StatusCode;
        var statusText = response.ReasonPhrase ?? string.Empty;
        if (string.IsNullOrWhiteSpace(body))
        {
            return Create(statusText, statusCode, body, url, requestBodyValues, headers);
        }

        var parsed = JsonParsing.SafeParse(body, errorSchema);
        if (!parsed.Success || parsed.Value is null)
        {
            return Create(statusText, statusCode, body, url, requestBodyValues, headers);
        }

        return Create(
            errorToMessage(parsed.Value.Value),
            statusCode,
            body,
            url,
            requestBodyValues,
            headers,
            parsed.Value.Value.Clone()
        );
    }

    /// <summary>
    /// Builds an <see cref="ApiException"/> whose message is the status text.
    /// Maps to <c>createStatusCodeErrorResponseHandler</c>.
    /// </summary>
    /// <exception cref="Util.DownloadError">The body is larger than <see cref="Util.Download.DefaultMaxBytes"/>.</exception>
    public static async Task<ApiException> CreateStatusCodeErrorResponseAsync(
        HttpResponseMessage response,
        string url,
        object? requestBodyValues = null,
        CancellationToken cancellationToken = default
    )
    {
        if (response is null)
        {
            throw new ArgumentNullException(nameof(response));
        }

        var body = await ReadTextAsync(response, url, cancellationToken).ConfigureAwait(false);
        return Create(
            response.ReasonPhrase ?? string.Empty,
            (int)response.StatusCode,
            body,
            url,
            requestBodyValues,
            JsonStreams.ExtractResponseHeaders(response)
        );
    }

    private static async IAsyncEnumerable<JsonParseResult> ReadEvents(
        HttpResponseMessage response,
        Stream stream,
        JsonNode? schema,
        int statusCode,
        string url,
        object? requestBodyValues,
        IReadOnlyDictionary<string, string> headers,
        [EnumeratorCancellation] CancellationToken cancellationToken,
        int maxEventSize
    )
    {
        using (response)
        using (stream)
        {
            await foreach (
                var result in WrapResponseBodyStream(
                        JsonStreams.ReadJsonEventsAsync(
                            stream,
                            schema,
                            cancellationToken,
                            maxEventSize
                        ),
                        statusCode,
                        url,
                        () => requestBodyValues,
                        headers,
                        cancellationToken
                    )
                    .ConfigureAwait(false)
            )
            {
                yield return result;
            }
        }
    }

    /// <summary>
    /// Enumerates <paramref name="source"/>, which reads a successful response body, and rethrows a read failure as
    /// <see cref="ReadFailure"/>. Maps to <c>wrapResponseBodyStream</c>.
    /// </summary>
    internal static async IAsyncEnumerable<T> WrapResponseBodyStream<T>(
        IAsyncEnumerable<T> source,
        int statusCode,
        string url,
        Func<object?>? requestBodyValues,
        IReadOnlyDictionary<string, string> responseHeaders,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        var enumerator = source.GetAsyncEnumerator(cancellationToken);
        try
        {
            while (true)
            {
                bool hasNext;
                try
                {
                    hasNext = await enumerator.MoveNextAsync().ConfigureAwait(false);
                }
                catch (Exception exception)
                    when (IsReadFailure(exception) && !cancellationToken.IsCancellationRequested)
                {
                    throw ReadFailure(
                        exception,
                        statusCode,
                        url,
                        requestBodyValues?.Invoke(),
                        responseHeaders
                    );
                }

                if (!hasNext)
                {
                    yield break;
                }

                yield return enumerator.Current;
            }
        }
        finally
        {
            await enumerator.DisposeAsync().ConfigureAwait(false);
        }
    }

    /// <summary>
    /// The <see cref="Stream"/> form of <c>wrapResponseBodyStream</c>: a read failure of <paramref name="stream"/> is
    /// rethrown as <see cref="ReadFailure"/>.
    /// </summary>
    internal static Stream WrapResponseBodyStream(
        Stream stream,
        int statusCode,
        string url,
        Func<object?>? requestBodyValues,
        IReadOnlyDictionary<string, string> responseHeaders,
        CancellationToken cancellationToken
    ) =>
        new ResponseBodyStream(
            stream,
            cause =>
                ReadFailure(cause, statusCode, url, requestBodyValues?.Invoke(), responseHeaders),
            cancellationToken
        );

    /// <summary>True for an exception of a connection that failed while the body was read.</summary>
    internal static bool IsReadFailure(Exception exception) =>
        exception is IOException or HttpRequestException;

    /// <summary>The retryable error of a successful response whose body could not be read.</summary>
    internal static ApiException ReadFailure(
        Exception cause,
        int statusCode,
        string url,
        object? requestBodyValues,
        IReadOnlyDictionary<string, string> responseHeaders
    ) =>
        new("Failed to process successful response", statusCode, null, cause)
        {
            Url = url,
            RequestBodyValues = requestBodyValues,
            ResponseHeaders = responseHeaders,
            IsRetryable = true,
        };

    private static ApiException Create(
        string message,
        int statusCode,
        string? body,
        string url,
        object? requestBodyValues,
        IReadOnlyDictionary<string, string> headers,
        object? errorData = null
    )
    {
        return new ApiException(message, statusCode, body)
        {
            ErrorData = errorData,
            Url = url,
            RequestBodyValues = requestBodyValues,
            ResponseHeaders = headers,
        };
    }

    private static async Task<string> ReadTextAsync(
        HttpResponseMessage response,
        string url,
        CancellationToken cancellationToken
    )
    {
        var bytes = await ResponseBodies
            .ReadResponseWithSizeLimitAsync(response, url, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
        return Encoding.UTF8.GetString(bytes);
    }

    // net5.0 and later never return a null Content: an unset one reads back as a placeholder type of its own.
    private static bool HasNullBody(HttpResponseMessage response) =>
        response.Content is null
        || response.Content.GetType() == s_unsetContentType
        || (int)response.StatusCode is 204 or 205;

    private static Type? CreateUnsetContentType()
    {
        using var response = new HttpResponseMessage();
        return response.Content?.GetType();
    }

    private static bool IsEmptyBody(HttpResponseMessage response)
    {
        return response.Content is null || response.Content.Headers.ContentLength == 0;
    }
}
