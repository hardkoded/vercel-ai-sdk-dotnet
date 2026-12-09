// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.RegularExpressions;
using Vercel.AI.Provider;

namespace Vercel.AI.BlackForestLabs;

/// <summary>Maps to the <c>modelApi</c> of <c>requestConfig.image</c> in <c>getBlackForestLabsImageModelEntry</c>.</summary>
internal enum BlackForestLabsModelApi
{
    /// <summary>Upstream <c>'legacy'</c>.</summary>
    Legacy,

    /// <summary>Upstream <c>'flux-3-image'</c>.</summary>
    Flux3Image,

    /// <summary>Upstream <c>'flux-3-image-klein'</c>.</summary>
    Flux3ImageKlein,

    /// <summary>Upstream <c>'latest'</c>.</summary>
    Latest,
}

/// <summary>Maps to <c>requestConfig.image</c> of a Black Forest Labs image model entry.</summary>
internal sealed class BlackForestLabsImageRequestConfig
{
    /// <summary>Upstream <c>modelApi</c>.</summary>
    public BlackForestLabsModelApi ModelApi { get; init; }

    /// <summary>Upstream <c>inputImageKey</c>.</summary>
    public string InputImageKey { get; init; } = "input_image";
}

/// <summary>Maps to the <c>modelApi</c> of <c>requestConfig.video</c> in <c>getBlackForestLabsVideoModelEntry</c>.</summary>
internal enum BlackForestLabsVideoModelApi
{
    /// <summary>Upstream <c>'flux-3-video'</c>.</summary>
    Flux3Video,

    /// <summary>Upstream <c>'latest'</c>.</summary>
    Latest,
}

/// <summary>Maps to <c>requestConfig.video</c> of a Black Forest Labs video model entry.</summary>
internal sealed class BlackForestLabsVideoRequestConfig
{
    /// <summary>Upstream <c>modelApi</c>.</summary>
    public BlackForestLabsVideoModelApi ModelApi { get; init; }
}

/// <summary>Maps to <c>requestConfig</c> of a Black Forest Labs model entry.</summary>
internal sealed class BlackForestLabsRequestConfig
{
    /// <summary>Upstream <c>image</c>.</summary>
    public BlackForestLabsImageRequestConfig? Image { get; init; }

    /// <summary>Upstream <c>video</c>.</summary>
    public BlackForestLabsVideoRequestConfig? Video { get; init; }
}

/// <summary>Known options accepted under <c>providerOptions.blackForestLabs</c>. Maps to <c>blackForestLabsProviderOptions</c>.</summary>
internal static class BlackForestLabsProviderOptions
{
    /// <summary>Maps to <c>blackForestLabsProviderOptions.image</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Image =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["resolution"] = new("resolution"),
            ["grounding"] = new("grounding"),
            ["version"] = new("version"),
            ["mode"] = new(
                "FLUX 3.1 Image speed and quality trade-off: `fast` or `quality`. Defaults to `quality`."
            ),
            ["imagePrompt"] = new("imagePrompt"),
            ["imagePromptStrength"] = new("imagePromptStrength"),
            ["inputImage"] = new("inputImage"),
            ["inputImage2"] = new("inputImage2"),
            ["inputImage3"] = new("inputImage3"),
            ["inputImage4"] = new("inputImage4"),
            ["inputImage5"] = new("inputImage5"),
            ["inputImage6"] = new("inputImage6"),
            ["inputImage7"] = new("inputImage7"),
            ["inputImage8"] = new("inputImage8"),
            ["inputImage9"] = new("inputImage9"),
            ["inputImage10"] = new("inputImage10"),
            ["steps"] = new("steps"),
            ["guidance"] = new("guidance"),
            ["width"] = new("width"),
            ["height"] = new("height"),
            ["outputFormat"] = new("outputFormat"),
            ["promptUpsampling"] = new("promptUpsampling"),
            ["raw"] = new("raw"),
            ["safetyTolerance"] = new("safetyTolerance"),
            ["webhookSecret"] = new("webhookSecret"),
            ["webhookUrl"] = new("webhookUrl"),
            ["pollIntervalMillis"] = new("pollIntervalMillis"),
            ["pollTimeoutMillis"] = new("pollTimeoutMillis"),
        };

    /// <summary>Maps to <c>blackForestLabsProviderOptions.video</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Video =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["resolution"] = new(
                "Output resolution tier: `hd` or `fhd`, plus `qhd` and `uhd` on FLUX 3.1 video. Takes precedence over the top-level `resolution`, which is expressed as `{width}x{height}` and has to be mapped onto a tier."
            ),
            ["aspectRatio"] = new(
                "Aspect ratio of the generated video. Takes precedence over the top-level `aspectRatio`, and unlike it can be set to `auto`. `9:21` requires FLUX 3.1 video."
            ),
            ["keyframes"] = new(
                "Keyframes for image-to-video generation, for the shapes the top-level `image` and `frameImages` options cannot express: more than two images, or images pinned to a specific second. Takes precedence over both. One image opens the clip, two open and close it, and with more the extras are spaced evenly in between. Three or more plain images require an explicit `duration`. `flux-3-video` only."
            ),
            ["safetyTolerance"] = new(
                "Moderation strictness from 0 (strictest). Defaults to 2. FLUX 3 video accepts up to 4. FLUX 3.1 video accepts up to 6 with an approved organization moderation policy, and up to 4 otherwise. On FLUX 3 video, sexual content is capped at 3 and hate content at 2 regardless of the request, and any request carrying conditioning media is capped at 2."
            ),
            ["draft"] = new(
                "Render a fast, lower-quality preview instead of the finished video. Defaults to `false`. `flux-3-video` only; use `mode: 'fast'` on FLUX 3.1 video."
            ),
            ["draftCache"] = new(
                "Encrypted draft-cache bundle from a prior `draft` generation, which switches the request to draft-enhance mode: the bundle is replayed at full quality. `flux-3-video` only. Either the base64-encoded `.bin` downloaded from the draft's `draftCache` URL, or that URL itself while it is still in its expiry window."
            ),
            ["version"] = new("Model version to pin. Only `latest` is available today."),
            ["mode"] = new(
                "Speed and quality trade-off for FLUX 3.1 video: `fast` returns sooner, `quality` gives the highest fidelity. Defaults to `quality`. Not supported by `flux-3-video`."
            ),
        };
}

