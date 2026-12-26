// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Mcp;

public sealed partial class McpClient
{
    private const string SubscriptionIdKey = "io.modelcontextprotocol/subscriptionId";

    /// <summary>
    /// Opens a <c>subscriptions/listen</c> subscription (MCP <c>2026-07-28</c>) and completes once the server sends
    /// <c>notifications/subscriptions/acknowledged</c>. Change notifications for the subscription go to <paramref name="onNotification"/>.
    /// The transport must report request ids (<see cref="IMcpCancellationTransport"/>), which the built-in HTTP and stdio transports do.
    /// Maps to <c>subscribe</c>.
    /// </summary>
    /// <param name="notifications">The change notifications to ask for.</param>
    /// <param name="onNotification">Receives each change notification of the subscription. A failure goes to <see cref="McpClientOptions.OnUncaughtError"/>.</param>
    /// <param name="options">Bounds the wait for the acknowledgment and can abort the subscription.</param>
    /// <param name="cancellationToken">Cancels the wait for the acknowledgment, and closes the subscription once it is acknowledged.</param>
    public async Task<McpSubscription> SubscribeAsync(
        McpSubscriptionFilter notifications,
        Func<McpSubscriptionNotification, Task> onNotification,
        McpRequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        if (notifications is null)
        {
            throw new ArgumentNullException(nameof(notifications));
        }

        if (onNotification is null)
        {
            throw new ArgumentNullException(nameof(onNotification));
        }

        if (_closeSource.IsCancellationRequested)
        {
            throw new MCPClientError("Attempted to send a request from a closed client");
        }

        if (!_isModern)
        {
            throw new MCPClientError(
                "subscriptions/listen requires MCP protocol version " + LatestProtocolVersion
            );
        }

        if (_transport is not IMcpCancellationTransport transport)
        {
            throw new MCPClientError(
                "subscriptions/listen needs a transport that reports request ids (IMcpCancellationTransport)"
            );
        }

        cancellationToken.ThrowIfCancellationRequested();
        if (options?.CancellationToken.IsCancellationRequested == true)
        {
            throw new MCPClientError("Request was aborted");
        }

        var ackTimeout = options is null ? null : GetEffectiveTimeout(options);
        if (ackTimeout is <= 0)
        {
            throw new MCPClientError($"Request timed out after {ackTimeout}ms");
        }

        var parameters = new JsonObject
        {
            ["notifications"] = notifications.ToJson(),
            ["_meta"] = new JsonObject
            {
                ["io.modelcontextprotocol/protocolVersion"] = _protocolVersion,
                ["io.modelcontextprotocol/clientCapabilities"] = _options.Capabilities?.ToJson()
                    ?? new JsonObject(),
                ["io.modelcontextprotocol/clientInfo"] = CreateClientInfo(),
            },
        };
        using var document = JsonStrings.ParseDocument(parameters.StringifyJson());
        var entry = new SubscriptionEntry(
            this,
            transport,
            onNotification,
            options?.CancellationToken ?? default,
            cancellationToken
        );
        return await entry
            .StartAsync(document.RootElement.Clone(), ackTimeout)
            .ConfigureAwait(false);
    }

    private static int? ParseNumericId(JsonElement id)
    {
        if (id.ValueKind == JsonValueKind.Number)
        {
            return id.TryGetInt32(out var number) ? number : null;
        }

        return
            id.ValueKind == JsonValueKind.String
            && int.TryParse(
                id.GetStringValue(),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var parsed
            )
            ? parsed
            : null;
    }

    private static int? GetSubscriptionId(JsonRpcNotificationParams? parameters) =>
        parameters?.Meta is { } meta && meta.TryGetProperty(SubscriptionIdKey, out var id)
            ? ParseNumericId(id)
            : null;

    private static bool TryGetStringField(
        JsonRpcNotificationParams? parameters,
        string name,
        out string? value
    )
    {
        value = null;
        if (parameters is null || !parameters.Fields.TryGetValue(name, out var field))
        {
            return true;
        }

        if (field.ValueKind != JsonValueKind.String)
        {
            return false;
        }

        value = field.GetStringValue();
        return true;
    }

