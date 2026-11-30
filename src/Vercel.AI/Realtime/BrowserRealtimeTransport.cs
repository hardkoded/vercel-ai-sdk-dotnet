// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.Provider;

namespace Vercel.AI;

/// <summary>How <see cref="BrowserRealtimeTransport.Connect"/> authenticates. Maps to the <c>mode</c> option.</summary>
public enum BrowserRealtimeConnectionMode
{
    /// <summary>Authenticates with a short-lived client secret. Maps to <c>client-secret</c>.</summary>
    ClientSecret,

    /// <summary>Connects to an application relay that authenticates the caller. Maps to <c>relay</c>.</summary>
    Relay,
}

/// <summary>The options of a <see cref="BrowserRealtimeTransport"/>. Maps to <c>BrowserRealtimeTransportOptions</c>.</summary>
public sealed class BrowserRealtimeTransportOptions
{
    /// <summary>Creates the options.</summary>
    /// <param name="model">The model whose codec and WebSocket configuration the transport uses.</param>
    /// <param name="onServerEvent">Receives each normalized server event.</param>
    /// <param name="onError">Receives recoverable errors.</param>
    /// <param name="onClose">Receives the end of the connection, with the error that ended it.</param>
    /// <param name="createWebSocket">
    /// Opens a socket for a URL and subprotocols. Stands in for the global <c>WebSocket</c> constructor.
    /// </param>
    public BrowserRealtimeTransportOptions(
        IClientRealtimeModel model,
        Func<RealtimeModelV4ServerEvent, Task> onServerEvent,
        Action<Exception> onError,
        Action<Exception?> onClose,
        Func<string, IReadOnlyList<string>?, IRealtimeWebSocket> createWebSocket
    )
    {
        Model = model ?? throw new ArgumentNullException(nameof(model));
        OnServerEvent = onServerEvent ?? throw new ArgumentNullException(nameof(onServerEvent));
        OnError = onError ?? throw new ArgumentNullException(nameof(onError));
        OnClose = onClose ?? throw new ArgumentNullException(nameof(onClose));
        CreateWebSocket = createWebSocket
            ?? throw new ArgumentNullException(nameof(createWebSocket));
    }

    /// <summary>The model. Maps to <c>model</c>.</summary>
    public IClientRealtimeModel Model { get; }

    /// <summary>Receives each normalized server event. Maps to <c>onServerEvent</c>.</summary>
    public Func<RealtimeModelV4ServerEvent, Task> OnServerEvent { get; }

    /// <summary>Receives recoverable errors. Maps to <c>onError</c>.</summary>
    public Action<Exception> OnError { get; }

    /// <summary>Receives the end of the connection. Maps to <c>onClose</c>.</summary>
    public Action<Exception?> OnClose { get; }

    /// <summary>Opens a socket. Stands in for the global <c>WebSocket</c> constructor.</summary>
    public Func<string, IReadOnlyList<string>?, IRealtimeWebSocket> CreateWebSocket { get; }

    /// <summary>Receives a fatal error and the drain of the accepted events. Maps to <c>onFatalError</c>.</summary>
    public Action<Exception, Task?>? OnFatalError { get; init; }

    /// <summary>Called once the transport stops accepting writes. Maps to <c>onClosing</c>.</summary>
    public Action? OnClosing { get; init; }
}

/// <summary>The arguments of <see cref="BrowserRealtimeTransport.Connect"/>. Maps to the options of <c>connect</c>.</summary>
public sealed class BrowserRealtimeTransportConnectOptions
{
    /// <summary>
    /// How to authenticate. Required: a caller without a token must select <see cref="BrowserRealtimeConnectionMode.Relay"/>.
    /// Maps to <c>mode</c>.
    /// </summary>
    public BrowserRealtimeConnectionMode? Mode { get; init; }

    /// <summary>The client secret, for <see cref="BrowserRealtimeConnectionMode.ClientSecret"/>. Maps to <c>token</c>.</summary>
    public string? Token { get; init; }

    /// <summary>The WebSocket URL. Maps to <c>url</c>.</summary>
    public string Url { get; init; } = string.Empty;

    /// <summary>Called when the socket opens. Maps to <c>onOpen</c>.</summary>
    public Func<Task>? OnOpen { get; init; }

    /// <summary>Subprotocols to offer, for <see cref="BrowserRealtimeConnectionMode.Relay"/>. Maps to <c>protocols</c>.</summary>
    public IReadOnlyList<string>? Protocols { get; init; }
}

