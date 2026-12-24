// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Prodia;
using Vercel.AI.Provider;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/prodia.mjs</c>.</summary>
internal static class Prodia
{
    /// <summary>Upstream <c>prodiaDocs</c>.</summary>
    public static ProviderDocs ProdiaDocs { get; } =
        new(
            "docs/articles/models/prodia.md",
            [
                .. ProdiaModelCatalog.Entries.Select(pair => new CatalogModel(
                    pair.Key,
                    pair.Value.Capabilities
                )),
            ],
            [
                new(
                    "prodia-image",
                    model => model.Capabilities?.Image,
                    [
                        CapabilityColumn.Of<ImageCapabilities>(
                            "Description",
                            value => value.Description,
                            NotDeclared
                        ),
                        CapabilityColumn.Of<ImageCapabilities>(
                            "Sizes",
                            value => value.Sizes ?? (object?)value.SizesDescription,
                            Sizes
                        ),
                        CapabilityColumn.Of<ImageCapabilities>("Image Editing", value =>
                            value.FileInput
                        ),
                        CapabilityColumn.Of<ImageCapabilities>("Mask Input", value =>
                            value.MaskInput
                        ),
                        CapabilityColumn.Of<ImageCapabilities>(
                            "Max Images Per Call",
                            value => value.MaxImagesPerCall,
                            NotDeclared
                        ),
                    ]
                ),
                new(
                    "prodia-language",
                    model => model.Capabilities?.Language,
                    [
                        CapabilityColumn.Of<ProdiaLanguageCapabilities>("Image Input", value =>
                            value.Inputs.Image
                        ),
                        CapabilityColumn.Of<ProdiaLanguageCapabilities>(
                            "Object Generation",
                            value => value.ObjectGeneration
                        ),
                        CapabilityColumn.Of<ProdiaLanguageCapabilities>("Tool Usage", value =>
                            value.Tools.Usage
                        ),
                        CapabilityColumn.Of<ProdiaLanguageCapabilities>("Tool Streaming", value =>
                            value.Tools.Streaming
                        ),
                        CapabilityColumn.Of<ProdiaLanguageCapabilities>("Text Generation", value =>
                            value.TextGeneration
                        ),
                        CapabilityColumn.Of<ProdiaLanguageCapabilities>("Image Generation", value =>
                            value.ImageGeneration
                        ),
                    ]
                ),
                new(
                    "prodia-video",
                    model => model.Capabilities?.Video,
                    [
                        CapabilityColumn.Of<VideoCapabilities>("Image Input", value =>
                            value.Inputs.Image
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("First Frame", value =>
                            value.Inputs.FirstFrame
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Last Frame", value =>
                            value.Inputs.LastFrame
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Reference Images", value =>
                            value.Inputs.ReferenceImage
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Reference Video", value =>
                            value.Inputs.ReferenceVideo
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Audio", value =>
                            value.GenerateAudio
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Aspect Ratio", value =>
                            value.AspectRatio
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Resolution", value =>
                            value.Resolution
                        ),
                        CapabilityColumn.Of<VideoCapabilities>("Duration", value => value.Duration),
                        CapabilityColumn.Of<VideoCapabilities>("FPS", value => value.Fps),
                        CapabilityColumn.Of<VideoCapabilities>("Seed", value => value.Seed),
                    ]
                ),
            ]
        )
        {
            ProviderOptions =
            [
                new("image", ProdiaProviderOptions.Image),
                new("language", ProdiaProviderOptions.Language),
                new("video", ProdiaProviderOptions.Video),
            ],
            ProviderOptionTables = [new("prodia-provider-options")],
        };

    // Upstream `v => (Array.isArray(v) ? v.join(', ') : v.description)`.
    private static string Sizes(object? value) =>
        value is string description ? description : CapabilityColumn.Join(value);

    // Upstream `v => v ?? 'Not declared'`.
    private static string NotDeclared(object? value) =>
        value is null ? "Not declared" : CapabilityColumn.Text(value);
}
