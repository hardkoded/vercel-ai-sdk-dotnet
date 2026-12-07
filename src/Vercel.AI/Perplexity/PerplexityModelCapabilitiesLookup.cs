// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Perplexity;

/// <summary>Public model capability lookup. Upstream <c>perplexityModelCapabilities</c>.</summary>
public static class PerplexityModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Language = PerplexityProviderOptions.Language,
        Embedding = PerplexityProviderOptions.Embedding,
        Decision = PerplexityProviderOptions.Decision,
    };

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_endpoints =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["language"] = ["agent"],
        };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke(
            "perplexity",
            modelId,
            PerplexityModelCatalog.Entries,
            s_providerOptions,
            s_endpoints
        );
}
