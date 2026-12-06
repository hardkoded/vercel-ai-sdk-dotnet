// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Alibaba;

/// <summary>Public model capability lookup. Upstream <c>alibabaModelCapabilities</c>.</summary>
public static class AlibabaModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Language = AlibabaProviderOptions.Language,
        Embedding = AlibabaProviderOptions.Embedding,
        Video = AlibabaProviderOptions.Video,
    };

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_endpoints =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["language"] = ["chat"],
        };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId)
    {
        if (!AlibabaModelCatalog.Entries.TryGetValue(modelId, out var entry))
        {
            return null;
        }

        var capabilities = new ModelCapabilities();
        var options = new ModelProviderOptions();
        if (entry.Language is { } language)
        {
            capabilities = new ModelCapabilities { Language = language.Capabilities.Language };
            options = new ModelProviderOptions { Language = language.ProviderOptions };
        }
        else if (entry.Embedding is { } embedding)
        {
            var c = embedding.Capabilities;
            capabilities = new ModelCapabilities
            {
                Embedding = c is null
                    ? null
                    : new EmbeddingCapabilities
                    {
                        DefaultDimensions = c.DefaultDimensions,
                        CustomDimensions = c.CustomDimensions,
                    },
            };
            options = new ModelProviderOptions { Embedding = embedding.ProviderOptions };
        }
        else if (entry.Video is { } video)
        {
            capabilities = new ModelCapabilities { Video = video.Capabilities.Video };
            options = new ModelProviderOptions { Video = video.ProviderOptions };
        }

        return GetModelCapabilities.Invoke(
            "alibaba",
            modelId,
            new Dictionary<string, ModelEntry<object>>
            {
                [modelId] = new ModelEntry<object>
                {
                    Capabilities = capabilities,
                    ProviderOptions = options,
                },
            },
            s_providerOptions,
            s_endpoints
        );
    }
}
