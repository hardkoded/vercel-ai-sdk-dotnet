// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI;

/// <summary>Options of a <see cref="BrowserRealtimeTransport"/>. Maps to <c>BrowserRealtimeTransportOptions</c>.</summary>
public sealed class BrowserRealtimeTransportOptions
{
    /// <summary>Creates the options.</summary>
    public BrowserRealtimeTransportOptions(
        IClientRealtimeModel model,
        Func<RealtimeModelV4ServerEvent, Task> onServerEvent,
        Action<Exception> onError,
        Action<Exception?> onClose
    )
    {
        Model = model ?? throw new ArgumentNullException(nameof(model));
        OnServerEvent = onServerEvent ?? throw new ArgumentNullException(nameof(onServerEvent));
        OnError = onError ?? throw new ArgumentNullException(nameof(onError));
        OnClose = onClose ?? throw new ArgumentNullException(nameof(onClose));
    }

    /// <summary>The model whose codec the transport uses. Maps to <c>model</c>.</summary>
    public IClientRealtimeModel Model { get; }

    /// <summary>Receives each normalized server event. Maps to <c>onServerEvent</c>.</summary>
    public Func<RealtimeModelV4ServerEvent, Task> OnServerEvent { get; }

    /// <summary>Receives recoverable errors. Maps to <c>onError</c>.</summary>
    public Action<Exception> OnError { get; }

    /// <summary>Receives fatal errors with the drain of accepted events. Maps to <c>onFatalError</c>.</summary>
    public Action<Exception, Task?>? OnFatalError { get; init; }

    /// <summary>Called once when the connection starts closing. Maps to <c>onClosing</c>.</summary>
    public Action? OnClosing { get; init; }

    /// <summary>Called when the connection closed. Maps to <c>onClose</c>.</summary>
    public Action<Exception?> OnClose { get; }
}

/// <summary>Arguments of <see cref="IBrowserRealtimeTransport.Connect"/>. Maps to the options of <c>connect</c>.</summary>
public sealed class BrowserRealtimeConnectOptions
{
    /// <summary><c>client-secret</c> or <c>relay</c>. Maps to <c>mode</c>.</summary>
    public string Mode { get; init; } = "relay";

    /// <summary>The client secret, for <c>client-secret</c> mode. Maps to <c>token</c>.</summary>
    public string? Token { get; init; }

    /// <summary>The WebSocket URL. Maps to <c>url</c>.</summary>
    public string Url { get; init; } = string.Empty;

    /// <summary>Subprotocols, for <c>relay</c> mode. Maps to <c>protocols</c>.</summary>
    public IReadOnlyList<string>? Protocols { get; init; }

    /// <summary>Called once the socket opened. Maps to <c>onOpen</c>.</summary>
    public Func<Task?>? OnOpen { get; init; }
}

/// <summary>
/// The WebSocket transport of a realtime session. Maps to the public surface of <c>BrowserRealtimeTransport</c>. It is
/// an interface so a session can run over a test transport, as upstream mocks the module.
/// </summary>
public interface IBrowserRealtimeTransport : IDisposable
{
    /// <summary>Whether the socket is open. Maps to <c>isOpen</c>.</summary>
    bool IsOpen { get; }

    /// <summary>Opens the connection. Maps to <c>connect</c>.</summary>
    void Connect(BrowserRealtimeConnectOptions options);

    /// <summary>Closes the connection. Maps to <c>disconnect</c>.</summary>
    void Disconnect();

    /// <summary>Sends an event. Maps to <c>sendEvent</c>.</summary>
    Task SendEvent(
        RealtimeModelV4ClientEvent clientEvent,
        Func<bool>? shouldSend = null,
        bool automaticAudio = false
    );

    /// <summary>Drains accepted incoming events. Maps to <c>finish</c>.</summary>
    Task Finish();
}

/// <summary>Creates the transport of a session. Maps to <c>new BrowserRealtimeTransport(options)</c>.</summary>
public delegate IBrowserRealtimeTransport BrowserRealtimeTransportFactory(
    BrowserRealtimeTransportOptions options
);

/// <summary>A WebSocket transport over <see cref="ClientWebSocket"/>. Maps to <c>BrowserRealtimeTransport</c>.</summary>
public sealed class BrowserRealtimeTransport : IBrowserRealtimeTransport
{
    private readonly object _gate = new();
    private readonly BrowserRealtimeTransportOptions _options;
    private ClientWebSocket? _ws;
    private CancellationTokenSource? _socketCts;
    private RealtimeEventChannel? _codec;
    private CancellationTokenSource? _drainTimer;
    private int _epoch;
    private volatile bool _failing;
    private volatile bool _closing;

