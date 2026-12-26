// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI;

/// <summary>The options of <see cref="ConnectRealtime.ConnectAsync"/>. Maps to the parameter of <c>connectRealtime</c>.</summary>
public sealed class ConnectRealtimeOptions
{
    /// <summary>Creates the options.</summary>
    public ConnectRealtimeOptions(IRealtimeModel model)
    {
        Model = model ?? throw new ArgumentNullException(nameof(model));
    }

    /// <summary>A realtime model that supports server-owned WebSocket connections. Maps to <c>model</c>.</summary>
    public IRealtimeModel Model { get; }

    /// <summary>
    /// Sent as the model's startup event (<c>session-update</c> or <c>session-start</c>) right after the socket opens.
    /// Null starts with provider defaults (<c>{}</c>). Maps to <c>sessionConfig</c>.
    /// </summary>
    public RealtimeModelV4SessionConfig? SessionConfig { get; init; }

    /// <summary>
    /// Whether to send the startup event. Set to <c>false</c> to send it yourself. A .NET-only stand-in for
    /// <c>sessionConfig: false</c>, because C# has no <c>config | false</c> union.
    /// </summary>
    public bool SendStartupEvent { get; init; } = true;

    /// <summary>Session intent passed to the model. Null uses the model default. Maps to <c>intent</c>.</summary>
    public RealtimeModelV4SessionIntent? Intent { get; init; }

    /// <summary>
    /// A WebSocket implementation that accepts headers. Null uses <see cref="System.Net.WebSockets.ClientWebSocket"/>.
    /// Maps to <c>webSocket</c>.
    /// </summary>
    public WebSocketFactory? WebSocket { get; init; }

    /// <summary>Fails the connection promise while connecting and errors the event iterator after opening. Maps to <c>abortSignal</c>.</summary>
    public CancellationToken AbortSignal { get; init; }
}

/// <summary>The options of <see cref="RealtimeConnection.CloseAsync"/>. Maps to <c>close({ timeoutMs })</c>.</summary>
public sealed class RealtimeConnectionCloseOptions
{
    /// <summary>The time to wait, including queued sends. Defaults to 15 seconds. Maps to <c>timeoutMs</c>.</summary>
    public int TimeoutMs { get; init; } = 15_000;
}

/// <summary>A server-owned realtime connection opened by <see cref="ConnectRealtime.ConnectAsync"/>. Maps to <c>RealtimeConnection</c>.</summary>
public sealed class RealtimeConnection : IAsyncDisposable
{
    private readonly Func<RealtimeModelV4ClientEvent, Task> _send;
    private readonly Func<RealtimeConnectionCloseOptions?, Task> _close;
    private readonly Func<bool> _isShuttingDown;

    internal RealtimeConnection(
        RealtimeEventQueue events,
        Func<RealtimeModelV4ClientEvent, Task> send,
        Func<RealtimeConnectionCloseOptions?, Task> close,
        Func<bool> isShuttingDown
    )
    {
        Events = events;
        _send = send;
        _close = close;
        _isShuttingDown = isShuttingDown;
    }

    /// <summary>
    /// Normalized server events in arrival order. Iterate once. Iteration ends when the socket closes and throws when
    /// it closes abnormally or a frame cannot be parsed. Stopping the iteration early closes the connection.
    /// </summary>
    public IAsyncEnumerable<RealtimeModelV4ServerEvent> Events { get; }

    /// <summary>
    /// Serializes a normalized client event with the model and sends it. Events are sent in call order. Events the
    /// model serializes to <c>null</c> are skipped. Maps to <c>send</c>.
    /// </summary>
    public Task SendAsync(RealtimeModelV4ClientEvent clientEvent)
    {
        if (clientEvent is null)
        {
            throw new ArgumentNullException(nameof(clientEvent));
        }

        return _isShuttingDown()
            ? Task.FromException(new InvalidOperationException("Realtime connection is not open"))
            : _send(clientEvent);
    }

    /// <summary>
    /// Ends the session. Models that finalize with <c>session-close</c> receive it first. Waits up to
    /// <see cref="RealtimeConnectionCloseOptions.TimeoutMs"/>, including queued sends. The first close call sets the
    /// deadline. On failure or timeout, requests socket closure and reports the error through <see cref="Events"/>.
    /// Maps to <c>close</c>.
    /// </summary>
    public Task CloseAsync(RealtimeConnectionCloseOptions? options = null) => _close(options);

