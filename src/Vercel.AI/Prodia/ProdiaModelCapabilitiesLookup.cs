// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Prodia;

/// <summary>Public model capability lookup. Upstream <c>prodiaModelCapabilities</c>.</summary>
public static class ProdiaModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Image = ProdiaProviderOptions.Image,
        Language = ProdiaProviderOptions.Language,
        Video = ProdiaProviderOptions.Video,
    };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke(
            "prodia",
            modelId,
            ProdiaModelCatalog.Entries,
            s_providerOptions
        );
}