/// <summary>Black Forest Labs model catalog. Maps to <c>black-forest-labs-model-catalog.ts</c>.</summary>
internal static class BlackForestLabsModelCatalog
{
    private static readonly Regex s_legacyFamily = new(
        @"^flux-[12](?:[.-]|\z)",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    /// <summary>Maps to <c>imageModelIds</c>.</summary>
    internal static readonly IReadOnlyList<string> ImageModelIds =
    [
        "flux-3.1-image",
        "flux-3-image",
        "flux-3-image-klein",
        "flux-kontext-pro",
        "flux-kontext-max",
        "flux-pro-1.1-ultra",
        "flux-pro-1.1",
        "flux-pro-1.0-fill",
    ];

    /// <summary>Maps to <c>videoModelIds</c>.</summary>
    internal static readonly IReadOnlyList<string> VideoModelIds =
    [
        "flux-3.1-video",
        "flux-3-video",
    ];

    private static readonly IReadOnlyDictionary<string, string> s_imageDescriptions =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["flux-3.1-image"] =
                "FLUX 3.1 Image for text-to-image and editing with up to ten reference images, in fast or quality mode, up to 4K",
            ["flux-3-image"] =
                "FLUX 3 for text-to-image and editing with up to ten reference images and optional web grounding",
            ["flux-3-image-klein"] =
                "FLUX 3 Image Klein for fast generation and editing, with open weights and exact output dimensions",
            ["flux-2-pro"] =
                "FLUX.2 [pro] for text-to-image and reference-based editing in one endpoint",
            ["flux-2-max"] =
                "FLUX.2 [max] for the highest prompt adherence and detail in the FLUX.2 family",
            ["flux-2-flex"] =
                "FLUX.2 [flex] exposes `steps` and `guidance` so you can trade speed against quality",
            ["flux-2-klein-9b"] = "FLUX.2 [klein] 9B, an open-weight distilled model",
            ["flux-2-klein-4b"] =
                "FLUX.2 [klein] 4B, the smallest and cheapest open-weight FLUX.2 model",
            ["flux-kontext-pro"] =
                "FLUX.1 Kontext [pro] handles both text and reference images as inputs, enabling targeted edits and complex transformations",
            ["flux-kontext-max"] =
                "FLUX.1 Kontext [max] with improved prompt adherence and typography generation",
            ["flux-pro-1.1-ultra"] = "Ultra-fast, ultra high-resolution image creation",
            ["flux-pro-1.1"] = "Fast, high-quality image generation from text.",
            ["flux-pro-1.0-fill"] =
                "Inpainting model for filling masked regions of images with new content",
        };

