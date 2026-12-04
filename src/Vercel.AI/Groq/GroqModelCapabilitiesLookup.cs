// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Groq;

/// <summary>Public model capability lookup. Upstream <c>groqModelCapabilities</c>.</summary>
public static class GroqModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Language = GroqProviderOptions.Language,
        Transcription = GroqProviderOptions.Transcription,
    };

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_endpoints =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["language"] = ["chat"],
        };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId)
    {
        var entry = new ModelEntry<object>();
        if (GroqModelCatalog.LanguageModelEntries.TryGetValue(modelId, out var language))
        {
            var c = language.Capabilities;
            entry = new ModelEntry<object>
            {
                Capabilities = new ModelCapabilities
                {
                    Language = new LanguageCapabilities
                    {
                        Inputs = c.Inputs,
                        ObjectGeneration = c.ObjectGeneration,
                        Tools = new LanguageToolCapabilities
                        {
                            Usage = c.Tools.Usage,
                            Streaming = c.Tools.Streaming,
                        },
                        Reasoning = new LanguageReasoningCapabilities
                        {
                            Support = c.Reasoning.Support,
                            Efforts = c.Reasoning.Efforts,
                        },
                        Sampling = new LanguageSamplingCapabilities
                        {
                            Temperature = c.Sampling.Temperature,
                            TopP = c.Sampling.TopP,
                            Logprobs = c.Sampling.Logprobs,
                        },
                    },
                },
                ProviderOptions = new ModelProviderOptions { Language = language.ProviderOptions },
            };
        }
        else if (
            Array.IndexOf(GroqModelCatalog.DeclaredTranscriptionModelIds.ToArray(), modelId) >= 0
        )
        {
            var transcription = GroqModelCatalog.GetGroqTranscriptionModelEntry(modelId);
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
            "groq",
            modelId,
            new Dictionary<string, ModelEntry<object>> { [modelId] = entry },
            s_providerOptions,
            s_endpoints
        );
    }
}
