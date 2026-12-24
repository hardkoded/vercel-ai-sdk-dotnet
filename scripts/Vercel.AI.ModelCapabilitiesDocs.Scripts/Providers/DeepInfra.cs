// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.DeepInfra;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/deepinfra.mjs</c>.</summary>
internal static class DeepInfra
{
    /// <summary>Upstream <c>deepinfraDocs</c>.</summary>
    public static ProviderDocs DeepInfraDocs { get; } =
        new(
            "docs/articles/models/deepinfra.md",
            CatalogModel.From(DeepInfraModelCatalog.Entries),
            [
                new(
                    "deepinfra-language",
                    model => model.Capabilities?.Language,
                    [
                        CapabilityColumn.Of<LanguageCapabilities>("Image Input", x =>
                            x.Inputs.Image
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Object Generation", x =>
                            x.ObjectGeneration
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Tool Usage", x => x.Tools.Usage),
                        CapabilityColumn.Of<LanguageCapabilities>("Tool Streaming", x =>
                            x.Tools.Streaming
                        ),
                    ]
                ),
                new(
                    "deepinfra-image",
                    model => model.Capabilities?.Image,
                    [
                        CapabilityColumn.Of<ImageCapabilities>(
                            "Dimensions Specification",
                            x => x.DimensionSpecification,
                            CapabilityColumn.TextOrNotDeclared
                        ),
                        CapabilityColumn.Of<ImageCapabilities>(
                            "Notes",
                            x => x.Notes,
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
                    "deepinfra-embedding",
                    model => model.Capabilities?.Embedding,
                    [
                        CapabilityColumn.Of<DeepInfraEmbeddingCapabilities>(
                            "Dimensions",
                            x => x.DefaultDimensions,
                            CapabilityColumn.Text
                        ),
                        CapabilityColumn.Of<DeepInfraEmbeddingCapabilities>(
                            "Max Tokens",
                            x => x.MaxTokens,
                            CapabilityColumn.TextOrNotDeclared
                        ),
                    ]
                ),
            ]
        )
        {
            ProviderOptions =
            [
                new("embedding", DeepInfraProviderOptions.Embedding),
                new("language", DeepInfraProviderOptions.Language),
                new("image", DeepInfraProviderOptions.Image),
            ],
            ProviderOptionTables = [new("deepinfra-provider-options")],
        };
}
