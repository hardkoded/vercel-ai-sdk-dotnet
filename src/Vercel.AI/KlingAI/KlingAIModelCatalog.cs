// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.KlingAI;

/// <summary>Maps to <c>requestConfig</c> of a KlingAI model entry.</summary>
internal sealed class KlingAIRequestConfig
{
    /// <summary>Upstream <c>requestConfig.video</c>.</summary>
    public KlingAIVideoRequestConfig? Video { get; init; }
}

/// <summary>Maps to <c>requestConfig.video</c> of a KlingAI model entry.</summary>
internal sealed class KlingAIVideoRequestConfig
{
    /// <summary>Upstream <c>mode</c>: <c>t2v</c>, <c>i2v</c> or <c>motion-control</c>. Null for an id with no known suffix.</summary>
    public string? Mode { get; init; }
}

/// <summary>Known options accepted under <c>providerOptions.klingai</c>. Maps to <c>klingAIProviderOptions</c>.</summary>
internal static class KlingAIProviderOptions
{
    /// <summary>Maps to <c>klingAIProviderOptions.video</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Video =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["mode"] = new(
                "Video generation mode. - `'std'`: Standard mode — cost-effective. - `'pro'`: Professional mode — higher quality but longer generation time."
            ),
            ["pollIntervalMs"] = new(
                "Polling interval in milliseconds for checking task status. Default: 5000 (5 seconds)."
            ),
            ["pollTimeoutMs"] = new(
                "Maximum time in milliseconds to wait for video generation. Default: 600000 (10 minutes)."
            ),
            ["negativePrompt"] = new(
                "Negative text prompt to specify what to avoid. Cannot exceed 2500 characters."
            ),
            ["sound"] = new(
                "Whether to generate sound simultaneously when generating videos. Only V2.6 and subsequent versions support this parameter, and requires `mode: 'pro'`."
            ),
            ["cfgScale"] = new(
                "Flexibility in video generation. The higher the value, the lower the model's flexibility, and the stronger the relevance to the user's prompt. Value range: [0, 1]. Kling-v2.x models do not support this parameter."
            ),
            ["cameraControl"] = new(
                "Camera movement control. If not specified, the model will intelligently match based on the input text/images."
            ),
            ["imageTail"] = new(
                "End frame image for I2V start+end frame control. Supports image URL or raw base64-encoded image data. Requires `mode: 'pro'` for most models."
            ),
            ["staticMask"] = new(
                "Static brush mask image for I2V motion brush. Supports image URL or raw base64-encoded image data."
            ),
            ["dynamicMasks"] = new(
                "Dynamic brush configurations for I2V motion brush. Up to 6 groups, each with a mask and motion trajectories."
            ),
            ["multiShot"] = new(
                "Enable multi-shot video generation (Kling v3.0+). When true, the video is split into up to 6 storyboard shots with individual prompts and durations. When multiShot is true with shotType 'customize', multiPrompt is required. When multiShot is true, the main prompt parameter is ignored by the API."
            ),
            ["shotType"] = new(
                "Storyboard method for multi-shot video generation (Kling v3.0+). Required when multiShot is true. - `'customize'`: User-defined shots via multiPrompt. - `'intelligence'`: Model auto-segments based on the main prompt."
            ),
            ["multiPrompt"] = new(
                "Per-shot details for multi-shot video generation (Kling v3.0+). Required when multiShot is true and shotType is 'customize'. Up to 6 shots. Each shot has an index, prompt (max 512 chars), and duration in seconds. Shot durations must sum to the total duration."
            ),
            ["elementList"] = new(
                "Reference elements for element control (Kling v3.0+). Supports video character elements and multi-image elements. - I2V: Up to 3 reference elements. Cannot coexist with voiceList. - Motion Control: Currently only 1 element supported. When referencing an element, the generated video can only refer to the orientation of the person in the video."
            ),
            ["voiceList"] = new(
                "Voice references for voice control (Kling v3.0+). Up to 2 voice references. Referenced via `<<<voice_1>>>` template syntax in the prompt. When voiceList is used and the prompt references voice IDs, sound must be set to 'on'. Cannot coexist with elementList on the I2V endpoint."
            ),
            ["watermarkEnabled"] = new("Whether to generate watermarked results simultaneously."),
            ["videoUrl"] = new(
                "URL of the reference video. The character actions in the generated video are consistent with the reference video. Supports .mp4/.mov, max 100MB, side lengths 340px–3850px, duration 3–30 seconds (depends on `characterOrientation`)."
            ),
            ["characterOrientation"] = new(
                "Orientation of the characters in the generated video. - `'image'`: Same orientation as the person in the image. Reference video duration max 10 seconds. - `'video'`: Same orientation as the person in the video. Reference video duration max 30 seconds."
            ),
            ["keepOriginalSound"] = new(
                "Whether to keep the original sound of the reference video. Default: `'yes'`."
            ),
        };
}

/// <summary>KlingAI model catalog. Maps to <c>klingai-model-catalog.ts</c>.</summary>
internal static class KlingAIModelCatalog
{
    private static readonly IReadOnlyList<string> s_videoModelIds =
    [
        "kling-v1-t2v",
        "kling-v1.6-t2v",
        "kling-v2-master-t2v",
        "kling-v2.1-master-t2v",
        "kling-v2.5-turbo-t2v",
        "kling-v2.6-t2v",
        "kling-v3.0-t2v",
        "kling-v1-i2v",
        "kling-v1.5-i2v",
        "kling-v1.6-i2v",
        "kling-v2-master-i2v",
        "kling-v2.1-i2v",
        "kling-v2.1-master-i2v",
        "kling-v2.5-turbo-i2v",
        "kling-v2.6-i2v",
        "kling-v3.0-i2v",
        "kling-v2.6-motion-control",
        "kling-v3.0-motion-control",
    ];

