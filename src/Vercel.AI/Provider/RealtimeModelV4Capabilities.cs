// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Provider;

/// <summary>
/// Conversation semantics and supported transports of a realtime model. Maps to <c>RealtimeModelV4.capabilities</c>.
/// </summary>
public sealed class RealtimeModelV4Capabilities
{
    /// <summary>Creates capabilities.</summary>
    public RealtimeModelV4Capabilities(string conversation, IReadOnlyList<string> transports)
    {
        Conversation = conversation ?? throw new ArgumentNullException(nameof(conversation));
        Transports = transports ?? throw new ArgumentNullException(nameof(transports));
    }

    /// <summary>The conversation mode: <c>continuous</c> or <c>turn-based</c>. Maps to <c>conversation</c>.</summary>
    public string Conversation { get; }

    /// <summary>The supported transports: <c>websocket</c> or <c>webrtc</c>. Maps to <c>transports</c>.</summary>
    public IReadOnlyList<string> Transports { get; }

    /// <summary>
    /// The connection kinds: <c>client-secret-websocket</c>, <c>server-websocket</c>, <c>webrtc</c> or <c>provider</c>.
    /// Omission preserves the legacy client-secret WebSocket connection. Maps to <c>connections</c>.
    /// </summary>
    public IReadOnlyList<string>? Connections { get; init; }

    /// <summary>
    /// <c>session-start</c> or <c>session-update</c>. Omission preserves session-update startup. Maps to <c>startup</c>.
    /// </summary>
    public string? Startup { get; init; }

    /// <summary>
    /// <c>session-close</c> or <c>transport-close</c>. Omission preserves transport-close finalization. Maps to
    /// <c>finalization</c>.
    /// </summary>
    public string? Finalization { get; init; }
}
