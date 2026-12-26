// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Ui;

/// <summary>The <c>credentials</c> modes of a chat request. Maps to <c>RequestCredentials</c>.</summary>
public static class RequestCredentials
{
    /// <summary>Never send credentials.</summary>
    public const string Omit = "omit";

    /// <summary>Send credentials to the same origin. The default.</summary>
    public const string SameOrigin = "same-origin";

    /// <summary>Always send credentials.</summary>
    public const string Include = "include";
}

/// <summary>The request a <see cref="HttpChatTransport"/> passes to its fetch function. Maps to the <c>RequestInit</c> it builds.</summary>
public sealed class ChatTransportRequestInit
{
    /// <summary>HTTP method: <c>POST</c> to send messages, <c>GET</c> to reconnect.</summary>
    public string Method { get; init; } = "POST";

    /// <summary>Request headers, lower-case names.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; init; } =
        new Dictionary<string, string>();

    /// <summary>JSON request body, or null.</summary>
    public string? Body { get; init; }

    /// <summary>The <c>credentials</c> mode, or null.</summary>
    public string? Credentials { get; init; }

    /// <summary>Aborts when the request is cancelled.</summary>
    public AbortSignal? Signal { get; init; }
}

/// <summary>Sends a chat request. Maps to <c>FetchFunction</c>. The default sends it with <see cref="HttpClient"/>.</summary>
public delegate Task<HttpResponseMessage> ChatTransportFetch(
    string url,
    ChatTransportRequestInit init
);

/// <summary>Input of <see cref="PrepareSendMessagesRequest"/>.</summary>
public sealed class PrepareSendMessagesRequestOptions
{
    /// <summary>The chat ID.</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>The conversation history.</summary>
    public IReadOnlyList<UIMessage> Messages { get; init; } = [];

    /// <summary>The metadata given with the request.</summary>
    public object? RequestMetadata { get; init; }

    /// <summary>The merged body properties, or null.</summary>
    public JsonObject? Body { get; init; }

    /// <summary>The credentials mode, or null.</summary>
    public string? Credentials { get; init; }

    /// <summary>The merged request headers, or null.</summary>
    public IReadOnlyDictionary<string, string>? Headers { get; init; }

    /// <summary>The API URL.</summary>
    public string Api { get; init; } = string.Empty;

    /// <summary>The trigger of the request.</summary>
    public string Trigger { get; init; } = ChatTrigger.SubmitMessage;

    /// <summary>The ID of the message to regenerate, or null.</summary>
    public string? MessageId { get; init; }
}

/// <summary>Output of <see cref="PrepareSendMessagesRequest"/>.</summary>
public sealed class PreparedSendMessagesRequest
{
    /// <summary>The request body.</summary>
    public JsonNode Body { get; init; } = new JsonObject();

    /// <summary>Replaces the request headers when set.</summary>
    public IReadOnlyDictionary<string, string>? Headers { get; init; }

    /// <summary>Replaces the credentials mode when set.</summary>
    public string? Credentials { get; init; }

    /// <summary>Replaces the API URL when set.</summary>
    public string? Api { get; init; }
}

/// <summary>Input of <see cref="PrepareReconnectToStreamRequest"/>.</summary>
public sealed class PrepareReconnectToStreamRequestOptions
{
    /// <summary>The chat ID.</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>The metadata given with the request.</summary>
    public object? RequestMetadata { get; init; }

    /// <summary>The merged body properties, or null.</summary>
    public JsonObject? Body { get; init; }

    /// <summary>The credentials mode, or null.</summary>
    public string? Credentials { get; init; }

    /// <summary>The merged request headers, or null.</summary>
    public IReadOnlyDictionary<string, string>? Headers { get; init; }

    /// <summary>The API URL.</summary>
    public string Api { get; init; } = string.Empty;
}

/// <summary>Output of <see cref="PrepareReconnectToStreamRequest"/>.</summary>
public sealed class PreparedReconnectToStreamRequest
{
    /// <summary>Replaces the request headers when set.</summary>
    public IReadOnlyDictionary<string, string>? Headers { get; init; }

    /// <summary>Replaces the credentials mode when set.</summary>
    public string? Credentials { get; init; }

