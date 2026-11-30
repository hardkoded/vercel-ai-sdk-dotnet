// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI;

/// <summary>The state of a <see cref="IRealtimeWebSocket"/>. Maps to <c>WebSocket.readyState</c>.</summary>
public enum RealtimeWebSocketReadyState
{
    /// <summary>The socket is connecting.</summary>
    Connecting = 0,

    /// <summary>The socket is open.</summary>
    Open = 1,

    /// <summary>The socket is closing.</summary>
    Closing = 2,

    /// <summary>The socket is closed.</summary>
    Closed = 3,
}

/// <summary>A message received from a socket. Exactly one of the properties is set. Maps to <c>MessageEvent.data</c>.</summary>
public sealed class RealtimeWebSocketMessage
{
    /// <summary>Creates a text message.</summary>
    public RealtimeWebSocketMessage(string text)
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }

    /// <summary>Creates a binary message.</summary>
    public RealtimeWebSocketMessage(byte[] bytes)
    {
        Bytes = bytes ?? throw new ArgumentNullException(nameof(bytes));
    }

    /// <summary>Creates a blob message.</summary>
    public RealtimeWebSocketMessage(RealtimeBlob blob)
    {
        Blob = blob ?? throw new ArgumentNullException(nameof(blob));
    }

    /// <summary>The text of a text message.</summary>
    public string? Text { get; }

    /// <summary>The content of a binary message.</summary>
    public byte[]? Bytes { get; }

    /// <summary>The content of a blob message.</summary>
    public RealtimeBlob? Blob { get; }
}

/// <summary>How a socket closed. Maps to <c>CloseEvent</c>.</summary>
public sealed class RealtimeWebSocketCloseEvent
{
    /// <summary>Creates a close event.</summary>
    public RealtimeWebSocketCloseEvent(int code, string reason = "", bool wasClean = true)
    {
        Code = code;
        Reason = reason ?? string.Empty;
        WasClean = wasClean;
    }

    /// <summary>The close code.</summary>
    public int Code { get; }

    /// <summary>The close reason.</summary>
    public string Reason { get; }

    /// <summary>Whether the close handshake completed.</summary>
    public bool WasClean { get; }
}

/// <summary>
/// The WebSocket a <see cref="BrowserRealtimeTransport"/> drives. Stands in for the browser <c>WebSocket</c>: the
/// handlers are the <c>onopen</c>, <c>onmessage</c>, <c>onerror</c> and <c>onclose</c> properties.
/// </summary>
public interface IRealtimeWebSocket
{
    /// <summary>The state of the socket. Maps to <c>readyState</c>.</summary>
    RealtimeWebSocketReadyState ReadyState { get; }

    /// <summary>The bytes queued and not yet sent. Maps to <c>bufferedAmount</c>.</summary>
    long BufferedAmount { get; }

    /// <summary>Called when the socket opens. Maps to <c>onopen</c>.</summary>
    Action? OnOpen { get; set; }

    /// <summary>Called with each message. Maps to <c>onmessage</c>.</summary>
    Action<RealtimeWebSocketMessage>? OnMessage { get; set; }

    /// <summary>Called on a connection error. Maps to <c>onerror</c>.</summary>
    Action? OnError { get; set; }

    /// <summary>Called when the socket closes. Maps to <c>onclose</c>.</summary>
    Action<RealtimeWebSocketCloseEvent>? OnClose { get; set; }

    /// <summary>
    /// Begins connecting. The transport calls it once every handler is set, because a browser socket connects on
    /// construction and delivers its events later.
    /// </summary>
    void Start();

    /// <summary>Sends a frame. Maps to <c>send</c>.</summary>
    void Send(EncodedRealtimeFrame frame);

    /// <summary>Starts closing the socket. Maps to <c>close</c>.</summary>
    void Close();
}
