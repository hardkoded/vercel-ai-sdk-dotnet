// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Voyage;

/// <summary>Embedding capabilities of a Voyage model. Maps to the catalog's <c>capabilities.embedding</c>.</summary>
public sealed class VoyageEmbeddingCapabilities : EmbeddingCapabilities
{
    /// <summary>Upstream <c>maxTokens</c>.</summary>
    public int MaxTokens { get; init; }

    /// <summary>Upstream <c>dimensions</c>. Null when the model has fixed dimensions.</summary>
    public IReadOnlyList<int>? Dimensions { get; init; }

    /// <summary>Upstream <c>maxEmbeddingsPerCall</c>.</summary>
    public int MaxEmbeddingsPerCall { get; init; }

    /// <summary>Upstream <c>supportsParallelCalls</c>.</summary>
    public bool SupportsParallelCalls { get; init; }
}

/// <summary>Reranking capabilities of a Voyage model. Maps to the catalog's <c>capabilities.reranking</c>.</summary>
public sealed class VoyageRerankingCapabilities : RerankingCapabilities
{
    /// <summary>Upstream <c>maxTokens</c>. Null when the model is not listed.</summary>
    public int? MaxTokens { get; init; }
}

/// <summary>Embedding limits of a Voyage model. Maps to <c>voyageEmbeddingLimits</c>.</summary>
internal sealed class VoyageEmbeddingLimits
{
    /// <summary>Upstream <c>maxEmbeddingsPerCall</c>.</summary>
    public int MaxEmbeddingsPerCall { get; init; }

    /// <summary>Upstream <c>supportsParallelCalls</c>.</summary>
    public bool SupportsParallelCalls { get; init; }
}

/// <summary>Maps to <c>requestConfig</c> of a Voyage model entry.</summary>
internal sealed class VoyageRequestConfig
{
    /// <summary>Upstream <c>requestConfig.embedding</c>.</summary>
    public VoyageEmbeddingLimits? Embedding { get; init; }
}

/// <summary>Known options accepted under <c>providerOptions.voyage</c>. Maps to <c>voyageProviderOptions</c>.</summary>
internal static class VoyageProviderOptions
{
    /// <summary>Maps to <c>voyageProviderOptions.embedding</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Embedding =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["inputType"] = new("inputType"),
            ["truncation"] = new("truncation"),
            ["outputDimension"] = new("outputDimension"),
            ["outputDtype"] = new("outputDtype"),
        };

    /// <summary>Maps to <c>voyageProviderOptions.reranking</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Reranking =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["returnDocuments"] = new("returnDocuments"),
            ["truncation"] = new("truncation"),
        };
}

/// <summary>Voyage model catalog. Maps to <c>voyage-model-catalog.ts</c>.</summary>
internal static class VoyageModelCatalog
{
    /// <summary>Maps to <c>voyageEmbeddingLimits</c>.</summary>
    internal static readonly VoyageEmbeddingLimits EmbeddingLimits = new()
    {
        MaxEmbeddingsPerCall = 128,
        SupportsParallelCalls = true,
    };

    private static readonly IReadOnlyList<string> s_embeddingModelIds =
    [
        "voyage-4-large",
        "voyage-4",
        "voyage-4-lite",
        "voyage-4-nano",
        "voyage-code-3.5",
        "voyage-code-3",
        "voyage-3-large",
        "voyage-3.5",
        "voyage-3.5-lite",
        "voyage-3",
        "voyage-3-lite",
        "voyage-finance-2",
        "voyage-law-2",
        "voyage-multilingual-2",
        "voyage-code-2",
        "voyage-2",
    ];

    private static readonly IReadOnlyList<string> s_rerankingModelIds =
    [
        "rerank-2.5",
        "rerank-2.5-lite",
        "rerank-2",
        "rerank-2-lite",
        "rerank-1",
        "rerank-lite-1",
    ];