    /// <summary>Closes the connection. A .NET-only disposal hook that calls <see cref="CloseAsync"/>.</summary>
    public async ValueTask DisposeAsync()
    {
        try
        {
            await CloseAsync().ConfigureAwait(false);
        }
        catch (Exception)
        {
            // Disposal is best effort. A close failure is reported through Events.
        }
    }
}

/// <summary>Opens a server-owned realtime connection. Maps to <c>connectRealtime</c> in <c>connect-realtime.ts</c>.</summary>
public static class ConnectRealtime
{
    /// <summary>
    /// Opens a server-owned WebSocket connection to a realtime model and returns a connection that sends normalized
    /// client events and yields normalized server events. The model's server credentials stay on the server. Resolves
    /// once the socket is open and, unless <see cref="ConnectRealtimeOptions.SendStartupEvent"/> is false, the model's
    /// startup event has been sent.
    /// </summary>
    public static async Task<RealtimeConnection> ConnectAsync(ConnectRealtimeOptions options)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var model = options.Model;
        var capabilities = (model as ICapableRealtimeModel)?.Capabilities;
        if (
            model is not IServerWebSocketRealtimeModel serverModel
            || model is not IClientRealtimeModel clientModel
            || (
                capabilities?.Connections is { } connections
                && !connections.Contains("server-websocket")
            )
        )
        {
            var functionality =
                $"server-owned WebSocket connections for {model.Provider} realtime model {model.ModelId}";
            throw new UnsupportedFunctionalityException(
                functionality,
                $"'{functionality}' functionality not supported."
            );
        }

