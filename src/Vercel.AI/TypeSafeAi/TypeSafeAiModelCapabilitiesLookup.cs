// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.TypeSafeAi;

/// <summary>Public model capability lookup. Upstream <c>typeSafeAiModelCapabilities</c>.</summary>
public static class TypeSafeAiModelCapabilitiesLookup
{
    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke(
            "typesafe-ai",
            modelId,
            TypeSafeAiModelCatalog.Entries,
            new ProviderOptionDefinitions { Decision = TypeSafeAiProviderOptions.Decision }
        );
}
