// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Voyage;

/// <summary>Public model capability lookup. Upstream <c>voyageModelCapabilities</c>.</summary>
public static class VoyageModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Embedding = VoyageProviderOptions.Embedding,
        Reranking = VoyageProviderOptions.Reranking,
    };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke(
            "voyage",
            modelId,
            VoyageModelCatalog.Entries,
            s_providerOptions
        );
}
