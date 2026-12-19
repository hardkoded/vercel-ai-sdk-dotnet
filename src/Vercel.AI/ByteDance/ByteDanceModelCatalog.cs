// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.ByteDance;

/// <summary>Maps to <c>requestConfig</c> of a ByteDance model entry. The image entry has an empty <c>image</c> config.</summary>
internal sealed class ByteDanceRequestConfig
{
    /// <summary>Upstream <c>requestConfig.image</c>. Null on a video entry.</summary>
    public ByteDanceImageRequestConfig? Image { get; init; }
}

/// <summary>Maps to <c>requestConfig.image</c> of a ByteDance model entry. It declares nothing.</summary>
internal sealed class ByteDanceImageRequestConfig { }

/// <summary>Known options accepted under <c>providerOptions.bytedance</c>. Maps to <c>byteDanceProviderOptions</c>.</summary>
internal static class ByteDanceProviderOptions
{
    /// <summary>Maps to <c>byteDanceProviderOptions.image</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Image =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["watermark"] = new(
                "Whether to add an \"AI generated\" watermark to the bottom-right corner of the output image."
            ),
            ["outputFormat"] = new(
                "Format of the generated image file. Supported by `seedream-5-0` and `dola-seedream-5-0-pro`; `seedream-4-5` / `seedream-4-0` always return `jpeg`."
            ),
            ["size"] = new(
                "A resolution level (e.g. `1K`, `2K`, `3K`, `4K`) as an alternative to passing pixel dimensions via the top-level `size` parameter. When set, this overrides the top-level `size`. Available levels vary by model."
            ),
            ["sequentialImageGeneration"] = new(
                "Set to `'auto'` to generate a batch of related images (e.g. storyboards or brand visuals). Defaults to `'disabled'` (single image)."
            ),
            ["maxImages"] = new(
                "Maximum number of images to generate when `sequentialImageGeneration` is `'auto'`. The number of input reference images plus generated images must not exceed the model's limit."
            ),
            ["optimizePromptMode"] = new(
                "Prompt optimization mode. `seedream-4-0` supports both `'standard'` and `'fast'`; other models support `'standard'` only."
            ),
        };

    /// <summary>Maps to <c>byteDanceProviderOptions.video</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Video =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["watermark"] = new("watermark"),
            ["generateAudio"] = new("generateAudio"),
            ["cameraFixed"] = new("cameraFixed"),
            ["returnLastFrame"] = new("returnLastFrame"),
            ["serviceTier"] = new("serviceTier"),
            ["draft"] = new("draft"),
            ["omniReferenceTaskType"] = new(
                "Task type for an omni reference request (`auto`, `reference`, `edit`, or `extend`). Seedance 2.5 and later only."
            ),
            ["outputFormat"] = new(
                "Container format of the generated video (`mp4` or `mov`). Seedance 2.5 and later only."
            ),
            ["lastFrameImage"] = new("lastFrameImage"),
            ["referenceImages"] = new("referenceImages"),
            ["referenceVideos"] = new("referenceVideos"),
            ["referenceAudio"] = new("referenceAudio"),
            ["pollIntervalMs"] = new("pollIntervalMs"),
            ["pollTimeoutMs"] = new("pollTimeoutMs"),
        };
}

/// <summary>ByteDance model catalog. Maps to <c>bytedance-model-catalog.ts</c>.</summary>
internal static class ByteDanceModelCatalog
{
    private static readonly IReadOnlyList<string> s_imageModelIds =
    [
        "dola-seedream-5-0-pro-260628",
        "seedream-5-0-260128",
        "seedream-5-0-lite-260128",
        "seedream-4-5-251128",
        "seedream-4-0-250828",
    ];

    private static readonly IReadOnlyList<string> s_videoModelIds =
    [
        "dreamina-seedance-2-6-261215",
        "dreamina-seedance-2-5-260628",
        "dreamina-seedance-2-5-flash-261115",
        "dreamina-seedance-2-0-mini-260615",
        "dreamina-seedance-2-0-fast-260128",
        "dreamina-seedance-2-0-260128",
        "seedance-1-5-pro-251215",
        "seedance-1-0-pro-250528",
        "seedance-1-0-pro-fast-251015",
        "seedance-1-0-lite-t2v-250428",
        "seedance-1-0-lite-i2v-250428",
    ];

