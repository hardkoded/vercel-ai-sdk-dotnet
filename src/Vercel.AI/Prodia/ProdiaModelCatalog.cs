// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Prodia;

/// <summary>Language capabilities of a Prodia model. Maps to the catalog's <c>capabilities.language</c>.</summary>
public sealed class ProdiaLanguageCapabilities : LanguageCapabilities
{
    /// <summary>Upstream <c>textGeneration</c>. Prodia language models only produce images.</summary>
    public bool TextGeneration { get; init; }

    /// <summary>Upstream <c>imageGeneration</c>.</summary>
    public bool ImageGeneration { get; init; }
}

/// <summary>Known options accepted under <c>providerOptions.prodia</c>. Maps to <c>prodiaProviderOptions</c>.</summary>
internal static class ProdiaProviderOptions
{
    /// <summary>Maps to <c>prodiaProviderOptions.image</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Image =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["steps"] = new(
                "Amount of computational iterations to run. More is typically higher quality."
            ),
            ["width"] = new("Width of the output image in pixels."),
            ["height"] = new("Height of the output image in pixels."),
            ["stylePreset"] = new("Apply a visual theme to your output image."),
            ["loras"] = new("Augment the output with a LoRa model."),
            ["progressive"] = new("When using JPEG output, return a progressive JPEG."),
        };

    /// <summary>Maps to <c>prodiaProviderOptions.language</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["aspectRatio"] = new("Aspect ratio for the output image."),
        };

    /// <summary>Maps to <c>prodiaProviderOptions.video</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Video =
        new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal)
        {
            ["resolution"] = new("Video resolution (e.g. \"480p\", \"720p\")."),
        };
}

/// <summary>Prodia model catalog. Maps to <c>prodia-model-catalog.ts</c>.</summary>
internal static class ProdiaModelCatalog
{
    private const string Img2VidModelId = "inference.wan2-2.lightning.img2vid.v0";
    private const string Txt2VidModelId = "inference.wan2-2.lightning.txt2vid.v0";

    private static readonly IReadOnlyList<string> s_imageModelIds =
    [
        "inference.flux-fast.schnell.txt2img.v2",
        "inference.flux.schnell.txt2img.v2",
    ];

    private static readonly IReadOnlyList<string> s_languageModelIds =
    [
        "inference.nano-banana.img2img.v2",
    ];

    private static readonly IReadOnlyList<string> s_videoModelIds =
    [
        Txt2VidModelId,
        Img2VidModelId,
    ];

    private static readonly IReadOnlyDictionary<string, string> s_imageDescriptions =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["inference.flux-fast.schnell.txt2img.v2"] =
                "Fast FLUX Schnell model for text-to-image generation",
            ["inference.flux.schnell.txt2img.v2"] =
                "FLUX Schnell model for text-to-image generation",
        };

    /// <summary>Entries of every known model id. Maps to <c>prodiaModelCatalog</c>.</summary>
    internal static readonly IReadOnlyDictionary<string, ModelEntry<object>> Entries =
        CreateEntries();

    /// <summary>Returns the entry of an image model. Maps to <c>getProdiaImageModelEntry</c>.</summary>
    internal static ModelEntry<object> GetProdiaImageModelEntry(string modelId) =>
        new()
        {
            Capabilities = new ModelCapabilities
            {
                Image = new ImageCapabilities
                {
                    Description = s_imageDescriptions.TryGetValue(modelId, out var description)
                        ? description
                        : null,
                    SizesDescription =
                        "Output width and height in pixels, configured with size or providerOptions.prodia.",
                    FileInput = ModelCapability.Unsupported,
                    MaskInput = ModelCapability.Unsupported,
                    MaxImagesPerCall = 1,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Image = Unknown(ProdiaProviderOptions.Image),
            },
        };

    /// <summary>Returns the entry of a language model. Maps to <c>getProdiaLanguageModelEntry</c>.</summary>
    internal static ModelEntry<object> GetProdiaLanguageModelEntry(string modelId) =>
        new()
        {
            Capabilities = new ModelCapabilities
            {
                Language = new ProdiaLanguageCapabilities
                {
                    Inputs = new LanguageInputCapabilities
                    {
                        Image = ModelCapability.Supported,
                        Audio = ModelCapability.Unsupported,
                    },
                    ObjectGeneration = ModelCapability.Unsupported,
                    Tools = new LanguageToolCapabilities
                    {
                        Usage = ModelCapability.Unsupported,
                        Streaming = ModelCapability.Unsupported,
                    },
                    Reasoning = new LanguageReasoningCapabilities
                    {
                        Support = ModelCapability.Unsupported,
                    },
                    Sampling = new LanguageSamplingCapabilities
                    {
                        Temperature = ModelCapability.Unsupported,
                        TopP = ModelCapability.Unsupported,
                        Logprobs = ModelCapability.Unsupported,
                    },
                    TextGeneration = false,
                    ImageGeneration = true,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Language = Unknown(ProdiaProviderOptions.Language),
            },
        };

    /// <summary>Returns the entry of a video model. Maps to <c>getProdiaVideoModelEntry</c>.</summary>
    internal static ModelEntry<object> GetProdiaVideoModelEntry(string modelId) =>
        new()
        {
            Capabilities = new ModelCapabilities
            {
                Video = new VideoCapabilities
                {
                    Inputs = new VideoInputCapabilities
                    {
                        Text = ModelCapability.Supported,
                        Image = modelId switch
                        {
                            Img2VidModelId => ModelCapability.Supported,
                            Txt2VidModelId => ModelCapability.Unsupported,
                            _ => ModelCapability.Unknown,
                        },
                        FirstFrame = ModelCapability.Unsupported,
                        LastFrame = ModelCapability.Unsupported,
                        ReferenceImage = ModelCapability.Unsupported,
                        ReferenceVideo = ModelCapability.Unsupported,
                    },
                    GenerateAudio = ModelCapability.Unsupported,
                    AspectRatio = ModelCapability.Unsupported,
                    Resolution = ModelCapability.When(
                        "Configured through providerOptions.prodia.resolution."
                    ),
                    Duration = ModelCapability.Unsupported,
                    Fps = ModelCapability.Unsupported,
                    Seed = ModelCapability.Supported,
                    MaxVideosPerCall = 1,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Video = Unknown(ProdiaProviderOptions.Video),
            },
        };

    private static Dictionary<string, ModelEntry<object>> CreateEntries()
    {
        var entries = new Dictionary<string, ModelEntry<object>>(StringComparer.Ordinal);
        foreach (var id in s_imageModelIds)
        {
            entries[id] = GetProdiaImageModelEntry(id);
        }

        foreach (var id in s_languageModelIds)
        {
            entries[id] = GetProdiaLanguageModelEntry(id);
        }

        foreach (var id in s_videoModelIds)
        {
            entries[id] = GetProdiaVideoModelEntry(id);
        }

        return entries;
    }

    private static Dictionary<string, ModelCapability> Unknown(
        IReadOnlyDictionary<string, ProviderOptionDefinition> options
    ) =>
        options.Keys.ToDictionary(key => key, _ => ModelCapability.Unknown, StringComparer.Ordinal);
}
