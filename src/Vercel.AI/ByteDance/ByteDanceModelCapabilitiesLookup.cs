// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.ByteDance;

/// <summary>Public model capability lookup. Upstream <c>byteDanceModelCapabilities</c>.</summary>
public static class ByteDanceModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Image = ByteDanceProviderOptions.Image,
        Video = ByteDanceProviderOptions.Video,
    };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke(
            "bytedance",
            modelId,
            ByteDanceModelCatalog.Entries,
            s_providerOptions
        );
}
