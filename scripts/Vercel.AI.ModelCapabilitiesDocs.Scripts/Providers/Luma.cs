// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Luma;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/luma.mjs</c>.</summary>
internal static class Luma
{
    /// <summary>Upstream <c>lumaDocs</c>.</summary>
    public static ProviderDocs LumaDocs { get; } =
        new(
            "docs/articles/models/luma.md",
            CatalogModel.From(LumaModelCatalog.Entries),
            [
                new(
                    "luma-image",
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
            ]
        )
        {
            ProviderOptions = [new("image", LumaProviderOptions.Image)],
            ProviderOptionTables = [new("luma-provider-options")],
        };
}
