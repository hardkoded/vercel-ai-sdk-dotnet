// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Provider;

/// <summary>Conversation semantics and supported transports. Maps to <c>RealtimeModelV4.capabilities</c>.</summary>
public sealed class RealtimeModelV4Capabilities
{
    /// <summary><c>continuous</c> or <c>turn-based</c>.</summary>
    public string Conversation { get; init; } = "turn-based";

    /// <summary>Supported transports: <c>websocket</c> and/or <c>webrtc</c>.</summary>
    public IReadOnlyList<string> Transports { get; init; } = [];

    /// <summary>
    /// Supported connections: <c>client-secret-websocket</c>, <c>server-websocket</c>, <c>webrtc</c>, <c>provider</c>.
    /// Omission preserves the legacy client-secret WebSocket connection.
    /// </summary>
    public IReadOnlyList<string>? Connections { get; init; }

    /// <summary><c>session-start</c> or <c>session-update</c>. Omission preserves session-update startup.</summary>
    public string? Startup { get; init; }

    /// <summary><c>session-close</c> or <c>transport-close</c>. Omission preserves transport-close finalization.</summary>
    public string? Finalization { get; init; }
}

/// <summary>
/// A realtime model that declares capabilities. Maps to the optional <c>RealtimeModelV4.capabilities</c>. It is a
/// separate interface because <c>netstandard2.0</c> has no default interface members.
/// </summary>
public interface ICapableRealtimeModel : IRealtimeModel
{
    /// <summary>The declared capabilities, or null for a legacy model. Maps to <c>capabilities</c>.</summary>
    RealtimeModelV4Capabilities? Capabilities { get; }
}

/// <summary>
/// A realtime model that can build a client-secret WebSocket config. Maps to the optional
/// <c>RealtimeModelV4.getWebSocketConfig</c>.
/// </summary>
public interface IWebSocketConfigRealtimeModel : IRealtimeModel
{
    /// <summary>Builds the WebSocket URL and subprotocols for a client secret. Maps to <c>getWebSocketConfig</c>.</summary>
    RealtimeModelV4WebSocketConfig? GetWebSocketConfig(string token, string url);
}

/// <summary>A realtime model that supports WebRTC. Maps to the optional <c>RealtimeModelV4.getWebRTCConfig</c>.</summary>
public interface IWebRTCConfigRealtimeModel : IRealtimeModel
{
    /// <summary>The label of the WebRTC data channel. Maps to <c>getWebRTCConfig().dataChannelLabel</c>.</summary>
    string GetWebRTCDataChannelLabel();
}
