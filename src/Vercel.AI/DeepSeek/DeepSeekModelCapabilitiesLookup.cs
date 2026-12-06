// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.DeepSeek;

/// <summary>Public model capability lookup. Upstream <c>deepSeekModelCapabilities</c>.</summary>
public static class DeepSeekModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Language = DeepSeekProviderOptions.Language,
    };

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_endpoints =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["language"] = ["chat"],
        };

    /// <summary>
    /// Looks up endpoint-specific metadata for a catalog model under <c>chat</c>, and under <c>responses</c> when the
    /// model is served there. Returns null for an unlisted id.
    /// </summary>
    public static ModelCapabilitiesResult? Get(string modelId)
    {
        if (!DeepSeekModelCatalog.Entries.TryGetValue(modelId, out var language))
        {
            return null;
        }

        var c = language.Language;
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

        var model = GetModelCapabilities.Invoke(
            "deepseek",
            modelId,
            new Dictionary<string, ModelEntry<object>> { [modelId] = entry },
            s_providerOptions,
            s_endpoints
        );
        if (
            model is null
            || !model.Endpoints.TryGetValue("chat", out var chat)
            || !Array.Exists(DeepSeekModelCatalog.LanguageDefinitions, d =>
                d.ModelId == modelId && Array.IndexOf(d.Endpoints, "responses") >= 0
            )
        )
        {
            return model;
        }

        var endpoints = new Dictionary<string, ModelEndpointCapabilities>(StringComparer.Ordinal);
        foreach (var pair in model.Endpoints)
        {
            endpoints[pair.Key] = pair.Value;
        }

        endpoints["responses"] = new ModelEndpointCapabilities(
            chat.Operation,
            chat.Capabilities,
            chat.ProviderOptions
        );
        return new ModelCapabilitiesResult(model.Provider, model.ModelId, endpoints);
    }
}