    /// <summary>Replaces the reconnect URL when set.</summary>
    public string? Api { get; init; }
}

/// <summary>Prepares the send-messages request. Maps to <c>PrepareSendMessagesRequest</c>.</summary>
public delegate Task<PreparedSendMessagesRequest> PrepareSendMessagesRequest(
    PrepareSendMessagesRequestOptions options
);

/// <summary>Prepares the reconnect request. Maps to <c>PrepareReconnectToStreamRequest</c>.</summary>
public delegate Task<PreparedReconnectToStreamRequest> PrepareReconnectToStreamRequest(
    PrepareReconnectToStreamRequestOptions options
);

/// <summary>Options of <see cref="HttpChatTransport"/>. Maps to <c>HttpChatTransportInitOptions</c>.</summary>
public class HttpChatTransportInitOptions
{
    /// <summary>The API URL. Defaults to <c>/api/chat</c>.</summary>
    public string? Api { get; init; }

    /// <summary>The credentials mode: <c>omit</c>, <c>same-origin</c> or <c>include</c>.</summary>
    public Resolvable<string>? Credentials { get; init; }

    /// <summary>HTTP headers to send with the API request.</summary>
    public Resolvable<IReadOnlyDictionary<string, string>>? Headers { get; init; }

    /// <summary>Extra body object to send with the API request.</summary>
    public Resolvable<JsonObject>? Body { get; init; }

    /// <summary>Custom fetch implementation, for middleware or tests.</summary>
    public ChatTransportFetch? Fetch { get; init; }

    /// <summary>Prepares the request body, headers, credentials or URL of a send-messages request.</summary>
    public PrepareSendMessagesRequest? PrepareSendMessagesRequest { get; init; }

    /// <summary>Prepares the headers, credentials or URL of a reconnect request.</summary>
    public PrepareReconnectToStreamRequest? PrepareReconnectToStreamRequest { get; init; }
}

/// <summary>Base of the transports that send chat messages over HTTP. Maps to <c>HttpChatTransport</c>.</summary>
public abstract class HttpChatTransport : IChatTransport
{
    private static readonly HttpClient s_httpClient = new();

    /// <summary>Creates a transport.</summary>
    protected HttpChatTransport(HttpChatTransportInitOptions? options = null)
    {
        options ??= new HttpChatTransportInitOptions();
        Api = options.Api ?? "/api/chat";
        Credentials = options.Credentials;
        Headers = options.Headers;
        Body = options.Body;
        Fetch = options.Fetch;
        PrepareSendMessagesRequest = options.PrepareSendMessagesRequest;
        PrepareReconnectToStreamRequest = options.PrepareReconnectToStreamRequest;
    }

    /// <inheritdoc />
    public virtual bool ResumeStreamIsReplay => false;

    /// <summary>The API URL.</summary>
    protected string Api { get; }

    /// <summary>The credentials mode.</summary>
    protected Resolvable<string>? Credentials { get; }

    /// <summary>The HTTP headers.</summary>
    protected Resolvable<IReadOnlyDictionary<string, string>>? Headers { get; }

    /// <summary>The extra body.</summary>
    protected Resolvable<JsonObject>? Body { get; }

    /// <summary>The custom fetch.</summary>
    protected ChatTransportFetch? Fetch { get; }

    /// <summary>Prepares send-messages requests.</summary>
    protected PrepareSendMessagesRequest? PrepareSendMessagesRequest { get; }

    /// <summary>Prepares reconnect requests.</summary>
    protected PrepareReconnectToStreamRequest? PrepareReconnectToStreamRequest { get; }

    /// <inheritdoc />
    public virtual void Close() { }

