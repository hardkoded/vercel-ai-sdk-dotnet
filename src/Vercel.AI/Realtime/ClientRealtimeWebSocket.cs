// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.WebSockets;
using System.Text;

namespace Vercel.AI;

/// <summary>
/// An <see cref="IRealtimeWebSocket"/> over <see cref="ClientWebSocket"/>. Stands in for the browser <c>WebSocket</c>
/// that <c>BrowserRealtimeTransport</c> opens upstream.
/// </summary>
public sealed class ClientRealtimeWebSocket : IRealtimeWebSocket
{
    private readonly ClientWebSocket _socket = new();
    private readonly CancellationTokenSource _cts = new();
    private readonly string _url;
    private int _started;
    private int _closed;

    /// <summary>Creates a socket for <paramref name="url"/>. It connects on <see cref="Start"/>.</summary>
    public ClientRealtimeWebSocket(string url, IReadOnlyList<string>? protocols = null)
    {
        _url = url ?? throw new ArgumentNullException(nameof(url));
        if (protocols != null)
        {
            foreach (var protocol in protocols)
            {
                _socket.Options.AddSubProtocol(protocol);
            }
        }
    }

    /// <inheritdoc />
    public RealtimeWebSocketReadyState ReadyState =>
        Volatile.Read(ref _closed) != 0
            ? RealtimeWebSocketReadyState.Closed
            : _socket.State switch
            {
                WebSocketState.Open => RealtimeWebSocketReadyState.Open,
                WebSocketState.CloseSent or WebSocketState.CloseReceived =>
                    RealtimeWebSocketReadyState.Closing,
                WebSocketState.Closed or WebSocketState.Aborted =>
                    RealtimeWebSocketReadyState.Closed,
                _ => RealtimeWebSocketReadyState.Connecting,
            };

    /// <summary>Always zero: <see cref="Send"/> completes when the frame is handed to the socket.</summary>
    public long BufferedAmount => 0;

    /// <inheritdoc />
    public Action? OnOpen { get; set; }

    /// <inheritdoc />
    public Action<RealtimeWebSocketMessage>? OnMessage { get; set; }

    /// <inheritdoc />
    public Action? OnError { get; set; }

    /// <inheritdoc />
    public Action<RealtimeWebSocketCloseEvent>? OnClose { get; set; }

    /// <inheritdoc />
    public void Start()
    {
        if (Interlocked.Exchange(ref _started, 1) == 0)
        {
            _ = RunAsync();
        }
    }

    /// <inheritdoc />
    public void Send(EncodedRealtimeFrame frame)
    {
        if (frame == null)
        {
            throw new ArgumentNullException(nameof(frame));
        }

        var token = _cts.Token;
        if (frame.Text != null)
        {
            _socket
                .SendAsync(
                    new ArraySegment<byte>(Encoding.UTF8.GetBytes(frame.Text)),
                    WebSocketMessageType.Text,
                    true,
                    token
                )
                .GetAwaiter()
                .GetResult();
        }
        else if (frame.Bytes is { } bytes)
        {
            _socket
                .SendAsync(bytes, WebSocketMessageType.Binary, true, token)
                .GetAwaiter()
                .GetResult();
        }
        else if (frame.Blob != null)
        {
            var text = frame.Blob.TextAsync().GetAwaiter().GetResult();
            _socket
                .SendAsync(
                    new ArraySegment<byte>(Encoding.UTF8.GetBytes(text)),
                    WebSocketMessageType.Binary,
                    true,
                    token
                )
                .GetAwaiter()
                .GetResult();
        }
    }

    /// <inheritdoc />
    public void Close()
    {
        if (Interlocked.Exchange(ref _closed, 1) != 0)
        {
            return;
        }

        try
        {
            _cts.Cancel();
        }
        catch (AggregateException)
        {
            // Callbacks of the cancelled token cannot interrupt the close.
        }

        _socket.Dispose();
    }

    private async Task RunAsync()
    {
        try
        {
            try
            {
                await _socket.ConnectAsync(new Uri(_url), _cts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (_cts.IsCancellationRequested)
            {
                return;
            }
            catch
            {
                if (Volatile.Read(ref _closed) != 0)
                {
                    return;
                }

                Raise(OnError);
                Raise(OnClose, new RealtimeWebSocketCloseEvent(1006, string.Empty, false));
                return;
            }

            Raise(OnOpen);
            var closeEvent = await ReceiveAsync().ConfigureAwait(false);
            if (closeEvent != null)
            {
                Raise(OnClose, closeEvent);
            }
        }
        finally
        {
            Volatile.Write(ref _closed, 1);
        }
    }

    private async Task<RealtimeWebSocketCloseEvent?> ReceiveAsync()
    {
        var buffer = new byte[16 * 1024];
        using var message = new MemoryStream();
        try
        {
            while (true)
            {
                var result = await _socket
                    .ReceiveAsync(new ArraySegment<byte>(buffer), _cts.Token)
                    .ConfigureAwait(false);
                if (result.MessageType == WebSocketMessageType.Close)
                {
                    return new RealtimeWebSocketCloseEvent(
                        (int)(result.CloseStatus ?? WebSocketCloseStatus.Empty),
                        result.CloseStatusDescription ?? string.Empty,
                        true
                    );
                }

                message.Write(buffer, 0, result.Count);
                if (!result.EndOfMessage)
                {
                    continue;
                }

                var data = message.ToArray();
                message.SetLength(0);
                Raise(
                    OnMessage,
                    result.MessageType == WebSocketMessageType.Text
                        ? new RealtimeWebSocketMessage(Encoding.UTF8.GetString(data))
                        : new RealtimeWebSocketMessage(data)
                );
            }
        }
        catch (OperationCanceledException) when (_cts.IsCancellationRequested)
        {
            return null;
        }
        catch
        {
            if (Volatile.Read(ref _closed) != 0)
            {
                return null;
            }

            Raise(OnError);
            return new RealtimeWebSocketCloseEvent(1006, string.Empty, false);
        }
    }

    private static void Raise(Action? handler)
    {
        try
        {
            handler?.Invoke();
        }
        catch
        {
            // Application callbacks cannot break the receive loop.
        }
    }

    private static void Raise<T>(Action<T>? handler, T value)
    {
        try
        {
            handler?.Invoke(value);
        }
        catch
        {
            // Application callbacks cannot break the receive loop.
        }
    }
}
