// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Topaz;

/// <summary>
/// Metadata about the input video. Starlight models require <c>width</c>, <c>height</c>, <c>duration</c> and
/// <c>frameRate</c> (Topaz prices them from these values), and for other models they let Topaz estimate the cost
/// before it has the video. Setting any of them requires all four.
/// </summary>
public sealed class TopazVideoSourceOptions
{
    /// <summary>Width of the input video in pixels.</summary>
    public int? Width { get; set; }

    /// <summary>Height of the input video in pixels.</summary>
    public int? Height { get; set; }

    /// <summary>Duration of the input video in seconds.</summary>
    public double? Duration { get; set; }

    /// <summary>Frame rate of the input video.</summary>
    public double? FrameRate { get; set; }

    /// <summary>
    /// Total number of frames in the input video. Derived from <c>duration * frameRate</c> when omitted, which is
    /// only correct for constant-frame-rate input, so set it explicitly for variable-frame-rate sources.
    /// </summary>
    public int? FrameCount { get; set; }

    /// <summary>
    /// Container of the input video. Detected from the input file's media type or URL extension when omitted.
    /// </summary>
    public string? Container { get; set; }
}

/// <summary>Output settings for the enhanced video.</summary>
public sealed class TopazVideoOutputOptions
{
    /// <summary>Width of the output video in pixels. Takes precedence over the <c>resolution</c> call option.</summary>
    public int? Width { get; set; }

    /// <summary>Height of the output video in pixels. Takes precedence over the <c>resolution</c> call option.</summary>
    public int? Height { get; set; }

    /// <summary>
    /// Frame rate of the output video. Takes precedence over the <c>fps</c> call option. Topaz only changes the frame
    /// rate when a frame-interpolation filter is present.
    /// </summary>
    public double? FrameRate { get; set; }

    /// <summary>Audio codec of the output video. Defaults to <c>AAC</c>.</summary>
    public string? AudioCodec { get; set; }

    /// <summary>Audio bitrate, e.g. <c>192k</c>. Topaz uses the codec default when omitted.</summary>
    public string? AudioBitrate { get; set; }

    /// <summary>How to handle the input audio track. Defaults to <c>Copy</c>.</summary>
    public string? AudioTransfer { get; set; }

    /// <summary>
    /// Video encoder. Topaz defaults to <c>H265</c>. <c>ProRes</c> forces a <c>mov</c> container, <c>AV1</c> and
    /// <c>VP9</c> force <c>mp4</c>.
    /// </summary>
    public string? VideoEncoder { get; set; }

    /// <summary>
    /// Encoder profile, e.g. <c>Main10</c> for H265 or <c>422 HQ</c> for ProRes. Topaz uses the encoder's default
    /// profile when omitted.
    /// </summary>
    public string? VideoProfile { get; set; }

    /// <summary>Constant bitrate, e.g. <c>20m</c>. Required for <c>VP9</c>. Mutually exclusive with <c>dynamicCompressionLevel</c>.</summary>
    public string? VideoBitrate { get; set; }

    /// <summary>Automatic constant-quality compression level. Topaz defaults to <c>High</c> unless <c>videoBitrate</c> is set.</summary>
    public string? DynamicCompressionLevel { get; set; }

    /// <summary>Center-crop to fit the output dimensions.</summary>
    public bool? CropToFit { get; set; }

    /// <summary>
    /// Container of the output video. Defaults to the input container when Topaz can produce it, otherwise <c>mp4</c>.
    /// </summary>
    public string? Container { get; set; }
}

