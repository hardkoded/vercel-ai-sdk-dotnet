// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Cohere;

/// <summary>Public model capability lookup. Upstream <c>cohereModelCapabilities</c>.</summary>
public static class CohereModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Language = CohereProviderOptions.Language,
        Embedding = CohereProviderOptions.Embedding,
        Reranking = CohereProviderOptions.Reranking,
        Transcription = CohereProviderOptions.Transcription,
    };

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_endpoints =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["language"] = ["chat"],
        };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke(
            "cohere",
            modelId,
            CohereModelCatalog.Entries,
            s_providerOptions,
            s_endpoints
        );
}
