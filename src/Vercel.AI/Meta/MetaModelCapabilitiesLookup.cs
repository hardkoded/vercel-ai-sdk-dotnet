// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Meta;

/// <summary>Public model capability lookup. Maps to <c>metaModelCapabilities</c> in <c>meta-model-capabilities.ts</c>.</summary>
public static class MetaModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Language = MetaProviderOptions.Language,
        Image = MetaProviderOptions.Image,
        Video = MetaProviderOptions.Video,
        Realtime = MetaProviderOptions.Realtime,
    };

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_endpoints =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["language"] = ["responses"],
        };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke(
            "meta",
            modelId,
            MetaModelCatalog.Entries,
            s_providerOptions,
            s_endpoints
        );
}
