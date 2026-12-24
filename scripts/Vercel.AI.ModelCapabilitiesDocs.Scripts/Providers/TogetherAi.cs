// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.TogetherAI;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/togetherai.mjs</c>.</summary>
internal static class TogetherAi
{
    /// <summary>Upstream <c>togetheraiDocs</c>.</summary>
    public static ProviderDocs TogetherAiDocs { get; } =
        new(
            "docs/articles/models/together-ai.md",
            Models(TogetherAIModelCatalog.Entries),
            [
                new(
                    "togetherai-language",
                    model => model.Capabilities?.Language,
                    [
                        CapabilityColumn.Of<LanguageCapabilities>("Image Input", language =>
                            language.Inputs.Image
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Object Generation", language =>
                            language.ObjectGeneration
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Tool Usage", language =>
                            language.Tools.Usage
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Tool Streaming", language =>
                            language.Tools.Streaming
                        ),
                    ]
                ),
                new(
                    "togetherai-image-editing",
                    model => model.Capabilities?.Image,
                    [
                        CapabilityColumn.Of<TogetherAIImageCapabilities>(
                            "Description",
                            value => value.EditingDescription,
                            CapabilityColumn.Text
                        ),
                    ]
                )
                {
                    Filter = model =>
                        (
                            model.Capabilities?.Image as TogetherAIImageCapabilities
                        )?.EditingDescription
                            is not null,
                },
                new(
                    "togetherai-image",
                    model => model.Capabilities?.Image,
                    [
                        CapabilityColumn.Of<ImageCapabilities>(
                            "Sizes",
                            image => image.SizesDescription ?? string.Join(", ", image.Sizes!),
                            CapabilityColumn.Text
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
                            value => value is null ? "Not declared" : CapabilityColumn.Text(value)
                        ),
                    ]
                ),
                new(
                    "togetherai-embedding",
                    model => model.Capabilities?.Embedding,
                    [
                        CapabilityColumn.Of<EmbeddingCapabilities>(
                            "Dimensions",
                            value => value.DefaultDimensions,
                            CapabilityColumn.Text
                        ),
                        CapabilityColumn.Of<TogetherAIEmbeddingCapabilities>(
                            "Max Tokens",
                            value => value.MaxTokens,
                            CapabilityColumn.Text
                        ),
                    ]
                ),
                new(
                    "togetherai-reranking",
                    model => model.Capabilities?.Reranking,
                    [
                        CapabilityColumn.Of<RerankingCapabilities>("Text Documents", value =>
                            value.Documents.Text
                        ),
                        CapabilityColumn.Of<RerankingCapabilities>("Object Documents", value =>
                            value.Documents.Object
                        ),
                        CapabilityColumn.Of<RerankingCapabilities>("Top N", value => value.TopN),
                    ]
                ),
            ]
        )
        {
            ProviderOptions =
            [
                new("embedding", TogetherAIProviderOptions.Embedding),
                new("language", TogetherAIProviderOptions.Language),
                new("image", TogetherAIProviderOptions.Image),
                new("reranking", TogetherAIProviderOptions.Reranking),
            ],
            ProviderOptionTables = [new("togetherai-provider-options")],
        };

    private static List<CatalogModel> Models(
        IEnumerable<KeyValuePair<string, ModelEntry<object>>> catalog
    ) => [.. catalog.Select(pair => new CatalogModel(pair.Key, pair.Value.Capabilities))];
}