/// <summary>
/// Provider options for Topaz video models. Maps to <c>topazVideoModelOptionsSchema</c>.
/// The video-specific filter settings are sent as fields of the model's <c>filters[]</c> entry. Assign it to
/// <c>ProviderOptions</c> as it is.
/// </summary>
public sealed class TopazVideoModelOptions : SharedProviderOptions
{
    private static readonly string[] SourceContainers =
    [
        "3gp",
        "avi",
        "dv",
        "flv",
        "m1v",
        "m2t",
        "m2ts",
        "m2v",
        "m4v",
        "mkv",
        "mov",
        "mp4",
        "mpeg",
        "mpg",
        "mts",
        "mxf",
        "ser",
        "ts",
        "vob",
        "webm",
        "wmv",
    ];

    private static readonly string[] OutputContainers = ["mp4", "mov", "mkv", "avi", "webm"];

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Returns the options under <c>topaz</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (Source is { } sourceValue)
        {
            json["source"] = SourceJson(sourceValue);
        }

        if (Output is { } outputValue)
        {
            json["output"] = OutputJson(outputValue);
        }

        if (AdditionalFilters is { } additionalFiltersValue)
        {
            json["additionalFilters"] = ProviderOptionsJson.Array(additionalFiltersValue, filter =>
                JsonNode.Parse(filter.GetRawText())
            );
        }

        if (Filter is { } filterValue)
        {
            json["filter"] = JsonNode.Parse(filterValue.GetRawText());
        }

        if (VideoType is { } videoTypeValue)
        {
            json["videoType"] = videoTypeValue;
        }

        if (Auto is { } autoValue)
        {
            json["auto"] = autoValue;
        }

        if (FieldOrder is { } fieldOrderValue)
        {
            json["fieldOrder"] = fieldOrderValue;
        }

        if (FocusFixLevel is { } focusFixLevelValue)
        {
            json["focusFixLevel"] = focusFixLevelValue;
        }

        if (Compression is { } compressionValue)
        {
            json["compression"] = compressionValue;
        }

        if (Details is { } detailsValue)
        {
            json["details"] = detailsValue;
        }

        if (Prenoise is { } prenoiseValue)
        {
            json["prenoise"] = prenoiseValue;
        }

        if (Noise is { } noiseValue)
        {
            json["noise"] = noiseValue;
        }

        if (Halo is { } haloValue)
        {
            json["halo"] = haloValue;
        }

        if (Preblur is { } preblurValue)
        {
            json["preblur"] = preblurValue;
        }

        if (Blur is { } blurValue)
        {
            json["blur"] = blurValue;
        }

        if (Grain is { } grainValue)
        {
            json["grain"] = grainValue;
        }

        if (GrainSigma is { } grainSigmaValue)
        {
            json["grainSigma"] = grainSigmaValue;
        }

        if (GrainSize is { } grainSizeValue)
        {
            json["grainSize"] = grainSizeValue;
        }

        if (GrainType is { } grainTypeValue)
        {
            json["grainType"] = grainTypeValue;
        }

        if (RecoverOriginalDetailValue is { } recoverOriginalDetailValueValue)
        {
            json["recoverOriginalDetailValue"] = recoverOriginalDetailValueValue;
        }

        if (Sharpness is { } sharpnessValue)
        {
            json["sharpness"] = sharpnessValue;
        }

        if (VideoBitDepth is { } videoBitDepthValue)
        {
            json["videoBitDepth"] = videoBitDepthValue;
        }

        if (VideoCodec is { } videoCodecValue)
        {
            json["videoCodec"] = videoCodecValue;
        }

        if (VideoProfile is { } videoProfileValue)
        {
            json["videoProfile"] = videoProfileValue;
        }

        if (Watermark is { } watermarkValue)
        {
            json["watermark"] = watermarkValue;
        }

        if (PollIntervalMillis is { } pollIntervalMillisValue)
        {
            json["pollIntervalMillis"] = pollIntervalMillisValue;
        }

        if (PollTimeoutMillis is { } pollTimeoutMillisValue)
        {
            json["pollTimeoutMillis"] = pollTimeoutMillisValue;
        }

