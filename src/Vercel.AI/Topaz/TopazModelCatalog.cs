// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Topaz;

/// <summary>The image request config of a Topaz model entry. Upstream <c>requestConfig.image</c>.</summary>
internal sealed class TopazImageRequestConfig
{
    /// <summary>The Topaz API model id, such as <c>Wonder 3.5</c>.</summary>
    public string ApiModelId { get; init; } = "";

    /// <summary>How often to poll the Topaz status endpoint, in milliseconds.</summary>
    public int PollIntervalMillis { get; init; }

    /// <summary>How long to wait for a job to finish, in milliseconds.</summary>
    public int PollTimeoutMillis { get; init; }
}

/// <summary>The video request config of a Topaz model entry. Upstream <c>requestConfig.video</c>.</summary>
internal sealed class TopazVideoRequestConfig
{
    /// <summary>The Topaz API model id, such as <c>prob-4</c>.</summary>
    public string ApiModelId { get; init; } = "";
}

/// <summary>The request config of a Topaz model entry. Upstream <c>requestConfig</c>.</summary>
internal sealed class TopazRequestConfig
{
    /// <summary>Maps to <c>requestConfig.image</c>.</summary>
    public TopazImageRequestConfig? Image { get; init; }

    /// <summary>Maps to <c>requestConfig.video</c>.</summary>
    public TopazVideoRequestConfig? Video { get; init; }
}

/// <summary>One known Topaz provider option: its name and description.</summary>
internal readonly record struct TopazProviderOption(string Name, string Description);

/// <summary>Known Topaz model option names, model ids, and per-model option support sets.</summary>
internal static class TopazModelOptions
{
    /// <summary>Known Topaz image model ids. Upstream <c>topazImageModelIds</c>.</summary>
    public static readonly IReadOnlyList<string> ImageModelIds = ["wonder-3.5"];

    /// <summary>Known Topaz video model ids. Upstream <c>topazVideoModelIds</c>.</summary>
    public static readonly IReadOnlyList<string> VideoModelIds =
    [
        "proteus",
        "starlight-precise-2.6",
    ];

    /// <summary>AI SDK image model id to Topaz API model name. Upstream <c>topazImageApiModelIds</c>.</summary>
    public static readonly IReadOnlyDictionary<string, string> ImageApiModelIds = new Dictionary<
        string,
        string
    >(StringComparer.Ordinal)
    {
        ["wonder-3.5"] = "Wonder 3.5",
    };

    /// <summary>AI SDK video model id to Topaz API model name. Upstream <c>topazVideoApiModelIds</c>.</summary>
    public static readonly IReadOnlyDictionary<string, string> VideoApiModelIds = new Dictionary<
        string,
        string
    >(StringComparer.Ordinal)
    {
        ["proteus"] = "prob-4",
        ["starlight-precise-2.6"] = "slp-2.6",
    };

    /// <summary>Default image polling interval in milliseconds. Upstream <c>topazImageRequestDefaults.pollIntervalMillis</c>.</summary>
    public const int ImagePollIntervalMillis = 2000;

    /// <summary>Default image polling timeout in milliseconds. Upstream <c>topazImageRequestDefaults.pollTimeoutMillis</c>.</summary>
    public const int ImagePollTimeoutMillis = 600000;

