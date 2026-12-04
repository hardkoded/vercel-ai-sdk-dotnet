// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Parallel;

/// <summary>Public model capability lookup. Upstream <c>parallelModelCapabilities</c>.</summary>
public static class ParallelModelCapabilitiesLookup
{
    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke(
            "parallel",
            modelId,
            ParallelModelCatalog.Entries,
            new ProviderOptionDefinitions { Decision = ParallelProviderOptions.Decision }
        );
}