    /// <inheritdoc />
    public async Task<IAsyncEnumerable<JsonObject>> SendMessagesAsync(
        ChatTransportSendMessagesOptions options,
        CancellationToken cancellationToken = default
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        using var link = LinkSignal(options.AbortSignal, cancellationToken);
        var signal = link.Signal;
        var resolvedBody = await ResolveAsync(Body, cancellationToken).ConfigureAwait(false);
        var resolvedHeaders = await ResolveAsync(Headers, cancellationToken).ConfigureAwait(false);
        var resolvedCredentials = await ResolveAsync(Credentials, cancellationToken)
            .ConfigureAwait(false);

        var baseHeaders = MergeHeaders(resolvedHeaders, options.Headers);
        var mergedBody = MergeBody(resolvedBody, options.Body);

        PreparedSendMessagesRequest? preparedRequest = null;
        if (PrepareSendMessagesRequest is not null)
        {
            preparedRequest = await PrepareSendMessagesRequest(
                    new PrepareSendMessagesRequestOptions
                    {
                        Api = Api,
                        Id = options.ChatId,
                        Messages = options.Messages,
                        Body = mergedBody,
                        Headers = baseHeaders,
                        Credentials = resolvedCredentials,
                        RequestMetadata = options.Metadata,
                        Trigger = options.Trigger,
                        MessageId = options.MessageId,
                    }
                )
                .ConfigureAwait(false);
        }

        var api = preparedRequest?.Api ?? Api;
        var headers = preparedRequest?.Headers is not null
            ? ProviderValues.NormalizeHeaders(ToNullable(preparedRequest.Headers))
            : baseHeaders;
        JsonNode body;
        if (preparedRequest is not null)
        {
            body = preparedRequest.Body;
        }
        else
        {
            var requestBody = mergedBody.DeepClone().AsObject();
            requestBody["id"] = options.ChatId;
            var messages = new JsonArray();
            foreach (var message in options.Messages)
            {
                messages.Add(UIMessageJson.ToJson(message));
            }

            requestBody["messages"] = messages;
            requestBody["trigger"] = options.Trigger;
            if (options.MessageId is not null)
            {
                requestBody["messageId"] = options.MessageId;
            }
            else
            {
                requestBody.Remove("messageId");
            }

            body = requestBody;
        }

        var credentials = preparedRequest?.Credentials ?? resolvedCredentials;

        var requestHeaders = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["content-type"] = "application/json",
        };
        foreach (var header in headers)
        {
            requestHeaders[header.Key] = header.Value;
        }

        var fetch = Fetch ?? DefaultFetch;
        var response = await fetch(
                api,
                new ChatTransportRequestInit
                {
                    Method = "POST",
                    Headers = requestHeaders,
                    Body = body.StringifyJson(),
                    Credentials = credentials,
                    Signal = signal,
                }
            )
            .ConfigureAwait(false);

        return await ProcessResponseAsync(
                response,
                api,
                options.AbortSignal,
                false,
                cancellationToken
            )
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<IAsyncEnumerable<JsonObject>?> ReconnectToStreamAsync(
        ChatTransportReconnectToStreamOptions options,
        CancellationToken cancellationToken = default
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        using var link = LinkSignal(options.AbortSignal, cancellationToken);
        var signal = link.Signal;
        var resolvedBody = await ResolveAsync(Body, cancellationToken).ConfigureAwait(false);
        var resolvedHeaders = await ResolveAsync(Headers, cancellationToken).ConfigureAwait(false);
        var resolvedCredentials = await ResolveAsync(Credentials, cancellationToken)
            .ConfigureAwait(false);

        var baseHeaders = MergeHeaders(resolvedHeaders, options.Headers);

        PreparedReconnectToStreamRequest? preparedRequest = null;
        if (PrepareReconnectToStreamRequest is not null)
        {
            preparedRequest = await PrepareReconnectToStreamRequest(
                    new PrepareReconnectToStreamRequestOptions
                    {
                        Api = Api,
                        Id = options.ChatId,
                        Body = MergeBody(resolvedBody, options.Body),
                        Headers = baseHeaders,
                        Credentials = resolvedCredentials,
                        RequestMetadata = options.Metadata,
                    }
                )
                .ConfigureAwait(false);
        }

        var api = preparedRequest?.Api;
        if (api is null)
        {
            // EncodeUriComponent leaves dot segments unchanged, and URL parsers
            // normalize them even when their dots are percent-encoded.
            if (options.ChatId == "." || options.ChatId == "..")
            {
                throw new InvalidArgumentError(
                    "chatId",
                    options.ChatId,
                    "Chat IDs must not be \".\" or \"..\" when using the default reconnect URL."
                );
            }

            api = AppendPathToUrl(Api, "/" + EncodeUriComponent(options.ChatId) + "/stream");
        }

        var headers = preparedRequest?.Headers is not null
            ? ProviderValues.NormalizeHeaders(ToNullable(preparedRequest.Headers))
            : baseHeaders;
        var credentials = preparedRequest?.Credentials ?? resolvedCredentials;

        var fetch = Fetch ?? DefaultFetch;
        var response = await fetch(
                api,
                new ChatTransportRequestInit
                {
                    Method = "GET",
                    Headers = headers,
                    Credentials = credentials,
                    Signal = signal,
                }
            )
            .ConfigureAwait(false);

        // no active stream found, so we do not resume
        if ((int)response.StatusCode == 204)
        {
            response.Dispose();
            return null;
        }

        return await ProcessResponseAsync(
                response,
                api,
                options.AbortSignal,
                true,
                cancellationToken
            )
            .ConfigureAwait(false);
    }

