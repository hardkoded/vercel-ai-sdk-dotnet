// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.QuiverAI;

/// <summary>Public model capability lookup. Upstream <c>quiveraiModelCapabilities</c>.</summary>
public static class QuiverAIModelCapabilitiesLookup
{
    private static readonly ProviderOptionDefinitions s_providerOptions = new()
    {
        Language = QuiverAIProviderOptions.Language,
        Image = QuiverAIProviderOptions.Image,
    };

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> s_endpoints =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["language"] = ["responses"],
        };

    /// <summary>Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.</summary>
    public static ModelCapabilitiesResult? Get(string modelId)
    {
        var isLanguage = QuiverAIModelCatalog.LanguageModelIds.Contains(modelId);
        var isImage = QuiverAIModelCatalog.ImageModelIds.Contains(modelId);
        if (!isLanguage && !isImage)
        {
            return null;
        }

        LanguageCapabilities? languageCapabilities = null;
        IReadOnlyDictionary<string, ModelCapability>? languageOptions = null;
        if (isLanguage)
        {
            var language = QuiverAIModelCatalog.GetQuiverAILanguageModelEntry(modelId);
            languageCapabilities = language.Capabilities;
            languageOptions = language.ProviderOptions;
        }

        ImageCapabilities? imageCapabilities = null;
        IReadOnlyDictionary<string, ModelCapability>? imageOptions = null;
        if (isImage)
        {
            var image = QuiverAIModelCatalog.GetQuiverAIImageModelEntry(modelId);
            imageCapabilities = new ImageCapabilities
            {
                SizesDescription = image.Capabilities.SizesDescription,
                FileInput = image.Capabilities.FileInput,
                MaskInput = image.Capabilities.MaskInput,
                MaxImagesPerCall = image.Capabilities.MaxImagesPerCall,
            };
            imageOptions = image.ProviderOptions;
        }

        return GetModelCapabilities.Invoke(
            "quiverai",
            modelId,
            new Dictionary<string, ModelEntry<object>>
            {
                [modelId] = new ModelEntry<object>
                {
                    Capabilities = new ModelCapabilities
                    {
                        Language = languageCapabilities,
                        Image = imageCapabilities,
                    },
                    ProviderOptions = new ModelProviderOptions
                    {
                        Language = languageOptions,
                        Image = imageOptions,
                    },
                },
            },
            s_providerOptions,
            s_endpoints
        );
    }
}
