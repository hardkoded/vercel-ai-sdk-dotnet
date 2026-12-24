// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Voyage;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>Upstream <c>model-capabilities-docs/providers/voyage.mjs</c>.</summary>
internal static class Voyage
{
    /// <summary>Upstream <c>voyageDocs</c>.</summary>
    public static ProviderDocs VoyageDocs { get; } =
        new(
            "docs/articles/models/voyage.md",
            CatalogModel.From(VoyageModelCatalog.Entries),
            [
                new(
                    "voyage-embedding",
                    model => model.Capabilities?.Embedding,
                    [
                        CapabilityColumn.Of<VoyageEmbeddingCapabilities>(
                            "Default Dimensions",
                            x => x.DefaultDimensions,
                            CapabilityColumn.Text
                        ),
                        CapabilityColumn.Of<VoyageEmbeddingCapabilities>(
                            "Context Length",
                            x => x.MaxTokens,
                            CapabilityColumn.Grouped
                        ),
                        CapabilityColumn.Of<VoyageEmbeddingCapabilities>("Custom Dimensions", x =>
                            x.CustomDimensions
                        ),
                        CapabilityColumn.Of<VoyageEmbeddingCapabilities>(
                            "Max Values per Call",
                            x => x.MaxEmbeddingsPerCall,
                            CapabilityColumn.Text
                        ),
                    ]
                ),
                new(
                    "voyage-reranking",
                    model => model.Capabilities?.Reranking,
                    [
                        CapabilityColumn.Of<VoyageRerankingCapabilities>(
                            "Context Length",
                            x => x.MaxTokens,
                            CapabilityColumn.Grouped
                        ),
                        CapabilityColumn.Of<VoyageRerankingCapabilities>("Text Documents", x =>
                            x.Documents.Text
                        ),
                        CapabilityColumn.Of<VoyageRerankingCapabilities>("Object Documents", x =>
                            x.Documents.Object
                        ),
                        CapabilityColumn.Of<VoyageRerankingCapabilities>("Top N", x => x.TopN),
                    ]
                ),
            ]
        )
        {
            ProviderOptions =
            [
                new("embedding", VoyageProviderOptions.Embedding),
                new("reranking", VoyageProviderOptions.Reranking),
            ],
            ProviderOptionTables = [new("voyage-provider-options")],
        };
}