    // voyage-2 has no definition: upstream declares no embedding capabilities for it.
    private static readonly IReadOnlyDictionary<
        string,
        (int DefaultDimensions, int MaxTokens)
    > s_embeddingDefinitions = new Dictionary<string, (int, int)>(StringComparer.Ordinal)
    {
        ["voyage-4-large"] = (1024, 32000),
        ["voyage-4"] = (1024, 32000),
        ["voyage-4-lite"] = (1024, 32000),
        ["voyage-4-nano"] = (1024, 32000),
        ["voyage-code-3.5"] = (1024, 32000),
        ["voyage-code-3"] = (1024, 32000),
        ["voyage-3-large"] = (1024, 32000),
        ["voyage-3.5"] = (1024, 32000),
        ["voyage-3.5-lite"] = (1024, 32000),
        ["voyage-3"] = (1024, 32000),
        ["voyage-3-lite"] = (512, 32000),
        ["voyage-finance-2"] = (1024, 32000),
        ["voyage-multilingual-2"] = (1024, 32000),
        ["voyage-law-2"] = (1024, 16000),
        ["voyage-code-2"] = (1536, 16000),
    };

    private static readonly IReadOnlyDictionary<string, int> s_rerankingDefinitions =
        new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["rerank-2.5"] = 32000,
            ["rerank-2.5-lite"] = 32000,
            ["rerank-2"] = 16000,
            ["rerank-2-lite"] = 8000,
            ["rerank-1"] = 8000,
            ["rerank-lite-1"] = 4000,
        };

    private static readonly HashSet<string> s_flexibleDimensions = new(StringComparer.Ordinal)
    {
        "voyage-4-large",
        "voyage-4",
        "voyage-4-lite",
        "voyage-4-nano",
        "voyage-code-3.5",
        "voyage-code-3",
        "voyage-3-large",
        "voyage-3.5",
        "voyage-3.5-lite",
    };

    /// <summary>Entries of every known model id. Maps to <c>voyageModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, ModelEntry<VoyageRequestConfig>> Entries =
        CreateEntries();

    /// <summary>Returns the entry of an embedding model. Maps to <c>getVoyageEmbeddingModelEntry</c>.</summary>
    internal static ModelEntry<VoyageRequestConfig> GetVoyageEmbeddingModelEntry(string modelId)
    {
        var flexible = s_flexibleDimensions.Contains(modelId);
        return new ModelEntry<VoyageRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Embedding = s_embeddingDefinitions.TryGetValue(modelId, out var definition)
                    ? new VoyageEmbeddingCapabilities
                    {
                        DefaultDimensions = definition.DefaultDimensions,
                        MaxTokens = definition.MaxTokens,
                        CustomDimensions = flexible
                            ? ModelCapability.Supported
                            : ModelCapability.Unknown,
                        Dimensions = flexible ? [256, 512, 1024, 2048] : null,
                        MaxEmbeddingsPerCall = EmbeddingLimits.MaxEmbeddingsPerCall,
                        SupportsParallelCalls = EmbeddingLimits.SupportsParallelCalls,
                    }
                    : null,
            },
            ProviderOptions = new ModelProviderOptions
            {
                Embedding = VoyageProviderOptions.Embedding.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
            RequestConfig = new VoyageRequestConfig { Embedding = EmbeddingLimits },
        };
    }

    /// <summary>Returns the entry of a reranking model. Maps to <c>getVoyageRerankingModelEntry</c>.</summary>
    internal static ModelEntry<VoyageRequestConfig> GetVoyageRerankingModelEntry(string modelId) =>
        new()
        {
            Capabilities = new ModelCapabilities
            {
                Reranking = new VoyageRerankingCapabilities
                {
                    Documents = new RerankingDocumentCapabilities
                    {
                        Text = ModelCapability.Supported,
                        Object = ModelCapability.Supported,
                    },
                    TopN = ModelCapability.Supported,
                    MaxTokens = s_rerankingDefinitions.TryGetValue(modelId, out var maxTokens)
                        ? maxTokens
                        : null,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Reranking = VoyageProviderOptions.Reranking.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
        };

    private static Dictionary<string, ModelEntry<VoyageRequestConfig>> CreateEntries()
    {
        var entries = new Dictionary<string, ModelEntry<VoyageRequestConfig>>(
            StringComparer.Ordinal
        );
        foreach (var id in s_embeddingModelIds)
        {
            entries[id] = GetVoyageEmbeddingModelEntry(id);
        }

        foreach (var id in s_rerankingModelIds)
        {
            entries[id] = GetVoyageRerankingModelEntry(id);
        }

        return entries;
    }
}