        return ProviderOptionsJson.Wrap(TopazProvider.ProviderId, json);
    }

    /// <summary>Input video metadata and container settings.</summary>
    public TopazVideoSourceOptions? Source { get; set; }

    /// <summary>Output dimensions, encoding, container, frame rate, and audio transfer settings.</summary>
    public TopazVideoOutputOptions? Output { get; set; }

    /// <summary>
    /// Extra <c>filters[]</c> entries to send alongside the model's own filter, e.g. a frame-interpolation filter.
    /// Each entry must include a <c>model</c> key.
    /// </summary>
    public IReadOnlyList<JsonElement>? AdditionalFilters { get; set; }

    /// <summary>
    /// Escape hatch for filter settings this package does not model yet. Merged into the model's filter entry,
    /// taking precedence over the typed options.
    /// </summary>
    public JsonElement? Filter { get; set; }

    /// <summary>Proteus: how the input frames are encoded.</summary>
    public string? VideoType { get; set; }

    /// <summary>Proteus: parameter estimation mode.</summary>
    public string? Auto { get; set; }

    /// <summary>Proteus: field order for interlaced input.</summary>
    public string? FieldOrder { get; set; }

    /// <summary>Proteus: focus-fix strength.</summary>
    public string? FocusFixLevel { get; set; }

    /// <summary>Proteus: compression artifact removal, -1 to 1.</summary>
    public double? Compression { get; set; }

    /// <summary>Proteus: detail recovery, -1 to 1.</summary>
    public double? Details { get; set; }

    /// <summary>Proteus: pre-processing noise reduction, 0 to 0.1.</summary>
    public double? Prenoise { get; set; }

    /// <summary>Proteus: noise reduction, -1 to 1.</summary>
    public double? Noise { get; set; }

    /// <summary>Proteus: halo suppression, -1 to 1.</summary>
    public double? Halo { get; set; }

    /// <summary>Proteus: pre-processing blur, -1 to 1.</summary>
    public double? Preblur { get; set; }

    /// <summary>Proteus: sharpening, -1 to 1.</summary>
    public double? Blur { get; set; }

    /// <summary>Proteus: grain amount, 0 to 0.1.</summary>
    public double? Grain { get; set; }

    /// <summary>Proteus: grain sigma, 0 to 1.</summary>
    public double? GrainSigma { get; set; }

    /// <summary>Proteus: grain size, 0 to 5.</summary>
    public double? GrainSize { get; set; }

    /// <summary>Proteus: grain model.</summary>
    public string? GrainType { get; set; }

    /// <summary>Proteus: original detail recovery, 0 to 1.</summary>
    public double? RecoverOriginalDetailValue { get; set; }

    /// <summary>Starlight: sharpening applied to the output, 1.0 to 5.0. Defaults to 5.0.</summary>
    public double? Sharpness { get; set; }

    /// <summary>Starlight: output bit depth.</summary>
    public int? VideoBitDepth { get; set; }

    /// <summary>Starlight: output video codec.</summary>
    public string? VideoCodec { get; set; }

    /// <summary>Starlight: output chroma subsampling profile.</summary>
    public string? VideoProfile { get; set; }

    /// <summary>Starlight: whether to watermark the output. Defaults to <c>false</c>.</summary>
    public bool? Watermark { get; set; }

    /// <summary>How often to poll the Topaz status endpoint, in milliseconds. Defaults to 2000.</summary>
    public int? PollIntervalMillis { get; set; }

    /// <summary>How long to wait for the job to finish before failing, in milliseconds. Defaults to 600000 (10 minutes).</summary>
    public int? PollTimeoutMillis { get; set; }

    private static JsonObject SourceJson(TopazVideoSourceOptions value)
    {
        var json = new JsonObject();
        if (value.Width is { } widthValue)
        {
            json["width"] = widthValue;
        }

        if (value.Height is { } heightValue)
        {
            json["height"] = heightValue;
        }

        if (value.Duration is { } durationValue)
        {
            json["duration"] = durationValue;
        }

        if (value.FrameRate is { } frameRateValue)
        {
            json["frameRate"] = frameRateValue;
        }

        if (value.FrameCount is { } frameCountValue)
        {
            json["frameCount"] = frameCountValue;
        }

        if (value.Container is { } containerValue)
        {
            json["container"] = containerValue;
        }

        return json;
    }

    private static JsonObject OutputJson(TopazVideoOutputOptions value)
    {
        var json = new JsonObject();
        if (value.Width is { } widthValue)
        {
            json["width"] = widthValue;
        }

        if (value.Height is { } heightValue)
        {
            json["height"] = heightValue;
        }

        if (value.FrameRate is { } frameRateValue)
        {
            json["frameRate"] = frameRateValue;
        }

        if (value.AudioCodec is { } audioCodecValue)
        {
            json["audioCodec"] = audioCodecValue;
        }

        if (value.AudioBitrate is { } audioBitrateValue)
        {
            json["audioBitrate"] = audioBitrateValue;
        }

        if (value.AudioTransfer is { } audioTransferValue)
        {
            json["audioTransfer"] = audioTransferValue;
        }

        if (value.VideoEncoder is { } videoEncoderValue)
        {
            json["videoEncoder"] = videoEncoderValue;
        }

        if (value.VideoProfile is { } videoProfileValue)
        {
            json["videoProfile"] = videoProfileValue;
        }

        if (value.VideoBitrate is { } videoBitrateValue)
        {
            json["videoBitrate"] = videoBitrateValue;
        }

        if (value.DynamicCompressionLevel is { } dynamicCompressionLevelValue)
        {
            json["dynamicCompressionLevel"] = dynamicCompressionLevelValue;
        }

        if (value.CropToFit is { } cropToFitValue)
        {
            json["cropToFit"] = cropToFitValue;
        }

        if (value.Container is { } containerValue)
        {
            json["container"] = containerValue;
        }

        return json;
    }

    /// <summary>
    /// Parses the <c>topaz</c> provider options. Unknown keys are dropped, like upstream's plain
    /// <c>z.object</c> schema, and a null value counts as unset.
    /// </summary>
    internal static TopazVideoModelOptions Parse(JsonElement? providerOptions)
    {
        var result = new TopazVideoModelOptions();
        if (
            providerOptions is not { ValueKind: JsonValueKind.Object } bag
            || !bag.TryGetProperty("topaz", out var options)
            || options.ValueKind != JsonValueKind.Object
        )
        {
            return result;
        }

        foreach (var property in options.EnumerateObject())
        {
            var value = property.Value;
            switch (property.Name)
            {
                case "source":
                    result.Source = ReadSource(value);
                    break;
                case "output":
                    result.Output = ReadOutput(value);
                    break;
                case "additionalFilters":
                    result.AdditionalFilters = ReadAdditionalFilters(value);
                    break;
                case "filter":
                    result.Filter = ReadFilter(value);
                    break;
                case "videoType":
                    result.VideoType = EnumOption(
                        value,
                        "videoType",
                        "Progressive",
                        "Interlaced",
                        "ProgressiveInterlaced"
                    );
                    break;
                case "auto":
                    result.Auto = EnumOption(value, "auto", "Auto", "Manual", "Relative");
                    break;
                case "fieldOrder":
                    result.FieldOrder = EnumOption(
                        value,
                        "fieldOrder",
                        "TopFirst",
                        "BottomFirst",
                        "Auto"
                    );
                    break;
                case "focusFixLevel":
                    result.FocusFixLevel = EnumOption(
                        value,
                        "focusFixLevel",
                        "None",
                        "Normal",
                        "Strong"
                    );
                    break;
                case "compression":
                    result.Compression = NumberOption(value, "compression", -1, 1);
                    break;
                case "details":
                    result.Details = NumberOption(value, "details", -1, 1);
                    break;
                case "prenoise":
                    result.Prenoise = NumberOption(value, "prenoise", 0, 0.1);
                    break;
                case "noise":
                    result.Noise = NumberOption(value, "noise", -1, 1);
                    break;
                case "halo":
                    result.Halo = NumberOption(value, "halo", -1, 1);
                    break;
                case "preblur":
                    result.Preblur = NumberOption(value, "preblur", -1, 1);
                    break;
                case "blur":
                    result.Blur = NumberOption(value, "blur", -1, 1);
                    break;
                case "grain":
                    result.Grain = NumberOption(value, "grain", 0, 0.1);
                    break;
                case "grainSigma":
                    result.GrainSigma = NumberOption(value, "grainSigma", 0, 1);
                    break;
                case "grainSize":
                    result.GrainSize = NumberOption(value, "grainSize", 0, 5);
                    break;
                case "grainType":
                    result.GrainType = EnumOption(
                        value,
                        "grainType",
                        "silver_rich",
                        "gaussian",
                        "grey"
                    );
                    break;
                case "recoverOriginalDetailValue":
                    result.RecoverOriginalDetailValue = NumberOption(
                        value,
                        "recoverOriginalDetailValue",
                        0,
                        1
                    );
                    break;
                case "sharpness":
                    result.Sharpness = NumberOption(value, "sharpness", 1, 5);
                    break;
                case "videoBitDepth":
                    result.VideoBitDepth = PositiveIntOption(value, "videoBitDepth");
                    break;
                case "videoCodec":
                    result.VideoCodec = EnumOption(value, "videoCodec", "ffv1", "prores", "vp9");
                    break;
                case "videoProfile":
                    result.VideoProfile = EnumOption(value, "videoProfile", "420", "422", "444");
                    break;
                case "watermark":
                    result.Watermark = BooleanOption(value, "watermark");
                    break;
                case "pollIntervalMillis":
                case "pollIntervalMs":
                    result.PollIntervalMillis = PositiveIntOption(value, property.Name);
                    break;
                case "pollTimeoutMillis":
                case "pollTimeoutMs":
                    result.PollTimeoutMillis = PositiveIntOption(value, property.Name);
                    break;
                default:
                    // Unknown keys are stripped, like upstream's plain z.object schema.
                    break;
            }
        }

        return result;
    }

    private static TopazVideoSourceOptions? ReadSource(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.Object)
        {
            throw Invalid("source");
        }

        return new TopazVideoSourceOptions
        {
            Width = PositiveIntProperty(value, "width"),
            Height = PositiveIntProperty(value, "height"),
            Duration = PositiveNumberProperty(value, "duration"),
            FrameRate = PositiveNumberProperty(value, "frameRate"),
            FrameCount = PositiveIntProperty(value, "frameCount"),
            Container = EnumOption(
                GetProperty(value, "container"),
                "source.container",
                SourceContainers
            ),
        };
    }

    private static TopazVideoOutputOptions? ReadOutput(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.Object)
        {
            throw Invalid("output");
        }

        return new TopazVideoOutputOptions
        {
            Width = PositiveIntProperty(value, "width"),
            Height = PositiveIntProperty(value, "height"),
            FrameRate = PositiveNumberProperty(value, "frameRate"),
            AudioCodec = EnumProperty(value, "audioCodec", "AAC", "AC3", "PCM"),
            AudioBitrate = StringProperty(value, "audioBitrate"),
            AudioTransfer = EnumProperty(value, "audioTransfer", "Copy", "Convert", "None"),
            VideoEncoder = EnumProperty(
                value,
                "videoEncoder",
                "AV1",
                "H264",
                "H265",
                "ProRes",
                "VP9"
            ),
            VideoProfile = StringProperty(value, "videoProfile"),
            VideoBitrate = StringProperty(value, "videoBitrate"),
            DynamicCompressionLevel = EnumProperty(
                value,
                "dynamicCompressionLevel",
                "Low",
                "Mid",
                "High"
            ),
            CropToFit = BooleanProperty(value, "cropToFit"),
            Container = EnumProperty(value, "container", OutputContainers),
        };
    }

    private static List<JsonElement>? ReadAdditionalFilters(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.Array)
        {
            throw Invalid("additionalFilters");
        }

        var filters = new List<JsonElement>();
        foreach (var entry in value.EnumerateArray())
        {
            if (entry.ValueKind != JsonValueKind.Object)
            {
                throw Invalid("additionalFilters");
            }

            filters.Add(entry.Clone());
        }

        return filters;
    }

    private static JsonElement? ReadFilter(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.Object)
        {
            throw Invalid("filter");
        }

        return value.Clone();
    }

    private static string? StringProperty(JsonElement options, string name)
    {
        return StringOption(GetProperty(options, name), "output." + name);
    }

    private static string? EnumProperty(JsonElement options, string name, params string[] allowed)
    {
        return EnumOption(GetProperty(options, name), "output." + name, allowed);
    }

    private static bool? BooleanProperty(JsonElement options, string name)
    {
        return BooleanOption(GetProperty(options, name), "output." + name);
    }

    private static int? PositiveIntProperty(JsonElement options, string name)
    {
        var value = GetProperty(options, name);
        return value == null ? null : PositiveIntOption(value.Value, name);
    }

    private static double? PositiveNumberProperty(JsonElement options, string name)
    {
        var value = GetProperty(options, name);
        if (value == null)
        {
            return null;
        }

        var number = NumberOption(value.Value, name, 0, double.MaxValue);
        if (number == null || number.Value <= 0)
        {
            throw Invalid(name);
        }

        return number;
    }

    private static JsonElement? GetProperty(JsonElement options, string name)
    {
        return options.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null
            ? value
            : null;
    }

    private static string? StringOption(JsonElement? valueElement, string name)
    {
        if (valueElement == null)
        {
            return null;
        }

        var value = valueElement.Value;
        if (value.ValueKind != JsonValueKind.String)
        {
            throw Invalid(name);
        }

        return value.GetString();
    }

    private static string? EnumOption(
        JsonElement? valueElement,
        string name,
        params string[] allowed
    )
    {
        var value = StringOption(valueElement, name);
        if (value != null && Array.IndexOf(allowed, value) < 0)
        {
            throw Invalid(name);
        }

        return value;
    }

    private static bool? BooleanOption(JsonElement? valueElement, string name)
    {
        if (valueElement == null)
        {
            return null;
        }

        var value = valueElement.Value;
        if (value.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
        {
            throw Invalid(name);
        }

        return value.GetBoolean();
    }

    private static double? NumberOption(
        JsonElement? valueElement,
        string name,
        double min,
        double max
    )
    {
        if (valueElement == null)
        {
            return null;
        }

        var value = valueElement.Value;
        if (value.ValueKind != JsonValueKind.Number)
        {
            throw Invalid(name);
        }

        var number = value.GetDouble();
        if (number < min || number > max || double.IsNaN(number) || double.IsInfinity(number))
        {
            throw Invalid(name);
        }

        return number;
    }

    private static int? PositiveIntOption(JsonElement? valueElement, string name)
    {
        if (valueElement == null)
        {
            return null;
        }

        var value = valueElement.Value;
        if (value.ValueKind != JsonValueKind.Number)
        {
            throw Invalid(name);
        }

        var number = value.GetDouble();
        if (
            number < 1
            || number > int.MaxValue
            || Math.Floor(number) != number
            || double.IsNaN(number)
            || double.IsInfinity(number)
        )
        {
            throw Invalid(name);
        }

        return (int)number;
    }

    private static InvalidArgumentException Invalid(string name)
    {
        return new InvalidArgumentException(
            "providerOptions",
            null,
            "Invalid Topaz provider option " + name + "."
        );
    }
}