    private static readonly IReadOnlyDictionary<string, string> s_videoDescriptions =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["kling-v3.0-t2v"] = "Latest v3.0, multi-shot, voice control, sound (3-15s)",
            ["kling-v2.6-t2v"] = "V2.6, sound in pro mode",
            ["kling-v2.5-turbo-t2v"] = "Optimized for speed, std and pro",
            ["kling-v2.1-master-t2v"] = "High-quality generation, pro only",
            ["kling-v2-master-t2v"] = "Master-quality generation",
            ["kling-v1.6-t2v"] = "V1.6 generation, std and pro",
            ["kling-v1-t2v"] = "Original V1 model, supports camera control (std)",
            ["kling-v3.0-i2v"] = "Latest v3.0, multi-shot, element/voice control, sound (3-15s)",
            ["kling-v2.6-i2v"] = "V2.6, sound and end-frame in pro mode",
            ["kling-v2.5-turbo-i2v"] = "Optimized for speed, end-frame in pro",
            ["kling-v2.1-master-i2v"] = "High-quality generation, pro only",
            ["kling-v2.1-i2v"] = "V2.1 generation, end-frame in pro",
            ["kling-v2-master-i2v"] = "Master-quality generation",
            ["kling-v1.6-i2v"] = "V1.6 generation, end-frame in pro",
            ["kling-v1.5-i2v"] = "V1.5 generation, end-frame and motion brush in pro",
            ["kling-v1-i2v"] = "Original V1 model, end-frame and motion brush in std/pro",
            ["kling-v3.0-motion-control"] =
                "Latest v3.0, enhanced facial consistency via element binding",
            ["kling-v2.6-motion-control"] =
                "Transfers motion from a reference video to a character image",
        };

    /// <summary>Entries of every known model id. Maps to <c>klingAIModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, ModelEntry<KlingAIRequestConfig>> Entries =
        s_videoModelIds.ToDictionary(id => id, GetKlingAIVideoModelEntry, StringComparer.Ordinal);

    /// <summary>
    /// Returns the model name the API expects, such as <c>kling-v2-6</c> for <c>kling-v2.6-t2v</c>. Maps to
    /// <c>getKlingAIApiModelName</c>. <paramref name="mode"/> is <c>t2v</c>, <c>i2v</c>, <c>mi2v</c> or <c>motion-control</c>.
    /// </summary>
    internal static string GetKlingAIApiModelName(string modelId, string mode)
    {
        var suffix = mode switch
        {
            "motion-control" => "-motion-control",
            "mi2v" => "-i2v",
            _ => "-" + mode,
        };
        var baseName = modelId.Substring(0, modelId.Length - suffix.Length);
        if (baseName.EndsWith(".0", StringComparison.Ordinal))
        {
            baseName = baseName.Substring(0, baseName.Length - 2);
        }

        return baseName.Replace('.', '-');
    }

    /// <summary>Returns the entry of a video model. Maps to <c>getKlingAIVideoModelEntry</c>.</summary>
    internal static ModelEntry<KlingAIRequestConfig> GetKlingAIVideoModelEntry(string modelId)
    {
        var mode = ResolveMode(modelId);
        return new ModelEntry<KlingAIRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Video = new VideoCapabilities
                {
                    Description = s_videoDescriptions.TryGetValue(modelId, out var description)
                        ? description
                        : null,
                    Inputs = new VideoInputCapabilities
                    {
                        Text =
                            mode == "motion-control" ? ModelCapability.Unsupported
                            : mode is null ? ModelCapability.Unknown
                            : ModelCapability.Supported,
                        Image = mode is null
                            ? ModelCapability.Unknown
                            : ModelCapability.From(mode != "t2v"),
                        FirstFrame = mode is null
                            ? ModelCapability.Unknown
                            : ModelCapability.From(mode == "i2v"),
                        LastFrame =
                            mode == "i2v"
                                ? ModelCapability.When(
                                    "Requires an end-frame-capable model and API mode."
                                )
                            : mode is null ? ModelCapability.Unknown
                            : ModelCapability.Unsupported,
                        ReferenceImage = mode is null
                            ? ModelCapability.Unknown
                            : ModelCapability.From(mode == "i2v"),
                        ReferenceVideo = ModelCapability.Unsupported,
                    },
                    GenerateAudio =
                        mode == "motion-control"
                            ? ModelCapability.Unsupported
                            : ModelCapability.When("Requires a sound-capable model and API mode."),
                    AspectRatio =
                        mode == "t2v" ? ModelCapability.Supported
                        : mode == "i2v"
                            ? ModelCapability.When("Supported for multi-image-to-video requests.")
                        : ModelCapability.Unsupported,
                    Resolution = ModelCapability.Unsupported,
                    Duration = mode is null
                        ? ModelCapability.Unknown
                        : ModelCapability.From(mode != "motion-control"),
                    Fps = ModelCapability.Unsupported,
                    Seed = ModelCapability.Unsupported,
                    MaxVideosPerCall = 1,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Video = KlingAIProviderOptions.Video.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
            RequestConfig = new KlingAIRequestConfig
            {
                Video = new KlingAIVideoRequestConfig { Mode = mode },
            },
        };
    }

    private static string? ResolveMode(string modelId)
    {
        if (modelId.EndsWith("-t2v", StringComparison.Ordinal))
        {
            return "t2v";
        }

        if (modelId.EndsWith("-i2v", StringComparison.Ordinal))
        {
            return "i2v";
        }

        return modelId.EndsWith("-motion-control", StringComparison.Ordinal)
            ? "motion-control"
            : null;
    }
}