    /// <summary>
    /// Routes the cancellation, acknowledgment and change notifications of <c>subscriptions/listen</c> to their subscription. The
    /// notification still reaches the handlers of <see cref="OnNotification"/> afterwards. Maps to the <c>switch</c> of <c>onNotificationMessage</c>.
    /// </summary>
    private void RouteSubscriptionNotification(JsonRpcNotification notification)
    {
        switch (notification.Method)
        {
            case "notifications/cancelled":
                if (
                    notification.Params?.Fields.TryGetValue("requestId", out var requestId) == true
                    && ParseNumericId(requestId) is { } cancelledId
                    && TryGetStringField(notification.Params, "reason", out var reason)
                    && _subscriptions.TryGetValue(cancelledId, out var cancelled)
                )
                {
                    cancelled.OnCancelled(reason);
                }

                break;
            case "notifications/subscriptions/acknowledged":
                if (
                    notification.Params?.Fields.TryGetValue("notifications", out var filterJson)
                        == true
                    && McpSubscriptionFilter.TryParse(filterJson, out var filter)
                    && GetSubscriptionId(notification.Params) is { } ackId
                    && _subscriptions.TryGetValue(ackId, out var acknowledged)
                )
                {
                    if (acknowledged.Acknowledged)
                    {
                        OnError(
                            new MCPClientError(
                                $"Received duplicate acknowledgment for subscription {ackId}"
                            )
                        );
                    }
                    else
                    {
                        acknowledged.OnAcknowledged(filter!);
                    }
                }

                break;
            case "notifications/tools/list_changed"
            or "notifications/prompts/list_changed"
            or "notifications/resources/list_changed":
                HandleSubscriptionChangeNotification(notification);
                break;
            case "notifications/resources/updated":
                if (TryGetStringField(notification.Params, "uri", out var uri) && uri is not null)
                {
                    HandleSubscriptionChangeNotification(notification);
                }

                break;
        }
    }

    private void HandleSubscriptionChangeNotification(JsonRpcNotification notification)
    {
        if (
            GetSubscriptionId(notification.Params) is not { } subscriptionId
            || !_subscriptions.TryGetValue(subscriptionId, out var subscription)
        )
        {
            return;
        }

        if (!subscription.Acknowledged)
        {
            OnError(
                new MCPClientError(
                    $"Received {notification.Method} before acknowledgment for subscription {subscriptionId}"
                )
            );
            return;
        }

        var change = new McpSubscriptionNotification(notification.Method, notification.Params);
        try
        {
            var task = subscription.OnNotification(change);
            _ = task?.ContinueWith(
                finished => ReportHandlerError(finished.Exception!.GetBaseException()),
                CancellationToken.None,
                TaskContinuationOptions.OnlyOnFaulted
                    | TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default
            );
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            ReportHandlerError(error);
        }
    }

