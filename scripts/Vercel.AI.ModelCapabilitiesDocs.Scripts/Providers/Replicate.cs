// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Replicate;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/replicate.mjs</c>.</summary>
internal static class Replicate
{
    /// <summary>Upstream <c>replicateDocs</c>.</summary>
    public static ProviderDocs ReplicateDocs { get; } =
        new(
            "docs/articles/models/replicate.md",
            CatalogModel.From(ReplicateModelCatalog.Entries),
            [
                new(
                    "replicate-image",
                    model => model.Capabilities?.Image,
                    [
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
                new("replicate-video", model => model.Capabilities?.Video, CapabilityColumn.Video),
            ]
        )
        {
            ProviderOptions =
            [
                new("image", ReplicateProviderOptions.Image),
                new("video", ReplicateProviderOptions.Video),
            ],
            ProviderOptionTables = [new("replicate-provider-options")],
        };
}
