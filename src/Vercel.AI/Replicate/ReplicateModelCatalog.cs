// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.RegularExpressions;
using Vercel.AI.Provider;

namespace Vercel.AI.Replicate;

/// <summary>Maps to <c>requestConfig.image</c> of a Replicate model entry.</summary>
internal sealed class ReplicateImageRequestConfig
{
    /// <summary>Upstream <c>isFlux2Model</c>.</summary>
    public bool IsFlux2Model { get; init; }
}

/// <summary>Maps to <c>requestConfig</c> of a Replicate model entry.</summary>
internal sealed class ReplicateRequestConfig
{
    /// <summary>Upstream <c>image</c>.</summary>
    public ReplicateImageRequestConfig? Image { get; init; }
}

/// <summary>Known options accepted under <c>providerOptions.replicate</c>. Maps to <c>replicateProviderOptions</c>.</summary>
internal static class ReplicateProviderOptions
{
    /// <summary>Maps to <c>replicateProviderOptions.image</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Image =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["maxWaitTimeInSeconds"] = new(
                "Maximum time in seconds to wait for the prediction to complete in sync mode. By default, Replicate uses sync mode with a 60-second timeout. - When not specified: Uses default 60-second sync wait (`prefer: wait`) - When set to a positive number: Uses that duration (`prefer: wait=N`)"
            ),
            ["pollIntervalMillis"] = new(
                "Interval in milliseconds between polling attempts when the prediction does not complete within the synchronous wait duration. Defaults to 500 milliseconds."
            ),
            ["maxPollAttempts"] = new(
                "Maximum number of polling attempts before giving up. Defaults to 240 attempts."
            ),
            ["guidance_scale"] = new(
                "Guidance scale for classifier-free guidance. Higher values make the output more closely match the prompt."
            ),
            ["num_inference_steps"] = new(
                "Number of denoising steps. More steps = higher quality but slower."
            ),
            ["negative_prompt"] = new(
                "Negative prompt to guide what to avoid in the generation."
            ),
            ["output_format"] = new(
                "Output image format."
            ),
            ["output_quality"] = new(
                "Output image quality (1-100). Only applies to jpg and webp."
            ),
            ["strength"] = new(
                "Strength of the transformation for img2img (0-1). Lower values keep more of the original image."
            ),
        };

    /// <summary>Maps to <c>replicateProviderOptions.video</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Video =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["pollIntervalMs"] = new(
                "pollIntervalMs"
            ),
            ["pollTimeoutMs"] = new(
                "pollTimeoutMs"
            ),
            ["maxWaitTimeInSeconds"] = new(
                "Maximum time in seconds to wait for the prediction to complete in sync mode. By default, Replicate uses sync mode with a 60-second timeout. - When not specified: Uses default 60-second sync wait (`prefer: wait`) - When set to a positive number: Uses that duration (`prefer: wait=N`)"
            ),
            ["guidance_scale"] = new(
                "Guidance scale for classifier-free guidance. Higher values make the output more closely match the prompt."
            ),
            ["num_inference_steps"] = new(
                "Number of denoising steps. More steps = higher quality but slower."
            ),
            ["motion_bucket_id"] = new(
                "motion_bucket_id"
            ),
            ["cond_aug"] = new(
                "cond_aug"
            ),
            ["decoding_t"] = new(
                "decoding_t"
            ),
            ["video_length"] = new(
                "video_length"
            ),
            ["sizing_strategy"] = new(
                "sizing_strategy"
            ),
            ["frames_per_second"] = new(
                "frames_per_second"
            ),
            ["prompt_optimizer"] = new(
                "prompt_optimizer"
            ),
        };
}

/// <summary>Replicate model catalog. Maps to <c>replicate-model-catalog.ts</c>.</summary>
internal static class ReplicateModelCatalog
{
    /// <summary>Maps to <c>MAX_FLUX_2_INPUT_IMAGES</c>.</summary>
    internal const int MaxFlux2InputImages = 8;

