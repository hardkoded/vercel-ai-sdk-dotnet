// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Mcp;

/// <summary>
/// MCP over the legacy HTTP+SSE transport. <see cref="StartAsync"/> opens a <c>GET</c> event stream, waits for the
/// <c>endpoint</c> event, then <see cref="SendAsync"/> posts JSON-RPC messages to that endpoint. Responses arrive on the stream.
/// </summary>
public sealed class SseMcpTransport
    : IMcpRequestIdTransport,
        IMcpLifecycleTransport,
        IMcpServerRequestTransport,
        IDisposable
{
    /// <summary>Protocol version sent in <c>mcp-protocol-version</c> until <see cref="ProtocolVersion"/> is set.</summary>
    public const string LatestLegacyProtocolVersion = "2024-11-05";

    private readonly HttpClient _httpClient;
    private readonly Uri _url;
    private readonly IReadOnlyDictionary<string, string>? _headers;
    private readonly McpRedirectMode _redirect;
    private readonly OAuthRecovery? _oauth;
    private readonly SemaphoreSlim _startGate = new SemaphoreSlim(1, 1);
    private readonly ConcurrentDictionary<int, TaskCompletionSource<JsonElement>> _pending =
        new ConcurrentDictionary<int, TaskCompletionSource<JsonElement>>();
    private Uri? _endpoint;
    private CancellationTokenSource? _cts;
    private Task? _loop;
    private volatile bool _connected;
    private int _id;

    internal Uri Url => _url;

    /// <summary>Creates a transport for the SSE endpoint at <paramref name="url"/>.</summary>
    /// <param name="httpClient">Client that sends the requests.</param>
    /// <param name="url">SSE endpoint.</param>
    /// <param name="headers">Extra request headers.</param>
    /// <param name="redirect">How to treat an HTTP redirect.</param>
    /// <param name="authProvider">
    /// OAuth provider. When it is set, requests carry its access token, and a <c>401</c> response starts the OAuth flow once and
    /// retries the request. A flow that ends in a redirect throws <see cref="UnauthorizedError"/>.
    /// </param>
    public SseMcpTransport(
        HttpClient httpClient,
        Uri url,
        IReadOnlyDictionary<string, string>? headers = null,
        McpRedirectMode redirect = McpRedirectMode.Error,
        IOAuthClientProvider? authProvider = null
    )
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _url = url ?? throw new ArgumentNullException(nameof(url));
        _headers = headers;
        _redirect = redirect;
        _oauth = authProvider == null ? null : new OAuthRecovery(_httpClient, _url, authProvider);
    }

    /// <summary>Called when the stream closes after <see cref="CloseAsync"/>.</summary>
    public Action? OnClose { get; set; }

    /// <summary>Called with each transport error, such as a failed connection or an unparsable message.</summary>
    public Action<Exception>? OnError { get; set; }

    /// <summary>Called with each JSON-RPC message the server sends.</summary>
    public Action<JsonElement>? OnMessage { get; set; }

    /// <summary>Negotiated protocol version. Defaults to <see cref="LatestLegacyProtocolVersion"/> when unset.</summary>
    public string? ProtocolVersion { get; set; }

    /// <summary>Opens the event stream and completes once the server has sent its <c>endpoint</c> event.</summary>
    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        if (_connected)
        {
            return;
        }

        // A stream that ended without CloseAsync must not make the next endpoint event look stale.
        _endpoint = null;
        var cts = new CancellationTokenSource();
        _cts = cts;
        var ready = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        HttpResponseMessage? response = null;
        try
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(
                cts.Token,
                cancellationToken
            );
            for (var triedAuth = false; ; triedAuth = true)
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, _url);
                await AddCommonHeadersAsync(request, "text/event-stream").ConfigureAwait(false);
                response = await _httpClient
                    .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, linked.Token)
                    .ConfigureAwait(false);
                ThrowIfRedirected(response, _url);
                if (
                    response.StatusCode != HttpStatusCode.Unauthorized
                    || _oauth == null
                    || triedAuth
                )
                {
                    break;
                }

                var challenge = OAuth.ExtractWWWAuthenticateParams(response);
                response.Dispose();
                response = null;
                if (
                    await _oauth.AuthorizeOnceAsync(challenge, linked.Token).ConfigureAwait(false)
                    != AuthResult.Authorized
                )
                {
                    throw new UnauthorizedError();
                }
            }

            if (!response.IsSuccessStatusCode)
            {
                var text = await TryReadBodyAsync(response, linked.Token).ConfigureAwait(false);
                var reason = response.ReasonPhrase;
                var message =
                    "MCP SSE Transport Error: "
                    + (int)response.StatusCode
                    + " "
                    + reason
                    + (string.IsNullOrEmpty(text) ? string.Empty : ": " + text);
                if ((int)response.StatusCode == 405)
                {
                    message +=
                        ". This server does not support SSE transport. Try using `http` transport instead";
                }

                throw new MCPClientError(
                    message,
                    statusCode: (int)response.StatusCode,
                    url: _url.ToString(),
                    responseBody: string.IsNullOrEmpty(text) ? null : text
                );
            }
        }
        catch (Exception error)
        {
            response?.Dispose();
            if (!(error is OperationCanceledException))
            {
                OnError?.Invoke(error);
            }

            cts.Cancel();
            throw;
        }

        _loop = Task.Run(() => ProcessEventsAsync(response, ready, cts), CancellationToken.None);
        try
        {
            using (cancellationToken.Register(() => ready.TrySetCanceled(cancellationToken)))
            {
                await ready.Task.ConfigureAwait(false);
            }
        }
        catch
        {
            cts.Cancel();
            throw;
        }
    }

    /// <summary>Posts one JSON-RPC message to the endpoint the server announced.</summary>
    public async Task SendAsync(JsonElement message, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var endpoint = _endpoint;
        var cts = _cts;
        if (endpoint is null || !_connected || cts is null)
        {
            throw new MCPClientError("MCP SSE Transport Error: Not connected");
        }

        try
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(
                cts.Token,
                cancellationToken
            );
            var body = message.GetRawText();
            HttpResponseMessage response;
            for (var triedAuth = false; ; triedAuth = true)
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/json"),
                };
                await AddCommonHeadersAsync(request, null).ConfigureAwait(false);
                response = await _httpClient
                    .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, linked.Token)
                    .ConfigureAwait(false);
                ThrowIfRedirected(response, endpoint);
                if (
                    response.StatusCode != HttpStatusCode.Unauthorized
                    || _oauth == null
                    || triedAuth
                )
                {
                    break;
                }

                var requestAuthorization = request.Headers.Contains("Authorization")
                    ? request.Headers.GetValues("Authorization").FirstOrDefault()
                    : null;
                var challenge = OAuth.ExtractWWWAuthenticateParams(response);
                response.Dispose();
                // Another request may already have refreshed the token. Retry with it instead of starting a second flow.
                if (
                    await _oauth.AccessTokenChangedAsync(requestAuthorization).ConfigureAwait(false)
                )
                {
                    continue;
                }

                if (
                    await _oauth.AuthorizeOnceAsync(challenge, linked.Token).ConfigureAwait(false)
                    != AuthResult.Authorized
                )
                {
                    throw new UnauthorizedError();
                }
            }

            using var disposeResponse = response;
            if (!response.IsSuccessStatusCode)
            {
                var text = await TryReadBodyAsync(response, linked.Token).ConfigureAwait(false);
                throw new MCPClientError(
                    "MCP SSE Transport Error: POSTing to endpoint (HTTP "
                        + (int)response.StatusCode
                        + "): "
                        + text,
                    statusCode: (int)response.StatusCode,
                    url: endpoint.ToString(),
                    responseBody: string.IsNullOrEmpty(text) ? null : text
                );
            }
        }
        catch (Exception error)
        {
            if (!cancellationToken.IsCancellationRequested)
            {
                OnError?.Invoke(error);
            }

            throw;
        }
    }

    /// <inheritdoc />
    public bool SendsCancellationNotification => true;

    /// <inheritdoc />
    public bool DropsAbortedResponses => false;

    /// <inheritdoc />
    public Task<JsonElement> CallAsync(
        string method,
        JsonElement parameters,
        CancellationToken cancellationToken
    ) => CallAsync(method, parameters, static _ => { }, cancellationToken);

    /// <inheritdoc />
    public int ReserveRequestId() => Interlocked.Increment(ref _id);

    /// <inheritdoc />
    public Task<JsonElement> CallAsync(
        string method,
        JsonElement parameters,
        IReadOnlyDictionary<string, string>? headers,
        int requestId,
        CancellationToken cancellationToken
    ) => CallWithIdAsync(method, parameters, requestId, onRequestId: null, cancellationToken);

    /// <inheritdoc />
    public Task<JsonElement> CallAsync(
        string method,
        JsonElement parameters,
        Action<int> onRequestId,
        CancellationToken cancellationToken
    ) => CallWithIdAsync(method, parameters, id: null, onRequestId, cancellationToken);

    private async Task<JsonElement> CallWithIdAsync(
        string method,
        JsonElement parameters,
        int? id,
        Action<int>? onRequestId,
        CancellationToken cancellationToken
    )
    {
        if (!_connected)
        {
            await _startGate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                await StartAsync(cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                _startGate.Release();
            }
        }

        var requestId = id ?? ReserveRequestId();
        onRequestId?.Invoke(requestId);
        var completion = new TaskCompletionSource<JsonElement>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        _pending[requestId] = completion;
        try
        {
            var request = new JsonObject
            {
                ["jsonrpc"] = "2.0",
                ["id"] = requestId,
                ["method"] = method,
                ["params"] = JsonNode.Parse(parameters.GetRawText()),
            };
            using var document = JsonDocument.Parse(request.ToJsonString());
            await SendAsync(document.RootElement, cancellationToken).ConfigureAwait(false);
            using (cancellationToken.Register(() => completion.TrySetCanceled(cancellationToken)))
            {
                return await completion.Task.ConfigureAwait(false);
            }
        }
        finally
        {
            _pending.TryRemove(requestId, out _);
        }
    }

    /// <inheritdoc />
    public async Task NotifyAsync(
        string method,
        JsonElement parameters,
        CancellationToken cancellationToken
    )
    {
        if (!_connected)
        {
            await _startGate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                await StartAsync(cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                _startGate.Release();
            }
        }

        var notification = new JsonObject
        {
            ["jsonrpc"] = "2.0",
            ["method"] = method,
            ["params"] = JsonNode.Parse(parameters.GetRawText()),
        };
        using var document = JsonDocument.Parse(notification.ToJsonString());
        await SendAsync(document.RootElement, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Closes the event stream and fails pending calls.</summary>
    public async Task CloseAsync(CancellationToken cancellationToken = default)
    {
        _connected = false;
        _endpoint = null;
        var cts = _cts;
        cts?.Cancel();
        FailPending(new MCPClientError("MCP SSE Transport Error: Connection closed"));
        var loop = _loop;
        if (loop != null)
        {
            try
            {
                await loop.ConfigureAwait(false);
            }
            catch (Exception)
            {
                // The loop reports its own errors through OnError.
            }
        }

        OnClose?.Invoke();
    }

    /// <summary>Closes the transport.</summary>
    public void Dispose()
    {
        _connected = false;
        _endpoint = null;
        _cts?.Cancel();
        FailPending(new MCPClientError("MCP SSE Transport Error: Connection closed"));
        _startGate.Dispose();
    }

    /// <summary>Parses one JSON-RPC message. Prototype-pollution keys are rejected.</summary>
    public static JsonElement DeserializeMessage(string line)
    {
        return JsonRpcMessages.Parse(line);
    }

    private async Task AddCommonHeadersAsync(HttpRequestMessage request, string? accept)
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
            request.Headers.Accept.ParseAdd(accept);
        }

        request.Headers.TryAddWithoutValidation(
            "mcp-protocol-version",
            ProtocolVersion ?? LatestLegacyProtocolVersion
        );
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
                "MCP SSE Transport Error: Redirect not allowed (redirect: error) for " + requested,
                statusCode: status,
                url: requested.ToString()
            );
        }
    }

    private static async Task<string?> TryReadBodyAsync(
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

    private async Task ProcessEventsAsync(
        HttpResponseMessage response,
        TaskCompletionSource<bool> ready,
        CancellationTokenSource cts
    )
    {
        var token = cts.Token;
        try
        {
            using (response)
            using (var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
            using (
                var reader = new StreamReader(
                    stream,
                    Encoding.UTF8,
                    detectEncodingFromByteOrderMarks: true,
                    bufferSize: 1024,
                    leaveOpen: true
                )
            )
            {
                string? eventName = null;
                var data = new StringBuilder();
                var hasData = false;
                while (true)
                {
                    var line = await CancellableReads
                        .ReadLineAsync(reader, token)
                        .ConfigureAwait(false);
                    if (line is null)
                    {
                        if (token.IsCancellationRequested)
                        {
                            return;
                        }

                        if (_connected)
                        {
                            _connected = false;
                            throw new MCPClientError(
                                "MCP SSE Transport Error: Connection closed unexpectedly"
                            );
                        }

                        throw new MCPClientError(
                            "MCP SSE Transport Error: Connection closed before endpoint event was received"
                        );
                    }

                    if (line.Length == 0)
                    {
                        if (hasData)
                        {
                            Dispatch(eventName, data.ToString(), ready, cts);
                        }

                        eventName = null;
                        data.Clear();
                        hasData = false;
                    }
                    else if (line.StartsWith("event:", StringComparison.Ordinal))
                    {
                        eventName = FieldValue(line, 6);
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
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception error)
        {
            _connected = false;
            _endpoint = null;
            OnError?.Invoke(error);
            ready.TrySetException(error);
            FailPending(error);
        }
    }

    private static string FieldValue(string line, int prefixLength)
    {
        return line.Length > prefixLength && line[prefixLength] == ' '
            ? line.Substring(prefixLength + 1)
            : line.Substring(prefixLength);
    }

    private void Dispatch(
        string? eventName,
        string data,
        TaskCompletionSource<bool> ready,
        CancellationTokenSource cts
    )
    {
        if (eventName == "endpoint")
        {
            if (_endpoint != null)
            {
                return;
            }

            var endpoint = new Uri(_url, data);
            if (!SameOrigin(endpoint, _url))
            {
                _connected = false;
                _endpoint = null;
                cts.Cancel();
                throw new MCPClientError(
                    "MCP SSE Transport Error: Endpoint origin does not match connection origin: "
                        + Origin(endpoint)
                );
            }

            _endpoint = endpoint;
            _connected = true;
            ready.TrySetResult(true);
        }
        else if (eventName is null || eventName == "message")
        {
            JsonElement message;
            try
            {
                message = JsonRpcMessages.Parse(data);
            }
            catch (Exception error) when (!(error is OperationCanceledException))
            {
                OnError?.Invoke(
                    new MCPClientError(
                        "MCP SSE Transport Error: Failed to parse message",
                        cause: error
                    )
                );
                return;
            }

            OnMessage?.Invoke(message);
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
    }

    private void FailPending(Exception error)
    {
        foreach (var entry in _pending)
        {
            entry.Value.TrySetException(error);
        }
    }

    private static bool SameOrigin(Uri left, Uri right)
    {
        return string.Equals(left.Scheme, right.Scheme, StringComparison.OrdinalIgnoreCase)
            && string.Equals(left.IdnHost, right.IdnHost, StringComparison.OrdinalIgnoreCase)
            && left.Port == right.Port;
    }

    private static string Origin(Uri uri)
    {
        return uri.GetLeftPart(UriPartial.Authority);
    }
}
