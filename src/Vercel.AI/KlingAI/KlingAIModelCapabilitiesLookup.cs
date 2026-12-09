// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.KlingAI;

/// <summary>Public model capability lookup. Upstream <c>klingaiModelCapabilities</c>.</summary>
public static class KlingAIModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Image = KlingAIProviderOptions.Image,
        Video = KlingAIProviderOptions.Video,
    };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke(
            "klingai",
            modelId,
            KlingAIModelCatalog.Entries,
            s_providerOptions
        );
}
