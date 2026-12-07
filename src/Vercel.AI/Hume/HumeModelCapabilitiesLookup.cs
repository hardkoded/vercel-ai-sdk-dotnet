// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Hume;

/// <summary>Public model capability lookup. Upstream <c>humeModelCapabilities</c>.</summary>
public static class HumeModelCapabilitiesLookup
{
    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke(
            "hume",
            modelId,
            HumeModelCatalog.Entries,
            new ProviderOptionDefinitions { Speech = HumeProviderOptions.Speech }
        );
}
