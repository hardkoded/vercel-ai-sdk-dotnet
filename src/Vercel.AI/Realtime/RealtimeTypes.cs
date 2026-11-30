// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI;

/// <summary>
/// Response shape for the realtime setup/token endpoint. Maps to <c>RealtimeSetupResponse</c>.
/// </summary>
public sealed class RealtimeSetupResponse
{
    /// <summary>Creates a setup response.</summary>
    public RealtimeSetupResponse(string token, string url)
    {
        Token = token ?? throw new ArgumentNullException(nameof(token));
        Url = url ?? throw new ArgumentNullException(nameof(url));
    }

    /// <summary>The client secret.</summary>
    public string Token { get; }

    /// <summary>The WebSocket URL.</summary>
    public string Url { get; }

    /// <summary>Expiry, when the endpoint reports one.</summary>
    public double? ExpiresAt { get; init; }

    /// <summary>Tool definitions to configure the session with.</summary>
    public IReadOnlyList<RealtimeModelV4ToolDefinition>? Tools { get; init; }
}
