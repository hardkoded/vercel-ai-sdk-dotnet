// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.FishAudio;

/// <summary>Public model capability lookup. Upstream <c>fishAudioModelCapabilities</c>.</summary>
public static class FishAudioModelCapabilitiesLookup
{
    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId) =>
        GetModelCapabilities.Invoke(
            "fish-audio",
            modelId,
            FishAudioModelCatalog.Entries,
            new ProviderOptionDefinitions
            {
                Speech = FishAudioProviderOptions.Speech,
                Transcription = FishAudioProviderOptions.Transcription,
            }
        );
}