    /// <summary>Maps to <c>imageModelIds</c>.</summary>
    internal static readonly IReadOnlyList<string> ImageModelIds =
    [
        "black-forest-labs/flux-1.1-pro",
        "black-forest-labs/flux-1.1-pro-ultra",
        "black-forest-labs/flux-dev",
        "black-forest-labs/flux-pro",
        "black-forest-labs/flux-schnell",
        "bytedance/sdxl-lightning-4step",
        "fofr/aura-flow",
        "fofr/latent-consistency-model",
        "fofr/realvisxl-v3-multi-controlnet-lora",
        "fofr/sdxl-emoji",
        "fofr/sdxl-multi-controlnet-lora",
        "ideogram-ai/ideogram-v2",
        "ideogram-ai/ideogram-v2-turbo",
        "lucataco/dreamshaper-xl-turbo",
        "lucataco/open-dalle-v1.1",
        "lucataco/realvisxl-v2.0",
        "lucataco/realvisxl2-lcm",
        "luma/photon",
        "luma/photon-flash",
        "nvidia/sana",
        "playgroundai/playground-v2.5-1024px-aesthetic",
        "recraft-ai/recraft-v3",
        "recraft-ai/recraft-v3-svg",
        "stability-ai/stable-diffusion-3.5-large",
        "stability-ai/stable-diffusion-3.5-large-turbo",
        "stability-ai/stable-diffusion-3.5-medium",
        "tstramer/material-diffusion",
        "black-forest-labs/flux-fill-pro",
        "black-forest-labs/flux-fill-dev",
        "black-forest-labs/flux-2-pro",
        "black-forest-labs/flux-2-dev",
    ];

    /// <summary>Maps to <c>videoModelIds</c>.</summary>
    internal static readonly IReadOnlyList<string> VideoModelIds =
    [
        "minimax/video-01",
        "minimax/video-01:6c1e4171-288a-4ca2-a738-894f0e87699d",
        "stability-ai/stable-video-diffusion:3f0457e4619daac51203dedb472816fd4af51f3149fa7a9e0b5ffcf1b8172438",
    ];

    private static readonly Regex s_flux2ModelPattern = new(
        @"^black-forest-labs/flux-2-",
        RegexOptions.None,
        TimeSpan.FromSeconds(1)
    );

    /// <summary>Entries of every known model id. Maps to <c>replicateModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, ModelEntry<ReplicateRequestConfig>> Entries =
        ImageModelIds
            .Select(id => (Id: id, Entry: GetReplicateImageModelEntry(id)))
            .Concat(VideoModelIds.Select(id => (Id: id, Entry: GetReplicateVideoModelEntry(id))))
            .ToDictionary(pair => pair.Id, pair => pair.Entry, StringComparer.Ordinal);

    /// <summary>Returns the entry of an image model. Maps to <c>getReplicateImageModelEntry</c>.</summary>
    internal static ModelEntry<ReplicateRequestConfig> GetReplicateImageModelEntry(string modelId)
    {
        var isFlux2Model = s_flux2ModelPattern.IsMatch(modelId);
        var supportsFileInputs =
            modelId
                is "black-forest-labs/flux-2-pro"
                    or "black-forest-labs/flux-2-dev"
                    or "black-forest-labs/flux-fill-pro"
                    or "black-forest-labs/flux-fill-dev";
        ModelCapability maskInputs;
        if (modelId is "black-forest-labs/flux-fill-pro" or "black-forest-labs/flux-fill-dev")
        {
            maskInputs = ModelCapability.Supported;
        }
        else
        {
            maskInputs = supportsFileInputs ? ModelCapability.Unsupported : ModelCapability.Unknown;
        }

        return new ModelEntry<ReplicateRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Image = new ImageCapabilities
                {
                    SizesDescription =
                        "Accepted size or aspect ratio depends on the model and operation.",
                    FileInput = supportsFileInputs
                        ? ModelCapability.Supported
                        : ModelCapability.Unknown,
                    MaskInput = maskInputs,
                    // Flux-2 models support up to 8 input images.
                    MaxImagesPerCall = isFlux2Model ? MaxFlux2InputImages : 1,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Image = ReplicateProviderOptions.Image.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
            RequestConfig = new ReplicateRequestConfig
            {
                Image = new ReplicateImageRequestConfig { IsFlux2Model = isFlux2Model },
            },
        };
    }

    /// <summary>Returns the entry of a video model. Maps to <c>getReplicateVideoModelEntry</c>.</summary>
    internal static ModelEntry<ReplicateRequestConfig> GetReplicateVideoModelEntry(string modelId)
    {
        var selected = ModelCapability.When("Supported by the selected model.");
        return new ModelEntry<ReplicateRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Video = new VideoCapabilities
                {
                    Inputs = new VideoInputCapabilities
                    {
                        Text = ModelCapability.Supported,
                        Image = selected,
                        FirstFrame = ModelCapability.Unsupported,
                        LastFrame = ModelCapability.Unsupported,
                        ReferenceImage = ModelCapability.Unsupported,
                        ReferenceVideo = ModelCapability.Unsupported,
                    },
                    GenerateAudio = ModelCapability.Unsupported,
                    AspectRatio = selected,
                    Resolution = selected,
                    Duration = selected,
                    Fps = selected,
                    Seed = selected,
                    MaxVideosPerCall = null,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Video = ReplicateProviderOptions.Video.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
        };
    }
}