    /// <summary>The state of one <c>subscriptions/listen</c> request, from the request to its end.</summary>
    private sealed class SubscriptionEntry
    {
        private readonly McpClient _client;
        private readonly IMcpCancellationTransport _transport;
        private readonly CancellationToken _optionsToken;
        private readonly CancellationToken _callerToken;
        private readonly TaskCompletionSource<McpSubscription> _ready = new(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        private readonly TaskCompletionSource<McpSubscriptionCloseResult> _closed = new(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        private readonly CancellationTokenSource _controller = new();
        private readonly object _gate = new();
        private readonly List<CancellationTokenRegistration> _registrations = [];
        private Timer? _ackTimer;
        private bool _terminated;
        private bool _controllerDisposed;
        private Task? _closeTask;
        private volatile bool _acknowledged;
        private int _id;

        public SubscriptionEntry(
            McpClient client,
            IMcpCancellationTransport transport,
            Func<McpSubscriptionNotification, Task> onNotification,
            CancellationToken optionsToken,
            CancellationToken callerToken
        )
        {
            _client = client;
            _transport = transport;
            OnNotification = onNotification;
            _optionsToken = optionsToken;
            _callerToken = callerToken;
        }

        public Func<McpSubscriptionNotification, Task> OnNotification { get; }

        public bool Acknowledged => _acknowledged;

        public async Task<McpSubscription> StartAsync(JsonElement parameters, int? ackTimeout)
        {
            _registrations.Add(
                _client._closeSource.Token.Register(() =>
                    TerminateWithError(new MCPClientError("Connection closed"))
                )
            );
            if (_optionsToken.CanBeCanceled)
            {
                _registrations.Add(_optionsToken.Register(() => OnExternalAbort(caller: false)));
            }

            if (_callerToken.CanBeCanceled)
            {
                _registrations.Add(_callerToken.Register(() => OnExternalAbort(caller: true)));
            }

            if (ackTimeout is { } milliseconds)
            {
                _ackTimer = new Timer(
                    _ => OnAckTimeout(milliseconds),
                    null,
                    milliseconds,
                    Timeout.Infinite
                );
            }

            _ = RunAsync(parameters);
            return await _ready.Task.ConfigureAwait(false);
        }

        public void OnAcknowledged(McpSubscriptionFilter honored)
        {
            lock (_gate)
            {
                if (_terminated || _acknowledged)
                {
                    return;
                }

                _acknowledged = true;
            }

            DisposeAckTimer();
            _ready.TrySetResult(new McpSubscription(_id, honored, _closed.Task, CloseAsync));
        }

        public void OnCancelled(string? reason)
        {
            if (!TryTerminate(out var wasAcknowledged))
            {
                return;
            }

            Cleanup();
            var cancelError = new MCPClientError(
                string.IsNullOrEmpty(reason)
                    ? "Subscription was cancelled by server"
                    : $"Subscription was cancelled by server: {reason}"
            );
            Abort();
            _closed.TrySetResult(new McpSubscriptionCloseResult(false, reason));
            if (!wasAcknowledged)
            {
                _ready.TrySetException(cancelError);
            }
        }

        private async Task RunAsync(JsonElement parameters)
        {
            try
            {
                var result = await _transport
                    .CallAsync(
                        "subscriptions/listen",
                        parameters,
                        id =>
                        {
                            _id = id;
                            _client._subscriptions[id] = this;
                        },
                        _controller.Token
                    )
                    .ConfigureAwait(false);
                OnResponse(result);
            }
            catch (OperationCanceledException) when (_controller.IsCancellationRequested)
            {
                // The subscription ended and aborted its own request.
            }
            catch (Exception error) when (error is not OutOfMemoryException)
            {
                TerminateWithError(error);
            }
            finally
            {
                lock (_gate)
                {
                    _controllerDisposed = true;
                    _controller.Dispose();
                }
            }
        }

        private void OnResponse(JsonElement result)
        {
            if (!_acknowledged)
            {
                TerminateWithError(
                    new MCPClientError("Server closed subscription before sending acknowledgment")
                );
                return;
            }

            if (result.ValueKind != JsonValueKind.Object)
            {
                TerminateWithError(new MCPClientError("Failed to parse server response"));
                return;
            }

            if (!TryTerminate(out _))
            {
                return;
            }

            Cleanup();
            Abort();
            _closed.TrySetResult(new McpSubscriptionCloseResult(true));
        }

        private void TerminateWithError(Exception error)
        {
            if (!TryTerminate(out var wasAcknowledged))
            {
                return;
            }

            Cleanup();
            Abort();
            _closed.TrySetResult(new McpSubscriptionCloseResult(false, error: error));
            if (!wasAcknowledged)
            {
                _ready.TrySetException(error);
            }
        }

        private Task CloseAsync() => CloseAsync("Subscription closed by client");

        private Task CloseAsync(string reason)
        {
            lock (_gate)
            {
                if (_closeTask is not null)
                {
                    return _closeTask;
                }

                if (_terminated)
                {
                    Abort();
                    return Task.CompletedTask;
                }

                _terminated = true;
            }

            Cleanup();
            Abort();
            _closed.TrySetResult(new McpSubscriptionCloseResult(false, reason));
            return _closeTask = SendCancelledAsync(reason);
        }

        private async Task SendCancelledAsync(string reason)
        {
            if (
                !_transport.SendsCancellationNotification
                || _client._closeSource.IsCancellationRequested
            )
            {
                return;
            }

            var parameters = new JsonObject { ["requestId"] = _id, ["reason"] = reason };
            using var document = JsonStrings.ParseDocument(parameters.StringifyJson());
            try
            {
                await _transport
                    .NotifyAsync(
                        "notifications/cancelled",
                        document.RootElement.Clone(),
                        CancellationToken.None
                    )
                    .ConfigureAwait(false);
            }
            catch (Exception error) when (error is not OutOfMemoryException)
            {
                // Best effort: a failure to deliver the cancellation is ignored.
            }
        }

        private void OnExternalAbort(bool caller)
        {
            if (!_acknowledged)
            {
                if (!TryTerminate(out _))
                {
                    return;
                }

                Exception abortError = caller
                    ? new OperationCanceledException(_callerToken)
                    : new MCPClientError(
                        "Request was aborted",
                        cause: new OperationCanceledException(_optionsToken)
                    );
                Cleanup();
                Abort();
                _client.SendCancellationNotification(_id, null);
                _closed.TrySetResult(new McpSubscriptionCloseResult(false, error: abortError));
                _ready.TrySetException(abortError);
                return;
            }

            _ = CloseAsync("Subscription closed by client");
        }

        private void OnAckTimeout(int milliseconds)
        {
            if (_acknowledged || !TryTerminate(out _))
            {
                return;
            }

            var timeoutError = new MCPClientError($"Request timed out after {milliseconds}ms");
            Cleanup();
            Abort();
            _client.SendCancellationNotification(_id, timeoutError.Message);
            _closed.TrySetResult(new McpSubscriptionCloseResult(false, error: timeoutError));
            _ready.TrySetException(timeoutError);
        }

        private bool TryTerminate(out bool wasAcknowledged)
        {
            lock (_gate)
            {
                wasAcknowledged = _acknowledged;
                if (_terminated)
                {
                    return false;
                }

                _terminated = true;
                return true;
            }
        }

        private void Cleanup()
        {
            DisposeAckTimer();
            if (_id != 0)
            {
                _client._subscriptions.TryRemove(_id, out _);
            }

            foreach (var registration in _registrations)
            {
                registration.Dispose();
            }
        }

        private void DisposeAckTimer() => Interlocked.Exchange(ref _ackTimer, null)?.Dispose();

        /// <summary>Aborts the transport request, which closes the HTTP stream.</summary>
        private void Abort()
        {
            lock (_gate)
            {
                if (_controllerDisposed)
                {
                    return;
                }

                try
                {
                    _controller.Cancel();
                }
                catch (ObjectDisposedException) { }
            }
        }
    }
}
