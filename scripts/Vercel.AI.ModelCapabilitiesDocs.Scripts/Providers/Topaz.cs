// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Topaz;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/topaz.mjs</c>.</summary>
internal static class Topaz
{
    /// <summary>Upstream <c>topazDocs</c>.</summary>
    public static ProviderDocs TopazDocs { get; } =
        new(
            "docs/articles/models/topaz.md",
            [
                .. TopazModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    pair.Value.Capabilities
                )),
            ],
            [
                new(
                    "topaz-image",
                    model => model.Capabilities?.Image,
                    [
                        CapabilityColumn.Of<ImageCapabilities>("Image Input", c => c.FileInput),
                        CapabilityColumn.Of<ImageCapabilities>("Mask Input", c => c.MaskInput),
                    ]
                ),
                new(
                    "topaz-video",
                    model => model.Capabilities?.Video,
                    [
                        CapabilityColumn.Of<VideoCapabilities>("Video Input", c =>
                            c.Inputs.ReferenceVideo
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Text Input", c => c.Inputs.Text),
                        CapabilityColumn.Of<VideoCapabilities>("Audio Generation", c =>
                            c.GenerateAudio
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Resolution", c => c.Resolution),
                        CapabilityColumn.Of<VideoCapabilities>("FPS", c => c.Fps),
                    ]
                ),
            ]
        )
        {
            ProviderOptions =
            [
                new("image", TopazProviderOptions.Image),
                new("video", TopazProviderOptions.Video),
            ],
            ProviderOptionTables = [new("topaz-provider-options")],
        };
}
