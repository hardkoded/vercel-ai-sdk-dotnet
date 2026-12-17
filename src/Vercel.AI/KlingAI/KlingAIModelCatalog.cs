// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.RegularExpressions;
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
    /// <summary>Upstream <c>mode</c>: <c>t2v</c>, <c>i2v</c>, <c>motion-control</c> or <c>v4</c>. Null for an id with no known suffix.</summary>
    public string? Mode { get; init; }
}

/// <summary>Known options accepted under <c>providerOptions.klingai</c>. Maps to <c>klingAIProviderOptions</c>.</summary>
internal static class KlingAIProviderOptions
{
    /// <summary>Maps to <c>klingAIProviderOptions.image</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Image =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["resolution"] = new(
                "Output image resolution tier (`'2k'`, `'4k'`, or `'8k'`). Defaults to `'2k'`."
            ),
            ["aspectRatio"] = new(
                "Aspect ratio of the generated images. Overrides the top-level `aspectRatio` option and additionally supports `'auto'`."
            ),
            ["resultType"] = new(
                "Output generation mode: `'single'` for independent images controlled by `n` (1-9), or `'series'` for a coordinated series controlled by `seriesAmount`."
            ),
            ["seriesAmount"] = new(
                "Number of images to generate in `'series'` mode (integer 2-10 or `'auto'`). Only applies when `resultType` is `'series'`."
            ),
            ["elements"] = new(
                "Multi-image reference elements to include alongside reference images, referenced via `@id` in the prompt. Combined images and elements must not exceed 10."
            ),
            ["fileIds"] = new(
                "Custom reference IDs corresponding by index to the top-level `files` array, used to reference images via `@id` in the prompt. Defaults to `'image_1'`, `'image_2'`, etc."
            ),
            ["watermarkEnabled"] = new("Whether to generate watermarked results simultaneously."),
            ["externalTaskId"] = new("User-defined external task ID."),
            ["callbackUrl"] = new("Callback URL for asynchronous task status notifications."),
            ["pollIntervalMs"] = new(
                "Polling interval in milliseconds for checking task status. Default: 2000 (2 seconds)."
            ),
            ["pollTimeoutMs"] = new(
                "Maximum time in milliseconds to wait for image generation. Default: 300000 (5 minutes)."
            ),
        };

    /// <summary>Maps to <c>klingAIProviderOptions.video</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Video =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["mode"] = new(
                "Video generation mode (Kling v1-v3). - `'std'`: Standard mode — cost-effective. - `'pro'`: Professional mode — higher quality but longer generation time."
            ),
            ["pollIntervalMs"] = new(
                "Polling interval in milliseconds for checking task status. Default: 5000 (5 seconds)."
            ),
            ["pollTimeoutMs"] = new(
                "Maximum time in milliseconds to wait for video generation. Default: 600000 (10 minutes)."
            ),
            ["negativePrompt"] = new(
                "Negative text prompt to specify what to avoid (Kling v1-v3). Cannot exceed 2500 characters."
            ),
            ["sound"] = new(
                "Whether to generate sound simultaneously when generating videos (Kling v2.6-v3.0). Requires `mode: 'pro'`."
            ),
            ["cfgScale"] = new(
                "Flexibility in video generation (Kling v1.x). The higher the value, the lower the model's flexibility, and the stronger the relevance to the user's prompt. Value range: [0, 1]."
            ),
            ["cameraControl"] = new(
                "Camera movement control (Kling v1-v3). If not specified, the model will intelligently match based on the input text/images."
            ),
            ["imageTail"] = new(
                "End frame image for I2V start+end frame control. Supports image URL or raw base64-encoded image data. Requires `mode: 'pro'` for most legacy models."
            ),
            ["staticMask"] = new(
                "Static brush mask image for I2V motion brush (Kling v1-v3). Supports image URL or raw base64-encoded image data."
            ),
            ["dynamicMasks"] = new(
                "Dynamic brush configurations for I2V motion brush (Kling v1-v3). Up to 6 groups, each with a mask and motion trajectories."
            ),
            ["multiShot"] = new(
                "Enable multi-shot video generation (Kling v3.0). When true, the video is split into up to 6 storyboard shots with individual prompts and durations. When multiShot is true with shotType 'customize', multiPrompt is required. When multiShot is true, the main prompt parameter is ignored by the API."
            ),
            ["shotType"] = new(
                "Storyboard method for multi-shot video generation (Kling v3.0). Required when multiShot is true. - `'customize'`: User-defined shots via multiPrompt. - `'intelligence'`: Model auto-segments based on the main prompt."
            ),
            ["multiPrompt"] = new(
                "Per-shot details for multi-shot video generation (Kling v3.0). Required when multiShot is true and shotType is 'customize'. Up to 6 shots. Each shot has an index, prompt (max 512 chars), and duration in seconds. Shot durations must sum to the total duration."
            ),
            ["elementList"] = new(
                "Reference elements for element control (Kling v3.0). Supports video character elements and multi-image elements."
            ),
            ["voiceList"] = new(
                "Voice references for voice control (Kling v3.0). Up to 2 voice references. Referenced via `<<<voice_1>>>` template syntax in the prompt."
            ),
            ["watermarkEnabled"] = new("Whether to generate watermarked results simultaneously."),
            ["videoUrl"] = new(
                "URL of the reference video for motion control (Kling v2.6-v3.0). Supports .mp4/.mov, max 100MB, side lengths 340px-3850px, duration 3-30 seconds."
            ),
            ["characterOrientation"] = new(
                "Orientation of the characters in the generated video for motion control (Kling v2.6-v3.0). - `'image'`: Same orientation as the person in the image. - `'video'`: Same orientation as the person in the video."
            ),
            ["keepOriginalSound"] = new(
                "Whether to keep the original sound of the reference video for motion control (Kling v2.6-v3.0). Default: `'yes'`."
            ),
            ["resolution"] = new(
                "Output video resolution tier for Kling 4.0+ models (`'720p'`, `'1080p'`, or `'4k'` on `kling-4.0`; `'720p'` on `kling-4.0-flash`; `'480p'` or `'1080p'` on `kling-4.5-preview`; `'1080p'` only on `/draft-to-video` — any other resolution emits an unsupported warning and omits `settings`). Overrides top-level `resolution`."
            ),
            ["aspectRatio"] = new(
                "Aspect ratio of the generated video for Kling 4.0+ models (`'21:9'`, `'16:9'`, `'9:16'`, `'1:1'`, `'4:3'`, `'3:4'`, or `'adaptive'`). Overrides top-level `aspectRatio`."
            ),
            ["audio"] = new(
                "Audio handling mode for Kling 4.0+ Omni video generation (`'native'` or `'original'`). Defaults to `'native'`."
            ),
            ["endpoint"] = new(
                "Explicit endpoint selection for Kling 4.0+ video models (`'text-to-video'`, `'image-to-video'`, `'omni-video'` on Kling 4.0, or `'draft-to-video'` on `kling-4.5-preview`). Auto-selected from inputs when omitted."
            ),
            ["promptMode"] = new(
                "Prompt interpretation mode for `kling-4.5-preview` text-to-video and image-to-video (`'director'` or `'precision'`). `'precision'` requires Kling enterprise allowlisting and returns an error otherwise."
            ),
            ["draftId"] = new(
                "Draft video output ID (`outputs[].id`) from a succeeded 480p draft task on `kling-4.5-preview`, used to render the final 1080p video via `/draft-to-video`. Only `'1080p'` resolution is accepted; any other resolution emits an unsupported warning and omits `settings`."
            ),
            ["referenceVideoType"] = new(
                "Role for video files passed via `inputReferences` on Kling 4.0+ models (`'feature'` for `feature_video`, `'base'` for `base_video`). Defaults to `'feature'`."
            ),
            ["contents"] = new(
                "Explicit structured `contents` array for Kling 4.0+ image-to-video and Omni requests (supports `middle_frame`, custom `@id` names, and mixed media). Overrides top-level media inputs."
            ),
            ["elements"] = new(
                "Reference elements for Kling 4.0+ Omni video generation, referenced via `@id` in the prompt."
            ),
            ["callbackUrl"] = new(
                "Callback URL for asynchronous Kling 4.0+ video task status notifications. Overrides top-level `webhookUrl` when both are provided."
            ),
            ["externalTaskId"] = new("User-defined external task ID for Kling 4.0+ video tasks."),
        };
}

