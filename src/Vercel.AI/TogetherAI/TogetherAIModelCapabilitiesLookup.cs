// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.TogetherAI;

/// <summary>Public model capability lookup. Upstream <c>togetheraiModelCapabilities</c>.</summary>
public static class TogetherAIModelCapabilitiesLookup
{
    private static readonly string[] s_completionOptions = ["echo", "logitBias", "suffix", "user"];

    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Language = TogetherAIProviderOptions.Language,
        Embedding = TogetherAIProviderOptions.Embedding,
        Image = TogetherAIProviderOptions.Image,
        Reranking = TogetherAIProviderOptions.Reranking,
    };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId)
    {
        var listed = TogetherAIModelCatalog
            .GetLanguageModelEndpoints(modelId)
            .Where(endpoint => endpoint is "chat" or "completion")
            .ToArray();
        var model = GetModelCapabilities.Invoke(
            "togetherai",
            modelId,
            TogetherAIModelCatalog.Entries,
            s_providerOptions,
            new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
            {
                ["language"] = listed,
            }
        );

        if (
            model is null
            || !model.Endpoints.TryGetValue("completion", out var completion)
            || completion.Capabilities.Language is not { } language
        )
        {
            return model;
        }

        var endpoints = new Dictionary<string, ModelEndpointCapabilities>(
            model.Endpoints,
            StringComparer.Ordinal
        )
        {
            ["completion"] = new ModelEndpointCapabilities(
                "language",
                new ModelCapabilities
                {
                    Language = new LanguageCapabilities
                    {
                        Inputs = new LanguageInputCapabilities
                        {
                            Image = ModelCapability.Unsupported,
                            Audio = ModelCapability.Unsupported,
                        },
                        ObjectGeneration = ModelCapability.Unsupported,
                        Tools = new LanguageToolCapabilities
                        {
                            Usage = ModelCapability.Unsupported,
                            Streaming = ModelCapability.Unsupported,
                        },
                        Reasoning = new LanguageReasoningCapabilities
                        {
                            Support = ModelCapability.Unsupported,
                        },
                        Sampling = language.Sampling,
                    },
                },
                completion
                    .ProviderOptions?.Where(pair => s_completionOptions.Contains(pair.Key))
                    .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal)
            ),
        };
        return new ModelCapabilitiesResult(model.Provider, model.ModelId, endpoints);
    }
}