    /// <summary>Creates a transport.</summary>
    public BrowserRealtimeTransport(BrowserRealtimeTransportOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <inheritdoc />
    public bool IsOpen => !_closing && !_failing && _ws?.State == WebSocketState.Open;

    /// <inheritdoc />
    public void Connect(BrowserRealtimeConnectOptions options)
    {
        Disconnect();
        var epoch = _epoch;
        if (
            options.Mode != "relay"
            && (options.Mode != "client-secret" || string.IsNullOrWhiteSpace(options.Token))
        )
        {
            throw new InvalidOperationException(
                "Realtime client-secret connection requires a nonempty token"
            );
        }

        string finalUrl;
        IReadOnlyList<string>? finalProtocols;
        if (options.Mode == "relay")
        {
            finalUrl = options.Url;
            finalProtocols = options.Protocols;
        }
        else
        {
            var config = (_options.Model as IWebSocketConfigRealtimeModel)?.GetWebSocketConfig(
                options.Token!,
                options.Url
            )
                ?? throw new InvalidOperationException(
                    "Model does not support client-secret WebSockets"
                );
            finalUrl = config.Url;
            finalProtocols = config.Protocols;
        }

        if (
            !(
                finalUrl.StartsWith("ws://", StringComparison.OrdinalIgnoreCase)
                || finalUrl.StartsWith("wss://", StringComparison.OrdinalIgnoreCase)
            )
            || finalUrl.Contains('#')
            || !Uri.TryCreate(finalUrl, UriKind.Absolute, out var uri)
            || uri.Host.Length == 0
        )
        {
            throw new InvalidOperationException(
                "Invalid realtime WebSocket URL; expected an absolute ws:// or wss:// URL with a host and no fragment"
            );
        }

        var ws = new ClientWebSocket();
        if (finalProtocols != null)
        {
            foreach (var protocol in finalProtocols)
            {
                ws.Options.AddSubProtocol(protocol);
            }
        }

        var cts = new CancellationTokenSource();
        var starting = false;
        Exception? connectionError = null;
        var codec = new RealtimeEventChannel(
            new RealtimeEventChannelOptions(
                _options.Model,
                data =>
                {
                    if (_epoch != epoch || _ws != ws || !IsOpen)
                    {
                        throw new InvalidOperationException("Realtime WebSocket is not open");
                    }

                    SendRaw(data);
                },
                _options.OnServerEvent,
                error =>
                {
                    if (!starting)
                    {
                        _options.OnError(error);
                    }
                }
            )
            {
                OnFatalError = Fail,
            }
        );
        lock (_gate)
        {
            _ws = ws;
            _socketCts = cts;
            _codec = codec;
        }

        _ = RunAsync();

        async Task RunAsync()
        {
            WebSocketCloseStatus? code = null;
            string? reason = null;
            try
            {
                await ws.ConnectAsync(uri, cts.Token).ConfigureAwait(false);
                if (_ws != ws)
                {
                    return;
                }

                starting = true;
                _ = OpenAsync();
                (code, reason) = await ReceiveLoopAsync(ws, codec, cts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cts.IsCancellationRequested) { }
            catch (Exception error) when (_ws == ws)
            {
                connectionError = new InvalidOperationException(
                    "WebSocket connection error",
                    error
                );
                _failing = true;
            }

            if (_ws != ws)
            {
                return;
            }

            _ws = null;
            var closeError =
                code == WebSocketCloseStatus.NormalClosure
                    ? null
                    : connectionError
                        ?? new InvalidOperationException(
                            $"Realtime WebSocket closed unexpectedly (code {(code == null ? 1006 : (int)code)}{(string.IsNullOrEmpty(reason) ? string.Empty : $": {reason}")})"
                        );
            var reportCloseErrorImmediately = closeError != null && !codec.HasPendingIncoming;
            codec.StopWriting();
            NotifyClosing();
            if (_epoch != epoch)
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
                catch { }

                if (_epoch != epoch)
                {
                    return;
                }
            }

            void Complete()
            {
                if (_epoch != epoch)
                {
                    return;
                }

                _drainTimer?.Cancel();
                Interlocked.Increment(ref _epoch);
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
            await AwaitDrainAsync(drain, Complete).ConfigureAwait(false);
        }

        async Task OpenAsync()
        {
            try
            {
                var pending = options.OnOpen?.Invoke();
                if (pending != null)
                {
                    await pending.ConfigureAwait(false);
                }
            }
            catch (Exception error)
            {
                if (_ws == ws)
                {
                    Fail(error, null);
                }
            }
            finally
            {
                starting = false;
            }
        }
    }

    /// <inheritdoc />
    public void Disconnect()
    {
        Interlocked.Increment(ref _epoch);
        _drainTimer?.Cancel();
        ClientWebSocket? ws;
        CancellationTokenSource? cts;
        RealtimeEventChannel? codec;
        lock (_gate)
        {
            ws = _ws;
            cts = _socketCts;
            codec = _codec;
            _ws = null;
            _socketCts = null;
            _codec = null;
        }

        codec?.Dispose();
        _failing = false;
        _closing = false;
        Release(ws, cts);
    }

    /// <inheritdoc />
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

        var codec = _codec;
        if (codec == null)
        {
            return Task.CompletedTask;
        }

        var epoch = _epoch;
        void Failed(Exception error)
        {
            if (automaticAudio && _epoch == epoch && IsOpen)
            {
                Fail(error, null);
            }
        }

        try
        {
            var sent = codec.Send(clientEvent, shouldSend);
            _ = sent.ContinueWith(
                t => Failed(t.Exception!.GetBaseException()),
                CancellationToken.None,
                TaskContinuationOptions.OnlyOnFaulted,
                TaskScheduler.Default
            );
            return sent;
        }
        catch (Exception error)
        {
            Failed(error);
            throw;
        }
    }

    /// <inheritdoc />
    public Task Finish() => _codec?.FinishAsync() ?? Task.CompletedTask;

    /// <summary>Sends a serialized message. Maps to <c>sendRaw</c>.</summary>
    public void SendRaw(JsonNode? data)
    {
        var ws = _ws;
        var epoch = _epoch;
        if (ws == null || !IsOpen)
        {
            return;
        }

        var frame = Encoding.UTF8.GetBytes(data?.ToJsonString() ?? "null");
        if (_epoch != epoch || _ws != ws || !IsOpen)
        {
            throw new InvalidOperationException("Realtime connection is closed");
        }

        ws.SendAsync(
                new ArraySegment<byte>(frame),
                WebSocketMessageType.Text,
                true,
                _socketCts?.Token ?? default
            )
            .GetAwaiter()
            .GetResult();
    }

    /// <summary>Drains accepted events when media or protocol continuity is lost. Maps to <c>fail</c>.</summary>
    public void Fail(Exception error) => Fail(error, null);

    /// <inheritdoc />
    public void Dispose() => Disconnect();

    private static async Task<(WebSocketCloseStatus? Code, string? Reason)> ReceiveLoopAsync(
        ClientWebSocket ws,
        RealtimeEventChannel codec,
        CancellationToken cancellationToken
    )
    {
        var buffer = new byte[16 * 1024];
        using var message = new MemoryStream();
        while (true)
        {
            var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken)
                .ConfigureAwait(false);
            if (result.MessageType == WebSocketMessageType.Close)
            {
                return (result.CloseStatus, result.CloseStatusDescription);
            }

            message.Write(buffer, 0, result.Count);
            if (!result.EndOfMessage)
            {
                continue;
            }

            if (result.MessageType == WebSocketMessageType.Text)
            {
                codec.Receive(Encoding.UTF8.GetString(message.GetBuffer(), 0, (int)message.Length));
            }
            else
            {
                codec.Receive(message.ToArray());
            }

            message.SetLength(0);
        }
    }

