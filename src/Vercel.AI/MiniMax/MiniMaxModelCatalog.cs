// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.MiniMax;

/// <summary>Known options accepted under <c>providerOptions.minimax</c>. Upstream <c>miniMaxProviderOptions</c>.</summary>
public static class MiniMaxProviderOptions
{
    /// <summary>Image options (upstream <c>miniMaxProviderOptions.image</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Image =
        new Dictionary<string, ProviderOptionDefinition>
        {
            ["area"] = new("Output area: 1K, 2K, or 4K. Use without a pixel size."),
            ["disablePromptEnhanced"] = new(
                "Disable prompt enhancement for text-to-image requests."
            ),
            ["outputCompression"] = new("JPEG or WebP compression quality, from 0 to 100."),
            ["outputFormat"] = new("Output format: JPEG, PNG, or WebP."),
        };

    /// <summary>Language options (upstream <c>miniMaxProviderOptions.language</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Language =
        new Dictionary<string, ProviderOptionDefinition>
        {
            ["effort"] = new(
                "Reasoning effort for MiniMax M3.1 and later models. Higher levels can use more reasoning tokens and increase latency. Defaults to the server's setting."
            ),
            ["serviceTier"] = new(
                "Request admission tier (`standard` or `priority`), sent as `service_tier`. Priority admission is billed at 1.5x the standard price. Omit to use the API's default tier."
            ),
            ["thinking"] = new("thinking"),
        };

    /// <summary>Video options (upstream <c>miniMaxProviderOptions.video</c>), keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Video =
        new Dictionary<string, ProviderOptionDefinition>
        {
            ["resolution"] = new("Output resolution."),
            ["ratio"] = new(
                "Aspect ratio of the generated video. Overrides the top-level `aspectRatio`."
            ),
            ["referenceAudioUrls"] = new("Reference audio URLs for reference-to-video generation."),
            ["aigcWatermark"] = new(
                "Whether to embed an AIGC watermark in the output. Defaults to `false`."
            ),
            ["pollIntervalMs"] = new(
                "Interval in milliseconds between task status polls. Default: 10000."
            ),
            ["pollTimeoutMs"] = new(
                "Maximum time in milliseconds to poll before timing out. Default: 600000."
            ),
        };
}

/// <summary>The request settings of one MiniMax video model (upstream <c>getMiniMaxVideoModelEntry</c>).</summary>
internal sealed class MiniMaxVideoModelEntry
{
    /// <summary>Creates an entry.</summary>
    public MiniMaxVideoModelEntry(
        IReadOnlyList<string> supportedResolutions,
        string defaultResolution,
        int minDurationSeconds,
        bool referenceImage
    )
    {
        SupportedResolutions = supportedResolutions;
        DefaultResolution = defaultResolution;
        MinDurationSeconds = minDurationSeconds;
        ReferenceImage = referenceImage;
    }

    /// <summary>Resolution tiers the model serves (<c>requestConfig.video.supportedResolutions</c>).</summary>
    public IReadOnlyList<string> SupportedResolutions { get; }

    /// <summary>Tier used when none is requested (<c>requestConfig.video.defaultResolution</c>).</summary>
    public string DefaultResolution { get; }

    /// <summary>Shortest duration the API accepts (<c>requestConfig.video.minDurationSeconds</c>).</summary>
    public int MinDurationSeconds { get; }

    /// <summary>Whether the model takes reference inputs (<c>capabilities.video.inputs.referenceImage</c>).</summary>
    public bool ReferenceImage { get; }
}

/// <summary>MiniMax model catalog (upstream <c>minimax-model-catalog.ts</c>), limited to what the video model reads.</summary>
internal static class MiniMaxModelCatalog
{
    /// <summary>Maps to <c>getMiniMaxVideoModelEntry</c>.</summary>
    public static MiniMaxVideoModelEntry GetMiniMaxVideoModelEntry(string modelId)
    {
        var (supported, defaultResolution) = modelId switch
        {
            "MiniMax-H3" => (new[] { "768P", "2K" }, "2K"),
            "MiniMax-H3-Max" => (new[] { "480P", "768P" }, "768P"),
            _ => (MiniMaxVideoModelOptions.MiniMaxVideoResolutions.ToArray(), "2K"),
        };
        return new MiniMaxVideoModelEntry(
            supported,
            defaultResolution,
            modelId == "MiniMax-H3" ? 4 : 5,
            modelId != "MiniMax-H3-Max"
        );
    }

    private static readonly string[] ListedLanguageModelIds =
    [
        "minimax-m3.1-flash",
        "minimax-m3",
        "minimax-m2.7",
        "minimax-m2.7-highspeed",
        "minimax-m2.5",
        "minimax-m2.5-highspeed",
        "minimax-m2.1",
        "minimax-m2.1-highspeed",
        "minimax-m2",
    ];

    private static readonly string[] ImageModelIds =
    [
        "MiniMax-H3-Image",
        "MiniMax-H3-Image-Highspeed",
    ];

    private static readonly string[] ListedVideoModelIds = ["MiniMax-H3", "MiniMax-H3-Max"];