    private static readonly IReadOnlyDictionary<
        string,
        (string Name, string Description)
    > s_imageDetails = new Dictionary<string, (string, string)>(StringComparer.Ordinal)
    {
        ["dola-seedream-5-0-pro-260628"] = (
            "Seedream 5.0 Pro",
            "Text-to-image, single/multi image-to-image, interactive editing (markers). Sizes: 1K, 2K. Formats: png, jpeg. Up to 10 references."
        ),
        ["seedream-5-0-260128"] = (
            "Seedream 5.0 Lite",
            "Text-to-image, single/multi image-to-image, batch generation. Sizes: 2K, 3K, 4K. Formats: png, jpeg. Up to 14 references."
        ),
        ["seedream-5-0-lite-260128"] = (
            "Seedream 5.0 Lite",
            "Text-to-image, single/multi image-to-image, batch generation. Sizes: 2K, 3K, 4K. Formats: png, jpeg. Up to 14 references."
        ),
        ["seedream-4-5-251128"] = (
            "Seedream 4.5",
            "Text-to-image, single/multi image-to-image, batch generation. Sizes: 2K, 4K. Format: jpeg. Up to 14 references."
        ),
        ["seedream-4-0-250828"] = (
            "Seedream 4.0",
            "Text-to-image, single/multi image-to-image, batch generation, fast prompt mode. Sizes: 1K, 2K, 4K. Format: jpeg. Up to 14 references."
        ),
    };

    private static readonly IReadOnlyDictionary<
        string,
        (string Name, string Description)
    > s_videoDetails = new Dictionary<string, (string, string)>(StringComparer.Ordinal)
    {
        ["dreamina-seedance-2-6-261215"] = (
            "Seedance 2.6",
            "T2V, I2V (first frame), I2V (first+last frame), reference images (up to 30), videos (up to 10), and audio (up to 10), video editing and extension, audio-video sync. Duration: 4-30s. Resolution: 720p, 1080p, 4k."
        ),
        ["dreamina-seedance-2-5-260628"] = (
            "Seedance 2.5",
            "T2V, I2V (first frame), I2V (first+last frame), reference images (up to 30), videos (up to 10), and audio (up to 10), video editing and extension, audio-video sync, draft mode. Duration: 4-30s. Resolution: 480p, 720p, 1080p, 4k."
        ),
        ["dreamina-seedance-2-5-flash-261115"] = (
            "Seedance 2.5 Flash",
            "T2V, I2V (first frame), I2V (first+last frame), reference images (up to 10), videos (up to 5), and audio (up to 5), video editing and extension, audio-video sync. Duration: 4-30s. Resolution: 480p, 720p."
        ),
        ["dreamina-seedance-2-0-mini-260615"] = (
            "Seedance 2.0 Mini",
            "T2V, I2V, reference videos (up to 3), reference audio (up to 3), audio-video sync. Duration: 4-15s. Resolution: 480p, 720p."
        ),
        ["dreamina-seedance-2-0-fast-260128"] = (
            "Seedance 2.0 Fast",
            "T2V, I2V, reference videos (up to 3), reference audio (up to 3), audio-video sync. Optimized for speed. Duration: 4-15s. Resolution: 480p, 720p."
        ),
        ["dreamina-seedance-2-0-260128"] = (
            "Seedance 2.0",
            "T2V, I2V, reference videos (up to 3), reference audio (up to 3), audio-video sync. Duration: 4-15s. Resolution: 480p, 720p, 1080p, 4k."
        ),
        ["seedance-1-5-pro-251215"] = (
            "Seedance 1.5 Pro",
            "T2V, I2V (first frame), I2V (first+last frame), audio-video sync, draft mode. Duration: 4-12s. Resolution: 480p, 720p, 1080p."
        ),
        ["seedance-1-0-pro-250528"] = (
            "Seedance 1.0 Pro",
            "T2V, I2V (first frame), I2V (first+last frame). Duration: 2-12s. Resolution: 480p, 720p, 1080p."
        ),
        ["seedance-1-0-pro-fast-251015"] = (
            "Seedance 1.0 Pro Fast",
            "T2V, I2V (first frame). Optimized for speed and cost. Duration: 2-12s."
        ),
        ["seedance-1-0-lite-t2v-250428"] = (
            "Seedance 1.0 Lite (T2V)",
            "Text-to-video only. Duration: 2-12s. Resolution: 480p, 720p, 1080p."
        ),
        ["seedance-1-0-lite-i2v-250428"] = (
            "Seedance 1.0 Lite (I2V)",
            "I2V (first frame), I2V (first+last frame), multi-reference images (1-4). Duration: 2-12s. Resolution: 480p, 720p."
        ),
    };

