// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.ScaleDown;

/// <summary>Public model capability lookup. Upstream <c>scaleDownModelCapabilities</c>.</summary>
public static class ScaleDownModelCapabilitiesLookup
{
    /// <summary>Looks up declared model operations; undeclared capability details remain omitted. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId)
    {
        var endpoints = new Dictionary<string, ModelEndpointCapabilities>(StringComparer.Ordinal);
        if (ScaleDownModelCatalog.DecisionModelIds.Contains(modelId))
        {
            endpoints["decision"] = new ModelEndpointCapabilities(
                "decision",
                new ModelCapabilities { Decision = new DecisionCapabilities() }
            );
        }

        // Upstream also declares an "extraction" operation, which the shared lookup does not know; it is built directly.
        if (ScaleDownModelCatalog.ExtractionModelIds.Contains(modelId))
        {
            endpoints["extraction"] = new ModelEndpointCapabilities(
                "extraction",
                new ModelCapabilities()
            );
        }

        return endpoints.Count == 0
            ? null
            : new ModelCapabilitiesResult("scaledown", modelId, endpoints);
    }
}
