// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Deepgram;

/// <summary>Public model capability lookup. Upstream <c>deepgramModelCapabilities</c>.</summary>
public static class DeepgramModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Speech = DeepgramProviderOptions.Speech,
        Transcription = DeepgramProviderOptions.Transcription,
    };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId)
    {
        ModelEntry<object> entry;
        if (Array.IndexOf(DeepgramModelCatalog.DeepgramSpeechModelIds, modelId) >= 0)
        {
            var speech = DeepgramModelCatalog.GetDeepgramSpeechModelEntry(modelId);
            entry = new ModelEntry<object>
            {
                Capabilities = new ModelCapabilities { Speech = speech.Capabilities },
                ProviderOptions = new ModelProviderOptions { Speech = speech.ProviderOptions },
            };
        }
        else if (Array.IndexOf(DeepgramModelCatalog.DeepgramTranscriptionModelIds, modelId) >= 0)
        {
            var transcription = DeepgramModelCatalog.GetDeepgramTranscriptionModelEntry(modelId);
            entry = new ModelEntry<object>
            {
                Capabilities = new ModelCapabilities { Transcription = transcription.Capabilities },
                ProviderOptions = new ModelProviderOptions
                {
                    Transcription = transcription.ProviderOptions,
                },
            };
        }
        else
        {
            return null;
        }

        return GetModelCapabilities.Invoke(
            "deepgram",
            modelId,
            new Dictionary<string, ModelEntry<object>> { [modelId] = entry },
            s_providerOptions
        );
    }
}
