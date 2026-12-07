// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.ElevenLabs;

/// <summary>Public model capability lookup. Upstream <c>elevenLabsModelCapabilities</c>.</summary>
public static class ElevenLabsModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Speech = ElevenLabsProviderOptions.Speech,
        Transcription = ElevenLabsProviderOptions.Transcription,
    };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId)
    {
        if (
            !ElevenLabsModelCatalog.ElevenLabsModelCatalogEntries.TryGetValue(
                modelId,
                out var entry
            )
        )
        {
            return null;
        }

        var catalog = new Dictionary<string, ModelEntry<object>>(StringComparer.Ordinal)
        {
            [modelId] = new ModelEntry<object>
            {
                Capabilities = new ModelCapabilities
                {
                    Speech = entry.Speech is null
                        ? null
                        : new SpeechCapabilities { Instructions = entry.Speech.Instructions },
                    Transcription = entry.Transcription is null
                        ? null
                        : new TranscriptionCapabilities
                        {
                            Transcription = entry.Transcription.Transcription,
                            Streaming = entry.Transcription.Streaming,
                            Duration = entry.Transcription.Duration,
                            Segments = entry.Transcription.Segments,
                            Language = entry.Transcription.Language,
                        },
                },
                ProviderOptions = entry.ProviderOptions,
            },
        };
        return GetModelCapabilities.Invoke("elevenlabs", modelId, catalog, s_providerOptions);
    }
}
