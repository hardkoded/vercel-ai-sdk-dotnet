// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Subquadratic;

/// <summary>Public model capability lookup. Upstream <c>subquadraticModelCapabilities</c>.</summary>
public static class SubquadraticModelCapabilitiesLookup
{
    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_endpoints =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["language"] = ["chat"],
        };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke(
            "subquadratic",
            modelId,
            SubquadraticModelCatalog.Entries,
            SubquadraticModelCatalog.ProviderOptions,
            s_endpoints
        );
}
