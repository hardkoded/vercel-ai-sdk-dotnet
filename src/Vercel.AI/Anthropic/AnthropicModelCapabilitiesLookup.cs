// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Anthropic;

/// <summary>Public model capability lookup. Upstream <c>anthropicModelCapabilities</c>.</summary>
public static class AnthropicModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Language = AnthropicProviderOptions.Language,
    };

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_endpoints =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["language"] = ["messages"],
        };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId)
    {
        if (!AnthropicModelCatalog.LanguageModelEntries.TryGetValue(modelId, out var language))
        {
            return null;
        }

        var c = language.Capabilities;
        var entry = new ModelEntry<object>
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

        return GetModelCapabilities.Invoke(
            "anthropic",
            modelId,
            new Dictionary<string, ModelEntry<object>> { [modelId] = entry },
            s_providerOptions,
            s_endpoints
        );
    }
}
