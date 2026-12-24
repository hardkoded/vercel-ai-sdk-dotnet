// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.FishAudio;
using Vercel.AI.Provider;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/fish-audio.mjs</c>.</summary>
internal static class FishAudio
{
    /// <summary>Upstream <c>fishAudioDocs</c>.</summary>
    public static ProviderDocs FishAudioDocs { get; } =
        new(
            "docs/articles/models/fish-audio.md",
            [
                .. FishAudioModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    pair.Value.Capabilities
                )),
            ],
            [
                new(
                    "fish-audio-speech",
                    model => model.Capabilities?.Speech,
                    [
                        CapabilityColumn.Of<FishAudioSpeechCapabilities>(
                            "Multi-Speaker",
                            c => c.MultiSpeaker,
                            Declared
                        ),
                        CapabilityColumn.Of<FishAudioSpeechCapabilities>(
                            "Loudness Normalization",
                            c => c.NormalizeLoudness,
                            Declared
                        ),
                        CapabilityColumn.Of<FishAudioSpeechCapabilities>("Instructions", c =>
                            c.Instructions
                        ),
                    ]
                ),
                new(
                    "fish-audio-transcription",
                    model => model.Capabilities?.Transcription,
                    [
                        CapabilityColumn.Of<TranscriptionCapabilities>("Transcription", c =>
                            c.Transcription
                        ),
                        CapabilityColumn.Of<TranscriptionCapabilities>("Streaming", c =>
                            c.Streaming
                        ),
                        CapabilityColumn.Of<TranscriptionCapabilities>("Duration", c => c.Duration),
                        CapabilityColumn.Of<TranscriptionCapabilities>("Segments", c => c.Segments),
                        CapabilityColumn.Of<TranscriptionCapabilities>("Language", c => c.Language),
                    ]
                ),
            ]
        )
        {
            ProviderOptions =
            [
                new("speech", FishAudioProviderOptions.Speech),
                new("transcription", FishAudioProviderOptions.Transcription),
            ],
            ProviderOptionTables = [new("fish-audio-provider-options")],
        };

    private static string Declared(object? value) =>
        value is ModelCapability { IsUnknown: true }
            ? "Not declared"
            : RenderTables.FormatSupport(value);
}