    // BytePlus lists only Seedance 2.6 and the 2.5 series as supporting
    // `omni_reference_task_type` and `output_format`.
    private static readonly IReadOnlyList<string> s_omniReferenceVideoModelIds =
    [
        "dreamina-seedance-2-6-261215",
        "dreamina-seedance-2-5-260628",
        "dreamina-seedance-2-5-flash-261115",
    ];

    /// <summary>Entries of every known model id. Maps to <c>byteDanceModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<
        string,
        ModelEntry<ByteDanceRequestConfig>
    > Entries = CreateEntries();

    /// <summary>Returns the entry of an image model. Maps to <c>getByteDanceImageModelEntry</c>.</summary>
    internal static ModelEntry<ByteDanceRequestConfig> GetByteDanceImageModelEntry(string modelId)
    {
        // Only the listed Seedream models are known to take file inputs; they take no mask.
        var listed = s_imageModelIds.Contains(modelId);
        var hasDetails = s_imageDetails.TryGetValue(modelId, out var details);
        return new ModelEntry<ByteDanceRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Image = new ImageCapabilities
                {
                    Name = hasDetails ? details.Name : null,
                    Description = hasDetails ? details.Description : null,
                    SizesDescription =
                        "Accepted size or aspect ratio depends on the model and operation.",
                    FileInput = listed ? ModelCapability.Supported : ModelCapability.Unknown,
                    MaskInput = listed ? ModelCapability.Unsupported : ModelCapability.Unknown,
                    MaxImagesPerCall = 1,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Image = Unknown(ByteDanceProviderOptions.Image),
            },
            RequestConfig = new ByteDanceRequestConfig
            {
                Image = new ByteDanceImageRequestConfig(),
            },
        };
    }

    /// <summary>Returns the entry of a video model. Maps to <c>getByteDanceVideoModelEntry</c>.</summary>
    internal static ModelEntry<ByteDanceRequestConfig> GetByteDanceVideoModelEntry(string modelId)
    {
        var hasDetails = s_videoDetails.TryGetValue(modelId, out var details);
        var omniReferenceSupport = s_videoModelIds.Contains(modelId)
            ? (
                s_omniReferenceVideoModelIds.Contains(modelId)
                    ? ModelCapability.Supported
                    : ModelCapability.Unsupported
            )
            : ModelCapability.Unknown;
        var videoOptions = Unknown(ByteDanceProviderOptions.Video);
        videoOptions["omniReferenceTaskType"] = omniReferenceSupport;
        videoOptions["outputFormat"] = omniReferenceSupport;
        return new ModelEntry<ByteDanceRequestConfig>
        {
            Capabilities = new ModelCapabilities
            {
                Video = new VideoCapabilities
                {
                    Name = hasDetails ? details.Name : null,
                    Description = hasDetails ? details.Description : null,
                    Inputs = new VideoInputCapabilities
                    {
                        Text = ModelCapability.Supported,
                        Image = ModelCapability.When("Requires an image-capable Seedance model."),
                        FirstFrame = ModelCapability.When(
                            "Requires an image-capable Seedance model."
                        ),
                        LastFrame = ModelCapability.When(
                            "Requires a model supporting first and last frames."
                        ),
                        ReferenceImage = ModelCapability.When(
                            "Requires a model supporting reference images."
                        ),
                        ReferenceVideo = ModelCapability.When("Requires Seedance 2.0 or later."),
                    },
                    GenerateAudio = ModelCapability.When(
                        "Requires an audio-capable Seedance model."
                    ),
                    AspectRatio = ModelCapability.Supported,
                    Resolution = ModelCapability.Supported,
                    Duration = ModelCapability.Supported,
                    Fps = ModelCapability.Unsupported,
                    Seed = ModelCapability.Supported,
                    MaxVideosPerCall = 1,
                },
            },
            ProviderOptions = new ModelProviderOptions { Video = videoOptions },
        };
    }

    private static Dictionary<string, ModelEntry<ByteDanceRequestConfig>> CreateEntries()
    {
        var entries = new Dictionary<string, ModelEntry<ByteDanceRequestConfig>>(
            StringComparer.Ordinal
        );
        foreach (var id in s_imageModelIds)
        {
            entries[id] = GetByteDanceImageModelEntry(id);
        }

        foreach (var id in s_videoModelIds)
        {
            entries[id] = GetByteDanceVideoModelEntry(id);
        }

        return entries;
    }

    private static Dictionary<string, ModelCapability> Unknown(
        IReadOnlyDictionary<string, ProviderOptionDefinition> options
    ) =>
        options.Keys.ToDictionary(key => key, _ => ModelCapability.Unknown, StringComparer.Ordinal);
}
