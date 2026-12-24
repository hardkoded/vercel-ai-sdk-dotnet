// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.BlackForestLabs;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/black-forest-labs.mjs</c>.</summary>
internal static class BlackForestLabs
{
    /// <summary>Upstream <c>blackForestLabsDocs</c>.</summary>
    public static ProviderDocs BlackForestLabsDocs { get; } =
        new(
            "docs/articles/models/black-forest-labs.md",
            CatalogModel.From(BlackForestLabsModelCatalog.Entries),
            [
                new(
                    "black-forest-labs-image",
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
                    "black-forest-labs-video",
                    model => model.Capabilities?.Video,
                    [
                        CapabilityColumn.Of<VideoCapabilities>(
                            "Description",
                            x => x.Description,
                            CapabilityColumn.TextOrNotDeclared
                        ),
                        .. CapabilityColumn.Video,
                    ]
                ),
            ]
        )
        {
            ProviderOptions =
            [
                new("image", BlackForestLabsProviderOptions.Image),
                new("video", BlackForestLabsProviderOptions.Video),
            ],
            ProviderOptionTables = [new("black-forest-labs-provider-options")],
        };
}
