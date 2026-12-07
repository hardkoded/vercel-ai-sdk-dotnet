// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Luma;

/// <summary>Maps to <c>requestConfig.image</c> of a Luma image model entry. Upstream declares it as an empty object.</summary>
internal sealed class LumaImageRequestConfig { }

/// <summary>Known options accepted under <c>providerOptions.luma</c>. Maps to <c>lumaProviderOptions</c>.</summary>
internal static class LumaProviderOptions
{
    /// <summary>Maps to <c>lumaProviderOptions.image</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Image =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["referenceType"] = new(
                "The type of image reference to use when providing input images. - `image`: Guide generation using reference images (up to 4). Default. - `style`: Apply a specific style from reference image(s). - `character`: Create consistent characters from reference images (up to 4). - `modify_image`: Transform a single input image with prompt guidance."
            ),
            ["images"] = new(
                "Per-image configuration array. Each entry corresponds to an image in `prompt.images`. Allows setting individual weights for each reference image."
            ),
            ["pollIntervalMillis"] = new(
                "Override the polling interval in milliseconds (default 500)."
            ),
            ["maxPollAttempts"] = new(
                "Override the maximum number of polling attempts (default 120)."
            ),
        };
}

/// <summary>Luma model catalog. Maps to <c>luma-model-catalog.ts</c>.</summary>
internal static class LumaModelCatalog
{
    /// <summary>Maps to <c>imageModelIds</c>.</summary>
    internal static readonly IReadOnlyList<string> ImageModelIds = ["photon-1", "photon-flash-1"];

    private static readonly IReadOnlyDictionary<string, string> s_imageDescriptions =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["photon-1"] = "High-quality image generation with superior prompt understanding",
            ["photon-flash-1"] = "Faster generation optimized for speed while maintaining quality",
        };

    /// <summary>Entries of every known model id. Maps to <c>lumaModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<
        string,
        ModelEntry<LumaImageRequestConfig>
    > Entries = ImageModelIds.ToDictionary(
        id => id,
        GetLumaImageModelEntry,
        StringComparer.Ordinal
    );

    /// <summary>Returns the entry of an image model. Maps to <c>getLumaImageModelEntry</c>.</summary>
    internal static ModelEntry<LumaImageRequestConfig> GetLumaImageModelEntry(string modelId)
    {
        var supportsFileInputs = ImageModelIds.Contains(modelId)
            ? ModelCapability.Supported
            : ModelCapability.Unknown;
        var supportsMaskInputs = supportsFileInputs.IsSupported
            ? ModelCapability.Unsupported
            : ModelCapability.Unknown;

        return new ModelEntry<LumaImageRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Image = new ImageCapabilities
                {
                    Description = s_imageDescriptions.TryGetValue(modelId, out var description)
                        ? description
                        : null,
                    SizesDescription =
                        "Accepted size or aspect ratio depends on the model and operation.",
                    FileInput = supportsFileInputs,
                    MaskInput = supportsMaskInputs,
                    MaxImagesPerCall = 1,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Image = LumaProviderOptions.Image.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
            RequestConfig = new LumaImageRequestConfig(),
        };
    }
}