/// <summary>A realtime client connection over a WebSocket. Maps to <c>BrowserRealtimeTransport</c>.</summary>
public class BrowserRealtimeTransport : IDisposable
{
    private static readonly Regex s_webSocketUrl = new(
        @"^wss?://",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    private readonly object _gate = new();
    private readonly BrowserRealtimeTransportOptions _options;
    private readonly IClientRealtimeModel _model;
    private readonly bool _continuous;
    private IRealtimeWebSocket? _ws;
    private RealtimeEventChannel? _codec;
    private int _epoch;
    private Timer? _drainTimer;
    private int _failingFlag;
    private volatile bool _closing;

    private bool _failing
    {
        get => Volatile.Read(ref _failingFlag) != 0;
        set => Volatile.Write(ref _failingFlag, value ? 1 : 0);
    }

    /// <summary>Creates a transport.</summary>
    public BrowserRealtimeTransport(BrowserRealtimeTransportOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _model = options.Model;
        _continuous = _model.Capabilities?.Conversation == "continuous";
    }

    /// <summary>Whether the socket is open and accepting writes. Maps to <c>isOpen</c>.</summary>
    public bool IsOpen
    {
        get
        {
            var ws = Volatile.Read(ref _ws);
            return !_closing && !_failing && ws?.ReadyState == RealtimeWebSocketReadyState.Open;
        }
    }

    private int Epoch => Volatile.Read(ref _epoch);

    /// <summary>Opens a socket, replacing any current one. Maps to <c>connect</c>.</summary>
    public void Connect(BrowserRealtimeTransportConnectOptions options)
    {
        if (options == null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        Disconnect();

        var epoch = Epoch;
        var mode = options.Mode;
        if (
            mode != BrowserRealtimeConnectionMode.Relay
            && (
                mode != BrowserRealtimeConnectionMode.ClientSecret
                || string.IsNullOrWhiteSpace(options.Token)
            )
        )
        {
            throw new InvalidOperationException(
                "Realtime client-secret connection requires a nonempty token"
            );
        }

        var wsConfig =
            mode == BrowserRealtimeConnectionMode.Relay
                ? new RealtimeModelV4WebSocketConfig(options.Url, options.Protocols)
                : _model.GetWebSocketConfig(options.Token!, options.Url);
        if (Epoch != epoch)
        {
            return;
        }

        if (wsConfig == null)
        {
            throw new InvalidOperationException("Model does not support client-secret WebSockets");
        }

        var finalUrl = wsConfig.Url;
        var finalProtocols = wsConfig.Protocols;
        if (Epoch != epoch)
        {
            return;
        }

        if (!IsValidWebSocketUrl(finalUrl))
        {
            throw new InvalidOperationException(
                "Invalid realtime WebSocket URL; expected an absolute ws:// or wss:// URL with a host and no fragment"
            );
        }

        if (Epoch != epoch)
        {
            return;
        }

        var ws = _options.CreateWebSocket(finalUrl, finalProtocols);

        // Track the socket immediately (not just in `OnOpen`) so that calling `Disconnect()` while it is still
        // connecting actually closes it. Otherwise `Close()` would be a no-op and the socket could open afterwards
        // and fire the `onOpen` (session-update) callback against a disconnected session.
        Volatile.Write(ref _ws, ws);
        var starting = false;
        Exception? connectionError = null;
        var codec = new RealtimeEventChannel(
            new RealtimeEventChannelOptions(
                _model,
                data =>
                {
                    if (Epoch != epoch || !ReferenceEquals(Volatile.Read(ref _ws), ws) || !IsOpen)
                    {
                        throw new InvalidOperationException("Realtime WebSocket is not open");
                    }

                    SendRaw(data);
                },
                _options.OnServerEvent,
                error =>
                {
                    if (!Volatile.Read(ref starting))
                    {
                        _options.OnError(error);
                    }
                }
            )
            {
                OnFatalError = Fail,
            }
        );
        if (Epoch != epoch)
        {
            codec.Dispose();
            return;
        }

        lock (_gate)
        {
            _codec = codec;
        }

        ws.OnOpen = () =>
        {
            // Ignore a late open for a socket that has since been replaced/closed.
            if (!ReferenceEquals(Volatile.Read(ref _ws), ws))
            {
                return;
            }

            Volatile.Write(ref starting, true);
            try
            {
                _ = ObserveOpenAsync(options.OnOpen?.Invoke() ?? Task.CompletedTask);
            }
            catch (Exception error)
            {
                if (Epoch == epoch)
                {
                    Fail(error);
                }
            }
        };

        async Task ObserveOpenAsync(Task opening)
        {
            try
            {
                await opening.ConfigureAwait(false);
            }
            catch (Exception error)
            {
                if (ReferenceEquals(Volatile.Read(ref _ws), ws))
                {
                    Fail(error);
                }
            }
            finally
            {
                Volatile.Write(ref starting, false);
            }
        }

        ws.OnMessage = message =>
        {
            if (!ReferenceEquals(Volatile.Read(ref _ws), ws))
            {
                return;
            }

            RealtimeEventChannel? current;
            lock (_gate)
            {
                current = _codec;
            }

            if (message.Text != null)
            {
                current?.Receive(message.Text);
            }
            else if (message.Bytes != null)
            {
                current?.Receive(message.Bytes);
            }
            else if (message.Blob != null)
            {
                current?.Receive(message.Blob);
            }
        };

        ws.OnError = () =>
        {
            if (ReferenceEquals(Volatile.Read(ref _ws), ws))
            {
                Volatile.Write(
                    ref connectionError,
                    new InvalidOperationException("WebSocket connection error")
                );
                _failing = true;
            }
        };

        ws.OnClose = closeEvent =>
        {
            if (!ReferenceEquals(Volatile.Read(ref _ws), ws))
            {
                return;
            }

            if (!ReferenceEquals(Interlocked.CompareExchange(ref _ws, null, ws), ws))
            {
                return;
            }

            var closeError = GetCloseError(closeEvent) ?? Volatile.Read(ref connectionError);
            var reportCloseErrorImmediately = closeError != null && !codec.HasPendingIncoming;
            codec.StopWriting();
            NotifyClosing();
            if (Epoch != epoch)
            {
                return;
            }

            var drain = codec.FinishAsync();
            if (reportCloseErrorImmediately)
            {
                try
                {
                    _options.OnError(closeError!);
                }
                catch
                {
                    // Application callbacks cannot interrupt teardown.
                }

                if (Epoch != epoch)
                {
                    return;
                }
            }

            void Complete()
            {
                // Claim the epoch atomically so the timer and the drain cannot both finish the connection.
                if (Interlocked.CompareExchange(ref _epoch, epoch + 1, epoch) != epoch)
                {
                    return;
                }

                ClearDrainTimer();
                codec.Dispose();
                try
                {
                    _options.OnClose(closeError);
                }
                catch (Exception error)
                {
                    ReportCallbackError(error);
                }
            }

            StartDrainTimer(Complete);
            _ = AwaitDrainAsync(drain, Complete);
        };
    }

    /// <summary>Closes the socket and retires the codec. Maps to <c>disconnect</c>.</summary>
    public void Disconnect()
    {
        Interlocked.Increment(ref _epoch);
        ClearDrainTimer();
        var ws = Interlocked.Exchange(ref _ws, null);
        RealtimeEventChannel? codec;
        lock (_gate)
        {
            codec = _codec;
            _codec = null;
        }

        codec?.Dispose();
        _failing = false;
        _closing = false;
        ws?.Close();
    }

    /// <summary>Sends a client event through the codec. Maps to <c>sendEvent</c>.</summary>
    public Task SendEvent(
        RealtimeModelV4ClientEvent clientEvent,
        Func<bool>? shouldSend = null,
        bool automaticAudio = false
    )
    {
        if (_failing || _closing)
        {
            throw new InvalidOperationException("Realtime connection is closed");
        }

        RealtimeEventChannel? codec;
        lock (_gate)
        {
            codec = _codec;
        }

        if (codec == null)
        {
            return Task.CompletedTask;
        }

        var epoch = Epoch;
        void Failed(Exception error)
        {
            if (automaticAudio && Epoch == epoch && IsOpen)
            {
                Fail(error);
            }
        }

        try
        {
            var sent = codec.Send(clientEvent, shouldSend);
            _ = ObserveSendAsync(sent, Failed);
            return sent;
        }
        catch (Exception error)
        {
            Failed(error);
            throw;
        }
    }

    /// <summary>Drains the accepted incoming events. Maps to <c>finish</c>.</summary>
    public virtual Task FinishAsync()
    {
        RealtimeEventChannel? codec;
        lock (_gate)
        {
            codec = _codec;
        }

        return codec?.FinishAsync() ?? Task.CompletedTask;
    }

    /// <summary>Drains accepted events when media or protocol continuity is lost. Maps to <c>fail</c>.</summary>
    public void Fail(Exception error)
    {
        if (Interlocked.Exchange(ref _failingFlag, 1) != 0)
        {
            return;
        }

        var epoch = Epoch;
        var ws = Interlocked.Exchange(ref _ws, null);
        RealtimeEventChannel? codec;
        lock (_gate)
        {
            codec = _codec;
        }

        codec?.StopWriting();
        ws?.Close();
        NotifyClosing();
        if (Epoch != epoch)
        {
            return;
        }

        var drain = FinishAsync();
        if (_options.OnFatalError != null)
        {
            _options.OnFatalError(error, drain);
            return;
        }

        void Complete()
        {
            if (Interlocked.CompareExchange(ref _epoch, epoch + 1, epoch) != epoch)
            {
                return;
            }

            Disconnect();
            try
            {
                _options.OnClose(null);
            }
            catch (Exception cause)
            {
                ReportCallbackError(cause);
            }
        }

        // Reported first: upstream's `awaitDrain` yields before it can complete, so the error always precedes the close.
        ReportCallbackError(error);
        StartDrainTimer(Complete);
        _ = AwaitDrainAsync(drain, Complete);
    }

    /// <summary>Writes already serialized data to the socket, within the live wire budgets. Maps to <c>sendRaw</c>.</summary>
    public void SendRaw(JsonNode? data)
    {
        var ws = Volatile.Read(ref _ws);
        var epoch = Epoch;
        if (ws == null || !IsOpen)
        {
            return;
        }

        var frame = EncodeRealtimeFrame.Encode(data);
        if (Epoch != epoch || !ReferenceEquals(Volatile.Read(ref _ws), ws) || !IsOpen)
        {
            throw new InvalidOperationException("Realtime connection is closed");
        }

        if (_continuous)
        {
            EncodeRealtimeFrame.AssertRealtimeFrameBudget(frame, ws.BufferedAmount);
        }

        ws.Send(frame);
    }

    /// <summary>Closes the connection. Maps to <c>dispose</c>.</summary>
    public void Dispose()
    {
        Disconnect();
    }

    private static bool IsValidWebSocketUrl(string? url)
    {
        if (url == null || !s_webSocketUrl.IsMatch(url))
        {
            return false;
        }

        return Uri.TryCreate(url, UriKind.Absolute, out var parsed)
            && (parsed.Scheme == "ws" || parsed.Scheme == "wss")
            && parsed.Host.Length > 0
            && !url.Contains('#');
    }

    private static Exception? GetCloseError(RealtimeWebSocketCloseEvent closeEvent)
    {
        if (closeEvent.Code == 1000 && closeEvent.WasClean)
        {
            return null;
        }

        return new InvalidOperationException(
            $"Realtime WebSocket closed unexpectedly (code {closeEvent.Code}{(closeEvent.Reason.Length == 0 ? string.Empty : ": " + closeEvent.Reason)})"
        );
    }

    private static async Task ObserveSendAsync(Task sent, Action<Exception> failed)
    {
        try
        {
            await sent.ConfigureAwait(false);
        }
        catch (Exception error)
        {
            failed(error);
        }
    }

    private void StartDrainTimer(Action complete)
    {
        var timer = new Timer(
            _ =>
            {
                try
                {
                    complete();
                }
                catch (Exception error)
                {
                    ReportCallbackError(error);
                }
            },
            null,
            1_000,
            Timeout.Infinite
        );
        lock (_gate)
        {
            _drainTimer = timer;
        }
    }

    private void ClearDrainTimer()
    {
        Timer? timer;
        lock (_gate)
        {
            timer = _drainTimer;
            _drainTimer = null;
        }

        timer?.Dispose();
    }

    private void NotifyClosing()
    {
        if (_closing)
        {
            return;
        }

        _closing = true;
        try
        {
            _options.OnClosing?.Invoke();
        }
        catch (Exception error)
        {
            ReportCallbackError(error);
        }
    }

    private async Task AwaitDrainAsync(Task drain, Action complete)
    {
        // A drain that already finished must still complete after the caller returns, as a promise does.
        await Task.Yield();
        try
        {
            await drain.ConfigureAwait(false);
        }
        catch
        {
            // Transport loss still requires finalization.
        }

        try
        {
            complete();
        }
        catch (Exception error)
        {
            ReportCallbackError(error);
        }
    }

    private void ReportCallbackError(Exception error)
    {
        try
        {
            _options.OnError(error);
        }
        catch
        {
            // Application callbacks cannot interrupt teardown.
        }
    }
}
