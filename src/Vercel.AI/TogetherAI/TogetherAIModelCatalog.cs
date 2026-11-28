// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.TogetherAI;

/// <summary>Maps to the image part of the <c>requestConfig</c> of a Together AI model entry. Carries the <c>diffusion</c> flag upstream spreads into <c>capabilities.image</c>.</summary>
internal sealed class TogetherAIRequestConfig
{
    /// <summary>False for models that reject the diffusion options and the seed. Maps to <c>diffusion</c>.</summary>
    public bool Diffusion { get; init; } = true;
}

/// <summary>Maps to <c>togetherai-model-catalog.ts</c>. Only the image entries are ported.</summary>
internal static class TogetherAIModelCatalog
{
    private static readonly HashSet<string> FileInputModels = new(StringComparer.Ordinal)
    {
        "black-forest-labs/FLUX.1-kontext-pro",
        "black-forest-labs/FLUX.1-kontext-max",
        "black-forest-labs/FLUX.1-kontext-dev",
        "black-forest-labs/FLUX.1-canny",
        "black-forest-labs/FLUX.1-depth",
        "black-forest-labs/FLUX.1-redux",
        "black-forest-labs/FLUX.2-pro",
        "black-forest-labs/FLUX.2-flex",
    };

    private static readonly HashSet<string> NoFileInputModels = new(StringComparer.Ordinal)
    {
        "stabilityai/stable-diffusion-xl-base-1.0",
        "black-forest-labs/FLUX.1-dev",
        "black-forest-labs/FLUX.1-dev-lora",
        "black-forest-labs/FLUX.1-schnell",
        "black-forest-labs/FLUX.1.1-pro",
        "black-forest-labs/FLUX.1-pro",
        "black-forest-labs/FLUX.1-schnell-Free",
        "black-forest-labs/FLUX.2-dev",
        "google/gemini-3-pro-image",
    };

    /// <summary>Returns the entry of an image model. Maps to <c>getTogetherAIImageModelEntry</c>.</summary>
    internal static ModelEntry<TogetherAIRequestConfig> GetTogetherAIImageModelEntry(string modelId)
    {
        var fileInput =
            FileInputModels.Contains(modelId) ? ModelCapability.Supported
            : NoFileInputModels.Contains(modelId) ? ModelCapability.Unsupported
            : ModelCapability.Unknown;
        return new ModelEntry<TogetherAIRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Image = new ImageCapabilities
                {
                    SizesDescription =
                        "Explicit width and height; accepted dimensions depend on the model.",
                    FileInput = fileInput,
                    MaskInput = fileInput.IsUnknown
                        ? ModelCapability.Unknown
                        : ModelCapability.Unsupported,
                    MaxImagesPerCall = 1,
                },
            },
            RequestConfig = new TogetherAIRequestConfig
            {
                Diffusion = modelId != "google/gemini-3-pro-image",
            },
        };
    }
}