    /// <summary>Known Topaz image provider options. Maps to <c>topazProviderOptions.image</c>.</summary>
    public static readonly TopazProviderOption[] ImageOptions = new TopazProviderOption[]
    {
        new(
            "enhancementStrength",
            "How aggressively the model enhances the image. Defaults to `high`."
        ),
        new("grain", "Whether to add grain to the output. Defaults to `false`."),
        new("grainDensity", "Grain intensity, 0.0 to 1.0. Defaults to 0.5."),
        new("grainModel", "Grain model. Defaults to `silver`."),
        new("grainSize", "Grain particle size, 1 to 5. Defaults to 1."),
        new("grainStrength", "Grain effect strength, 0.0 to 1.0. Defaults to 0.5."),
        new(
            "inputWidth",
            "Width of the input image in pixels. Topaz infers this from the upload when omitted."
        ),
        new(
            "inputHeight",
            "Height of the input image in pixels. Topaz infers this from the upload when omitted."
        ),
        new(
            "outputWidth",
            "Width of the output image in pixels, 1 to 32000. Takes precedence over the width derived from the `size` call option."
        ),
        new(
            "outputHeight",
            "Height of the output image in pixels, 1 to 32000. Takes precedence over the height derived from the `size` call option."
        ),
        new("outputFormat", "Output image format. Defaults to the Topaz API default."),
        new(
            "cropToFill",
            "Whether to crop the output to fill the requested dimensions. Defaults to `false`."
        ),
        new("webhookUrl", "URL to receive job-status webhooks."),
        new(
            "pollIntervalMillis",
            "How often to poll the Topaz status endpoint, in milliseconds. Defaults to 2000."
        ),
        new(
            "pollTimeoutMillis",
            "How long to wait for the job to finish before failing, in milliseconds. Defaults to 600000 (10 minutes)."
        ),
    };

    /// <summary>Known Topaz video provider options. Maps to <c>topazProviderOptions.video</c>.</summary>
    public static readonly TopazProviderOption[] VideoOptions = new TopazProviderOption[]
    {
        new("source", "Input video metadata and container settings."),
        new(
            "output",
            "Output dimensions, encoding, container, frame rate, and audio transfer settings."
        ),
        new(
            "additionalFilters",
            "Extra `filters[]` entries to send alongside the model's own filter, e.g. a frame-interpolation filter. Each entry must include a `model` key."
        ),
        new(
            "filter",
            "Escape hatch for filter settings this package does not model yet. Merged into the model's filter entry, taking precedence over the typed options below."
        ),
        new("videoType", "Proteus: how the input frames are encoded."),
        new("auto", "Proteus: parameter estimation mode."),
        new("fieldOrder", "Proteus: field order for interlaced input."),
        new("focusFixLevel", "Proteus: focus-fix strength."),
        new("compression", "Proteus: compression artifact removal, -1 to 1."),
        new("details", "Proteus: detail recovery, -1 to 1."),
        new("prenoise", "Proteus: pre-processing noise reduction, 0 to 0.1."),
        new("noise", "Proteus: noise reduction, -1 to 1."),
        new("halo", "Proteus: halo suppression, -1 to 1."),
        new("preblur", "Proteus: pre-processing blur, -1 to 1."),
        new("blur", "Proteus: sharpening, -1 to 1."),
        new("grain", "Proteus: grain amount, 0 to 0.1."),
        new("grainSigma", "Proteus: grain sigma, 0 to 1."),
        new("grainSize", "Proteus: grain size, 0 to 5."),
        new("grainType", "Proteus: grain model."),
        new("recoverOriginalDetailValue", "Proteus: original detail recovery, 0 to 1."),
        new(
            "sharpness",
            "Starlight: sharpening applied to the output, 1.0 to 5.0. Defaults to 5.0."
        ),
        new("videoBitDepth", "Starlight: output bit depth."),
        new("videoCodec", "Starlight: output video codec."),
        new("videoProfile", "Starlight: output chroma subsampling profile."),
        new("watermark", "Starlight: whether to watermark the output. Defaults to `false`."),
    };

    /// <summary>Known Topaz video option names specific to the Proteus model.</summary>
    public static readonly HashSet<string> ProteusOptionNames = new HashSet<string>(
        new[]
        {
            "videoType",
            "auto",
            "fieldOrder",
            "focusFixLevel",
            "compression",
            "details",
            "prenoise",
            "noise",
            "halo",
            "preblur",
            "blur",
            "grain",
            "grainSigma",
            "grainSize",
            "grainType",
            "recoverOriginalDetailValue",
        },
        StringComparer.Ordinal
    );

