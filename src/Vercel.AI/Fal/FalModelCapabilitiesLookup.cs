// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Fal;

/// <summary>Public model capability lookup. Upstream <c>falModelCapabilities</c>.</summary>
public static class FalModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Image = FalProviderOptions.Image,
        Speech = FalProviderOptions.Speech,
        Transcription = FalProviderOptions.Transcription,
        Video = FalProviderOptions.Video,
    };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke("fal", modelId, FalModelCatalog.Entries, s_providerOptions);
}
