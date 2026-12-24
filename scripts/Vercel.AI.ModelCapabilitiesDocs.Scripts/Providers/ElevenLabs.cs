// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ElevenLabs;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/elevenlabs.mjs</c>.</summary>
internal static class ElevenLabs
{
    /// <summary>Upstream <c>elevenLabsDocs</c>.</summary>
    public static ProviderDocs ElevenLabsDocs { get; } =
        new(
            "docs/articles/models/elevenlabs.md",
            [
                .. ElevenLabsModelCatalog.ElevenLabsModelCatalogEntries.Select(
                    pair => new CatalogModel(pair.Key, null, pair.Value)
                ),
            ],
            [
                new(
                    "elevenlabs-speech",
                    model => ((ElevenLabsModelEntry)model.Entry!).Speech,
                    [
                        CapabilityColumn.Of<ElevenLabsSpeechCapabilities>("Speech", value =>
                            value.Speech
                        ),
                        CapabilityColumn.Of<ElevenLabsSpeechCapabilities>(
                            "Streaming Speech",
                            value => value.Streaming
                        ),
                        CapabilityColumn.Of<ElevenLabsSpeechCapabilities>("Instructions", value =>
                            value.Instructions
                        ),
                    ]
                ),
                new(
                    "elevenlabs-transcription",
                    model => ((ElevenLabsModelEntry)model.Entry!).Transcription,
                    [
                        CapabilityColumn.Of<ElevenLabsTranscriptionCapabilities>(
                            "Transcription",
                            value => value.Transcription
                        ),
                        CapabilityColumn.Of<ElevenLabsTranscriptionCapabilities>(
                            "Streaming",
                            value => value.Streaming
                        ),
                        CapabilityColumn.Of<ElevenLabsTranscriptionCapabilities>(
                            "Duration",
                            value => value.Duration
                        ),
                        CapabilityColumn.Of<ElevenLabsTranscriptionCapabilities>(
                            "Segments",
                            value => value.Segments
                        ),
                        CapabilityColumn.Of<ElevenLabsTranscriptionCapabilities>(
                            "Language",
                            value => value.Language
                        ),
                    ]
                ),
                new(
                    "elevenlabs-streaming-transcription",
                    model => ((ElevenLabsModelEntry)model.Entry!).Transcription,
                    [
                        CapabilityColumn.Of<ElevenLabsTranscriptionCapabilities>(
                            "Streaming Transcription",
                            value => value.Streaming
                        ),
                        CapabilityColumn.Of<ElevenLabsTranscriptionCapabilities>(
                            "Timestamps",
                            value => value.Timestamps
                        ),
                        CapabilityColumn.Of<ElevenLabsTranscriptionCapabilities>(
                            "Language Detection",
                            value => value.LanguageDetection
                        ),
                        CapabilityColumn.Of<ElevenLabsTranscriptionCapabilities>(
                            "Turn Prediction",
                            value => value.TurnPrediction
                        ),
                    ]
                )
                {
                    Filter = model =>
                        ((ElevenLabsModelEntry)model.Entry!).Transcription?.Streaming.IsSupported
                        == true,
                },
            ]
        )
        {
            ProviderOptions =
            [
                new("speech", ElevenLabsProviderOptions.Speech),
                new("transcription", ElevenLabsProviderOptions.Transcription),
            ],
            ProviderOptionTables = [new("elevenlabs-provider-options")],
        };
}