    /// <summary>Known Topaz video option names specific to the Starlight model.</summary>
    public static readonly HashSet<string> StarlightOptionNames = new HashSet<string>(
        new[] { "sharpness", "videoBitDepth", "videoCodec", "videoProfile", "watermark" },
        StringComparer.Ordinal
    );
}

/// <summary>Known Topaz provider options, keyed by option name.</summary>
internal static class TopazProviderOptions
{
    /// <summary>Maps to <c>topazProviderOptions.image</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Image =
        BuildOptions(TopazModelOptions.ImageOptions);

    /// <summary>Maps to <c>topazProviderOptions.video</c>, keyed by option name.</summary>
    public static readonly IReadOnlyDictionary<string, ProviderOptionDefinition> Video =
        BuildOptions(TopazModelOptions.VideoOptions);

    private static IReadOnlyDictionary<string, ProviderOptionDefinition> BuildOptions(
        TopazProviderOption[] options
    )
    {
        var result = new Dictionary<string, ProviderOptionDefinition>(StringComparer.Ordinal);
        foreach (var option in options)
        {
            result[option.Name] = new ProviderOptionDefinition(option.Description);
        }

        return result;
    }
}

/// <summary>Creates the Topaz image capabilities. Maps to <c>topazImageCapabilities</c>.</summary>
internal static class TopazImageCapabilities
{
    /// <summary>Returns the image capabilities.</summary>
    public static ImageCapabilities Create() =>
        new()
        {
            SizesDescription = "Output width and height from 1 to 32000 pixels.",
            FileInput = ModelCapability.Supported,
            MaskInput = ModelCapability.Unsupported,
            MaxImagesPerCall = 1,
        };
}

/// <summary>Creates the Topaz video capabilities. Maps to <c>topazVideoCapabilities</c>.</summary>
internal static class TopazVideoCapabilities
{
    /// <summary>Returns the video capabilities.</summary>
    public static VideoCapabilities Create() =>
        new()
        {
            Inputs = new VideoInputCapabilities
            {
                Text = ModelCapability.Unsupported,
                Image = ModelCapability.Unsupported,
                FirstFrame = ModelCapability.Unsupported,
                LastFrame = ModelCapability.Unsupported,
                ReferenceImage = ModelCapability.Unsupported,
                ReferenceVideo = ModelCapability.Supported,
            },
            GenerateAudio = ModelCapability.Unsupported,
            AspectRatio = ModelCapability.Unsupported,
            Resolution = ModelCapability.Supported,
            Duration = ModelCapability.Unsupported,
            Fps = ModelCapability.Supported,
            Seed = ModelCapability.Unsupported,
            MaxVideosPerCall = 1,
        };
}

/// <summary>Maps to <c>topazModelCatalog</c>. Renamed because C# does not allow a member named like its class.</summary>
internal static class TopazModelCatalog
{
    /// <summary>Known Topaz image model ids. Upstream <c>topazImageModelIds</c>.</summary>
    public static readonly IReadOnlyList<string> ImageModelIds = TopazModelOptions.ImageModelIds;

    /// <summary>Known Topaz video model ids. Upstream <c>topazVideoModelIds</c>.</summary>
    public static readonly IReadOnlyList<string> VideoModelIds = TopazModelOptions.VideoModelIds;

    /// <summary>Entries of every known model id. Maps to <c>topazModelCatalog</c>.</summary>
    public static readonly IReadOnlyDictionary<string, ModelEntry<TopazRequestConfig>> Entries =
        BuildEntries();

