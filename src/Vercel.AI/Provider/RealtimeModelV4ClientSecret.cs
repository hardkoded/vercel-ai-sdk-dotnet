// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Provider;

/// <summary>Options of <see cref="IClientSecretRealtimeModel.DoCreateClientSecretAsync"/>. Maps to <c>RealtimeModelV4ClientSecretOptions</c>.</summary>
public sealed class RealtimeModelV4ClientSecretOptions
{
    /// <summary>Number of seconds until the client secret expires. Maps to <c>expiresAfterSeconds</c>.</summary>
    public int? ExpiresAfterSeconds { get; init; }

    /// <summary>
    /// Optional session configuration to embed in the token request. Some providers (for example Google) need the
    /// full session config at token creation time. Maps to <c>sessionConfig</c>.
    /// </summary>
    public RealtimeModelV4SessionConfig? SessionConfig { get; init; }
}

/// <summary>A client secret and the WebSocket URL to open with it. Maps to <c>RealtimeModelV4ClientSecretResult</c>.</summary>
public class RealtimeModelV4ClientSecretResult
{
    /// <summary>Creates a client secret result.</summary>
    public RealtimeModelV4ClientSecretResult(string token, string url, long? expiresAt = null)
    {
        Token = token ?? throw new ArgumentNullException(nameof(token));
        Url = url ?? throw new ArgumentNullException(nameof(url));
        ExpiresAt = expiresAt;
    }

    /// <summary>The short-lived client secret, safe to expose to client code.</summary>
    public string Token { get; }

    /// <summary>The WebSocket URL to connect to.</summary>
    public string Url { get; }

    /// <summary>Expiry as unix seconds, when known. Maps to <c>expiresAt</c>.</summary>
    public long? ExpiresAt { get; }
}

/// <summary>
/// A realtime model that can create an ephemeral client secret for browser-side WebSocket connections. Maps to the
/// optional <c>RealtimeModelV4.doCreateClientSecret</c>. It is a separate interface because <c>netstandard2.0</c>
/// has no default interface members.
/// </summary>
public interface IClientSecretRealtimeModel : IRealtimeModel
{
    /// <summary>Creates an ephemeral client secret. Maps to <c>doCreateClientSecret</c>.</summary>
    Task<RealtimeModelV4ClientSecretResult> DoCreateClientSecretAsync(
        RealtimeModelV4ClientSecretOptions? options,
        CancellationToken cancellationToken = default
    );
}
