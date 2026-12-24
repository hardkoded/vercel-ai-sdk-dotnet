// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.ElevenLabs;

/// <summary>
/// Speech capabilities the ElevenLabs catalog declares beyond <see cref="SpeechCapabilities"/>. Upstream
/// <c>capabilities.speech.speech</c> and <c>capabilities.speech.streaming</c>.
/// </summary>
public sealed class ElevenLabsSpeechRuntimeCapabilities
{
    /// <summary>Upstream <c>speech</c>.</summary>
    public bool Speech { get; init; }

    /// <summary>Upstream <c>streaming</c>.</summary>
    public ModelCapability Streaming { get; init; } = ModelCapability.Unknown;
}

/// <summary>
/// Transcription capabilities the ElevenLabs catalog declares beyond <see cref="TranscriptionCapabilities"/>.
/// Upstream <c>capabilities.transcription.timestamps</c>, <c>capabilities.transcription.languageDetection</c> and
/// <c>capabilities.transcription.turnPrediction</c>.
/// </summary>
public sealed class ElevenLabsTranscriptionRuntimeCapabilities
{
    /// <summary>Upstream <c>timestamps</c>.</summary>
    public ModelCapability Timestamps { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>languageDetection</c>.</summary>
    public ModelCapability LanguageDetection { get; init; } = ModelCapability.Unknown;

    /// <summary>Upstream <c>turnPrediction</c>.</summary>
    public ModelCapability TurnPrediction { get; init; } = ModelCapability.Unknown;
}

/// <summary>
/// Result of <see cref="ElevenLabsModelCapabilitiesLookup.Get"/>: the shared metadata plus the capability keys
/// <see cref="ModelCapabilities"/> does not declare.
/// </summary>
public sealed class ElevenLabsModelCapabilitiesResult : ModelCapabilitiesResult
{
    /// <summary>Creates the result.</summary>
    public ElevenLabsModelCapabilitiesResult(
        ModelCapabilitiesResult metadata,
        ElevenLabsSpeechRuntimeCapabilities? speech,
        ElevenLabsTranscriptionRuntimeCapabilities? transcription
    )
        : base(metadata.Provider, metadata.ModelId, metadata.Endpoints)
    {
        Speech = speech;
        Transcription = transcription;
    }

    /// <summary>Extra speech capabilities. Null when the model has no speech endpoint.</summary>
    public ElevenLabsSpeechRuntimeCapabilities? Speech { get; }

    /// <summary>Extra transcription capabilities. Null when the model has no transcription endpoint.</summary>
    public ElevenLabsTranscriptionRuntimeCapabilities? Transcription { get; }
}

/// <summary>Public model capability lookup. Upstream <c>elevenLabsModelCapabilities</c>.</summary>
public static class ElevenLabsModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Speech = ElevenLabsProviderOptions.Speech,
        Transcription = ElevenLabsProviderOptions.Transcription,
    };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ElevenLabsModelCapabilitiesResult? Get(string modelId)
    {
        if (
            !ElevenLabsModelCatalog.ElevenLabsModelCatalogEntries.TryGetValue(
                modelId,
                out var entry
            )
        )
        {
            return null;
        }

        var catalog = new Dictionary<string, ModelEntry<object>>(StringComparer.Ordinal)
        {
            [modelId] = new ModelEntry<object>
            {
                Capabilities = new ModelCapabilities
                {
                    Speech = entry.Speech is null
                        ? null
                        : new SpeechCapabilities { Instructions = entry.Speech.Instructions },
                    Transcription = entry.Transcription is null
                        ? null
                        : new TranscriptionCapabilities
                        {
                            Transcription = entry.Transcription.Transcription,
                            Streaming = entry.Transcription.Streaming,
                            Duration = entry.Transcription.Duration,
                            Segments = entry.Transcription.Segments,
                            Language = entry.Transcription.Language,
                        },
                },
                ProviderOptions = entry.ProviderOptions,
            },
        };
        var metadata = GetModelCapabilities.Invoke(
            "elevenlabs",
            modelId,
            catalog,
            s_providerOptions
        );
        if (metadata is null)
        {
            return null;
        }

        return new ElevenLabsModelCapabilitiesResult(
            metadata,
            entry.Speech is null
                ? null
                : new ElevenLabsSpeechRuntimeCapabilities
                {
                    Speech = entry.Speech.Speech,
                    Streaming = entry.Speech.Streaming,
                },
            entry.Transcription is null
                ? null
                : new ElevenLabsTranscriptionRuntimeCapabilities
                {
                    Timestamps = entry.Transcription.Timestamps,
                    LanguageDetection = entry.Transcription.LanguageDetection,
                    TurnPrediction = entry.Transcription.TurnPrediction,
                }
        );
    }
}
