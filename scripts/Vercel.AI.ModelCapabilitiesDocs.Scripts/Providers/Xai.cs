// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Xai;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>The <c>xai</c> entry written inline in upstream <c>providers</c> of <c>model-capabilities-docs/providers.mjs</c>.</summary>
internal static class Xai
{
    /// <summary>The <c>xai-model-catalog.ts</c> entry of upstream <c>providers</c>.</summary>
    public static ProviderDocs XaiDocs { get; } =
        new(
            "docs/articles/models/xai.md",
            [
                .. XaiModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    null,
                    pair.Value
                )),
            ],
            [
                new(
                    "xai-language",
                    model => Entry(model).Language,
                    [
                        .. CapabilityColumn.Language,
                        CapabilityColumn.Of<LanguageCapabilities>("Reasoning", value =>
                            value.Reasoning.Support
                        ),
                    ]
                ),
                new(
                    "xai-image",
                    model => Entry(model).Image,
                    [
                        CapabilityColumn.Of<XaiImageCapabilities>(
                            "Resolution",
                            value => value.Resolutions,
                            CapabilityColumn.CodeList
                        ),
                        CapabilityColumn.Of<XaiImageCapabilities>(
                            "Aspect Ratios",
                            value => value.AspectRatios,
                            CapabilityColumn.CodeList
                        ),
                        CapabilityColumn.Of<XaiImageCapabilities>("Image Editing", value =>
                            value.FileInput
                        ),
                    ]
                ),
                new(
                    "xai-speech",
                    model => Entry(model).Speech,
                    [
                        CapabilityColumn.Of<XaiSpeechCapabilities>("Language", value =>
                            value.Language
                        ),
                        CapabilityColumn.Of<XaiSpeechCapabilities>("Speed", value => value.Speed),
                        CapabilityColumn.Of<XaiSpeechCapabilities>(
                            "Output Formats",
                            value => value.OutputFormats,
                            CapabilityColumn.Join
                        ),
                    ]
                )
                {
                    FormatModelId = DefaultModelId,
                },
                new(
                    "xai-transcription",
                    model => Entry(model).Transcription,
                    [
                        CapabilityColumn.Of<XaiTranscriptionCapabilities>(
                            "Request/Response",
                            value => value.Transcription
                        ),
                        CapabilityColumn.Of<XaiTranscriptionCapabilities>("Streaming", value =>
                            value.Streaming
                        ),
                        CapabilityColumn.Of<XaiTranscriptionCapabilities>(
                            "Word Timestamps",
                            value => value.WordTimestamps
                        ),
                        CapabilityColumn.Of<XaiTranscriptionCapabilities>("Diarization", value =>
                            value.Diarization
                        ),
                        CapabilityColumn.Of<XaiTranscriptionCapabilities>("Multichannel", value =>
                            value.Multichannel
                        ),
                    ]
                )
                {
                    FormatModelId = DefaultModelId,
                },
            ]
        );

    // Upstream formatModelId: the empty model id selects the provider's default model.
    private static string DefaultModelId(string modelId) =>
        modelId.Length == 0 ? "default" : modelId;

    private static XaiModelEntry Entry(CatalogModel model) => (XaiModelEntry)model.Entry!;
}