    private static readonly IReadOnlyDictionary<string, string> s_videoDescriptions =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["flux-3.1-video"] =
                "Up to 4K and 20 seconds, with synchronized audio, in fast or quality mode. Text-to-video, a start frame, and up to eight image, video, and audio references.",
            ["flux-3-video"] =
                "Up to full-HD and 20 seconds, with synchronized audio. Text-to-video, keyframes, and video continuation.",
        };

    /// <summary>Entries of every known model id. Maps to <c>blackForestLabsModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<
        string,
        ModelEntry<BlackForestLabsRequestConfig>
    > Entries = CreateEntries();

    /// <summary>Returns the entry of an image model. Maps to <c>getBlackForestLabsImageModelEntry</c>.</summary>
    internal static ModelEntry<BlackForestLabsRequestConfig> GetBlackForestLabsImageModelEntry(
        string modelId
    )
    {
        var modelApi = GetModelApi(modelId);
        bool? supportsFileInputs;
        if (
            modelApi != BlackForestLabsModelApi.Legacy
            || modelId is "flux-kontext-pro" or "flux-kontext-max" or "flux-pro-1.0-fill"
        )
        {
            supportsFileInputs = true;
        }
        else if (modelId is "flux-pro-1.1-ultra" or "flux-pro-1.1")
        {
            supportsFileInputs = false;
        }
        else
        {
            supportsFileInputs = null;
        }

        bool? supportsMaskInputs =
            modelId == "flux-pro-1.0-fill" ? true
            : supportsFileInputs == null ? null
            : false;

        return new ModelEntry<BlackForestLabsRequestConfig>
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
                    FileInput = ToCapability(supportsFileInputs),
                    MaskInput = ToCapability(supportsMaskInputs),
                    MaxImagesPerCall = 1,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Image = Unknown(BlackForestLabsProviderOptions.Image),
            },
            RequestConfig = new BlackForestLabsRequestConfig
            {
                Image = new BlackForestLabsImageRequestConfig
                {
                    ModelApi = modelApi,
                    InputImageKey = modelId == "flux-pro-1.0-fill" ? "image" : "input_image",
                },
            },
        };
    }

    /// <summary>Returns the entry of a video model. Maps to <c>getBlackForestLabsVideoModelEntry</c>.</summary>
    internal static ModelEntry<BlackForestLabsRequestConfig> GetBlackForestLabsVideoModelEntry(
        string modelId
    )
    {
        // FLUX 3.1 video and unknown model IDs inherit the latest supported video API.
        var modelApi =
            modelId == "flux-3-video"
                ? BlackForestLabsVideoModelApi.Flux3Video
                : BlackForestLabsVideoModelApi.Latest;
        var isFlux3Video = modelApi == BlackForestLabsVideoModelApi.Flux3Video;
        return new ModelEntry<BlackForestLabsRequestConfig>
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
                        Text = ModelCapability.Supported,
                        Image = ModelCapability.Supported,
                        FirstFrame = ModelCapability.Supported,
                        LastFrame = ModelCapability.From(isFlux3Video),
                        ReferenceImage = ModelCapability.From(!isFlux3Video),
                        ReferenceVideo = ModelCapability.Supported,
                    },
                    GenerateAudio = isFlux3Video
                        ? ModelCapability.Supported
                        : ModelCapability.When(
                            "Audio is always generated; disabling it is unsupported."
                        ),
                    AspectRatio = ModelCapability.Supported,
                    Resolution = ModelCapability.Supported,
                    Duration = ModelCapability.Supported,
                    Fps = ModelCapability.Unsupported,
                    Seed = ModelCapability.Unsupported,
                    MaxVideosPerCall = 1,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Video = Unknown(BlackForestLabsProviderOptions.Video),
            },
            RequestConfig = new BlackForestLabsRequestConfig
            {
                Video = new BlackForestLabsVideoRequestConfig { ModelApi = modelApi },
            },
        };
    }

    private static BlackForestLabsModelApi GetModelApi(string modelId)
    {
        if (
            modelId is "flux-pro" or "flux-dev"
            || modelId.StartsWith("flux-pro-", StringComparison.Ordinal)
            || modelId.StartsWith("flux-kontext-", StringComparison.Ordinal)
            || s_legacyFamily.IsMatch(modelId)
        )
        {
            return BlackForestLabsModelApi.Legacy;
        }

        if (modelId == "flux-3-image")
        {
            return BlackForestLabsModelApi.Flux3Image;
        }

        if (modelId.StartsWith("flux-3-image-klein", StringComparison.Ordinal))
        {
            return BlackForestLabsModelApi.Flux3ImageKlein;
        }

        // FLUX 3.1 Image and unknown model ids inherit the latest supported image API.
        return BlackForestLabsModelApi.Latest;
    }

    private static ModelCapability ToCapability(bool? value) =>
        value is { } supported ? ModelCapability.From(supported) : ModelCapability.Unknown;

    private static Dictionary<string, ModelEntry<BlackForestLabsRequestConfig>> CreateEntries()
    {
        var entries = new Dictionary<string, ModelEntry<BlackForestLabsRequestConfig>>(
            StringComparer.Ordinal
        );
        foreach (var id in ImageModelIds)
        {
            entries[id] = GetBlackForestLabsImageModelEntry(id);
        }

        foreach (var id in VideoModelIds)
        {
            entries[id] = GetBlackForestLabsVideoModelEntry(id);
        }

        foreach (var id in s_imageDescriptions.Keys)
        {
            entries[id] = GetBlackForestLabsImageModelEntry(id);
        }

        return entries;
    }

    private static Dictionary<string, ModelCapability> Unknown(
        IReadOnlyDictionary<string, ProviderOptionDefinition> options
    ) =>
        options.Keys.ToDictionary(key => key, _ => ModelCapability.Unknown, StringComparer.Ordinal);
}
