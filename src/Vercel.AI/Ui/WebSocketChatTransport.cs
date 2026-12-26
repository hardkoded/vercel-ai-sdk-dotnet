// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.AspNetCore;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Ui;

/// <summary>The <c>type</c> values of the frames of <see cref="WebSocketChatTransport"/>.</summary>
public static class WebSocketChatTransportFrameType
{
    /// <summary>Client to server: send messages.</summary>
    public const string Send = "send";

    /// <summary>Client to server: resume the response stream of a chat.</summary>
    public const string Resume = "resume";

    /// <summary>Client to server: abort a request.</summary>
    public const string Abort = "abort";

    /// <summary>Server to client: the response of a request started.</summary>
    public const string Start = "start";

    /// <summary>Server to client: one UI message chunk.</summary>
    public const string Chunk = "chunk";

    /// <summary>Server to client: the response of a request ended.</summary>
    public const string End = "end";

    /// <summary>Server to client: the request failed.</summary>
    public const string Error = "error";

    /// <summary>Server to client: a resume request found no active stream.</summary>
    public const string NoActive = "no-active";
}

/// <summary>A client-to-server frame used by <see cref="WebSocketChatTransport"/>. Maps to <c>WebSocketChatTransportRequest</c>.</summary>
public abstract class WebSocketChatTransportRequest
{
    internal WebSocketChatTransportRequest(string type, string requestId)
    {
        Type = type;
        RequestId = requestId;
    }

    /// <summary>The frame type: <see cref="WebSocketChatTransportFrameType.Send"/>, <see cref="WebSocketChatTransportFrameType.Resume"/> or <see cref="WebSocketChatTransportFrameType.Abort"/>.</summary>
    public string Type { get; }

    /// <summary>The ID that correlates the frames of one request.</summary>
    public string RequestId { get; }

    /// <summary>The JSON of the frame, as the transport sends it.</summary>
    public abstract JsonObject ToJson();
}

/// <summary>A <c>send</c> frame. Maps to <c>WebSocketChatTransportSendRequest</c>.</summary>
public sealed class WebSocketChatTransportSendRequest : WebSocketChatTransportRequest
{
    /// <summary>Creates a frame.</summary>
    public WebSocketChatTransportSendRequest(string requestId, string id, string trigger)
        : base(WebSocketChatTransportFrameType.Send, requestId)
    {
        Id = id;
        Trigger = trigger;
    }

    /// <summary>The chat ID.</summary>
    public string Id { get; }

    /// <summary>The trigger: <see cref="ChatTrigger.SubmitMessage"/> or <see cref="ChatTrigger.RegenerateMessage"/>.</summary>
    public string Trigger { get; }

    /// <summary>The ID of the message to regenerate, or null.</summary>
    public string? MessageId { get; init; }

    /// <summary>The conversation history.</summary>
    public IReadOnlyList<UIMessage> Messages { get; init; } = [];

    /// <summary>The request headers, lower-case names.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; init; } =
        new Dictionary<string, string>();

    /// <summary>The extra body properties.</summary>
    public JsonObject Body { get; init; } = new();

    /// <summary>The metadata given with the request, or null.</summary>
    public JsonNode? Metadata { get; init; }

    /// <inheritdoc />
    public override JsonObject ToJson()
    {
        var messages = new JsonArray();
        foreach (var message in Messages)
        {
            messages.Add(UIMessageJson.ToJson(message));
        }

        var frame = new JsonObject
        {
            ["type"] = Type,
            ["requestId"] = RequestId,
            ["id"] = Id,
            ["trigger"] = Trigger,
        };
        if (MessageId is not null)
        {
            frame["messageId"] = MessageId;
        }

        frame["messages"] = messages;
        frame["headers"] = WebSocketChatTransportJson.HeadersToJson(Headers);
        frame["body"] = Body.DeepClone();
        if (Metadata is not null)
        {
            frame["metadata"] = Metadata.DeepClone();
        }

        return frame;
    }
}

/// <summary>A <c>resume</c> frame. Maps to <c>WebSocketChatTransportResumeRequest</c>.</summary>
public sealed class WebSocketChatTransportResumeRequest : WebSocketChatTransportRequest
{
    /// <summary>Creates a frame.</summary>
    public WebSocketChatTransportResumeRequest(string requestId, string id)
        : base(WebSocketChatTransportFrameType.Resume, requestId)
    {
        Id = id;
    }

    /// <summary>The chat ID.</summary>
    public string Id { get; }

    /// <summary>Omitted by this transport to request a complete UI message replay.</summary>
    public long? LastSequence { get; init; }

    /// <summary>The request headers, lower-case names.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; init; } =
        new Dictionary<string, string>();

    /// <summary>The extra body properties.</summary>
    public JsonObject Body { get; init; } = new();

    /// <summary>The metadata given with the request, or null.</summary>
    public JsonNode? Metadata { get; init; }

    /// <inheritdoc />
    public override JsonObject ToJson()
    {
        var frame = new JsonObject
        {
            ["type"] = Type,
            ["requestId"] = RequestId,
            ["id"] = Id,
        };
        if (LastSequence is not null)
        {
            frame["lastSequence"] = LastSequence;
        }

        frame["headers"] = WebSocketChatTransportJson.HeadersToJson(Headers);
        frame["body"] = Body.DeepClone();
        if (Metadata is not null)
        {
            frame["metadata"] = Metadata.DeepClone();
        }

        return frame;
    }
}

/// <summary>An <c>abort</c> frame. Maps to <c>WebSocketChatTransportAbortRequest</c>.</summary>
public sealed class WebSocketChatTransportAbortRequest : WebSocketChatTransportRequest
{
    /// <summary>Creates a frame.</summary>
    public WebSocketChatTransportAbortRequest(string requestId)
        : base(WebSocketChatTransportFrameType.Abort, requestId) { }

    /// <inheritdoc />
    public override JsonObject ToJson() => new() { ["type"] = Type, ["requestId"] = RequestId };
}

/// <summary>A server-to-client frame used by <see cref="WebSocketChatTransport"/>. Maps to <c>WebSocketChatTransportResponse</c>.</summary>
public sealed class WebSocketChatTransportResponse
{
    /// <summary>Creates a frame of the given <see cref="WebSocketChatTransportFrameType"/>.</summary>
    public WebSocketChatTransportResponse(string type, string requestId)
    {
        Type = type;
        RequestId = requestId;
    }

    /// <summary>The frame type: start, chunk, end, error or no-active.</summary>
    public string Type { get; }

    /// <summary>The ID of the request the frame answers.</summary>
    public string RequestId { get; }

    /// <summary>The sequence number of a <c>chunk</c> frame, starting at 0.</summary>
    public long? Sequence { get; init; }

    /// <summary>The UI message chunk of a <c>chunk</c> frame.</summary>
    public JsonObject? Chunk { get; init; }

    /// <summary>The text of an <c>error</c> frame.</summary>
    public string? ErrorText { get; init; }

    /// <summary>The JSON of the frame.</summary>
    public JsonObject ToJson()
    {
        var frame = new JsonObject { ["type"] = Type, ["requestId"] = RequestId };
        if (Sequence is not null)
        {
            frame["sequence"] = Sequence;
        }

        if (Chunk is not null)
        {
            frame["chunk"] = Chunk.DeepClone();
        }

        if (ErrorText is not null)
        {
            frame["errorText"] = ErrorText;
        }

        return frame;
    }
}