    /// <summary>Maps to <c>getTopazImageModelEntry</c>. Unknown ids map onto themselves with unknown options.</summary>
    internal static ModelEntry<TopazRequestConfig> GetTopazImageModelEntry(string modelId)
    {
        var apiModelId = TopazModelOptions.ImageApiModelIds.TryGetValue(modelId, out var mapped)
            ? mapped
            : modelId;
        var known = false;
        foreach (var knownApiModelId in TopazModelOptions.ImageApiModelIds.Values)
        {
            known |= string.Equals(knownApiModelId, apiModelId, StringComparison.Ordinal);
        }

        var options = new Dictionary<string, ModelCapability>(StringComparer.Ordinal);
        foreach (var option in TopazModelOptions.ImageOptions)
        {
            options[option.Name] = known ? ModelCapability.Supported : ModelCapability.Unknown;
        }

        return new ModelEntry<TopazRequestConfig>
        {
            Capabilities = new ModelCapabilities { Image = TopazImageCapabilities.Create() },
            ProviderOptions = new ModelProviderOptions { Image = options },
            RequestConfig = new TopazRequestConfig
            {
                Image = new TopazImageRequestConfig
                {
                    ApiModelId = apiModelId,
                    PollIntervalMillis = TopazModelOptions.ImagePollIntervalMillis,
                    PollTimeoutMillis = TopazModelOptions.ImagePollTimeoutMillis,
                },
            },
        };
    }

    /// <summary>Maps to <c>getTopazVideoModelEntry</c>. Unknown ids map onto themselves with unknown options.</summary>
    internal static ModelEntry<TopazRequestConfig> GetTopazVideoModelEntry(string modelId)
    {
        var apiModelId = TopazModelOptions.VideoApiModelIds.TryGetValue(modelId, out var mapped)
            ? mapped
            : modelId;
        var proteus = string.Equals(
            TopazModelOptions.VideoApiModelIds["proteus"],
            apiModelId,
            StringComparison.Ordinal
        );
        var starlight = string.Equals(
            TopazModelOptions.VideoApiModelIds["starlight-precise-2.6"],
            apiModelId,
            StringComparison.Ordinal
        );
        var known = proteus || starlight;

        var options = new Dictionary<string, ModelCapability>(StringComparer.Ordinal);
        foreach (var option in TopazModelOptions.VideoOptions)
        {
            options[option.Name] = GetVideoOptionSupport(option.Name, known, proteus, starlight);
        }

        return new ModelEntry<TopazRequestConfig>
        {
            Capabilities = new ModelCapabilities { Video = TopazVideoCapabilities.Create() },
            ProviderOptions = new ModelProviderOptions { Video = options },
            RequestConfig = new TopazRequestConfig
            {
                Video = new TopazVideoRequestConfig { ApiModelId = apiModelId },
            },
        };
    }

    private static ModelCapability GetVideoOptionSupport(
        string optionName,
        bool known,
        bool proteus,
        bool starlight
    )
    {
        if (optionName == "filter")
        {
            return ModelCapability.When(
                "Overrides typed filter settings, including model selection; support depends on the resulting model."
            );
        }

        if (!known)
        {
            return ModelCapability.Unknown;
        }

        if (optionName is "source" or "output" or "additionalFilters")
        {
            return ModelCapability.Supported;
        }

        if (TopazModelOptions.ProteusOptionNames.Contains(optionName))
        {
            return proteus ? ModelCapability.Supported : ModelCapability.Unsupported;
        }

        if (TopazModelOptions.StarlightOptionNames.Contains(optionName))
        {
            return starlight ? ModelCapability.Supported : ModelCapability.Unsupported;
        }

        return ModelCapability.Supported;
    }

    private static IReadOnlyDictionary<string, ModelEntry<TopazRequestConfig>> BuildEntries()
    {
        var entries = new Dictionary<string, ModelEntry<TopazRequestConfig>>(
            StringComparer.Ordinal
        );
        foreach (var modelId in TopazModelOptions.ImageModelIds)
        {
            entries[modelId] = GetTopazImageModelEntry(modelId);
        }

        foreach (var modelId in TopazModelOptions.VideoModelIds)
        {
            entries[modelId] = GetTopazVideoModelEntry(modelId);
        }

        return entries;
    }
}