/// <summary>KlingAI model catalog. Maps to <c>klingai-model-catalog.ts</c>.</summary>
internal static class KlingAIModelCatalog
{
    private static readonly IReadOnlyList<string> s_imageModelIds = ["kling-image-4.0"];

    private static readonly IReadOnlyList<string> s_videoModelIds =
    [
        "kling-4.0",
        "kling-4.0-flash",
        "kling-4.5-preview",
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
            ["kling-4.0"] =
                "Kling 4.0 unified T2V, multi-keyframe I2V, and Omni multi-reference video (720p/1080p/4K, 3-30s, native audio)",
            ["kling-4.0-flash"] =
                "Kling 4.0 Flash fast T2V, first-frame I2V, and Omni multi-reference video (720p, 3-20s, native audio)",
            ["kling-4.5-preview"] =
                "Kling 4.5 Preview T2V, first/last-frame I2V, and 480p-to-1080p Draft Mode (480p/1080p, 3-45s or prompt duration/30s default, native audio)",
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

    private static readonly Regex s_klingV4VideoModelRegex = new(
        @"^kling-(\d+)(?:\.\d+)*(?:-[a-z0-9-]+)?\z",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    private static readonly HashSet<string> s_v4VideoOptions = new(StringComparer.Ordinal)
    {
        "resolution",
        "aspectRatio",
        "audio",
        "endpoint",
        "referenceVideoType",
        "contents",
        "elements",
        "callbackUrl",
        "externalTaskId",
        "imageTail",
        "watermarkEnabled",
    };

    private static readonly HashSet<string> s_v45PreviewVideoOptions = new(StringComparer.Ordinal)
    {
        "resolution",
        "aspectRatio",
        "endpoint",
        "contents",
        "promptMode",
        "draftId",
        "imageTail",
        "callbackUrl",
        "externalTaskId",
        "watermarkEnabled",
    };

    private static readonly HashSet<string> s_v4OnlyVideoOptions =
    [
        .. s_v4VideoOptions,
        .. s_v45PreviewVideoOptions,
    ];

    /// <summary>Entries of every known model id. Maps to <c>klingAIModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, ModelEntry<KlingAIRequestConfig>> Entries =
        s_imageModelIds
            .Select(id => (Id: id, Entry: GetKlingAIImageModelEntry()))
            .Concat(s_videoModelIds.Select(id => (Id: id, Entry: GetKlingAIVideoModelEntry(id))))
            .ToDictionary(pair => pair.Id, pair => pair.Entry, StringComparer.Ordinal);

    /// <summary>
    /// True for a Kling 4.0+ video model id such as <c>kling-4.0</c> or <c>kling-4.0-flash</c>. Maps to
    /// <c>isKlingV4VideoModel</c>.
    /// </summary>
    internal static bool IsKlingV4VideoModel(string modelId)
    {
        if (
            modelId.EndsWith("-t2v", StringComparison.Ordinal)
            || modelId.EndsWith("-i2v", StringComparison.Ordinal)
            || modelId.EndsWith("-motion-control", StringComparison.Ordinal)
        )
        {
            return false;
        }

        var match = s_klingV4VideoModelRegex.Match(modelId);
        return match.Success
            && int.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture)
                >= 4;
    }

    /// <summary>Returns the model name the image API expects. Maps to <c>getKlingAIImageApiModelName</c>.</summary>
    internal static string GetKlingAIImageApiModelName(string modelId)
    {
        const string prefix = "kling-image-";
        return modelId.StartsWith(prefix, StringComparison.Ordinal)
            ? "kling-" + modelId.Substring(prefix.Length)
            : modelId;
    }

    /// <summary>
    /// Returns the model name the API expects, such as <c>kling-v2-6</c> for <c>kling-v2.6-t2v</c>. Maps to
    /// <c>getKlingAIApiModelName</c>. <paramref name="mode"/> is <c>t2v</c>, <c>i2v</c>, <c>mi2v</c>, <c>motion-control</c> or <c>v4</c>.
    /// </summary>
    internal static string GetKlingAIApiModelName(string modelId, string mode)
    {
        if (mode == "v4")
        {
            return modelId;
        }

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
        var isV4 = mode == "v4";
        var isFlash = isV4 && modelId.EndsWith("-flash", StringComparison.Ordinal);
        var isKling45Preview = isV4 && modelId == "kling-4.5-preview";
        s_videoDescriptions.TryGetValue(modelId, out var description);
        return new ModelEntry<KlingAIRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Video = isV4
                    ? new VideoCapabilities
                    {
                        Description = description,
                        Inputs = new VideoInputCapabilities
                        {
                            Text = ModelCapability.Supported,
                            Image = ModelCapability.Supported,
                            FirstFrame = ModelCapability.Supported,
                            LastFrame =
                                isFlash ? ModelCapability.Unsupported
                                : isKling45Preview
                                    ? ModelCapability.When(
                                        "Requires a first frame; last frame alone is not supported."
                                    )
                                : ModelCapability.Supported,
                            ReferenceImage = ModelCapability.From(!isKling45Preview),
                            ReferenceVideo = ModelCapability.From(!isKling45Preview),
                        },
                        GenerateAudio = ModelCapability.When(
                            "Audio is always generated natively; disabling audio is not supported."
                        ),
                        AspectRatio = isKling45Preview
                            ? ModelCapability.When(
                                "Supported for text-to-video (including adaptive); image-to-video uses the first frame aspect ratio."
                            )
                            : ModelCapability.Supported,
                        Resolution =
                            isFlash ? ModelCapability.When("720p only.")
                            : isKling45Preview ? ModelCapability.When("480p (draft) and 1080p.")
                            : ModelCapability.Supported,
                        Duration = ModelCapability.Supported,
                        Fps = ModelCapability.Unsupported,
                        Seed = ModelCapability.Unsupported,
                        MaxVideosPerCall = 1,
                    }
                    : new VideoCapabilities
                    {
                        Description = description,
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
                                : ModelCapability.When(
                                    "Requires a sound-capable model and API mode."
                                ),
                        AspectRatio =
                            mode == "t2v" ? ModelCapability.Supported
                            : mode == "i2v"
                                ? ModelCapability.When(
                                    "Supported for multi-image-to-video requests."
                                )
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
                    key =>
                        isV4
                            ? isKling45Preview
                                ? ModelCapability.From(s_v45PreviewVideoOptions.Contains(key))
                                : key == "imageTail" && isFlash
                                    ? ModelCapability.Unsupported
                                    : ModelCapability.From(s_v4VideoOptions.Contains(key))
                            : s_v4OnlyVideoOptions.Contains(key)
                            && key != "imageTail"
                            && key != "watermarkEnabled"
                                ? ModelCapability.Unsupported
                                : ModelCapability.Unknown,
                    StringComparer.Ordinal
                ),
            },
            RequestConfig = new KlingAIRequestConfig
            {
                Video = new KlingAIVideoRequestConfig { Mode = mode },
            },
        };
    }

    /// <summary>Returns the entry of an image model. Maps to <c>getKlingAIImageModelEntry</c>.</summary>
    internal static ModelEntry<KlingAIRequestConfig> GetKlingAIImageModelEntry()
    {
        return new ModelEntry<KlingAIRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Image = new ImageCapabilities
                {
                    FileInput = ModelCapability.Supported,
                    MaskInput = ModelCapability.Unsupported,
                    SizesDescription =
                        "2K, 4K, and 8K resolution tiers with aspect ratios 16:9, 9:16, 1:1, 4:3, 3:4, 3:2, 2:3, 21:9, or auto.",
                    MaxImagesPerCall = 9,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Image = KlingAIProviderOptions.Image.Keys.ToDictionary(
                    key => key,
                    key =>
                        key == "seriesAmount"
                            ? ModelCapability.When("Only applies when `resultType` is `'series'`.")
                            : ModelCapability.Supported,
                    StringComparer.Ordinal
                ),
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

        if (modelId.EndsWith("-motion-control", StringComparison.Ordinal))
        {
            return "motion-control";
        }

        return IsKlingV4VideoModel(modelId) ? "v4" : null;
    }
}