        var session = new Session(clientModel, capabilities, options);
        var config = await serverModel
            .GetServerWebSocketConfigAsync(options.Intent, options.AbortSignal)
            .ConfigureAwait(false);
        return await session.OpenAsync(config).ConfigureAwait(false);
    }

    private sealed class Session
    {
        private readonly object _gate = new();
        private readonly IClientRealtimeModel _model;
        private readonly RealtimeModelV4Capabilities? _capabilities;
        private readonly ConnectRealtimeOptions _options;
        private readonly Func<JsonElement, IReadOnlyList<RealtimeModelV4ServerEvent>> _parse;
        private readonly RealtimeEventQueue _events;
        private IWebSocketLike? _socket;
        private bool _open;
        private bool _closing;
        private bool _closed;
        private Task _sendTail = Task.CompletedTask;
        private WebSocketConnection? _connection;
        private bool _closeRequested;
        private TaskCompletionSource<bool>? _finishClose;
        private Task? _closePromise;
        private Timer? _closeTimer;

        public Session(
            IClientRealtimeModel model,
            RealtimeModelV4Capabilities? capabilities,
            ConnectRealtimeOptions options
        )
        {
            _model = model;
            _capabilities = capabilities;
            _options = options;
            _parse = model.CreateServerEventParser() ?? model.ParseServerEvent;
            _events = new RealtimeEventQueue(() =>
            {
                lock (_gate)
                {
                    _closing = true;
                }

                CloseSocket(1000);
            });
        }

        public async Task<RealtimeConnection> OpenAsync(RealtimeModelV4ServerConnection config)
        {
            var opened = new TaskCompletionSource<bool>(
                TaskCreationOptions.RunContinuationsAsynchronously
            );
            var settled = 0;

            void Settle(Exception? error = null)
            {
                if (Interlocked.Exchange(ref settled, 1) != 0)
                {
                    return;
                }

                if (error is not null)
                {
                    opened.TrySetException(error);
                }
                else
                {
                    opened.TrySetResult(true);
                }
            }

            var headers = new Dictionary<string, string?>();
            foreach (var header in config.Headers)
            {
                headers[header.Key] = header.Value;
            }

            var connection = ConnectToWebSocket.Connect(
                new ConnectToWebSocketOptions
                {
                    Url = new Uri(config.Url),
                    Protocols = config.Protocols,
                    Headers = headers,
                    WebSocket = _options.WebSocket,
                    AbortSignal = _options.AbortSignal,
                    OnOpen = openedSocket =>
                    {
                        lock (_gate)
                        {
                            _socket = openedSocket;
                            _open = true;
                        }

                        if (!_options.SendStartupEvent)
                        {
                            Settle();
                            return;
                        }

                        var startup = new RealtimeModelV4ClientEvent(
                            _capabilities?.Startup ?? "session-update"
                        )
                        {
                            Config = _options.SessionConfig ?? new RealtimeModelV4SessionConfig(),
                        };
                        _ = SendCore(startup)
                            .ContinueWith(
                                sent =>
                                {
                                    if (sent.IsFaulted)
                                    {
                                        Settle(sent.Exception!.GetBaseException());
                                        CloseSocket(1000);
                                    }
                                    else if (sent.IsCanceled)
                                    {
                                        Settle(new OperationCanceledException());
                                        CloseSocket(1000);
                                    }
                                    else
                                    {
                                        Settle();
                                    }
                                },
                                TaskScheduler.Default
                            );
                    },
                    OnMessageText = text =>
                    {
                        JsonElement value;
                        try
                        {
                            using var document = JsonStrings.ParseDocument(text);
                            value = document.RootElement.Clone();
                        }
                        catch (JsonException error)
                        {
                            throw new AiSdkException(
                                "Invalid JSON in realtime server message",
                                error
                            );
                        }

                        var health = _model.GetHealthCheckResponse(value);
                        if (health is not null && IsOpen)
                        {
                            Write(health);
                        }

                        foreach (var serverEvent in _parse(value))
                        {
                            _events.Push(serverEvent);
                        }

                        return Task.CompletedTask;
                    },
                    OnProcessingError = error =>
                    {
                        Settle(error);
                        Finish(error);
                        CloseSocket(1000);
                    },
                    OnSocketError = () =>
                        Settle(
                            new InvalidOperationException("Realtime WebSocket failed to connect")
                        ),
                    OnClose = (code, reason) =>
                    {
                        bool closing;
                        lock (_gate)
                        {
                            closing = _closing;
                        }

                        var normal =
                            code is 1000 or 1005
                            || (closing && _capabilities?.Finalization != "session-close");
                        var error = normal
                            ? null
                            : new InvalidOperationException(
                                string.Format(
                                    CultureInfo.InvariantCulture,
                                    "Realtime WebSocket closed with code {0}{1}",
                                    code?.ToString(CultureInfo.InvariantCulture) ?? "unknown",
                                    string.IsNullOrEmpty(reason) ? "" : ": " + reason
                                )
                            );
                        Settle(
                            error
                                ?? new InvalidOperationException(
                                    "Realtime WebSocket closed before opening"
                                )
                        );
                        Finish(error);
                    },
                    OnAbort = reason =>
                    {
                        lock (_gate)
                        {
                            _closing = true;
                        }

                        Settle(reason);
                        CloseSocket(1000);
                        Finish(reason);
                    },
                }
            );
            bool closeNow;
            lock (_gate)
            {
                _connection = connection;
                closeNow = _closeRequested;
            }

            // A callback can run before the connection exists, for example when the token is already cancelled.
            if (closeNow)
            {
                connection.Close(1000);
            }

            await opened.Task.ConfigureAwait(false);
            return new RealtimeConnection(_events, SendCore, CloseAsync, () => IsShuttingDown);
        }

        private void CloseSocket(int? code)
        {
            WebSocketConnection? connection;
            lock (_gate)
            {
                connection = _connection;
                if (connection is null)
                {
                    _closeRequested = true;
                    return;
                }
            }

            connection.Close(code);
        }

        private bool IsOpen
        {
            get
            {
                lock (_gate)
                {
                    return _open;
                }
            }
        }

        private bool IsShuttingDown
        {
            get
            {
                lock (_gate)
                {
                    return _closing || _closed;
                }
            }
        }

        private void Finish(Exception? error = null)
        {
            TaskCompletionSource<bool>? finishClose;
            lock (_gate)
            {
                if (_closed)
                {
                    return;
                }

                _closed = true;
                _open = false;
                finishClose = _finishClose;
                _closeTimer?.Dispose();
            }

            if (error is not null)
            {
                _events.Fail(error);
            }
            else
            {
                _events.End();
            }

            finishClose?.TrySetResult(true);
        }

        private void Write(JsonNode? wire)
        {
            if (wire is null)
            {
                return;
            }

            IWebSocketLike socket;
            lock (_gate)
            {
                if (_socket is null || !_open)
                {
                    throw new InvalidOperationException("Realtime connection is not open");
                }

                socket = _socket;
            }

            var frame = EncodeRealtimeFrame.Encode(wire);
            if (frame.Text is not null)
            {
                socket.Send(frame.Text);
            }
            else if (frame.Bytes is { } bytes)
            {
                socket.Send(
                    bytes.Array is { } array && bytes.Offset == 0 && bytes.Count == array.Length
                        ? array
                        : bytes.ToArray()
                );
            }
            else
            {
                throw new NotSupportedException(
                    "A RealtimeBlob cannot be sent over a server-owned WebSocket."
                );
            }
        }

        private Task SendCore(RealtimeModelV4ClientEvent clientEvent)
        {
            var gate = new TaskCompletionSource<bool>(
                TaskCreationOptions.RunContinuationsAsynchronously
            );
            Task previous;
            lock (_gate)
            {
                previous = _sendTail;
                _sendTail = gate.Task;
            }

            // Serialization and the socket write run outside the session lock.
            var sent = SendAfterAsync(previous, clientEvent);
            _ = sent.ContinueWith(
                _ => gate.TrySetResult(true),
                CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default
            );
            return sent;
        }

        private async Task SendAfterAsync(Task previous, RealtimeModelV4ClientEvent clientEvent)
        {
            await previous.ConfigureAwait(false);
            Write(
                await _model
                    .SerializeClientEventAsync(clientEvent, _options.Intent)
                    .ConfigureAwait(false)
            );
        }

        private Task CloseAsync(RealtimeConnectionCloseOptions? options)
        {
            var timeoutMs = Math.Max(0, options?.TimeoutMs ?? 15_000);
            bool requestClose;
            Task promise;
            lock (_gate)
            {
                if (_closed)
                {
                    return Task.CompletedTask;
                }

                if (_closePromise is not null)
                {
                    return _closePromise;
                }

                _finishClose = new TaskCompletionSource<bool>(
                    TaskCreationOptions.RunContinuationsAsynchronously
                );
                promise = _closePromise = _finishClose.Task;
                requestClose = !_closing;
                _closing = true;
            }

            if (requestClose)
            {
                if (_capabilities?.Finalization == "session-close" && IsOpen)
                {
                    _ = SendCore(new RealtimeModelV4ClientEvent("session-close"))
                        .ContinueWith(
                            sent =>
                            {
                                if (sent.IsFaulted)
                                {
                                    FailClose(sent.Exception!.GetBaseException());
                                }
                            },
                            TaskScheduler.Default
                        );
                }
                else
                {
                    CloseSocket(1000);
                }
            }

            // Armed after the close is initiated: the timer runs on another thread, while upstream's cannot fire before
            // close() returns. Queued sends and serialization are still inside the shutdown deadline.
            lock (_gate)
            {
                if (!_closed)
                {
                    _closeTimer = new Timer(
                        _ => FailClose(new TimeoutException("Realtime connection close timed out")),
                        null,
                        timeoutMs,
                        Timeout.Infinite
                    );
                }
            }

            return promise;
        }

        private void FailClose(Exception error)
        {
            lock (_gate)
            {
                if (_closed)
                {
                    return;
                }
            }

            Finish(error);
            CloseSocket(1000);
        }
    }
}

