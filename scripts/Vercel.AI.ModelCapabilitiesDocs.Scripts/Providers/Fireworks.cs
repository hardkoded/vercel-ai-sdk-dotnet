// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Fireworks;
using Vercel.AI.Provider;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/fireworks.mjs</c>.</summary>
internal static class Fireworks
{
    /// <summary>Upstream <c>fireworksDocs</c>.</summary>
    public static ProviderDocs FireworksDocs { get; } =
        new(
            "docs/articles/models/fireworks.md",
            Models(
                FireworksModelCatalog.Entries.Where(pair =>
                    !FireworksModelCatalog.StabilityEntries.ContainsKey(pair.Key)
                )
            ),
            [
                new(
                    "fireworks-language",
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
                    "fireworks-embedding",
                    model => model.Capabilities?.Embedding,
                    [
                        CapabilityColumn.Of<EmbeddingCapabilities>(
                            "Dimensions",
                            value => value.DefaultDimensions,
                            CapabilityColumn.Text
                        ),
                        CapabilityColumn.Of<FireworksEmbeddingCapabilities>(
                            "Max Tokens",
                            value => value.MaxTokens,
                            CapabilityColumn.Text
                        ),
                    ]
                ),
                new(
                    "fireworks-image",
                    model => model.Capabilities?.Image,
                    [
                        CapabilityColumn.Of<FireworksImageCapabilities>(
                            "Dimensions Specification",
                            value => value.Size,
                            value => value is true ? "Size" : "Aspect Ratio"
                        ),
                        CapabilityColumn.Of<FireworksImageCapabilities>("Image Editing", value =>
                            value.FileInput
                        ),
                    ]
                ),
                new("fireworks-stability", model => model.Capabilities?.Image, [])
                {
                    Entries = Models(FireworksModelCatalog.StabilityEntries),
                },
            ]
        )
        {
            ProviderOptions =
            [
                new("language", FireworksProviderOptions.Language),
                new("embedding", FireworksProviderOptions.Embedding),
                new("image", FireworksProviderOptions.Image),
            ],
            ProviderOptionTables = [new("fireworks-provider-options")],
        };

    private static List<CatalogModel> Models(
        IEnumerable<KeyValuePair<string, ModelEntry<object>>> catalog
    ) => [.. catalog.Select(pair => new CatalogModel(pair.Key, pair.Value.Capabilities))];
}
