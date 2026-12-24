// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.AmazonBedrock;
using Vercel.AI.Provider;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/amazon-bedrock.mjs</c>.</summary>
internal static class AmazonBedrock
{
    /// <summary>Upstream <c>amazonBedrockDocs</c>.</summary>
    public static ProviderDocs AmazonBedrockDocs { get; } =
        new(
            "docs/articles/models/amazon-bedrock.md",
            Models(AmazonBedrockModelCatalog.Entries),
            [
                new(
                    "amazon-bedrock-language",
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
                    "amazon-bedrock-embedding",
                    model => model.Capabilities?.Embedding,
                    [
                        CapabilityColumn.Of<EmbeddingCapabilities>(
                            "Default Dimensions",
                            value => value.DefaultDimensions,
                            CapabilityColumn.Text
                        ),
                        CapabilityColumn.Of<EmbeddingCapabilities>("Custom Dimensions", value =>
                            value.CustomDimensions
                        ),
                    ]
                ),
                new(
                    "amazon-bedrock-reranking",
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
                new(
                    "amazon-bedrock-image",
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
                    "amazon-bedrock-anthropic",
                    model => model.Capabilities?.Language,
                    [
                        CapabilityColumn.Of<LanguageCapabilities>("Image Input", value =>
                            value.Inputs.Image
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Object Generation", value =>
                            value.ObjectGeneration
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Tool Usage", value =>
                            value.Tools.Usage
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Computer Use", value =>
                            ((AmazonBedrockToolCapabilities)value.Tools).ComputerUse
                        ),
                        CapabilityColumn.Of<LanguageCapabilities>("Reasoning", value =>
                            value.Reasoning.Support
                        ),
                    ]
                )
                {
                    Entries = Models(AmazonBedrockModelCatalog.AnthropicEntries),
                },
                new(
                    "amazon-bedrock-mantle",
                    model => model.Capabilities?.Language,
                    [
                        CapabilityColumn.Of<AmazonBedrockMantleLanguageCapabilities>(
                            "Chat Completions",
                            value => value.Endpoints.ChatCompletions
                        ),
                        CapabilityColumn.Of<AmazonBedrockMantleLanguageCapabilities>(
                            "Responses API",
                            value => value.Endpoints.Responses
                        ),
                    ]
                )
                {
                    Entries = Models(AmazonBedrockModelCatalog.MantleEntries),
                },
            ]
        )
        {
            ProviderOptions =
            [
                new("language", AmazonBedrockProviderOptions.Language),
                new("embedding", AmazonBedrockProviderOptions.Embedding),
                new("image", AmazonBedrockProviderOptions.Image),
                new("reranking", AmazonBedrockProviderOptions.Reranking),
            ],
            ProviderOptionTables = [new("amazon-bedrock-provider-options")],
        };

    private static List<CatalogModel> Models<TRequestConfig>(
        IReadOnlyDictionary<string, ModelEntry<TRequestConfig>> catalog
    )
        where TRequestConfig : class =>
        [.. catalog.Select(pair => new CatalogModel(pair.Key, pair.Value.Capabilities))];
}
