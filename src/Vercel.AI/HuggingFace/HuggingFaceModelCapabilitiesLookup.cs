// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.HuggingFace;

/// <summary>Public model capability lookup. Upstream <c>huggingFaceModelCapabilities</c>.</summary>
public static class HuggingFaceModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Language = HuggingFaceProviderOptions.Language,
    };

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_endpoints =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["language"] = ["responses"],
        };

    /// <summary>Looks up endpoint-specific metadata for a catalog model under <c>responses</c>. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke(
            "huggingface",
            modelId,
            HuggingFaceModelCatalog.Entries,
            s_providerOptions,
            s_endpoints
        );
}
