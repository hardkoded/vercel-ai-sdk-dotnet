// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Perplexity;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>The <c>perplexity</c> entry written inline in upstream <c>providers</c> of <c>model-capabilities-docs/providers.mjs</c>.</summary>
internal static class Perplexity
{
    /// <summary>The <c>perplexity-model-catalog.ts</c> entry of upstream <c>providers</c>.</summary>
    public static ProviderDocs PerplexityDocs { get; } =
        new(
            "docs/articles/models/perplexity.md",
            CatalogModel.From(PerplexityModelCatalog.Entries),
            [
                new(
                    "perplexity-language",
                    model => model.Capabilities?.Language,
                    CapabilityColumn.Language
                ),
                new(
                    "perplexity-embedding",
                    model => model.Capabilities?.Embedding,
                    [
                        CapabilityColumn.Of<PerplexityEmbeddingCapabilities>(
                            "Dimensions",
                            value => value.DefaultDimensions,
                            CapabilityColumn.Text
                        ),
                        CapabilityColumn.Of<PerplexityEmbeddingCapabilities>(
                            "Max Values Per Call",
                            value => value.MaxEmbeddingsPerCall,
                            CapabilityColumn.Text
                        ),
                    ]
                ),
                new(
                    "perplexity-decision",
                    model => model.Capabilities?.Decision,
                    [
                        CapabilityColumn.Of<DecisionCapabilities>("Boolean", value =>
                            value.QuestionTypes.Boolean
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Choice", value =>
                            value.QuestionTypes.Choice
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Score", value =>
                            value.QuestionTypes.Score
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Box", value =>
                            value.QuestionTypes.Box
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Image Input", value =>
                            value.Inputs.Image
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Reasoning", value =>
                            value.Reasoning
                        ),
                        CapabilityColumn.Of<DecisionCapabilities>("Max Output Tokens", value =>
                            value.MaxOutputTokens
                        ),
                    ]
                ),
            ]
        );
}