/// <summary>Single-consumer async queue of server events. Maps to <c>RealtimeEventQueue</c>.</summary>
internal sealed class RealtimeEventQueue : IAsyncEnumerable<RealtimeModelV4ServerEvent>
{
    private readonly object _gate = new();
    private readonly Queue<RealtimeModelV4ServerEvent> _buffer = new();
    private readonly List<TaskCompletionSource<RealtimeModelV4ServerEvent?>> _waiters = [];
    private readonly Action _onReturn;
    private bool _done;
    private Exception? _error;
    private bool _iterating;

    public RealtimeEventQueue(Action onReturn)
    {
        _onReturn = onReturn;
    }

    public void Push(RealtimeModelV4ServerEvent serverEvent)
    {
        TaskCompletionSource<RealtimeModelV4ServerEvent?>? waiter = null;
        lock (_gate)
        {
            if (_done)
            {
                return;
            }

            if (_waiters.Count > 0)
            {
                waiter = _waiters[0];
                _waiters.RemoveAt(0);
            }
            else
            {
                _buffer.Enqueue(serverEvent);
            }
        }

        waiter?.TrySetResult(serverEvent);
    }

    public void End()
    {
        List<TaskCompletionSource<RealtimeModelV4ServerEvent?>> waiters;
        lock (_gate)
        {
            if (_done)
            {
                return;
            }

            _done = true;
            waiters = [.. _waiters];
            _waiters.Clear();
        }

        foreach (var waiter in waiters)
        {
            waiter.TrySetResult(null);
        }
    }