    private static void Release(ClientWebSocket? ws, CancellationTokenSource? cts)
    {
        if (ws == null)
        {
            return;
        }

        try
        {
            cts?.Cancel();
        }
        catch (AggregateException) { }

        ws.Dispose();
    }

    private void Fail(Exception error, Task? _)
    {
        if (_failing)
        {
            return;
        }

        _failing = true;
        var epoch = _epoch;
        ClientWebSocket? ws;
        CancellationTokenSource? cts;
        lock (_gate)
        {
            ws = _ws;
            cts = _socketCts;
            _ws = null;
        }

        _codec?.StopWriting();
        Release(ws, cts);
        NotifyClosing();
        if (_epoch != epoch)
        {
            return;
        }

        var drain = Finish();
        if (_options.OnFatalError != null)
        {
            _options.OnFatalError(error, drain);
            return;
        }

        void Complete()
        {
            if (epoch != _epoch)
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

        StartDrainTimer(Complete);
        _ = AwaitDrainAsync(drain, Complete);
        ReportCallbackError(error);
    }

    private void StartDrainTimer(Action complete)
    {
        var timer = new CancellationTokenSource();
        _drainTimer = timer;
        _ = Task.Delay(1_000, timer.Token)
            .ContinueWith(
                _ => complete(),
                CancellationToken.None,
                TaskContinuationOptions.OnlyOnRanToCompletion,
                TaskScheduler.Default
            );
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
        try
        {
            await drain.ConfigureAwait(false);
        }
        catch { }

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
        catch { }
    }
}
