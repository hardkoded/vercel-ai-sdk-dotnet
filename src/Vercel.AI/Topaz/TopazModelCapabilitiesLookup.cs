// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Topaz;

/// <summary>Public model capability lookup. Upstream <c>topazModelCapabilities</c>.</summary>
public static class TopazModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Image = TopazProviderOptions.Image,
        Video = TopazProviderOptions.Video,
    };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke("topaz", modelId, TopazModelCatalog.Entries, s_providerOptions);
}