    public void Fail(Exception error)
    {
        List<TaskCompletionSource<RealtimeModelV4ServerEvent?>> waiters;
        lock (_gate)
        {
            if (_done)
            {
                return;
            }

            _done = true;
            _error = error;
            waiters = [.. _waiters];
            _waiters.Clear();
        }

        foreach (var waiter in waiters)
        {
            waiter.TrySetException(error);
        }
    }

    public IAsyncEnumerator<RealtimeModelV4ServerEvent> GetAsyncEnumerator(
        CancellationToken cancellationToken = default
    )
    {
        lock (_gate)
        {
            if (_iterating)
            {
                throw new InvalidOperationException(
                    "Realtime connection events can only be iterated once"
                );
            }

            _iterating = true;
        }

        return new Enumerator(this, cancellationToken);
    }

    /// <summary>Maps to the <c>next</c> of the upstream async iterator. A null result means done.</summary>
    internal Task<RealtimeModelV4ServerEvent?> NextAsync()
    {
        lock (_gate)
        {
            if (_buffer.Count > 0)
            {
                return Task.FromResult<RealtimeModelV4ServerEvent?>(_buffer.Dequeue());
            }

            if (_error is not null)
            {
                return Task.FromException<RealtimeModelV4ServerEvent?>(_error);
            }

            if (_done)
            {
                return Task.FromResult<RealtimeModelV4ServerEvent?>(null);
            }

            var waiter = new TaskCompletionSource<RealtimeModelV4ServerEvent?>(
                TaskCreationOptions.RunContinuationsAsynchronously
            );
            _waiters.Add(waiter);
            return waiter.Task;
        }
    }

    /// <summary>Maps to the <c>return</c> of the upstream async iterator.</summary>
    internal void Return(Exception? error = null)
    {
        bool wasDone;
        lock (_gate)
        {
            wasDone = _done;
        }

        if (!wasDone)
        {
            _onReturn();
        }

        if (error is not null)
        {
            Fail(error);
        }
        else
        {
            End();
        }

        lock (_gate)
        {
            if (error is null)
            {
                _buffer.Clear();
            }
        }
    }

    internal sealed class Enumerator : IAsyncEnumerator<RealtimeModelV4ServerEvent>
    {
        private readonly RealtimeEventQueue _queue;
        private readonly CancellationTokenRegistration _registration;

        public Enumerator(RealtimeEventQueue queue, CancellationToken cancellationToken)
        {
            _queue = queue;
            if (cancellationToken.CanBeCanceled)
            {
                _registration = cancellationToken.Register(() =>
                {
                    // Request the close first: Return skips it once the queue is done.
                    queue.Return(new OperationCanceledException(cancellationToken));
                });
            }
        }

        public RealtimeModelV4ServerEvent Current { get; private set; } = null!;

        public async ValueTask<bool> MoveNextAsync()
        {
            var next = await _queue.NextAsync().ConfigureAwait(false);
            if (next is null)
            {
                return false;
            }

            Current = next;
            return true;
        }

        /// <summary>Reads one event. Overlapping reads are served in order. Null means the iteration is done.</summary>
        internal Task<RealtimeModelV4ServerEvent?> NextAsync() => _queue.NextAsync();

        public ValueTask DisposeAsync()
        {
            _registration.Dispose();
            _queue.Return();
            return default;
        }
    }
}