    /// <summary>
    /// Entries of every known model id. Maps to <c>minimaxModelCatalog</c>; renamed because C# does not allow a member
    /// named like its class.
    /// </summary>
    public static IReadOnlyDictionary<string, ModelEntry<object>> Entries { get; } =
        CreateEntries();

    private static Dictionary<string, ModelEntry<object>> CreateEntries()
    {
        var entries = new Dictionary<string, ModelEntry<object>>(StringComparer.Ordinal);
        foreach (var id in ImageModelIds)
        {
            entries[id] = GetMiniMaxImageModelEntry();
        }

        foreach (var id in ListedLanguageModelIds)
        {
            entries[id] = CreateLanguageModelEntry(
                documented: true,
                image: id == "minimax-m3.1-flash"
            );
        }

        foreach (var id in ListedVideoModelIds)
        {
            entries[id] = CreateVideoModelEntry(references: id != "MiniMax-H3-Max");
        }

        return entries;
    }

    /// <summary>Maps to <c>createLanguageModelEntry</c> (capabilities and provider options only).</summary>
    private static ModelEntry<object> CreateLanguageModelEntry(bool documented, bool image)
    {
        var documentedSupport = documented ? ModelCapability.Supported : ModelCapability.Unknown;
        return new ModelEntry<object>
        {
            Capabilities = new ModelCapabilities
            {
                Language = new LanguageCapabilities
                {
                    Inputs = new LanguageInputCapabilities
                    {
                        Image = image ? ModelCapability.Supported : ModelCapability.Unsupported,
                        Audio = ModelCapability.Unsupported,
                    },
                    ObjectGeneration = documentedSupport,
                    Tools = new LanguageToolCapabilities
                    {
                        Usage = documentedSupport,
                        Streaming = documentedSupport,
                    },
                    Reasoning = new LanguageReasoningCapabilities
                    {
                        Support = ModelCapability.Supported,
                    },
                    Sampling = new LanguageSamplingCapabilities
                    {
                        Temperature = ModelCapability.Supported,
                        TopP = ModelCapability.Supported,
                        Logprobs = ModelCapability.Unsupported,
                    },
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Language = MiniMaxProviderOptions.Language.Keys.ToDictionary(
                    key => key,
                    _ => ModelCapability.Supported,
                    StringComparer.Ordinal
                ),
            },
        };
    }

    /// <summary>Maps to <c>createVideoModelEntry</c> (capabilities and provider options only).</summary>
    private static ModelEntry<object> CreateVideoModelEntry(bool references)
    {
        var options = MiniMaxProviderOptions.Video.Keys.ToDictionary(
            key => key,
            _ => ModelCapability.Supported,
            StringComparer.Ordinal
        );
        options["referenceAudioUrls"] = references
            ? ModelCapability.Supported
            : ModelCapability.Unsupported;
        return new ModelEntry<object>
        {
            Capabilities = new ModelCapabilities
            {
                Video = new VideoCapabilities
                {
                    Inputs = new VideoInputCapabilities
                    {
                        Text = ModelCapability.Supported,
                        Image = ModelCapability.Supported,
                        FirstFrame = ModelCapability.Supported,
                        LastFrame = ModelCapability.When("A first frame is also supplied."),
                        ReferenceImage = references
                            ? ModelCapability.Supported
                            : ModelCapability.Unsupported,
                        ReferenceVideo = references
                            ? ModelCapability.Supported
                            : ModelCapability.Unsupported,
                    },
                    GenerateAudio = ModelCapability.Unsupported,
                    AspectRatio = ModelCapability.When("No frame images are supplied."),
                    Resolution = ModelCapability.Supported,
                    Duration = ModelCapability.Supported,
                    Fps = ModelCapability.Unsupported,
                    Seed = ModelCapability.Unsupported,
                    MaxVideosPerCall = 1,
                },
            },
            ProviderOptions = new ModelProviderOptions { Video = options },
        };
    }

    /// <summary>Maps to <c>getMiniMaxImageModelEntry</c>. No capability differs between image models.</summary>
    private static ModelEntry<object> GetMiniMaxImageModelEntry()
    {
        return new ModelEntry<object>
        {
            Capabilities = new ModelCapabilities
            {
                Image = new ImageCapabilities
                {
                    FileInput = ModelCapability.Supported,
                    MaskInput = ModelCapability.Unsupported,
                    SizesDescription =
                        "655,360 to 20,000,000 pixels, with aspect ratio from 1:3 to 3:1.",
                    MaxImagesPerCall = 10,
                },
            },
            ProviderOptions = new ModelProviderOptions
            {
                Image = new Dictionary<string, ModelCapability>(StringComparer.Ordinal)
                {
                    ["area"] = ModelCapability.Supported,
                    ["disablePromptEnhanced"] = ModelCapability.When(
                        "Text-to-image requests only."
                    ),
                    ["outputCompression"] = ModelCapability.When("JPEG or WebP output only."),
                    ["outputFormat"] = ModelCapability.Supported,
                },
            },
        };
    }
}
