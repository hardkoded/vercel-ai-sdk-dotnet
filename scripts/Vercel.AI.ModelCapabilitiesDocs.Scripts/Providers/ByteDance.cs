// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ByteDance;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/bytedance.mjs</c>.</summary>
internal static class ByteDance
{
    /// <summary>Upstream <c>bytedanceDocs</c>.</summary>
    public static ProviderDocs ByteDanceDocs { get; } =
        new(
            "docs/articles/models/bytedance.md",
            CatalogModel.From(ByteDanceModelCatalog.Entries),
            [
                new(
                    "bytedance-image",
                    model => model.Capabilities?.Image,
                    [
                        CapabilityColumn.Of<ImageCapabilities>(
                            "Name",
                            x => x.Name,
                            CapabilityColumn.TextOrNotDeclared
                        ),
                        CapabilityColumn.Of<ImageCapabilities>(
                            "Capabilities",
                            x => x.Description,
                            CapabilityColumn.TextOrNotDeclared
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
                    "bytedance-video",
                    model => model.Capabilities?.Video,
                    [
                        CapabilityColumn.Of<VideoCapabilities>(
                            "Name",
                            x => x.Name,
                            CapabilityColumn.TextOrNotDeclared
                        ),
                        CapabilityColumn.Of<VideoCapabilities>(
                            "Capabilities",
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
                new("image", ByteDanceProviderOptions.Image),
                new("video", ByteDanceProviderOptions.Video),
            ],
            ProviderOptionTables = [new("bytedance-provider-options")],
        };
}