/// <summary>The result of <see cref="Ai.SafeValidateWebSocketChatTransportRequestAsync"/>. Maps to <c>SafeValidateWebSocketChatTransportRequestResult</c>.</summary>
public sealed class SafeValidateWebSocketChatTransportRequestResult
{
    private SafeValidateWebSocketChatTransportRequestResult(
        WebSocketChatTransportRequest? data,
        Exception? error
    )
    {
        Data = data;
        Error = error;
    }

    /// <summary>True when the frame is valid.</summary>
    public bool Success => Data is not null;

    /// <summary>The validated frame. Null on failure.</summary>
    public WebSocketChatTransportRequest? Data { get; }

    /// <summary>The validation error. Null on success.</summary>
    public Exception? Error { get; }

    internal static SafeValidateWebSocketChatTransportRequestResult Ok(
        WebSocketChatTransportRequest data
    ) => new(data, null);

    internal static SafeValidateWebSocketChatTransportRequestResult Fail(Exception error) =>
        new(null, error);
}

/// <summary>Input of <see cref="PrepareWebSocketChatTransportSendMessagesRequest"/>.</summary>
public sealed class PrepareWebSocketChatTransportSendMessagesRequestOptions
{
    /// <summary>The chat ID.</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>The conversation history.</summary>
    public IReadOnlyList<UIMessage> Messages { get; init; } = [];

    /// <summary>The metadata given with the request.</summary>
    public object? RequestMetadata { get; init; }

    /// <summary>The merged body properties.</summary>
    public JsonObject Body { get; init; } = new();

    /// <summary>The merged request headers.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; init; } =
        new Dictionary<string, string>();

    /// <summary>The trigger of the request.</summary>
    public string Trigger { get; init; } = ChatTrigger.SubmitMessage;

    /// <summary>The ID of the message to regenerate, or null.</summary>
    public string? MessageId { get; init; }
}

/// <summary>Output of <see cref="PrepareWebSocketChatTransportSendMessagesRequest"/>. Each property replaces the default when set.</summary>
public sealed class PreparedWebSocketChatTransportSendMessagesRequest
{
    /// <summary>Replaces the messages of the frame.</summary>
    public IReadOnlyList<UIMessage>? Messages { get; init; }

    /// <summary>Replaces the body of the frame.</summary>
    public JsonObject? Body { get; init; }

    /// <summary>Replaces the headers of the frame.</summary>
    public IReadOnlyDictionary<string, string>? Headers { get; init; }
}

/// <summary>Input of <see cref="PrepareWebSocketChatTransportReconnectToStreamRequest"/>.</summary>
public sealed class PrepareWebSocketChatTransportReconnectToStreamRequestOptions
{
    /// <summary>The chat ID.</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>The metadata given with the request.</summary>
    public object? RequestMetadata { get; init; }

    /// <summary>The merged body properties.</summary>
    public JsonObject Body { get; init; } = new();

    /// <summary>The merged request headers.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; init; } =
        new Dictionary<string, string>();
}

/// <summary>Output of <see cref="PrepareWebSocketChatTransportReconnectToStreamRequest"/>. Each property replaces the default when set.</summary>
public sealed class PreparedWebSocketChatTransportReconnectToStreamRequest
{
    /// <summary>Replaces the body of the frame.</summary>
    public JsonObject? Body { get; init; }

    /// <summary>Replaces the headers of the frame.</summary>
    public IReadOnlyDictionary<string, string>? Headers { get; init; }
}

/// <summary>Customizes send request frames before they are transmitted. Maps to <c>PrepareWebSocketChatTransportSendMessagesRequest</c>.</summary>
public delegate Task<PreparedWebSocketChatTransportSendMessagesRequest> PrepareWebSocketChatTransportSendMessagesRequest(
    PrepareWebSocketChatTransportSendMessagesRequestOptions options
);

/// <summary>Customizes resume request frames before they are transmitted. Maps to <c>PrepareWebSocketChatTransportReconnectToStreamRequest</c>.</summary>
public delegate Task<PreparedWebSocketChatTransportReconnectToStreamRequest> PrepareWebSocketChatTransportReconnectToStreamRequest(
    PrepareWebSocketChatTransportReconnectToStreamRequestOptions options
);

/// <summary>Options for <see cref="WebSocketChatTransport"/>. Maps to <c>WebSocketChatTransportInitOptions</c>.</summary>
public sealed class WebSocketChatTransportInitOptions
{
    /// <summary>
    /// WebSocket endpoint URL. HTTP(S) URLs are converted to WS(S). Unlike in a browser, it must be absolute.
    /// </summary>
    public string Url { get; init; } = string.Empty;

    /// <summary>Optional WebSocket subprotocols used during the connection handshake.</summary>
    public IReadOnlyList<string>? Protocols { get; init; }

    /// <summary>Query parameters appended when a new connection is opened.</summary>
    public Resolvable<IReadOnlyDictionary<string, string>>? Params { get; init; }

    /// <summary>
    /// Headers included in each application-level request frame.
    /// Browser WebSocket APIs cannot set handshake headers. Use cookies, query parameters, or subprotocols for handshake authentication.
    /// </summary>
    public Resolvable<IReadOnlyDictionary<string, string>>? Headers { get; init; }

    /// <summary>Extra application data included in each send and resume request.</summary>
    public Resolvable<JsonObject>? Body { get; init; }

    /// <summary>Custom WebSocket implementation. Maps to <c>webSocket</c>.</summary>
    public WebSocketFactory? WebSocket { get; init; }

    /// <summary>Customizes send request frames before they are transmitted.</summary>
    public PrepareWebSocketChatTransportSendMessagesRequest? PrepareSendMessagesRequest { get; init; }

    /// <summary>Customizes resume request frames before they are transmitted.</summary>
    public PrepareWebSocketChatTransportReconnectToStreamRequest? PrepareReconnectToStreamRequest { get; init; }