    /// <summary>Turns the body of a successful response into UI message chunks.</summary>
    protected abstract IAsyncEnumerable<JsonObject> ProcessResponseStream(Stream stream);

    // A caller token aborts the request like the AbortSignal does. Without a token the signal is used as is.
    // The owner releases the token registration and the signal handler when the request ends.
    internal static LinkedAbortSignal LinkSignal(
        AbortSignal? signal,
        CancellationToken cancellationToken
    ) => new(signal, cancellationToken);

    /// <summary>An abort signal linked to a caller token. Dispose it to release both links.</summary>
    internal sealed class LinkedAbortSignal : IDisposable
    {
        private readonly AbortSignal? _source;
        private readonly Action? _sourceHandler;
        private readonly CancellationTokenRegistration _registration;

        internal LinkedAbortSignal(AbortSignal? signal, CancellationToken cancellationToken)
        {
            if (!cancellationToken.CanBeCanceled)
            {
                Signal = signal;
                return;
            }

            var controller = new AbortController();
            Signal = controller.Signal;
            if (signal is not null)
            {
                _source = signal;
                _sourceHandler = () => controller.Abort(signal.Reason);
                signal.AddAbortHandler(_sourceHandler);
            }

            _registration = cancellationToken.Register(() =>
                controller.Abort(new OperationCanceledException(cancellationToken))
            );
        }

        public AbortSignal? Signal { get; }

        public void Dispose()
        {
            _registration.Dispose();
            if (_sourceHandler is not null)
            {
                _source?.RemoveAbortHandler(_sourceHandler);
            }
        }
    }

    private static string AppendPathToUrl(string url, string path)
    {
        var queryOrFragmentStart = url.IndexOfAny(['?', '#']);
        var urlPath = queryOrFragmentStart == -1 ? url : url.Substring(0, queryOrFragmentStart);
        var suffix =
            queryOrFragmentStart == -1 ? string.Empty : url.Substring(queryOrFragmentStart);

        return (
                urlPath.EndsWith("/", StringComparison.Ordinal)
                && path.StartsWith("/", StringComparison.Ordinal)
                    ? urlPath.Substring(0, urlPath.Length - 1)
                    : urlPath
            )
            + path
            + suffix;
    }

    // Maps JavaScript's encodeURIComponent.
    private static string EncodeUriComponent(string value)
    {
        var builder = new StringBuilder();
        foreach (var @byte in Encoding.UTF8.GetBytes(value))
        {
            var c = (char)@byte;
            if (@byte < 0x80 && (char.IsLetterOrDigit(c) || "-_.!~*'()".IndexOf(c) >= 0))
            {
                builder.Append(c);
            }
            else
            {
                builder
                    .Append('%')
                    .Append(
                        @byte.ToString("X2", System.Globalization.CultureInfo.InvariantCulture)
                    );
            }
        }

        return builder.ToString();
    }

    private static async Task<T?> ResolveAsync<T>(
        Resolvable<T>? resolvable,
        CancellationToken cancellationToken
    )
        where T : class =>
        resolvable is null
            ? null
            : await resolvable.ResolveAsync(cancellationToken).ConfigureAwait(false);

