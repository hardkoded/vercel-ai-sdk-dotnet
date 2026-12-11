// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Mcp;

/// <summary>
/// MCP over Streamable HTTP. <see cref="SendAsync"/> posts JSON-RPC messages and accepts a JSON body or an SSE stream.
/// Unless the negotiated protocol is the stateless one, the transport also keeps the <c>mcp-session-id</c> of the server and
/// opens an inbound <c>GET</c> event stream for server messages. Maps to upstream's <c>HttpMCPTransport</c>.
/// </summary>
public sealed class HttpMcpTransport
    : IMcpProtocolVersionDiscoveryTransport,
        IMcpToolParameterHeadersTransport,
        IMcpRequestIdTransport,
        IMcpLifecycleTransport,
        IMcpServerRequestTransport,
        IDisposable
{
    private static readonly HashSet<string> NameParamMethods = new HashSet<string>(
        StringComparer.Ordinal
    )
    {
        "tools/call",
        "prompts/get",
        "events/subscribe",
        "events/unsubscribe",
        "events/poll",
        "events/stream",
    };

    private readonly HttpClient _httpClient;
    private readonly Uri _url;
    private readonly IReadOnlyDictionary<string, string>? _headers;
    private readonly McpRedirectMode _redirect;
    private readonly OAuthRecovery? _oauth;
    private readonly Action<string?>? _onSessionIdChange;
    private readonly Action<string>? _onSessionExpired;
    private readonly bool _terminateSessionOnClose;
    private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();
    private readonly ConcurrentDictionary<int, TaskCompletionSource<JsonElement>> _pending =
        new ConcurrentDictionary<int, TaskCompletionSource<JsonElement>>();
    private readonly object _inboundGate = new object();
    private readonly object _sessionGate = new object();
    private string? _sessionId;
    private CancellationTokenSource? _inbound;
    private string? _lastInboundEventId;
    private int _inboundReconnectAttempts;
    private int _started;
    private int _id;

    internal Uri Endpoint => _url;

    /// <summary>Creates a transport that posts to <paramref name="endpoint"/>.</summary>
    /// <param name="httpClient">Client that sends the requests.</param>
    /// <param name="endpoint">MCP endpoint.</param>
    /// <param name="authProvider">
    /// OAuth provider. When it is set, requests carry its access token, and a <c>401</c> response starts the OAuth flow once and
    /// retries the request. A flow that ends in a redirect throws <see cref="UnauthorizedError"/>.
    /// </param>
    /// <param name="headers">Extra request headers, sent with every request.</param>
    /// <param name="redirect">How to treat an HTTP redirect. Default <see cref="McpRedirectMode.Error"/>.</param>
    /// <param name="initialSessionId">Session id to resume. It is not sent with <c>initialize</c>.</param>
    /// <param name="initialProtocolVersion">Protocol version to announce until <see cref="SetProtocolVersion"/> is called.</param>
    /// <param name="onSessionIdChange">Called with the new session id, or null when the session was cleared.</param>
    /// <param name="onSessionExpired">Called with the session id the server no longer knows (HTTP 404).</param>
    /// <param name="terminateSessionOnClose">Whether <see cref="CloseAsync"/> sends a <c>DELETE</c> to end the session. Default true.</param>
    public HttpMcpTransport(
        HttpClient httpClient,
        Uri endpoint,
        IOAuthClientProvider? authProvider = null,
        IReadOnlyDictionary<string, string>? headers = null,
        McpRedirectMode redirect = McpRedirectMode.Error,
        string? initialSessionId = null,
        string? initialProtocolVersion = null,
        Action<string?>? onSessionIdChange = null,
        Action<string>? onSessionExpired = null,
        bool terminateSessionOnClose = true
    )
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _url = endpoint ?? throw new ArgumentNullException(nameof(endpoint));
        _headers = headers;
        _redirect = redirect;
        _oauth = authProvider == null ? null : new OAuthRecovery(_httpClient, _url, authProvider);
        _sessionId = initialSessionId;
        ProtocolVersion = initialProtocolVersion ?? McpClient.LatestLegacyProtocolVersion;
        _onSessionIdChange = onSessionIdChange;
        _onSessionExpired = onSessionExpired;
        _terminateSessionOnClose = terminateSessionOnClose;
    }

    /// <summary>Called when the transport closes after <see cref="CloseAsync"/>. Maps to <c>onclose</c>.</summary>
    public Action? OnClose { get; set; }

    /// <summary>Called with each transport error, such as a failed inbound stream or an unparsable message. Maps to <c>onerror</c>.</summary>
    public Action<Exception>? OnError { get; set; }

    /// <summary>Called with each JSON-RPC message the server sends. Maps to <c>onmessage</c>.</summary>
    public Action<JsonElement>? OnMessage { get; set; }

    /// <inheritdoc />
    public bool SupportsProtocolVersionDiscovery => true;

    /// <inheritdoc />
    public bool WaitsForProtocolVersionDiscovery => true;

    /// <inheritdoc />
    public string? ProtocolVersion { get; set; }

    private bool IsModernProtocol =>
        (ProtocolVersion ?? McpClient.LatestProtocolVersion) == McpClient.LatestProtocolVersion;

    /// <inheritdoc />
    public void SetProtocolVersion(string version)
    {
        var wasModern = IsModernProtocol;
        ProtocolVersion = version;
        if (Volatile.Read(ref _started) == 0)
        {
            return;
        }

        if (IsModernProtocol)
        {
            CloseInboundSse();
            return;
        }

        // `StartAsync` already opened the stream for a legacy protocol, and a 202 response reopens it. Only a switch from
        // the stateless protocol, which closed it, needs a new one. Upstream also reopens when a 405 left no stream, which
        // issues a second `GET` that races the first request.
        if (wasModern)
        {
            StartInboundSse();
        }
    }

    /// <summary>
    /// Marks the transport as started. When the protocol is not the stateless one, it also opens the inbound <c>GET</c> event stream
    /// in the background. Maps to <c>start()</c>.
    /// </summary>
    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        if (Interlocked.Exchange(ref _started, 1) != 0)
        {
            throw new MCPClientError(
                "MCP HTTP Transport Error: Transport already started. Note: client.connect() calls start() automatically."
            );
        }

        if (ProtocolVersion != null && ProtocolVersion != McpClient.LatestProtocolVersion)
        {
            StartInboundSse();
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Closes the inbound stream and, when the server gave a session id, ends the session with a <c>DELETE</c> request. Maps to <c>close()</c>.
    /// </summary>
    /// <param name="cancellationToken">Cancels the session cleanup.</param>
    public async Task CloseAsync(CancellationToken cancellationToken = default)
    {
        var wasStarted = Volatile.Read(ref _started) != 0;
        CloseInboundSse();
        try
        {
            _lifetime.Cancel();
        }
        catch (ObjectDisposedException) { }

        FailPending(new MCPClientError("MCP HTTP Transport Error: Connection closed"));
        try
        {
            var sessionId = _sessionId;
            if (!IsModernProtocol && sessionId != null && _terminateSessionOnClose && wasStarted)
            {
                cancellationToken.ThrowIfCancellationRequested();
                using var request = new HttpRequestMessage(HttpMethod.Delete, _url);
                await AddCommonHeadersAsync(request, null, includeSessionId: true)
                    .ConfigureAwait(false);
                cancellationToken.ThrowIfCancellationRequested();
                using var response = await _httpClient
                    .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                    .ConfigureAwait(false);
                // A rejected redirect is ignored like any other cleanup failure, but the request is checked like the others.
                ThrowIfRedirected(response, _url);
            }
        }
        catch (Exception)
        {
            // Session cleanup is best effort, like upstream's `.catch(() => undefined)`.
        }

        OnClose?.Invoke();
    }

    /// <summary>Stops the transport without sending a <c>DELETE</c> request.</summary>
    public void Dispose()
    {
        CloseInboundSse();
        try
        {
            _lifetime.Cancel();
        }
        catch (ObjectDisposedException) { }

        FailPending(new MCPClientError("MCP HTTP Transport Error: Connection closed"));
        _lifetime.Dispose();
    }

    /// <summary>
    /// Posts one JSON-RPC message. The response, if any, reaches <see cref="OnMessage"/> and the pending call.
    /// A JSON-RPC error answering the request is thrown here and not reported to <see cref="OnError"/>. Maps to <c>send()</c>.
    /// </summary>
    public Task SendAsync(JsonElement message, CancellationToken cancellationToken = default) =>
        SendCoreAsync(message, new SendState(), cancellationToken);

    private async Task SendCoreAsync(
        JsonElement message,
        SendState state,
        CancellationToken cancellationToken
    )
    {
        cancellationToken.ThrowIfCancellationRequested();
        var jsonRpcError = await AttemptAsync(message, state, triedAuth: false, cancellationToken)
            .ConfigureAwait(false);
        if (jsonRpcError != null)
        {
            // Thrown outside the try/catch of AttemptAsync so it is not reported as an uncaught transport error.
            throw jsonRpcError;
        }
    }

    /// <inheritdoc />
    public bool SupportsMcpToolParameterHeaders => true;

    /// <inheritdoc />
    public bool SendsCancellationNotification => false;

    /// <summary>
    /// True on the modern protocol, where aborting the request closes the HTTP response and drops any response resolved afterwards.
    /// Maps to <c>dropsAbortedResponses</c>.
    /// </summary>
    public bool DropsAbortedResponses => IsModernProtocol;

    /// <inheritdoc />
    public Task<JsonElement> CallAsync(
        string method,
        JsonElement parameters,
        CancellationToken cancellationToken
    ) => CallCoreAsync(method, parameters, headers: null, cancellationToken);

    /// <inheritdoc />
    public Task<JsonElement> CallAsync(
        string method,
        JsonElement parameters,
        Action<int> onRequestId,
        CancellationToken cancellationToken
    ) => CallCoreAsync(method, parameters, headers: null, cancellationToken, onRequestId);

    /// <inheritdoc />
    public int ReserveRequestId() => Interlocked.Increment(ref _id);

    /// <inheritdoc />
    public Task<JsonElement> CallAsync(
        string method,
        JsonElement parameters,
        IReadOnlyDictionary<string, string>? headers,
        int requestId,
        CancellationToken cancellationToken
    ) => CallCoreAsync(method, parameters, headers, cancellationToken, requestId: requestId);

    /// <inheritdoc />
    public Task<JsonElement> CallWithHeadersAsync(
        string method,
        JsonElement parameters,
        IReadOnlyDictionary<string, string>? headers,
        CancellationToken cancellationToken
    ) => CallCoreAsync(method, parameters, headers, cancellationToken);

    private async Task<JsonElement> CallCoreAsync(
        string method,
        JsonElement parameters,
        IReadOnlyDictionary<string, string>? headers,
        CancellationToken cancellationToken,
        Action<int>? onRequestId = null,
        int? requestId = null
    )
    {
        var id = requestId ?? ReserveRequestId();
        onRequestId?.Invoke(id);
        var completion = new TaskCompletionSource<JsonElement>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        _pending[id] = completion;
        try
        {
            var request = new JsonObject
            {
                ["jsonrpc"] = "2.0",
                ["id"] = id,
                ["method"] = method,
                ["params"] = JsonNode.Parse(parameters.GetRawText()),
            };
            using var document = JsonDocument.Parse(request.ToJsonString());
            var state = new SendState { ToolParameterHeaders = headers };
            await SendCoreAsync(document.RootElement, state, cancellationToken)
                .ConfigureAwait(false);
            if (!state.AwaitsStream && !completion.Task.IsCompleted)
            {
                throw new MCPClientError(
                    "MCP HTTP Transport Error: The response did not answer request " + id,
                    url: _url.ToString()
                );
            }

            using (cancellationToken.Register(() => completion.TrySetCanceled(cancellationToken)))
            {
                return await completion.Task.ConfigureAwait(false);
            }
        }
        finally
        {
            _pending.TryRemove(id, out _);
        }
    }

    /// <inheritdoc />
    public async Task NotifyAsync(
        string method,
        JsonElement parameters,
        CancellationToken cancellationToken
    )
    {
        var notification = new JsonObject
        {
            ["jsonrpc"] = "2.0",
            ["method"] = method,
            ["params"] = JsonNode.Parse(parameters.GetRawText()),
        };
        using var document = JsonDocument.Parse(notification.ToJsonString());
        await SendAsync(document.RootElement, cancellationToken).ConfigureAwait(false);
    }

    private async Task<MCPClientError?> AttemptAsync(
        JsonElement message,
        SendState state,
        bool triedAuth,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var isRequest = message.TryGetProperty("id", out _);
            var method = message.TryGetProperty("method", out var methodElement)
                ? methodElement.GetString()
                : null;
            var isInitializeRequest = method == "initialize";
            var sessionIdForRequest = isInitializeRequest ? null : _sessionId;

            var linked = CancellationTokenSource.CreateLinkedTokenSource(
                _lifetime.Token,
                cancellationToken
            );
            var ownsLinked = true;
            HttpResponseMessage? response = null;
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, _url)
                {
                    Content = new StringContent(message.GetRawText(), Encoding.UTF8),
                };
                // Upstream sends exactly `application/json`, with no charset.
                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                await AddCommonHeadersAsync(
                        request,
                        "application/json, text/event-stream",
                        includeSessionId: !isInitializeRequest
                    )
                    .ConfigureAwait(false);
                if (IsModernProtocol && isRequest && method != null)
                {
                    AddStandardRequestHeaders(request, method, message);
                }

                if (state.ToolParameterHeaders is { } toolParameterHeaders)
                {
                    foreach (var header in toolParameterHeaders)
                    {
                        request.Headers.Remove(header.Key);
                        request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                    }
                }

                response = await _httpClient
                    .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, linked.Token)
                    .ConfigureAwait(false);
                ThrowIfRedirected(response, _url);
                ApplySessionIdFromResponse(response);

                if (response.StatusCode == HttpStatusCode.Unauthorized && _oauth != null)
                {
                    if (triedAuth)
                    {
                        // A second 401 falls through to the HTTP error below, like upstream's `!triedAuth` guard.
                    }
                    else
                    {
                        var challenge = OAuth.ExtractWWWAuthenticateParams(response);
                        response.Dispose();
                        response = null;
                        // The outer catch reports a failed flow to OnError once.
                        if (
                            await _oauth
                                .AuthorizeOnceAsync(challenge, linked.Token)
                                .ConfigureAwait(false) != AuthResult.Authorized
                        )
                        {
                            throw new UnauthorizedError();
                        }

                        return await AttemptAsync(
                                message,
                                state,
                                triedAuth: true,
                                cancellationToken
                            )
                            .ConfigureAwait(false);
                    }
                }

                // The server accepted the message (for example `initialized`), so (re)start the inbound stream.
                if (response.StatusCode == HttpStatusCode.Accepted)
                {
                    // Only a started legacy transport has a stream a reply could still arrive on.
                    var canReceiveInbound = !IsModernProtocol && Volatile.Read(ref _started) != 0;
                    state.AwaitsStream = canReceiveInbound;
                    if (canReceiveInbound)
                    {
                        StartInboundSse();
                    }

                    return null;
                }

                if (!response.IsSuccessStatusCode)
                {
                    var text = await ReadBodyOrNullAsync(response, linked.Token)
                        .ConfigureAwait(false);
                    if (isRequest && text != null && TryParseJsonRpcError(text, out var rpcError))
                    {
                        using (rpcError)
                        {
                            return StdioMcpTransport.CreateError(
                                rpcError.RootElement,
                                (int)response.StatusCode,
                                _url.AbsoluteUri,
                                text
                            );
                        }
                    }

                    var errorMessage =
                        "MCP HTTP Transport Error: POSTing to endpoint (HTTP "
                        + (int)response.StatusCode
                        + "): "
                        + text;
                    if (response.StatusCode == HttpStatusCode.NotFound)
                    {
                        if (!IsModernProtocol && sessionIdForRequest != null)
                        {
                            ExpireSessionId(sessionIdForRequest);
                            errorMessage +=
                                ". The MCP session expired. Create a new client without `initialSessionId` to start a fresh session";
                        }
                        else if (!IsModernProtocol)
                        {
                            errorMessage +=
                                ". This server does not support HTTP transport. Try using `sse` transport instead";
                        }
                    }

                    var error = new MCPClientError(
                        errorMessage,
                        statusCode: (int)response.StatusCode,
                        url: _url.ToString(),
                        responseBody: text
                    );
                    OnError?.Invoke(error);
                    throw error;
                }

                // Notifications do not expect a JSON-RPC response. Some servers answer 200 with an acknowledgment instead of 202.
                if (!isRequest)
                {
                    return null;
                }

                var contentType = response.Content.Headers.ContentType?.ToString() ?? string.Empty;
                if (
                    contentType.IndexOf("application/json", StringComparison.OrdinalIgnoreCase) >= 0
                )
                {
                    var body = await CancellableReads
                        .ReadAsStringAsync(response.Content, linked.Token)
                        .ConfigureAwait(false);
                    // A response resolved after the request was aborted is dropped.
                    cancellationToken.ThrowIfCancellationRequested();
                    foreach (var jsonRpcMessage in ParseMessages(body))
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        DispatchMessage(jsonRpcMessage);
                    }

                    return null;
                }

                if (
                    contentType.IndexOf("text/event-stream", StringComparison.OrdinalIgnoreCase)
                    >= 0
                )
                {
                    var requestId = message.GetProperty("id").Clone();
                    state.AwaitsStream = true;
                    // The background reader owns the response and the linked token source from here on.
                    var streamResponse = response;
                    var streamLinked = linked;
                    response = null;
                    ownsLinked = false;
                    _ = Task.Run(
                        () => ProcessPostStreamAsync(streamResponse, streamLinked, requestId),
                        CancellationToken.None
                    );
                    return null;
                }

                var unexpected = new MCPClientError(
                    "MCP HTTP Transport Error: Unexpected content type: " + contentType,
                    statusCode: (int)response.StatusCode,
                    url: _url.ToString()
                );
                OnError?.Invoke(unexpected);
                throw unexpected;
            }
            finally
            {
                response?.Dispose();
                if (ownsLinked)
                {
                    linked.Dispose();
                }
            }
        }
        catch (Exception error)
        {
            if (!cancellationToken.IsCancellationRequested && !(error is MCPClientError))
            {
                OnError?.Invoke(error);
            }

            throw;
        }
    }

    private async Task ProcessPostStreamAsync(
        HttpResponseMessage response,
        CancellationTokenSource linked,
        JsonElement requestId
    )
    {
        var receivedResponse = false;
        try
        {
            using (response)
            using (var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
            {
                await ReadEventsAsync(stream, linked.Token, (eventName, data, eventId) =>
                    {
                        if (!IsMessageEvent(eventName) || linked.IsCancellationRequested)
                        {
                            return;
                        }

                        JsonElement jsonRpcMessage;
                        try
                        {
                            jsonRpcMessage = JsonRpcMessages.Parse(data);
                        }
                        catch (Exception error) when (!(error is OperationCanceledException))
                        {
                            OnError?.Invoke(
                                new MCPClientError(
                                    "MCP HTTP Transport Error: Failed to parse message",
                                    cause: error
                                )
                            );
                            return;
                        }

                        var isReply =
                            (
                                jsonRpcMessage.TryGetProperty("result", out _)
                                || jsonRpcMessage.TryGetProperty("error", out _)
                            )
                            && jsonRpcMessage.TryGetProperty("id", out var id)
                            && id.GetRawText() == requestId.GetRawText();
                        DispatchMessage(jsonRpcMessage);
                        if (isReply)
                        {
                            receivedResponse = true;
                            // The reply ends the request. Release the response even if the server keeps the stream open.
                            linked.Cancel();
                        }
                    })
                    .ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException) when (linked.IsCancellationRequested) { }
        catch (Exception error)
        {
            ReportError(error);
        }
        finally
        {
            if (!receivedResponse && !linked.IsCancellationRequested)
            {
                var id = requestId.GetRawText();
                using var document = JsonDocument.Parse(
                    "{\"jsonrpc\":\"2.0\",\"id\":"
                        + id
                        + ",\"error\":{\"code\":-32000,\"message\":"
                        + JsonSerializer.Serialize(
                            "MCP HTTP Transport Error: SSE stream ended before the response for request "
                                + id
                        )
                        + "}}"
                );
                DispatchMessage(document.RootElement.Clone());
            }

            linked.Dispose();
        }
    }

    private void DispatchMessage(JsonElement message)
    {
        // Settle the pending call first: a throwing callback must not leave it without its response.
        try
        {
            CompletePending(message);
        }
        finally
        {
            try
            {
                OnMessage?.Invoke(message);
            }
            catch (Exception error)
            {
                ReportError(error);
            }
        }
    }

    private void ReportError(Exception error)
    {
        try
        {
            OnError?.Invoke(error);
        }
        catch (Exception)
        {
            // An observer that throws must not break the transport.
        }
    }

    private void CompletePending(JsonElement message)
    {
        if (
            !message.TryGetProperty("method", out _)
            && message.TryGetProperty("id", out var id)
            && id.ValueKind == JsonValueKind.Number
            && id.TryGetInt32(out var number)
            && _pending.TryGetValue(number, out var completion)
        )
        {
            try
            {
                completion.TrySetResult(StdioMcpTransport.Unwrap(message));
            }
            catch (MCPClientError error)
            {
                completion.TrySetException(error);
            }
        }
    }

    private void FailPending(Exception error)
    {
        foreach (var entry in _pending)
        {
            entry.Value.TrySetException(error);
        }
    }

    private static IEnumerable<JsonElement> ParseMessages(string body)
    {
        using var document = JsonDocument.Parse(body);
        var root = document.RootElement;
        if (root.ValueKind == JsonValueKind.Array)
        {
            var messages = new List<JsonElement>();
            foreach (var item in root.EnumerateArray())
            {
                messages.Add(JsonRpcMessages.Parse(item.GetRawText()));
            }

            return messages;
        }

        return [JsonRpcMessages.Parse(root.GetRawText())];
    }

    private static bool IsMessageEvent(string? eventName) =>
        eventName is null || eventName == "message";

    private static bool TryParseJsonRpcError(string body, out JsonDocument document)
    {
        try
        {
            document = JsonDocument.Parse(body);
        }
        catch (JsonException)
        {
            document = null!;
            return false;
        }

        if (
            document.RootElement.ValueKind == JsonValueKind.Object
            && document.RootElement.TryGetProperty("error", out _)
        )
        {
            return true;
        }

        document.Dispose();
        return false;
    }

    private static async Task<string?> ReadBodyOrNullAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken
    )
    {
        try
        {
            return await CancellableReads
                .ReadAsStringAsync(response.Content, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception error) when (!(error is OperationCanceledException))
        {
            return null;
        }
    }

    private static string FieldValue(string line, int prefixLength)
    {
        return line.Length > prefixLength && line[prefixLength] == ' '
            ? line.Substring(prefixLength + 1)
            : line.Substring(prefixLength);
    }

    /// <summary>Reads SSE events until the stream ends. A trailing event without a blank line is dropped, like the SSE spec says.</summary>
    private static async Task ReadEventsAsync(
        Stream stream,
        CancellationToken cancellationToken,
        Action<string?, string, string?> onEvent
    )
    {
        using var reader = new StreamReader(
            stream,
            Encoding.UTF8,
            detectEncodingFromByteOrderMarks: true,
            bufferSize: 1024,
            leaveOpen: true
        );
        string? eventName = null;
        string? eventId = null;
        var data = new StringBuilder();
        var hasData = false;
        while (true)
        {
            var line = await CancellableReads
                .ReadLineAsync(reader, cancellationToken)
                .ConfigureAwait(false);
            if (line is null)
            {
                return;
            }

            if (line.Length == 0)
            {
                if (hasData)
                {
                    onEvent(eventName, data.ToString(), eventId);
                }

                eventName = null;
                data.Clear();
                hasData = false;
            }
            else if (line.StartsWith("event:", StringComparison.Ordinal))
            {
                eventName = FieldValue(line, 6);
            }
            else if (line.StartsWith("id:", StringComparison.Ordinal))
            {
                eventId = FieldValue(line, 3);
            }
            else if (line.StartsWith("data:", StringComparison.Ordinal))
            {
                if (hasData)
                {
                    data.Append('\n');
                }

                data.Append(FieldValue(line, 5));
                hasData = true;
            }
        }
    }

    private async Task AddCommonHeadersAsync(
        HttpRequestMessage request,
        string? accept,
        bool includeSessionId
    )
    {
        if (_headers != null)
        {
            foreach (var header in _headers)
            {
                request.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }

        if (accept != null)
        {
            request.Headers.Remove("Accept");
            request.Headers.TryAddWithoutValidation("Accept", accept);
        }

        request.Headers.Remove("mcp-protocol-version");
        request.Headers.TryAddWithoutValidation(
            "mcp-protocol-version",
            ProtocolVersion ?? McpClient.LatestLegacyProtocolVersion
        );
        var sessionId = _sessionId;
        if (!IsModernProtocol && includeSessionId && sessionId != null)
        {
            request.Headers.Remove("mcp-session-id");
            request.Headers.TryAddWithoutValidation("mcp-session-id", sessionId);
        }

        request.Headers.TryAddWithoutValidation(
            "user-agent",
            ProviderValues.WithUserAgentSuffix(
                null,
                "ai-sdk/" + AiSdkVersion.Version,
                ProviderValues.GetRuntimeEnvironmentUserAgent()
            )["user-agent"]
        );
        if (_oauth != null)
        {
            await _oauth.ApplyAuthorizationAsync(request).ConfigureAwait(false);
        }
    }

    private static void AddStandardRequestHeaders(
        HttpRequestMessage request,
        string method,
        JsonElement message
    )
    {
        request.Headers.TryAddWithoutValidation("Mcp-Method", method);
        string? name = null;
        if (
            message.TryGetProperty("params", out var parameters)
            && parameters.ValueKind == JsonValueKind.Object
        )
        {
            var key =
                method == "resources/read" ? "uri"
                : NameParamMethods.Contains(method) ? "name"
                : null;
            if (
                key != null
                && parameters.TryGetProperty(key, out var value)
                && value.ValueKind == JsonValueKind.String
            )
            {
                name = value.GetString();
            }
        }

        if (name != null)
        {
            request.Headers.TryAddWithoutValidation("Mcp-Name", EncodeMcpHeaderValue(name));
        }
    }

    private static string EncodeMcpHeaderValue(string value)
    {
        var plain = true;
        foreach (var character in value)
        {
            if (!(character == 0x09 || (character >= 0x20 && character <= 0x7e)))
            {
                plain = false;
                break;
            }
        }

        var isBase64Sentinel =
            value.StartsWith("=?base64?", StringComparison.Ordinal)
            && value.EndsWith("?=", StringComparison.Ordinal);
        if (plain && value.Trim() == value && !isBase64Sentinel)
        {
            return value;
        }

        return "=?base64?" + Convert.ToBase64String(Encoding.UTF8.GetBytes(value)) + "?=";
    }

    private void SetSessionId(string? sessionId)
    {
        lock (_sessionGate)
        {
            if (_sessionId == sessionId)
            {
                return;
            }

            _sessionId = sessionId;
        }

        _onSessionIdChange?.Invoke(sessionId);
    }

    private void ApplySessionIdFromResponse(HttpResponseMessage response)
    {
        if (IsModernProtocol)
        {
            return;
        }

        if (
            response.Headers.TryGetValues("mcp-session-id", out var values)
            && values.FirstOrDefault() is { Length: > 0 } sessionId
        )
        {
            SetSessionId(sessionId);
        }
    }

    private void ExpireSessionId(string sessionId)
    {
        var cleared = false;
        lock (_sessionGate)
        {
            if (_sessionId == sessionId)
            {
                _sessionId = null;
                cleared = true;
            }
        }

        if (cleared)
        {
            _onSessionIdChange?.Invoke(null);
        }

        _onSessionExpired?.Invoke(sessionId);
    }

    /// <summary>
    /// Upstream passes <c>redirect: 'error'</c> to <c>fetch</c>. The transport cannot change the handler of the
    /// <see cref="HttpClient"/> it was given, so it rejects a redirect it can see: a <c>3xx</c> response, or a response
    /// whose request URI is not the one that was sent (the handler followed the redirect).
    /// </summary>
    private void ThrowIfRedirected(HttpResponseMessage response, Uri requested)
    {
        if (_redirect != McpRedirectMode.Error)
        {
            return;
        }

        var status = (int)response.StatusCode;
        var finalUri = response.RequestMessage?.RequestUri;
        if (
            (status >= 300 && status < 400)
            || (finalUri is not null && finalUri.AbsoluteUri != requested.AbsoluteUri)
        )
        {
            response.Dispose();
            throw new MCPClientError(
                "MCP HTTP Transport Error: Redirect not allowed (redirect: error) for " + requested,
                statusCode: status,
                url: requested.ToString()
            );
        }
    }

    private void CloseInboundSse()
    {
        CancellationTokenSource? inbound;
        lock (_inboundGate)
        {
            inbound = _inbound;
            _inbound = null;
        }

        ReleaseConnection(inbound);
    }

    /// <summary>Cancels an inbound connection and disposes its token source, which is registered on the lifetime token.</summary>
    private static void ReleaseConnection(CancellationTokenSource? connection)
    {
        if (connection is null)
        {
            return;
        }

        try
        {
            connection.Cancel();
        }
        catch (ObjectDisposedException) { }

        connection.Dispose();
    }

    /// <summary>Opens the optional inbound stream in the background, unless the protocol is stateless or one is already open.</summary>
    private void StartInboundSse(bool triedAuth = false, string? resumeToken = null)
    {
        if (IsModernProtocol || _lifetime.IsCancellationRequested)
        {
            return;
        }

        CancellationTokenSource connection;
        lock (_inboundGate)
        {
            if (_inbound != null && !triedAuth && resumeToken == null)
            {
                return;
            }

            ReleaseConnection(_inbound);
            connection = CancellationTokenSource.CreateLinkedTokenSource(_lifetime.Token);
            _inbound = connection;
        }

        // Runs inline until its first real await, so the request is issued in call order.
        _ = OpenInboundSseAsync(connection, triedAuth, resumeToken);
    }

    private void ClearInbound(CancellationTokenSource connection)
    {
        var owned = false;
        lock (_inboundGate)
        {
            if (ReferenceEquals(_inbound, connection))
            {
                _inbound = null;
                owned = true;
            }
        }

        if (owned)
        {
            ReleaseConnection(connection);
        }
    }

    private async Task OpenInboundSseAsync(
        CancellationTokenSource connection,
        bool triedAuth,
        string? resumeToken
    )
    {
        var token = connection.Token;
        var keepConnection = false;
        try
        {
            var sessionIdForRequest = _sessionId;
            HttpResponseMessage? response = null;
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, _url);
                await AddCommonHeadersAsync(request, "text/event-stream", includeSessionId: true)
                    .ConfigureAwait(false);
                if (resumeToken != null)
                {
                    request.Headers.TryAddWithoutValidation("last-event-id", resumeToken);
                }

                response = await _httpClient
                    .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token)
                    .ConfigureAwait(false);
                ThrowIfRedirected(response, _url);
                ApplySessionIdFromResponse(response);

                if (
                    response.StatusCode == HttpStatusCode.Unauthorized
                    && _oauth != null
                    && !triedAuth
                )
                {
                    var challenge = OAuth.ExtractWWWAuthenticateParams(response);
                    response.Dispose();
                    response = null;
                    try
                    {
                        if (
                            await _oauth.AuthorizeOnceAsync(challenge, token).ConfigureAwait(false)
                            != AuthResult.Authorized
                        )
                        {
                            OnError?.Invoke(new UnauthorizedError());
                            return;
                        }
                    }
                    catch (Exception error) when (!(error is OperationCanceledException))
                    {
                        OnError?.Invoke(error);
                        return;
                    }

                    ClearInbound(connection);
                    StartInboundSse(triedAuth: true, resumeToken);
                    keepConnection = true;
                    return;
                }

                if (response.StatusCode == HttpStatusCode.MethodNotAllowed)
                {
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    if (
                        response.StatusCode == HttpStatusCode.NotFound
                        && sessionIdForRequest != null
                    )
                    {
                        ExpireSessionId(sessionIdForRequest);
                    }

                    OnError?.Invoke(
                        new MCPClientError(
                            "MCP HTTP Transport Error: GET SSE failed: "
                                + (int)response.StatusCode
                                + " "
                                + response.ReasonPhrase,
                            statusCode: (int)response.StatusCode,
                            url: _url.ToString()
                        )
                    );
                    return;
                }

                _inboundReconnectAttempts = 0;
                keepConnection = true;
                var streamResponse = response;
                response = null;
                using (streamResponse)
                using (
                    var stream = await streamResponse
                        .Content.ReadAsStreamAsync()
                        .ConfigureAwait(false)
                )
                {
                    await ReadEventsAsync(stream, token, (eventName, data, id) =>
                        {
                            if (!string.IsNullOrEmpty(id))
                            {
                                _lastInboundEventId = id;
                            }

                            if (!IsMessageEvent(eventName))
                            {
                                return;
                            }

                            JsonElement jsonRpcMessage;
                            try
                            {
                                jsonRpcMessage = JsonRpcMessages.Parse(data);
                            }
                            catch (Exception error) when (!(error is OperationCanceledException))
                            {
                                OnError?.Invoke(
                                    new MCPClientError(
                                        "MCP HTTP Transport Error: Failed to parse message",
                                        cause: error
                                    )
                                );
                                return;
                            }

                            DispatchMessage(jsonRpcMessage);
                        })
                        .ConfigureAwait(false);
                }
            }
            finally
            {
                response?.Dispose();
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception error)
        {
            OnError?.Invoke(error);
            if (!token.IsCancellationRequested)
            {
                ClearInbound(connection);
                ScheduleInboundSseReconnection();
            }
        }
        finally
        {
            if (!keepConnection)
            {
                ClearInbound(connection);
            }
        }
    }

    private void ScheduleInboundSseReconnection()
    {
        const int maxRetries = 2;
        if (_inboundReconnectAttempts >= maxRetries)
        {
            OnError?.Invoke(
                new MCPClientError(
                    "MCP HTTP Transport Error: Maximum reconnection attempts ("
                        + maxRetries
                        + ") exceeded."
                )
            );
            return;
        }

        var delay = Math.Min(1000 * Math.Pow(1.5, _inboundReconnectAttempts), 30000);
        _inboundReconnectAttempts++;
        _ = Task.Run(
            async () =>
            {
                try
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(delay), _lifetime.Token)
                        .ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                catch (ObjectDisposedException)
                {
                    return;
                }

                StartInboundSse(triedAuth: false, _lastInboundEventId);
            },
            CancellationToken.None
        );
    }

    /// <summary>What one <c>SendAsync</c> learned about where its response will arrive.</summary>
    private sealed class SendState
    {
        /// <summary>True when the response comes later on a stream, so the caller has to keep waiting.</summary>
        public bool AwaitsStream { get; set; }

        /// <summary><c>Mcp-Param-*</c> headers for a <c>tools/call</c> request, when the client supplied any.</summary>
        public IReadOnlyDictionary<string, string>? ToolParameterHeaders { get; set; }
    }
}
