// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Cerebras;

/// <summary>Public model capability lookup. Upstream <c>cerebrasModelCapabilities</c>.</summary>
public static class CerebrasModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Language = CerebrasProviderOptions.Language,
    };

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_endpoints =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["language"] = ["chat"],
        };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId)
    {
        if (!CerebrasModelCatalog.Entries.TryGetValue(modelId, out var entry))
        {
            return null;
        }

        var c = entry.Language;
        var catalog = new Dictionary<string, ModelEntry<object>>
        {
            [modelId] = new ModelEntry<object>
            {
                Capabilities = new ModelCapabilities
                {
                    Language = new LanguageCapabilities
                    {
                        Inputs = c.Inputs,
                        ObjectGeneration = c.ObjectGeneration,
                        Tools = c.Tools,
                        Reasoning = c.Reasoning,
                        Sampling = c.Sampling,
                    },
                },
                ProviderOptions = new ModelProviderOptions { Language = entry.ProviderOptions },
            },
        };
        return GetModelCapabilities.Invoke(
            "cerebras",
            modelId,
            catalog,
            s_providerOptions,
            s_endpoints
        );
    }
}
