// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Google;

/// <summary>Public model capability lookup. Upstream <c>googleModelCapabilities</c>.</summary>
public static class GoogleModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Language = GoogleProviderOptions.Language,
    };

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_endpoints =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["language"] = ["generateContent"],
        };

    /// <summary>
    /// Looks up all declared operations of a catalog model. Undeclared capability details stay unset. Returns null
    /// for an unlisted id.
    /// </summary>
    public static ModelCapabilitiesResult? Get(string modelId)
    {
        if (
            modelId is null
            || !GoogleModelCatalog.GoogleModelDefinitions.TryGetValue(modelId, out var definition)
        )
        {
            return null;
        }

        var types = definition.Types;
        var language = types.Contains("language")
            ? GoogleModelCatalog.GetGoogleLanguageModelEntry(modelId)
            : null;

        // The id matrix also lists operations without capability declarations.
        var capabilities = new ModelCapabilities
        {
            Language = language?.Capabilities,
            Embedding = types.Contains("embedding") ? new EmbeddingCapabilities() : null,
            Image = types.Contains("image") ? new ImageCapabilities() : null,
            Video = types.Contains("video") ? new VideoCapabilities() : null,
            Decision = types.Contains("decision") ? new DecisionCapabilities() : null,
            Transcription = types.Contains("transcription")
                ? new TranscriptionCapabilities()
                : null,
            SpeechTranslation = types.Contains("speechTranslation")
                ? new SpeechTranslationCapabilities()
                : null,
            Speech = types.Contains("speech") ? new SpeechCapabilities() : null,
        };
        var entry = new ModelEntry<object>
        {
            Capabilities = capabilities,
            ProviderOptions = new ModelProviderOptions { Language = language?.ProviderOptions },
        };

        var model = GetModelCapabilities.Invoke(
            "google",
            modelId,
            new Dictionary<string, ModelEntry<object>> { [modelId] = entry },
            s_providerOptions,
            s_endpoints
        );
        var endpoints = new Dictionary<string, ModelEndpointCapabilities>(StringComparer.Ordinal);
        foreach (
            var endpoint in model?.Endpoints ?? new Dictionary<string, ModelEndpointCapabilities>()
        )
        {
            endpoints[endpoint.Key] = endpoint.Value;
        }

        if (types.Contains("interactions"))
        {
            endpoints["interactions"] = new ModelEndpointCapabilities(
                "language",
                new ModelCapabilities
                {
                    Language = new GoogleLanguageCapabilities
                    {
                        SystemInput = GoogleModelCatalog
                            .GetGoogleInteractionsModelCapabilities(modelId)
                            .SystemInput,
                    },
                }
            );
        }

        return new ModelCapabilitiesResult("google", modelId, endpoints);
    }
}
