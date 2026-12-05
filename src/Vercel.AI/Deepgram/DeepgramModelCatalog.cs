// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Deepgram;

/// <summary>Capabilities of a Deepgram transcription model.</summary>
public sealed class DeepgramTranscriptionCapabilities
{
    internal DeepgramTranscriptionCapabilities(bool flux, bool streaming, bool mipOptOut)
    {
        Flux = flux;
        Streaming = streaming;
        MipOptOut = mipOptOut;
    }

    /// <summary>True for Flux models, which only the turn-based <c>/v2/listen</c> WebSocket serves. Maps to <c>requestConfig.transcription.flux</c>.</summary>
    public bool Flux { get; }

    /// <summary>True when the model lists <c>mipOptOut</c> as a supported transcription option.</summary>
    public bool MipOptOut { get; }

    /// <summary>True when the model streams: Nova models over <c>/v1/listen</c> and Flux models over <c>/v2/listen</c>.</summary>
    public bool Streaming { get; }
}

/// <summary>Deepgram model catalog. Maps to <c>deepgram-model-catalog.ts</c>.</summary>
public static class DeepgramModelCatalog
{
    /// <summary>Returns the capabilities of a transcription model id.</summary>
    public static DeepgramTranscriptionCapabilities GetDeepgramTranscriptionModelEntry(
        string modelId
    )
    {
        // Flux models are served only by the turn-based /v2/listen WebSocket; the /v1/listen batch and live endpoints
        // reject them.
        return new DeepgramTranscriptionCapabilities(
            flux: (modelId ?? string.Empty).StartsWith("flux", StringComparison.Ordinal),
            streaming: true,
            mipOptOut: true
        );
    }
}
