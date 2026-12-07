// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.BlackForestLabs;

/// <summary>Public model capability lookup. Upstream <c>blackForestLabsModelCapabilities</c>.</summary>
public static class BlackForestLabsModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Image = BlackForestLabsProviderOptions.Image,
        Video = BlackForestLabsProviderOptions.Video,
    };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke(
            "black-forest-labs",
            modelId,
            BlackForestLabsModelCatalog.Entries,
            s_providerOptions
        );
}