    private static IEnumerable<KeyValuePair<string, string?>> ToNullable(
        IReadOnlyDictionary<string, string> headers
    )
    {
        foreach (var header in headers)
        {
            yield return new KeyValuePair<string, string?>(header.Key, header.Value);
        }
    }

    private static Dictionary<string, string> MergeHeaders(
        IReadOnlyDictionary<string, string>? first,
        IReadOnlyDictionary<string, string>? second
    )
    {
        var merged = ProviderValues.NormalizeHeaders(first is null ? null : ToNullable(first));
        foreach (
            var header in ProviderValues.NormalizeHeaders(
                second is null ? null : ToNullable(second)
            )
        )
        {
            merged[header.Key] = header.Value;
        }

        return merged;
    }

    private static JsonObject MergeBody(JsonObject? first, JsonObject? second)
    {
        var merged = new JsonObject();
        foreach (var source in new[] { first, second })
        {
            if (source is null)
            {
                continue;
            }

            foreach (var property in source)
            {
                merged[property.Key] = property.Value?.DeepClone();
            }
        }

        return merged;
    }

    private async Task<IAsyncEnumerable<JsonObject>> ProcessResponseAsync(
        HttpResponseMessage response,
        string api,
        AbortSignal? signal,
        bool reconnect,
        CancellationToken cancellationToken
    )
    {
        Stream? body = null;
        try
        {
            if (!response.IsSuccessStatusCode)
            {
                throw await CreateUIApiCallError
                    .CreateAsync(
                        response,
                        api,
                        "Failed to fetch the chat response.",
                        cancellationToken
                    )
                    .ConfigureAwait(false);
            }

            // HttpResponseMessage has no null body: an absent body reads as a zero-length content.
            if (response.Content is null || response.Content.Headers.ContentLength == 0)
            {
                throw new EmptyResponseBodyError("The response body is empty.");
            }

#if NET
            body = await response
                .Content.ReadAsStreamAsync(cancellationToken)
                .ConfigureAwait(false);
#else
            body = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
#endif
            return Stream(response, body, signal, cancellationToken);
        }
        catch
        {
            body?.Dispose();
            response.Dispose();
            throw;
        }
    }

    // Keeps the response alive while the consumer reads, and releases it when the consumer stops.
    private async IAsyncEnumerable<JsonObject> Stream(
        HttpResponseMessage response,
        Stream body,
        AbortSignal? signal,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        void Cancel()
        {
            try
            {
                cancellation.Cancel();
            }
            catch (ObjectDisposedException)
            {
                // The stream already ended.
            }
        }

        signal?.AddAbortHandler(Cancel);
        try
        {
            using (response)
            using (body)
            {
                await foreach (
                    var chunk in ProcessResponseStream(body)
                        .WithCancellation(cancellation.Token)
                        .ConfigureAwait(false)
                )
                {
                    yield return chunk;
                }
            }
        }
        finally
        {
            signal?.RemoveAbortHandler(Cancel);
        }
    }

    private static async Task<HttpResponseMessage> DefaultFetch(
        string url,
        ChatTransportRequestInit init
    )
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out _))
        {
            throw new InvalidArgumentError(
                "api",
                url,
                "The default fetch needs an absolute API URL. Set Api to an absolute URL or provide Fetch."
            );
        }

        using var cancellation = new CancellationTokenSource();
        void Cancel()
        {
            try
            {
                cancellation.Cancel();
            }
            catch (ObjectDisposedException)
            {
                // The request already ended.
            }
        }

        init.Signal?.AddAbortHandler(Cancel);
        try
        {
            using var request = new HttpRequestMessage(new HttpMethod(init.Method), url);
            if (init.Body is not null)
            {
                request.Content = new StringContent(init.Body, Encoding.UTF8, "application/json");
            }

            foreach (var header in init.Headers)
            {
                if (request.Headers.TryAddWithoutValidation(header.Key, header.Value))
                {
                    continue;
                }

                if (request.Content is null)
                {
                    continue;
                }

                request.Content.Headers.Remove(header.Key);
                request.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            return await s_httpClient
                .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellation.Token)
                .ConfigureAwait(false);
        }
        finally
        {
            init.Signal?.RemoveAbortHandler(Cancel);
        }
    }
}