    /// <summary>
    /// How long to wait for the WebSocket to open. A timeout closes the connection, so the next request opens a new one,
    /// and throws <see cref="TimeoutException"/>. Defaults to 30 seconds. Use <see cref="System.Threading.Timeout.InfiniteTimeSpan"/> for no bound.
    /// .NET-only: upstream has no timeouts.
    /// </summary>
    public TimeSpan ConnectTimeout { get; init; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// How long to wait for the socket send buffer to drain before a frame is sent. A timeout throws <see cref="TimeoutException"/>.
    /// Defaults to 30 seconds. Use <see cref="System.Threading.Timeout.InfiniteTimeSpan"/> for no bound.
    /// .NET-only: upstream has no timeouts.
    /// </summary>
    public TimeSpan DrainTimeout { get; init; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// How long to wait for the server to acknowledge a resume request (a <c>start</c> or <c>no-active</c> frame).
    /// A timeout fails the resume request with <see cref="TimeoutException"/>. Defaults to 10 seconds.
    /// Use <see cref="System.Threading.Timeout.InfiniteTimeSpan"/> for no bound. .NET-only: upstream has no timeouts.
    /// </summary>
    public TimeSpan ResumeAckTimeout { get; init; } = TimeSpan.FromSeconds(10);
}

internal static class WebSocketChatTransportJson
{
    internal static JsonObject HeadersToJson(IReadOnlyDictionary<string, string> headers)
    {
        var json = new JsonObject();
        foreach (var header in headers)
        {
            json[header.Key] = header.Value;
        }

        return json;
    }

    internal static bool IsStringRecord(JsonElement value) =>
        value.ValueKind == JsonValueKind.Object
        && value.EnumerateObject().All(item => item.Value.ValueKind == JsonValueKind.String);

    internal static bool IsSequence(JsonElement value) =>
        value.ValueKind == JsonValueKind.Number
        && value.TryGetInt64(out var number)
        && number >= 0
        && number <= 9007199254740991;

    // Maps safeValidateWebSocketChatTransportRequest.
    internal static async Task<SafeValidateWebSocketChatTransportRequestResult> SafeValidateAsync(
        JsonElement value
    )
    {
        try
        {
            if (
                value.ValueKind != JsonValueKind.Object
                || !value.TryGetProperty("type", out var typeElement)
                || typeElement.ValueKind != JsonValueKind.String
            )
            {
                throw new InvalidOperationException("Invalid WebSocket chat request frame.");
            }

            var type = typeElement.GetStringValue();
            var hasRequestId =
                value.TryGetProperty("requestId", out var requestIdElement)
                && requestIdElement.ValueKind == JsonValueKind.String;

            if (type == WebSocketChatTransportFrameType.Abort)
            {
                if (!hasRequestId)
                {
                    throw new InvalidOperationException("Invalid WebSocket chat abort request.");
                }

                return SafeValidateWebSocketChatTransportRequestResult.Ok(
                    new WebSocketChatTransportAbortRequest(requestIdElement.GetStringValue()!)
                );
            }

            if (
                !hasRequestId
                || !value.TryGetProperty("id", out var id)
                || id.ValueKind != JsonValueKind.String
                || !value.TryGetProperty("headers", out var headers)
                || !IsStringRecord(headers)
                || !value.TryGetProperty("body", out var body)
                || body.ValueKind != JsonValueKind.Object
            )
            {
                throw new InvalidOperationException("Invalid WebSocket chat request frame.");
            }

            var requestId = requestIdElement.GetStringValue()!;
            var headerMap = headers
                .EnumerateObject()
                .ToDictionary(item => item.Name, item => item.Value.GetStringValue()!);
            var bodyObject = body.ToNode()!.AsObject();
            JsonNode? metadata =
                value.TryGetProperty("metadata", out var metadataElement)
                && metadataElement.ValueKind != JsonValueKind.Undefined
                    ? metadataElement.ToNode()
                    : null;

            if (type == WebSocketChatTransportFrameType.Resume)
            {
                long? lastSequence = null;
                if (value.TryGetProperty("lastSequence", out var sequence))
                {
                    if (!IsSequence(sequence))
                    {
                        throw new InvalidOperationException(
                            "Invalid WebSocket chat resume sequence."
                        );
                    }

                    lastSequence = sequence.GetInt64();
                }

                return SafeValidateWebSocketChatTransportRequestResult.Ok(
                    new WebSocketChatTransportResumeRequest(requestId, id.GetStringValue()!)
                    {
                        LastSequence = lastSequence,
                        Headers = headerMap,
                        Body = bodyObject,
                        Metadata = metadata,
                    }
                );
            }

            string? messageId = null;
            if (
                type != WebSocketChatTransportFrameType.Send
                || !value.TryGetProperty("trigger", out var trigger)
                || trigger.ValueKind != JsonValueKind.String
                || trigger.GetStringValue()
                    is not (ChatTrigger.SubmitMessage or ChatTrigger.RegenerateMessage)
                || (
                    value.TryGetProperty("messageId", out var messageIdElement)
                    && (
                        messageIdElement.ValueKind != JsonValueKind.String
                        || (messageId = messageIdElement.GetStringValue()) is null
                    )
                )
            )
            {
                throw new InvalidOperationException("Invalid WebSocket chat send request.");
            }

            if (!value.TryGetProperty("messages", out var messagesElement))
            {
                throw new InvalidOperationException(
                    "Invalid UI messages in WebSocket chat request."
                );
            }

            var messages = await Ai.SafeValidateUIMessagesAsync(
                    new ValidateUIMessagesOptions { MessagesJson = messagesElement }
                )
                .ConfigureAwait(false);
            if (!messages.Success)
            {
                throw new InvalidOperationException(
                    "Invalid UI messages in WebSocket chat request.",
                    messages.Error
                );
            }

            return SafeValidateWebSocketChatTransportRequestResult.Ok(
                new WebSocketChatTransportSendRequest(
                    requestId,
                    id.GetStringValue()!,
                    trigger.GetStringValue()!
                )
                {
                    MessageId = messageId,
                    Messages = messages.Data!,
                    Headers = headerMap,
                    Body = bodyObject,
                    Metadata = metadata,
                }
            );
        }
        catch (Exception error)
        {
            return SafeValidateWebSocketChatTransportRequestResult.Fail(error);
        }
    }
}

/// <summary>
/// A <see cref="IChatTransport"/> that multiplexes correlated UI message streams over one persistent WebSocket connection.
/// The server must implement the protocol represented by <see cref="WebSocketChatTransportRequest"/> and
/// <see cref="WebSocketChatTransportResponse"/>. Maps to <c>WebSocketChatTransport</c>.
/// </summary>
public class WebSocketChatTransport : IChatTransport
{
    private const int WebSocketOpenState = 1;

    private readonly string _url;
    private readonly IReadOnlyList<string>? _protocols;
    private readonly Resolvable<IReadOnlyDictionary<string, string>>? _params;
    private readonly Resolvable<IReadOnlyDictionary<string, string>>? _headers;
    private readonly Resolvable<JsonObject>? _body;
    private readonly WebSocketFactory? _webSocket;
    private readonly PrepareWebSocketChatTransportSendMessagesRequest? _prepareSendMessagesRequest;
    private readonly PrepareWebSocketChatTransportReconnectToStreamRequest? _prepareReconnectToStreamRequest;
    private readonly TimeSpan _connectTimeout;
    private readonly TimeSpan _drainTimeout;
    private readonly TimeSpan _resumeAckTimeout;

    // Guards the connection and the active requests. No user code and no await runs under it.
    private readonly object _gate = new();
    private readonly Dictionary<string, ActiveRequest> _activeRequests = new(
        StringComparer.Ordinal
    );
    private ConnectionState? _connection;
    private Task _sendQueue = Task.CompletedTask;

    /// <summary>Creates a transport.</summary>
    public WebSocketChatTransport(WebSocketChatTransportInitOptions options)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        _url = options.Url;
        _protocols = options.Protocols;
        _params = options.Params;
        _headers = options.Headers;
        _body = options.Body;
        _webSocket = options.WebSocket;
        _prepareSendMessagesRequest = options.PrepareSendMessagesRequest;
        _prepareReconnectToStreamRequest = options.PrepareReconnectToStreamRequest;
        _connectTimeout = ValidateTimeout(options.ConnectTimeout, nameof(options.ConnectTimeout));
        _drainTimeout = ValidateTimeout(options.DrainTimeout, nameof(options.DrainTimeout));
        _resumeAckTimeout = ValidateTimeout(
            options.ResumeAckTimeout,
            nameof(options.ResumeAckTimeout)
        );
    }

    private static TimeSpan ValidateTimeout(TimeSpan value, string name)
    {
        if (
            value != Timeout.InfiniteTimeSpan
            && (value <= TimeSpan.Zero || value.TotalMilliseconds > int.MaxValue)
        )
        {
            throw new ArgumentOutOfRangeException(
                name,
                value,
                "The timeout must be positive, at most int.MaxValue milliseconds, or Timeout.InfiniteTimeSpan."
            );
        }

        return value;
    }

    /// <inheritdoc />
    public bool ResumeStreamIsReplay => true;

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

        // The request owns the link once it is registered. Before that, a failure releases it here.
        var link = HttpChatTransport.LinkSignal(options.AbortSignal, cancellationToken);
        try
        {
            return await SendMessagesCore(options, link, cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            link.Dispose();
            throw;
        }
    }

    private async Task<IAsyncEnumerable<JsonObject>> SendMessagesCore(
        ChatTransportSendMessagesOptions options,
        HttpChatTransport.LinkedAbortSignal link,
        CancellationToken cancellationToken
    )
    {
        var abortSignal = link.Signal;
        ThrowIfAborted(abortSignal);

        var resolvedHeaders = await ResolveAsync(_headers, cancellationToken).ConfigureAwait(false);
        var resolvedBody = await ResolveAsync(_body, cancellationToken).ConfigureAwait(false);
        ThrowIfAborted(abortSignal);

        var headers = MergeHeaders(resolvedHeaders, options.Headers);
        var body = MergeBody(resolvedBody, options.Body);

        PreparedWebSocketChatTransportSendMessagesRequest? preparedRequest = null;
        if (_prepareSendMessagesRequest is not null)
        {
            preparedRequest = await _prepareSendMessagesRequest(
                    new PrepareWebSocketChatTransportSendMessagesRequestOptions
                    {
                        Id = options.ChatId,
                        Messages = options.Messages,
                        RequestMetadata = options.Metadata,
                        Body = body,
                        Headers = headers,
                        Trigger = options.Trigger,
                        MessageId = options.MessageId,
                    }
                )
                .ConfigureAwait(false);
        }

        ThrowIfAborted(abortSignal);

        var socket = await GetSocketAsync(abortSignal).ConfigureAwait(false);
        var requestId = JsonValues.GenerateId(string.Empty);
        // Fallible frame preparation comes before the request is registered.
        var metadata = ToMetadataNode(options.Metadata);

        var frame = new WebSocketChatTransportSendRequest(
            requestId,
            options.ChatId,
            options.Trigger
        )
        {
            MessageId = options.MessageId,
            Messages = preparedRequest?.Messages ?? options.Messages,
            Headers = preparedRequest?.Headers is null
                ? headers
                : NormalizeHeaders(preparedRequest.Headers),
            Body = preparedRequest?.Body ?? body,
            Metadata = metadata,
        };

        // The frame is complete before the request is registered, and registration still precedes transmission.
        var request = CreateActiveRequest(
            requestId,
            ActiveRequestKind.Send,
            abortSignal,
            null,
            link
        );

        try
        {
            await SendFrameAsync(socket, frame, abortSignal).ConfigureAwait(false);
            return new RequestStream(this, request);
        }
        catch (Exception error)
        {
            FailRequest(request, error);
            throw;
        }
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

        // The request owns the link once it is registered. Before that, a failure releases it here.
        var link = HttpChatTransport.LinkSignal(options.AbortSignal, cancellationToken);
        try
        {
            return await ReconnectToStreamCore(options, link, cancellationToken)
                .ConfigureAwait(false);
        }
        catch
        {
            link.Dispose();
            throw;
        }
    }

    private async Task<IAsyncEnumerable<JsonObject>?> ReconnectToStreamCore(
        ChatTransportReconnectToStreamOptions options,
        HttpChatTransport.LinkedAbortSignal link,
        CancellationToken cancellationToken
    )
    {
        var abortSignal = link.Signal;
        ThrowIfAborted(abortSignal);

        var resolvedHeaders = await ResolveAsync(_headers, cancellationToken).ConfigureAwait(false);
        var resolvedBody = await ResolveAsync(_body, cancellationToken).ConfigureAwait(false);
        ThrowIfAborted(abortSignal);

        var headers = MergeHeaders(resolvedHeaders, options.Headers);
        var body = MergeBody(resolvedBody, options.Body);

        PreparedWebSocketChatTransportReconnectToStreamRequest? preparedRequest = null;
        if (_prepareReconnectToStreamRequest is not null)
        {
            preparedRequest = await _prepareReconnectToStreamRequest(
                    new PrepareWebSocketChatTransportReconnectToStreamRequestOptions
                    {
                        Id = options.ChatId,
                        RequestMetadata = options.Metadata,
                        Body = body,
                        Headers = headers,
                    }
                )
                .ConfigureAwait(false);
        }

        ThrowIfAborted(abortSignal);

        var socket = await GetSocketAsync(abortSignal).ConfigureAwait(false);
        var requestId = JsonValues.GenerateId(string.Empty);
        // Fallible frame preparation comes before the request is registered.
        var metadata = ToMetadataNode(options.Metadata);

        var responseSource = new TaskCompletionSource<IAsyncEnumerable<JsonObject>?>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        // The request can be aborted between registration and transmission. Mark the task as handled
        // immediately while preserving its failure for the caller that receives it below.
        _ = responseSource.Task.ContinueWith(
            static task => _ = task.Exception,
            CancellationToken.None,
            TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default
        );

        var frame = new WebSocketChatTransportResumeRequest(requestId, options.ChatId)
        {
            // Chat reconstructs a resumed message with a fresh stream parser. Replay
            // from the beginning so text, reasoning, and tool deltas have their
            // prerequisite chunks, even when this transport received them before.
            LastSequence = null,
            Headers = preparedRequest?.Headers is null
                ? headers
                : NormalizeHeaders(preparedRequest.Headers),
            Body = preparedRequest?.Body ?? body,
            Metadata = metadata,
        };

        var request = CreateActiveRequest(
            requestId,
            ActiveRequestKind.Resume,
            abortSignal,
            responseSource,
            link
        );

        try
        {
            await SendFrameAsync(socket, frame, abortSignal).ConfigureAwait(false);
        }
        catch (Exception error)
        {
            lock (_gate)
            {
                request.ResponseSettled = true;
            }

            FailRequest(request, error);
            throw;
        }

        if (_resumeAckTimeout == Timeout.InfiniteTimeSpan)
        {
            return await responseSource.Task.ConfigureAwait(false);
        }

        using var timeoutSource = new CancellationTokenSource();
        var winner = await Task.WhenAny(
                responseSource.Task,
                Task.Delay(_resumeAckTimeout, timeoutSource.Token)
            )
            .ConfigureAwait(false);
        if (winner == responseSource.Task)
        {
            timeoutSource.Cancel();
            return await responseSource.Task.ConfigureAwait(false);
        }

        var timeout = new TimeoutException(
            "WebSocket chat resume request was not acknowledged within "
                + _resumeAckTimeout.TotalSeconds.ToString("0.###", CultureInfo.InvariantCulture)
                + " seconds."
        );
        // A response that arrived in the same instant wins.
        if (responseSource.Task.IsCompleted)
        {
            return await responseSource.Task.ConfigureAwait(false);
        }

        FailRequest(request, timeout);
        // The server may still hold the request. The abort is best-effort.
        IWebSocketLike? openSocket;
        lock (_gate)
        {
            openSocket = _connection?.Socket;
        }

        if (openSocket?.ReadyState == WebSocketOpenState)
        {
            _ = SendFrameAsync(openSocket, new WebSocketChatTransportAbortRequest(requestId), null)
                .ContinueWith(
                    static task => _ = task.Exception,
                    CancellationToken.None,
                    TaskContinuationOptions.OnlyOnFaulted,
                    TaskScheduler.Default
                );
        }

        throw timeout;
    }

    /// <summary>
    /// Closes the current connection and errors any active response streams.
    /// A later request opens a new connection.
    /// </summary>
    public void Close()
    {
        var error = new InvalidOperationException("WebSocket chat transport was closed.");
        ConnectionState? connection;
        ActiveRequest[] requests;
        lock (_gate)
        {
            connection = _connection;
            _connection = null;
            requests = _activeRequests.Values.ToArray();
        }

        FailRequests(requests, error);

        if (connection is not null)
        {
            RejectConnection(connection, error);
            try
            {
                connection.Socket?.Close(1000, "Client closed transport");
            }
            catch (Exception)
            {
                // The socket may already be closed.
            }
        }
    }

    /// <summary>Validates one UI message chunk of a response frame. Maps to <c>validateResponseChunk</c>.</summary>
    internal virtual Task<JsonObject> ValidateResponseChunkAsync(JsonElement value)
    {
        try
        {
            return Task.FromResult(UIMessageChunks.Parse(value));
        }
        catch (UIMessageChunkException)
        {
            throw new InvalidOperationException("Invalid UI message chunk in WebSocket response.");
        }
    }

    private static void ThrowIfAborted(AbortSignal? abortSignal)
    {
        if (abortSignal?.Aborted == true)
        {
            throw CreateAbortError(abortSignal);
        }
    }

    private static Exception CreateAbortError(AbortSignal? signal) =>
        signal?.Reason as Exception
        ?? new OperationCanceledException("The WebSocket chat request was aborted.");

    private static JsonNode? ToMetadataNode(object? metadata) =>
        metadata is null ? null : metadata as JsonNode ?? JsonSerializer.SerializeToNode(metadata);

    private static async Task<T?> ResolveAsync<T>(
        Resolvable<T>? resolvable,
        CancellationToken cancellationToken
    )
        where T : class =>
        resolvable is null
            ? null
            : await resolvable.ResolveAsync(cancellationToken).ConfigureAwait(false);

    private static Dictionary<string, string> NormalizeHeaders(
        IReadOnlyDictionary<string, string>? headers
    ) =>
        ProviderValues.NormalizeHeaders(
            headers?.Select(header => new KeyValuePair<string, string?>(header.Key, header.Value))
        );

    private static Dictionary<string, string> MergeHeaders(
        IReadOnlyDictionary<string, string>? first,
        IReadOnlyDictionary<string, string>? second
    )
    {
        var merged = NormalizeHeaders(first);
        foreach (var header in NormalizeHeaders(second))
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

    private async Task<IWebSocketLike> GetSocketAsync(AbortSignal? abortSignal)
    {
        ConnectionState connection;
        var initialize = false;
        lock (_gate)
        {
            var existingSocket = _connection?.Socket;
            if (existingSocket?.ReadyState == WebSocketOpenState)
            {
                return existingSocket;
            }

            if (_connection is null)
            {
                _connection = new ConnectionState();
                initialize = true;
            }

            connection = _connection;
        }

        if (initialize)
        {
            _ = InitializeConnectionAsync(connection);
        }

        if (_connectTimeout == Timeout.InfiniteTimeSpan)
        {
            return await WaitForConnectionAsync(connection.Source.Task, abortSignal)
                .ConfigureAwait(false);
        }

        using var timeoutSource = new CancellationTokenSource();
        var wait = WaitForConnectionAsync(connection.Source.Task, abortSignal);
        var winner = await Task.WhenAny(wait, Task.Delay(_connectTimeout, timeoutSource.Token))
            .ConfigureAwait(false);
        if (winner == wait)
        {
            timeoutSource.Cancel();
            return await wait.ConfigureAwait(false);
        }

        // A connection that opened in the same instant wins.
        if (connection.Source.Task.IsCompleted)
        {
            return await wait.ConfigureAwait(false);
        }

        // The wait keeps observing the connection source, so its failure is not left unobserved.
        _ = wait.ContinueWith(
            static task => _ = task.Exception,
            CancellationToken.None,
            TaskContinuationOptions.OnlyOnFaulted,
            TaskScheduler.Default
        );
        var timeout = new TimeoutException(
            "WebSocket chat connection did not open within "
                + _connectTimeout.TotalSeconds.ToString("0.###", CultureInfo.InvariantCulture)
                + " seconds."
        );
        TerminateConnection(connection, timeout);
        throw timeout;
    }

    private async Task InitializeConnectionAsync(ConnectionState connection)
    {
        try
        {
            var parameters = await ResolveAsync(_params, CancellationToken.None)
                .ConfigureAwait(false);
            lock (_gate)
            {
                if (_connection != connection)
                {
                    return;
                }
            }

            var url = BuildUrl(parameters);
            var socket = WebSocketUtils.GetWebSocketConstructor(_webSocket)(url, _protocols, null);
            var messageTail = Task.CompletedTask;
            var tailGate = new object();

            // Message and close events are processed one at a time, in arrival order.
            void Enqueue(Func<Task> step)
            {
                lock (tailGate)
                {
                    messageTail = ChainAsync(messageTail, step);
                }
            }

            async Task ChainAsync(Task previous, Func<Task> step)
            {
                await previous.ConfigureAwait(false);
                try
                {
                    await step().ConfigureAwait(false);
                }
                catch (Exception error)
                {
                    TerminateConnection(connection, error);
                }
            }

            socket.OnMessage = data =>
                Enqueue(async () =>
                {
                    var text = await WebSocketUtils
                        .ReadWebSocketMessageTextAsync(data)
                        .ConfigureAwait(false);
                    await HandleResponseFrameAsync(connection, text).ConfigureAwait(false);
                });

            socket.OnError = _ =>
                TerminateConnection(
                    connection,
                    new System.IO.IOException("WebSocket chat network connection failed.")
                );

            socket.OnClose = closeEvent =>
                Enqueue(() =>
                {
                    lock (_gate)
                    {
                        if (_connection != connection)
                        {
                            return Task.CompletedTask;
                        }
                    }

                    var code = (closeEvent as WebSocketCloseEvent)?.Code;
                    var reason = (closeEvent as WebSocketCloseEvent)?.Reason;
                    var reasonText = string.IsNullOrEmpty(reason) ? string.Empty : ": " + reason;

                    TerminateConnection(
                        connection,
                        new System.IO.IOException(
                            "WebSocket chat network connection closed"
                                + (
                                    code is null
                                        ? string.Empty
                                        : " (code "
                                            + code.Value.ToString(CultureInfo.InvariantCulture)
                                            + reasonText
                                            + ")"
                                )
                                + "."
                        ),
                        false
                    );
                    return Task.CompletedTask;
                });

            // Installed last: opening completes the connection, so the other handlers must exist first.
            socket.OnOpen = _ =>
            {
                lock (_gate)
                {
                    if (_connection != connection)
                    {
                        return;
                    }
                }

                ResolveConnection(connection, socket);
            };

            // Publish the socket only after its handlers are installed, so no caller can send before OnMessage is set.
            bool stale;
            lock (_gate)
            {
                stale = _connection != connection;
                if (!stale)
                {
                    connection.Socket = socket;
                }
            }

            if (stale)
            {
                // Close() ran while the socket was created: nobody owns it.
                try
                {
                    socket.Close(1000, "Client closed transport");
                }
                catch (Exception)
                {
                    // The socket may already be closed.
                }

                return;
            }

            // A custom factory can return a socket that is already open and never raises OnOpen,
            // or one that failed before the handlers were installed.
            if (socket.ReadyState == WebSocketOpenState)
            {
                ResolveConnection(connection, socket);
            }
            else if (socket.ReadyState == 3)
            {
                TerminateConnection(
                    connection,
                    new System.IO.IOException("WebSocket chat network connection closed."),
                    false
                );
            }
        }
        catch (Exception error)
        {
            TerminateConnection(connection, error, false);
        }
    }

    private Uri BuildUrl(IReadOnlyDictionary<string, string>? parameters)
    {
        Uri url;
        try
        {
            url = WebSocketUtils.ToWebSocketUrl(new Uri(_url, UriKind.Absolute));
        }
        catch (Exception)
        {
            throw new InvalidOperationException(
                "Invalid WebSocket chat URL. Use an absolute URL outside the browser."
            );
        }

        if ((url.Scheme != "ws" && url.Scheme != "wss") || url.Host.Length == 0)
        {
            throw new InvalidOperationException(
                "Invalid WebSocket chat URL. Expected ws:// or wss://."
            );
        }

        if (url.Fragment.Length != 0)
        {
            throw new InvalidOperationException(
                "Invalid WebSocket chat URL. Fragments are not allowed."
            );
        }

        if (parameters is null || parameters.Count == 0)
        {
            return url;
        }

        // URLSearchParams.set semantics: replaces the first value of a name and drops the others.
        var pairs = SearchParams.Parse(url.Query);
        foreach (var parameter in parameters)
        {
            SearchParams.Set(pairs, parameter.Key, parameter.Value);
        }

        var builder = new UriBuilder(url) { Query = SearchParams.Serialize(pairs) };
        return builder.Uri;
    }

    private static async Task<IWebSocketLike> WaitForConnectionAsync(
        Task<IWebSocketLike> connection,
        AbortSignal? abortSignal
    )
    {
        if (abortSignal is null)
        {
            return await connection.ConfigureAwait(false);
        }

        ThrowIfAborted(abortSignal);

        var aborted = new TaskCompletionSource<IWebSocketLike>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        void OnAbort() => aborted.TrySetException(CreateAbortError(abortSignal));
        abortSignal.AddAbortHandler(OnAbort);
        try
        {
            var winner = await Task.WhenAny(connection, aborted.Task).ConfigureAwait(false);
            return await winner.ConfigureAwait(false);
        }
        finally
        {
            abortSignal.RemoveAbortHandler(OnAbort);
        }
    }

    private void ResolveConnection(ConnectionState connection, IWebSocketLike socket)
    {
        lock (_gate)
        {
            if (connection.Settled)
            {
                return;
            }

            connection.Settled = true;
        }

        connection.Source.TrySetResult(socket);
    }

    private void RejectConnection(ConnectionState connection, Exception error)
    {
        lock (_gate)
        {
            if (connection.Settled)
            {
                return;
            }

            connection.Settled = true;
        }

        connection.Source.TrySetException(error);
    }

    private void TerminateConnection(
        ConnectionState connection,
        Exception error,
        bool closeSocket = true
    )
    {
        ActiveRequest[] requests;
        lock (_gate)
        {
            if (_connection != connection)
            {
                return;
            }

            _connection = null;
            // The requests of this connection, taken with it: a replacement connection's requests are not touched.
            requests = _activeRequests.Values.ToArray();
        }

        RejectConnection(connection, error);
        FailRequests(requests, error);

        try
        {
            // A peer-initiated close still releases the .NET socket adapter.
            if (closeSocket)
            {
                connection.Socket?.Close(1011, "WebSocket chat transport error");
            }
            else
            {
                connection.Socket?.Close();
            }
        }
        catch (Exception)
        {
            // The socket may already be closed.
        }
    }

    private ActiveRequest CreateActiveRequest(
        string requestId,
        ActiveRequestKind kind,
        AbortSignal? abortSignal,
        TaskCompletionSource<IAsyncEnumerable<JsonObject>?>? responseSource,
        IDisposable? link = null
    )
    {
        var request = new ActiveRequest(requestId, kind, abortSignal, responseSource)
        {
            Link = link,
        };
        lock (_gate)
        {
            _activeRequests[requestId] = request;
        }

        if (abortSignal is not null)
        {
            void OnAbort() => AbortRequest(requestId, true);
            request.AbortListener = OnAbort;
            // Runs immediately when the signal is already aborted.
            abortSignal.AddAbortHandler(OnAbort);
        }

        return request;
    }

    // Reads the response stream of a request. The consumer stopping early cancels the request.
    private async IAsyncEnumerable<JsonObject> Read(
        ActiveRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        try
        {
            while (true)
            {
                var chunk = await request.Queue.ReadAsync(cancellationToken).ConfigureAwait(false);
                if (chunk is null)
                {
                    yield break;
                }

                yield return chunk;
            }
        }
        finally
        {
            AbortRequest(request.RequestId, false);
        }
    }

    private void AbortRequest(string requestId, bool closeStream)
    {
        ActiveRequest? request;
        lock (_gate)
        {
            if (!_activeRequests.TryGetValue(requestId, out request))
            {
                return;
            }
        }

        var error = CreateAbortError(request.AbortSignal);
        if (TrySettleResume(request))
        {
            request.ResponseSource?.TrySetException(error);
        }

        CleanupRequest(request);
        if (closeStream)
        {
            // An explicit AbortSignal ends the stream gracefully, as upstream does.
            // A caller's CancellationToken (a .NET-only route to the same signal) surfaces as cancellation.
            request.Queue.TryComplete(
                request.AbortSignal?.Reason is OperationCanceledException ? error : null
            );
        }

        IWebSocketLike? socket;
        lock (_gate)
        {
            socket = _connection?.Socket;
        }

        if (socket?.ReadyState == WebSocketOpenState)
        {
            // Aborting is best-effort once the local stream has been closed.
            _ = SendFrameAsync(socket, new WebSocketChatTransportAbortRequest(requestId), null)
                .ContinueWith(
                    static task => _ = task.Exception,
                    CancellationToken.None,
                    TaskContinuationOptions.OnlyOnFaulted
                        | TaskContinuationOptions.ExecuteSynchronously,
                    TaskScheduler.Default
                );
        }
    }

    // Marks the response of a resume request as settled. Returns true for the caller that settles it.
    private bool TrySettleResume(ActiveRequest request)
    {
        lock (_gate)
        {
            if (request.Kind != ActiveRequestKind.Resume || request.ResponseSettled)
            {
                return false;
            }

            request.ResponseSettled = true;
            return true;
        }
    }

    private void CleanupRequest(ActiveRequest request)
    {
        Action? listener;
        lock (_gate)
        {
            _activeRequests.Remove(request.RequestId);
            listener = request.AbortListener;
            request.AbortListener = null;
        }

        if (listener is not null)
        {
            request.AbortSignal?.RemoveAbortHandler(listener);
        }

        request.Link?.Dispose();
    }

    private void FailRequest(ActiveRequest request, Exception error)
    {
        lock (_gate)
        {
            if (!_activeRequests.ContainsKey(request.RequestId))
            {
                return;
            }
        }

        if (TrySettleResume(request))
        {
            request.ResponseSource?.TrySetException(error);
        }

        CleanupRequest(request);
        request.Queue.TryComplete(error);
    }

    private void FailRequests(ActiveRequest[] requests, Exception error)
    {
        foreach (var request in requests)
        {
            FailRequest(request, error);
        }
    }

    private void ResolveResumeStream(ActiveRequest request)
    {
        if (!TrySettleResume(request))
        {
            return;
        }

        request.ResponseSource?.TrySetResult(new RequestStream(this, request));
    }

    private async Task HandleResponseFrameAsync(ConnectionState connection, string text)
    {
        lock (_gate)
        {
            if (_connection != connection)
            {
                return;
            }
        }

        JsonElement frame;
        try
        {
            using var document = JsonStrings.ParseDocument(text);
            frame = document.RootElement.Clone();
        }
        catch (JsonException)
        {
            throw new InvalidOperationException("Invalid WebSocket chat response frame.");
        }

        if (
            frame.ValueKind != JsonValueKind.Object
            || !frame.TryGetProperty("type", out var typeElement)
            || typeElement.ValueKind != JsonValueKind.String
            || !frame.TryGetProperty("requestId", out var requestIdElement)
            || requestIdElement.ValueKind != JsonValueKind.String
        )
        {
            throw new InvalidOperationException("Invalid WebSocket chat response frame.");
        }

        var type = typeElement.GetStringValue()!;
        var requestId = requestIdElement.GetStringValue()!;

        ActiveRequest? request;
        lock (_gate)
        {
            _activeRequests.TryGetValue(requestId, out request);
        }

        if (request is null)
        {
            return;
        }

        switch (type)
        {
            case WebSocketChatTransportFrameType.Start:
                ResolveResumeStream(request);
                return;

            case WebSocketChatTransportFrameType.Chunk:
            {
                if (
                    !frame.TryGetProperty("sequence", out var sequenceElement)
                    || !WebSocketChatTransportJson.IsSequence(sequenceElement)
                )
                {
                    throw new InvalidOperationException("Invalid WebSocket chat chunk sequence.");
                }

                var sequence = sequenceElement.GetInt64();
                if (sequence <= request.LastSequence)
                {
                    return;
                }

                if (sequence != request.LastSequence + 1)
                {
                    throw new InvalidOperationException(
                        "Out-of-order WebSocket chat chunk sequence."
                    );
                }

                var chunkElement = frame.TryGetProperty("chunk", out var found) ? found : default;
                var chunk = await ValidateResponseChunkAsync(chunkElement).ConfigureAwait(false);

                // Validation is asynchronous, so the request may have been aborted or
                // canceled while it was in progress. Ignore the stale frame instead of
                // touching a closed queue and terminating the shared connection.
                lock (_gate)
                {
                    if (
                        !_activeRequests.TryGetValue(requestId, out var current)
                        || current != request
                    )
                    {
                        return;
                    }
                }

                ResolveResumeStream(request);
                if (!request.Queue.TryEnqueue(chunk))
                {
                    // The stream may already be closed or canceled.
                    return;
                }

                request.LastSequence = sequence;
                return;
            }

            case WebSocketChatTransportFrameType.End:
                ResolveResumeStream(request);
                CleanupRequest(request);
                request.Queue.TryComplete();
                return;

            case WebSocketChatTransportFrameType.NoActive:
                if (TrySettleResume(request))
                {
                    request.ResponseSource?.TrySetResult(null);
                }

                CleanupRequest(request);
                request.Queue.TryComplete();
                return;

            case WebSocketChatTransportFrameType.Error:
            {
                string? errorText = null;
                if (frame.TryGetProperty("errorText", out var errorTextElement))
                {
                    if (errorTextElement.ValueKind != JsonValueKind.String)
                    {
                        throw new InvalidOperationException(
                            "Invalid WebSocket chat error response."
                        );
                    }

                    errorText = errorTextElement.GetStringValue();
                }

                FailRequest(
                    request,
                    new InvalidOperationException(
                        errorText ?? "WebSocket chat server returned an error."
                    )
                );
                return;
            }

            default:
                throw new InvalidOperationException(
                    "Unknown WebSocket chat response type: " + type + "."
                );
        }
    }

    private Task SendFrameAsync(
        IWebSocketLike socket,
        WebSocketChatTransportRequest frame,
        AbortSignal? abortSignal
    )
    {
        Task send;
        lock (_gate)
        {
            var previous = _sendQueue;
            send = RunSendAsync(previous, socket, frame, abortSignal);

            // A canceled send returns early, but the tail stays pending until the send before it
            // settles too, so a later send cannot pass an earlier one on the same socket.
            _sendQueue = Task.WhenAll(previous, SwallowAsync(send));
        }

        return send;
    }

    private static async Task SwallowAsync(Task task)
    {
        try
        {
            await task.ConfigureAwait(false);
        }
        catch (Exception)
        {
            // The caller of the send observes the failure.
        }
    }

    private async Task RunSendAsync(
        Task previous,
        IWebSocketLike socket,
        WebSocketChatTransportRequest frame,
        AbortSignal? abortSignal
    )
    {
        using var cancellation = new CancellationTokenSource();
        void Cancel()
        {
            try
            {
                cancellation.Cancel();
            }
            catch (ObjectDisposedException)
            {
                // The wait already ended.
            }
        }

        abortSignal?.AddAbortHandler(Cancel);
        // 0 while waiting, 1 when the timer won, 2 when the drain finished first.
        var drainState = 0;
        using var timer =
            _drainTimeout == Timeout.InfiniteTimeSpan
                ? null
                : new Timer(
                    _ =>
                    {
                        if (Interlocked.CompareExchange(ref drainState, 1, 0) == 0)
                        {
                            Cancel();
                        }
                    },
                    null,
                    _drainTimeout,
                    Timeout.InfiniteTimeSpan
                );
        try
        {
            // A canceled queued send stops waiting for the send before it.
            if (!previous.IsCompleted)
            {
                var aborted = new TaskCompletionSource<bool>(
                    TaskCreationOptions.RunContinuationsAsynchronously
                );
                using var registration = cancellation.Token.Register(() =>
                    aborted.TrySetResult(true)
                );
                if (await Task.WhenAny(previous, aborted.Task).ConfigureAwait(false) != previous)
                {
                    ThrowIfAborted(abortSignal);
                }
            }

            await previous.ConfigureAwait(false);
            await WebSocketUtils
                .WaitForWebSocketBufferDrainAsync(socket, cancellationToken: cancellation.Token)
                .ConfigureAwait(false);
        }
        finally
        {
            abortSignal?.RemoveAbortHandler(Cancel);
        }

        ThrowIfAborted(abortSignal);

        // The drain wait returns, rather than throws, when its token is cancelled.
        if (Interlocked.CompareExchange(ref drainState, 2, 0) == 1)
        {
            var drainError = new TimeoutException(
                "WebSocket send buffer did not drain within "
                    + _drainTimeout.TotalSeconds.ToString("0.###", CultureInfo.InvariantCulture)
                    + " seconds."
            );
            ConnectionState? stalled;
            lock (_gate)
            {
                stalled = _connection?.Socket == socket ? _connection : null;
            }

            // A stalled socket is dropped, so the next request opens a new connection.
            if (stalled is not null)
            {
                TerminateConnection(stalled, drainError);
            }

            throw drainError;
        }

        bool isCurrent;
        lock (_gate)
        {
            isCurrent = _connection?.Socket == socket;
        }

        if (!isCurrent || socket.ReadyState != WebSocketOpenState)
        {
            throw new System.IO.IOException("WebSocket chat network connection is not open.");
        }

        socket.Send(frame.ToJson().ToJsonString());
    }

    // Disposing the enumerator before its first MoveNextAsync never runs the finally of Read:
    // abort the request here so the server gets an abort frame and the request is unregistered.
    private sealed class RequestStream(WebSocketChatTransport owner, ActiveRequest request)
        : IAsyncEnumerable<JsonObject>
    {
        public IAsyncEnumerator<JsonObject> GetAsyncEnumerator(
            CancellationToken cancellationToken = default
        ) =>
            new Enumerator(
                owner,
                request,
                owner.Read(request, cancellationToken).GetAsyncEnumerator(cancellationToken)
            );

        private sealed class Enumerator(
            WebSocketChatTransport owner,
            ActiveRequest request,
            IAsyncEnumerator<JsonObject> inner
        ) : IAsyncEnumerator<JsonObject>
        {
            private bool _started;

            public JsonObject Current => inner.Current;

            public ValueTask<bool> MoveNextAsync()
            {
                _started = true;
                return inner.MoveNextAsync();
            }

            public async ValueTask DisposeAsync()
            {
                try
                {
                    await inner.DisposeAsync().ConfigureAwait(false);
                }
                finally
                {
                    if (!_started)
                    {
                        owner.AbortRequest(request.RequestId, false);
                    }
                }
            }
        }
    }

    private enum ActiveRequestKind
    {
        Send,
        Resume,
    }

    private sealed class ConnectionState
    {
        public ConnectionState()
        {
            Source = new TaskCompletionSource<IWebSocketLike>(
                TaskCreationOptions.RunContinuationsAsynchronously
            );
            // Nobody may wait for the connection when it fails: observe the failure.
            _ = Source.Task.ContinueWith(
                static task => _ = task.Exception,
                CancellationToken.None,
                TaskContinuationOptions.OnlyOnFaulted
                    | TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default
            );
        }

        public TaskCompletionSource<IWebSocketLike> Source { get; }

        public IWebSocketLike? Socket { get; set; }

        public bool Settled { get; set; }
    }

    private sealed class ActiveRequest(
        string requestId,
        ActiveRequestKind kind,
        AbortSignal? abortSignal,
        TaskCompletionSource<IAsyncEnumerable<JsonObject>?>? responseSource
    )
    {
        public string RequestId { get; } = requestId;

        public ActiveRequestKind Kind { get; } = kind;

        public long LastSequence { get; set; } = -1;

        public ChunkQueue Queue { get; } = new();

        public bool ResponseSettled { get; set; }

        public TaskCompletionSource<IAsyncEnumerable<JsonObject>?>? ResponseSource { get; } =
            responseSource;

        public AbortSignal? AbortSignal { get; } = abortSignal;

        public Action? AbortListener { get; set; }

        public IDisposable? Link { get; set; }
    }

    // Maps the ReadableStream of a request: chunks that were queued before it closes are still delivered, an error discards them.
    private sealed class ChunkQueue
    {
        private readonly object _lock = new();
        private readonly Queue<JsonObject> _items = new();
        private TaskCompletionSource<bool>? _waiter;
        private bool _completed;
        private Exception? _error;

        public bool TryEnqueue(JsonObject chunk)
        {
            TaskCompletionSource<bool>? waiter;
            lock (_lock)
            {
                if (_completed)
                {
                    return false;
                }

                _items.Enqueue(chunk);
                waiter = _waiter;
                _waiter = null;
            }

            waiter?.TrySetResult(true);
            return true;
        }

        public bool TryComplete(Exception? error = null)
        {
            TaskCompletionSource<bool>? waiter;
            lock (_lock)
            {
                if (_completed)
                {
                    return false;
                }

                _completed = true;
                _error = error;
                if (error is not null)
                {
                    _items.Clear();
                }

                waiter = _waiter;
                _waiter = null;
            }

            waiter?.TrySetResult(true);
            return true;
        }

        // Returns null when the stream is done.
        public async Task<JsonObject?> ReadAsync(CancellationToken cancellationToken)
        {
            while (true)
            {
                TaskCompletionSource<bool> waiter;
                lock (_lock)
                {
                    if (_items.Count > 0)
                    {
                        return _items.Dequeue();
                    }

                    if (_completed)
                    {
                        if (_error is null)
                        {
                            return null;
                        }

                        // Surfaces the original exception, as controller.error(error) does.
                        System
                            .Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(_error)
                            .Throw();
                        return null;
                    }

                    waiter = _waiter ??= new TaskCompletionSource<bool>(
                        TaskCreationOptions.RunContinuationsAsynchronously
                    );
                }

                using var registration = cancellationToken.Register(
                    static state => ((TaskCompletionSource<bool>)state!).TrySetCanceled(),
                    waiter
                );
                await waiter.Task.ConfigureAwait(false);
            }
        }
    }

    // Maps URLSearchParams: the pairs of a query, with set and serialize.
    private static class SearchParams
    {
        public static List<KeyValuePair<string, string>> Parse(string query)
        {
            var pairs = new List<KeyValuePair<string, string>>();
            var text = query.StartsWith("?", StringComparison.Ordinal) ? query.Substring(1) : query;
            foreach (var part in text.Split(['&'], StringSplitOptions.RemoveEmptyEntries))
            {
                var index = part.IndexOf('=');
                var name = index < 0 ? part : part.Substring(0, index);
                var value = index < 0 ? string.Empty : part.Substring(index + 1);
                pairs.Add(new KeyValuePair<string, string>(Decode(name), Decode(value)));
            }

            return pairs;
        }

        public static void Set(List<KeyValuePair<string, string>> pairs, string name, string value)
        {
            var index = pairs.FindIndex(pair => pair.Key == name);
            if (index < 0)
            {
                pairs.Add(new KeyValuePair<string, string>(name, value));
                return;
            }

            pairs[index] = new KeyValuePair<string, string>(name, value);
            for (var i = pairs.Count - 1; i > index; i--)
            {
                if (pairs[i].Key == name)
                {
                    pairs.RemoveAt(i);
                }
            }
        }

        public static string Serialize(List<KeyValuePair<string, string>> pairs) =>
            string.Join("&", pairs.Select(pair => Encode(pair.Key) + "=" + Encode(pair.Value)));

        private static string Decode(string value) =>
            Uri.UnescapeDataString(value.Replace('+', ' '));

        // application/x-www-form-urlencoded: everything but * - . _ and alphanumerics is percent-encoded.
        private static string Encode(string value)
        {
            var builder = new StringBuilder();
            foreach (var @byte in Encoding.UTF8.GetBytes(value))
            {
                var c = (char)@byte;
                if (@byte < 0x80 && (char.IsLetterOrDigit(c) || "*-._".IndexOf(c) >= 0))
                {
                    builder.Append(c);
                }
                else if (c == ' ')
                {
                    builder.Append('+');
                }
                else
                {
                    builder.Append('%').Append(@byte.ToString("X2", CultureInfo.InvariantCulture));
                }
            }

            return builder.ToString();
        }
    }
}
