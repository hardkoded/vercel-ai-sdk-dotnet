// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Provider;

/// <summary>
/// Provider-specific setup for the WebRTC event channel. Maps to the result of
/// <c>RealtimeModelV4.getWebRTCConfig</c>.
/// </summary>
public sealed class RealtimeModelV4WebRTCConfig
{
    /// <summary>Creates a WebRTC config.</summary>
    public RealtimeModelV4WebRTCConfig(string dataChannelLabel)
    {
        DataChannelLabel = dataChannelLabel
            ?? throw new ArgumentNullException(nameof(dataChannelLabel));
    }

    /// <summary>The label of the data channel the client opens.</summary>
    public string DataChannelLabel { get; }
}
