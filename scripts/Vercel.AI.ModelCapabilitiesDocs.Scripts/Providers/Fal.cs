// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Fal;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/fal.mjs</c>.</summary>
internal static class Fal
{
    /// <summary>Upstream <c>falDocs</c>.</summary>
    public static ProviderDocs FalDocs { get; } =
        new(
            "docs/articles/models/fal.md",
            CatalogModel.From(FalModelCatalog.Entries),
            [
                new(
                    "fal-image",
                    model => model.Capabilities?.Image,
                    [
                        CapabilityColumn.Of<ImageCapabilities>(
                            "Description",
                            x => x.Description,
                            CapabilityColumn.TextOrNotDeclared
                        ),
                        CapabilityColumn.Of<ImageCapabilities>(
                            "Sizes",
                            x => (object?)x.Sizes ?? x.SizesDescription,
                            CapabilityColumn.ListOrDescription
                        ),
                        CapabilityColumn.Of<ImageCapabilities>("Image Editing", x => x.FileInput),
                        CapabilityColumn.Of<ImageCapabilities>("Mask Input", x => x.MaskInput),
                        CapabilityColumn.Of<ImageCapabilities>(
                            "Max Images Per Call",
                            x => x.MaxImagesPerCall,
                            CapabilityColumn.TextOrNotDeclared
                        ),
                    ]
                ),
                new(
                    "fal-speech",
                    model => model.Capabilities?.Speech,
                    [
                        CapabilityColumn.Of<SpeechCapabilities>(
                            "Description",
                            x => x.Description,
                            CapabilityColumn.TextOrNotDeclared
                        ),
                        CapabilityColumn.Of<SpeechCapabilities>("Instructions", x =>
                            x.Instructions
                        ),
                    ]
                ),
                new(
                    "fal-transcription",
                    model => model.Capabilities?.Transcription,
                    [
                        CapabilityColumn.Of<TranscriptionCapabilities>("Transcription", x =>
                            x.Transcription
                        ),
                        CapabilityColumn.Of<TranscriptionCapabilities>("Streaming", x =>
                            x.Streaming
                        ),
                        CapabilityColumn.Of<TranscriptionCapabilities>("Duration", x => x.Duration),
                        CapabilityColumn.Of<TranscriptionCapabilities>("Segments", x => x.Segments),
                        CapabilityColumn.Of<TranscriptionCapabilities>("Language", x => x.Language),
                    ]
                ),
                new("fal-video", model => model.Capabilities?.Video, CapabilityColumn.Video),
            ]
        )
        {
            ProviderOptions =
            [
                new("image", FalProviderOptions.Image),
                new("speech", FalProviderOptions.Speech),
                new("transcription", FalProviderOptions.Transcription),
                new("video", FalProviderOptions.Video),
            ],
            ProviderOptionTables = [new("fal-provider-options")],
        };
}
