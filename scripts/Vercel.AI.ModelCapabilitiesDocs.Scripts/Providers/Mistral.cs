// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Mistral;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>The <c>mistral</c> entry written inline in upstream <c>providers</c> of <c>model-capabilities-docs/providers.mjs</c>.</summary>
internal static class Mistral
{
    /// <summary>The <c>mistral-model-catalog.ts</c> entry of upstream <c>providers</c>.</summary>
    public static ProviderDocs MistralDocs { get; } =
        new(
            "docs/articles/models/mistral.md",
            [
                .. MistralModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    null,
                    pair.Value
                )),
            ],
            [
                new(
                    "mistral-language",
                    model => Entry(model).Language?.Language,
                    [
                        CapabilityColumn.Of<MistralLanguageCapabilities>("Image Input", value =>
                            value.Inputs.Image
                        ),
                        CapabilityColumn.Of<MistralLanguageCapabilities>("Tool Usage", value =>
                            value.Tools.Usage
                        ),
                    ]
                ),
                new(
                    "mistral-transcription",
                    model => Entry(model).Transcription?.Transcription,
                    [
                        CapabilityColumn.Of<MistralTranscriptionCapabilities>("Timestamps", value =>
                            value.Timestamps
                        ),
                        CapabilityColumn.Of<MistralTranscriptionCapabilities>(
                            "Diarization",
                            value => value.Diarization
                        ),
                        CapabilityColumn.Of<MistralTranscriptionCapabilities>(
                            "Context Bias",
                            value => value.ContextBias
                        ),
                    ]
                ),
                new(
                    "mistral-speech",
                    model => Entry(model).Speech?.Speech,
                    [
                        CapabilityColumn.Of<MistralSpeechCapabilities>("Saved Voices", value =>
                            value.SavedVoices
                        ),
                        CapabilityColumn.Of<MistralSpeechCapabilities>("Reference Audio", value =>
                            value.ReferenceAudio
                        ),
                        CapabilityColumn.Of<MistralSpeechCapabilities>("Non-Streaming", value =>
                            value.NonStreaming
                        ),
                    ]
                ),
                new(
                    "mistral-embedding",
                    model => Entry(model).Embedding?.Embedding,
                    [
                        CapabilityColumn.Of<EmbeddingCapabilities>(
                            "Default Dimensions",
                            value => value.DefaultDimensions,
                            CapabilityColumn.Text
                        ),
                    ]
                ),
            ]
        );

    private static MistralModelEntry Entry(CatalogModel model) => (MistralModelEntry)model.Entry!;
}
