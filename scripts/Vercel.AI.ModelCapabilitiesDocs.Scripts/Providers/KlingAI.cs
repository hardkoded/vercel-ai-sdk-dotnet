// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.KlingAI;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/klingai.mjs</c>.</summary>
internal static class KlingAI
{
    /// <summary>Upstream <c>klingaiDocs</c>.</summary>
    public static ProviderDocs KlingAIDocs { get; } =
        new(
            "docs/articles/models/kling-ai.md",
            CatalogModel.From(KlingAIModelCatalog.Entries),
            [
                new(
                    "klingai-image",
                    model => model.Capabilities?.Image,
                    [
                        CapabilityColumn.Of<ImageCapabilities>("Image Editing", x => x.FileInput),
                        CapabilityColumn.Of<ImageCapabilities>("Mask Input", x => x.MaskInput),
                        CapabilityColumn.Of<ImageCapabilities>(
                            "Sizes",
                            x => (object?)x.Sizes ?? x.SizesDescription,
                            CapabilityColumn.ListOrDescriptionOrNotDeclared
                        ),
                        CapabilityColumn.Of<ImageCapabilities>(
                            "Max Images Per Call",
                            x => x.MaxImagesPerCall,
                            CapabilityColumn.TextOrNotDeclared
                        ),
                    ]
                ),
                new(
                    "klingai-v4",
                    model => model.Capabilities?.Video,
                    [
                        CapabilityColumn.Of<VideoCapabilities>(
                            "Description",
                            x => x.Description,
                            CapabilityColumn.TextOrNotDeclared
                        ),
                        .. CapabilityColumn.Video,
                    ]
                )
                {
                    Filter = model => Mode(model) == "v4",
                },
                new(
                    "klingai-t2v",
                    model => model.Capabilities?.Video,
                    [
                        CapabilityColumn.Of<VideoCapabilities>(
                            "Description",
                            x => x.Description,
                            CapabilityColumn.TextOrNotDeclared
                        ),
                        .. CapabilityColumn.Video,
                    ]
                )
                {
                    Filter = model => Mode(model) == "t2v",
                },
                new(
                    "klingai-i2v",
                    model => model.Capabilities?.Video,
                    [
                        CapabilityColumn.Of<VideoCapabilities>(
                            "Description",
                            x => x.Description,
                            CapabilityColumn.TextOrNotDeclared
                        ),
                        .. CapabilityColumn.Video,
                    ]
                )
                {
                    Filter = model => Mode(model) == "i2v",
                },
                new(
                    "klingai-motion-control",
                    model => model.Capabilities?.Video,
                    [
                        CapabilityColumn.Of<VideoCapabilities>(
                            "Description",
                            x => x.Description,
                            CapabilityColumn.TextOrNotDeclared
                        ),
                        .. CapabilityColumn.Video,
                    ]
                )
                {
                    Filter = model => Mode(model) == "motion-control",
                },
            ]
        )
        {
            ProviderOptions =
            [
                new("image", KlingAIProviderOptions.Image),
                new("video", KlingAIProviderOptions.Video),
            ],
            ProviderOptionTables = [new("klingai-provider-options")],
        };

    private static string? Mode(CatalogModel model) =>
        ((ModelEntry<KlingAIRequestConfig>)model.Entry!).RequestConfig?.Video?.Mode;
}
