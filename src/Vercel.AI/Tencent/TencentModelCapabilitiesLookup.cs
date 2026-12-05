// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tencent;

/// <summary>Public model capability lookup. Upstream <c>tencentModelCapabilities</c>.</summary>
public static class TencentModelCapabilitiesLookup
{
    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_endpoints =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["language"] = ["chat"],
        };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke(
            "tencent",
            modelId,
            TencentModelCatalog.Entries,
            new ProviderOptionDefinitions
            {
                Language = TencentProviderOptions.Language,
                Video = TencentProviderOptions.Video,
            },
            s_endpoints
        );
}
