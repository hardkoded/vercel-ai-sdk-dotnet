// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.MiniMax;

/// <summary>Public model capability lookup. Upstream <c>minimaxModelCapabilities</c>.</summary>
public static class MiniMaxModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Image = MiniMaxProviderOptions.Image,
        Language = MiniMaxProviderOptions.Language,
        Video = MiniMaxProviderOptions.Video,
    };

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_endpoints =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["language"] = ["chat"],
        };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId)
    {
        return GetModelCapabilities.Invoke(
            "minimax",
            modelId,
            MiniMaxModelCatalog.Entries,
            s_providerOptions,
            s_endpoints
        );
    }
}
