// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tencent;

/// <summary>Audio of a TokenHub Kling video. Maps to the <c>audio</c> enum.</summary>
public enum TencentVideoAudio
{
    /// <summary><c>native</c>.</summary>
    Native,

    /// <summary><c>original</c>.</summary>
    Original,

    /// <summary><c>off</c>.</summary>
    Off,
}

/// <summary>Where the character orientation of a motion-control video comes from. Maps to the <c>characterOrientation</c> enum.</summary>
public enum TencentVideoCharacterOrientation
{
    /// <summary><c>image</c>.</summary>
    Image,

    /// <summary><c>video</c>.</summary>
    Video,
}

/// <summary>How reference videos are used. Maps to the <c>referenceVideoType</c> enum.</summary>
public enum TencentVideoReferenceVideoType
{
    /// <summary><c>feature</c>. The default.</summary>
    Feature,

    /// <summary><c>base</c>.</summary>
    Base,
}

/// <summary>Where VOD input files are stored. Maps to the <c>inputRegion</c> enum.</summary>
public enum TencentVideoInputRegion
{
    /// <summary><c>Oversea</c>.</summary>
    Oversea,

    /// <summary><c>OverseaUSWest</c>.</summary>
    OverseaUSWest,

    /// <summary><c>Mainland</c>.</summary>
    Mainland,
}

/// <summary>Whether VOD may generate people. Maps to the <c>personGeneration</c> enum.</summary>
public enum TencentVideoPersonGeneration
{
    /// <summary><c>AllowAdult</c>.</summary>
    AllowAdult,

    /// <summary><c>Disallowed</c>.</summary>
    Disallowed,
}

/// <summary>What a VOD asset is used for. Maps to the <c>usage</c> enum of <c>assets</c>.</summary>
public enum TencentVideoAssetUsage
{
    /// <summary><c>FirstFrame</c>.</summary>
    FirstFrame,

    /// <summary><c>LastFrame</c>.</summary>
    LastFrame,

    /// <summary><c>Reference</c>. The default.</summary>
    Reference,
}

/// <summary>The kind of a VOD asset. Maps to the <c>category</c> enum of <c>assets</c>.</summary>
public enum TencentVideoAssetCategory
{
    /// <summary><c>Image</c>. The default.</summary>
    Image,

    /// <summary><c>Video</c>.</summary>
    Video,

    /// <summary><c>Audio</c>.</summary>
    Audio,
}

/// <summary>A custom TokenHub Kling element. Upstream <c>elements</c> entries.</summary>
public sealed class TencentVideoElement
{
    /// <summary>Element id created through the TokenHub element API.</summary>
    public string ElementId { get; set; } = string.Empty;

    /// <summary>Id that lets the prompt reference the element. Required by motion control models.</summary>
    public string? Id { get; set; }
}

/// <summary>A TokenHub Kling omni voice. Upstream <c>voices</c> entries.</summary>
public sealed class TencentVideoVoice
{
    /// <summary>Voice id.</summary>
    public string VoiceId { get; set; } = string.Empty;

    /// <summary>Id the prompt uses as <c>@id</c>.</summary>
    public string Id { get; set; } = string.Empty;
}

/// <summary>A VOD material registered with <c>CreateAigcMaterial</c>. Upstream <c>assets</c> entries.</summary>
public sealed class TencentVideoAsset
{
    /// <summary>Asset URL, for example <c>asset://asset-…</c>.</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>What the asset is used for. Defaults to <see cref="TencentVideoAssetUsage.Reference"/>.</summary>
    public TencentVideoAssetUsage? Usage { get; set; }

    /// <summary>The kind of the asset. Defaults to <see cref="TencentVideoAssetCategory.Image"/>.</summary>
    public TencentVideoAssetCategory? Category { get; set; }

    internal string? UsageWire => Usage?.ToString();

    internal string? CategoryWire => Category?.ToString();
}

/// <summary>
/// Provider-specific options for Tencent video generation, passed as <c>providerOptions.tencent</c>.
/// Options apply to TokenHub Kling models (<c>kling-video-*</c>), VOD AIGC models (<c>vod/&lt;ModelName&gt;/&lt;ModelVersion&gt;</c>), or both.
/// An option that does not apply to the selected model is ignored with a warning.
/// </summary>
public sealed class TencentVideoModelOptions : SharedProviderOptions
{
    private static readonly string[] s_audios = ["native", "original", "off"];
    private static readonly string[] s_characterOrientations = ["image", "video"];
    private static readonly string[] s_referenceVideoTypes = ["feature", "base"];

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Output resolution tier, sent as is. Takes precedence over the top-level resolution. Both backends.</summary>
    public string? Resolution { get; set; }

    /// <summary>TokenHub Kling: where the audio comes from. Takes precedence over the top-level generateAudio.</summary>
    public TencentVideoAudio? Audio { get; set; }

    /// <summary>TokenHub Kling: whether a multi-shot prompt produces multi-shot output.</summary>
    public bool? MultiShot { get; set; }

    /// <summary>TokenHub Kling motion control: where the character orientation comes from.</summary>
    public TencentVideoCharacterOrientation? CharacterOrientation { get; set; }

    /// <summary>TokenHub Kling: custom elements.</summary>
    public IReadOnlyList<TencentVideoElement>? Elements { get; set; }

    /// <summary>TokenHub Kling omni: voices, referenced in the prompt as <c>@id</c>.</summary>
    public IReadOnlyList<TencentVideoVoice>? Voices { get; set; }

    /// <summary>How reference videos are used. TokenHub Kling omni and VOD Kling.</summary>
    public TencentVideoReferenceVideoType? ReferenceVideoType { get; set; }

    /// <summary>Whether to add a watermark (TokenHub <c>watermark_info</c>, VOD <c>LogoAdd</c>). Both backends.</summary>
    public bool? Watermark { get; set; }

    /// <summary>TokenHub Kling: custom task id.</summary>
    public string? ExternalTaskId { get; set; }

    /// <summary>VOD: prompt describing what the model should avoid.</summary>
    public string? NegativePrompt { get; set; }

    /// <summary>VOD: whether to optimize the prompt automatically.</summary>
    public bool? EnhancePrompt { get; set; }

    /// <summary>VOD: where input files are stored.</summary>
    public TencentVideoInputRegion? InputRegion { get; set; }

    /// <summary>VOD: scenario type, for example <c>motion_control</c>.</summary>
    public string? SceneType { get; set; }

    /// <summary>VOD: whether people may be generated.</summary>
    public TencentVideoPersonGeneration? PersonGeneration { get; set; }

    /// <summary>VOD: whether to run a compliance check on the input.</summary>
    public bool? InputComplianceCheck { get; set; }

    /// <summary>VOD: whether to run a compliance check on the output.</summary>
    public bool? OutputComplianceCheck { get; set; }

    /// <summary>VOD: whether to upscale output with video enhancement.</summary>
    public bool? EnhanceSwitch { get; set; }

    /// <summary>VOD: whether to run the task in off-peak mode.</summary>
    public bool? OffPeak { get; set; }

    /// <summary>VOD: deduplication identifier.</summary>
    public string? SessionId { get; set; }

    /// <summary>VOD: context string passed through to callbacks.</summary>
    public string? SessionContext { get; set; }

    /// <summary>VOD: task priority from -10 to 10.</summary>
    public int? TasksPriority { get; set; }

    /// <summary>VOD: reserved field for model-specific parameters, sent as is.</summary>
    public string? ExtInfo { get; set; }

    /// <summary>VOD: registered materials, referenced by their <c>asset://</c> URL. Sent after the other file inputs.</summary>
    public IReadOnlyList<TencentVideoAsset>? Assets { get; set; }

    internal string? AudioWire => Audio is { } value ? s_audios[(int)value] : null;

    internal string? CharacterOrientationWire =>
        CharacterOrientation is { } value ? s_characterOrientations[(int)value] : null;

    internal string? ReferenceVideoTypeWire =>
        ReferenceVideoType is { } value ? s_referenceVideoTypes[(int)value] : null;

    internal string? InputRegionWire => InputRegion?.ToString();

    internal string? PersonGenerationWire => PersonGeneration?.ToString();

    /// <summary>
    /// Validates the options and builds the <c>tencent</c> provider options entry. Options that are not set are omitted.
    /// </summary>
    /// <exception cref="InvalidArgumentException">An option has a value that Tencent does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        Set(json, "resolution", Resolution);
        Set(json, "audio", AudioWire);
        Set(json, "multiShot", MultiShot);
        Set(json, "characterOrientation", CharacterOrientationWire);
        if (Elements is not null)
        {
            var elements = new JsonArray();
            foreach (var element in Elements)
            {
                var item = new JsonObject { ["elementId"] = element.ElementId };
                Set(item, "id", element.Id);
                elements.Add(item);
            }

            json["elements"] = elements;
        }

        if (Voices is not null)
        {
            var voices = new JsonArray();
            foreach (var voice in Voices)
            {
                voices.Add(new JsonObject { ["voiceId"] = voice.VoiceId, ["id"] = voice.Id });
            }

            json["voices"] = voices;
        }

        Set(json, "referenceVideoType", ReferenceVideoTypeWire);
        Set(json, "watermark", Watermark);
        Set(json, "externalTaskId", ExternalTaskId);
        Set(json, "negativePrompt", NegativePrompt);
        Set(json, "enhancePrompt", EnhancePrompt);
        Set(json, "inputRegion", InputRegionWire);
        Set(json, "sceneType", SceneType);
        Set(json, "personGeneration", PersonGenerationWire);
        Set(json, "inputComplianceCheck", InputComplianceCheck);
        Set(json, "outputComplianceCheck", OutputComplianceCheck);
        Set(json, "enhanceSwitch", EnhanceSwitch);
        Set(json, "offPeak", OffPeak);
        Set(json, "sessionId", SessionId);
        Set(json, "sessionContext", SessionContext);
        if (TasksPriority is { } tasksPriority)
        {
            json["tasksPriority"] = tasksPriority;
        }

        Set(json, "extInfo", ExtInfo);
        if (Assets is not null)
        {
            var assets = new JsonArray();
            foreach (var asset in Assets)
            {
                var item = new JsonObject { ["url"] = asset.Url };
                Set(item, "usage", asset.UsageWire);
                Set(item, "category", asset.CategoryWire);
                assets.Add(item);
            }

            json["assets"] = assets;
        }

        // The parse path is the one validator of the option shape, so the options that are built here are the ones the model reads.
        var result = new Dictionary<string, JsonElement>
        {
            ["tencent"] = JsonSerializer.SerializeToElement(json),
        };
        Parse(JsonSerializer.SerializeToElement(result));
        return result;
    }

    private static void Set(JsonObject json, string name, string? value)
    {
        if (value is not null)
        {
            json[name] = value;
        }
    }

    private static void Set(JsonObject json, string name, bool? value)
    {
        if (value is { } flag)
        {
            json[name] = flag;
        }
    }

    private static T? ParseEnum<T>(string? value)
        where T : struct, Enum => value is null ? null : (T)Enum.Parse(typeof(T), value);

    /// <summary>Reads <c>providerOptions.tencent</c>. Returns null when absent. An invalid value throws <see cref="InvalidArgumentException"/>.</summary>
    public static TencentVideoModelOptions? Parse(JsonElement providerOptions)
    {
        if (
            providerOptions.ValueKind != JsonValueKind.Object
            || !providerOptions.TryGetProperty("tencent", out var raw)
            || raw.ValueKind == JsonValueKind.Null
        )
        {
            return null;
        }

        if (raw.ValueKind != JsonValueKind.Object)
        {
            throw Invalid("expected an object.");
        }

        var reader = new Reader(raw);
        var options = new TencentVideoModelOptions
        {
            Resolution = reader.String("resolution"),
            Audio = reader.Enum("audio", s_audios) is { } audio
                ? (TencentVideoAudio)Array.IndexOf(s_audios, audio)
                : null,
            MultiShot = reader.Bool("multiShot"),
            CharacterOrientation = reader.Enum("characterOrientation", s_characterOrientations)
                is { } orientation
                ? (TencentVideoCharacterOrientation)
                    Array.IndexOf(s_characterOrientations, orientation)
                : null,
            Elements = reader.List("elements", item =>
            {
                var entry = new Reader(item);
                return new TencentVideoElement
                {
                    ElementId = entry.Required("elementId"),
                    Id = entry.String("id"),
                };
            }),
            Voices = reader.List("voices", item =>
            {
                var entry = new Reader(item);
                return new TencentVideoVoice
                {
                    VoiceId = entry.Required("voiceId"),
                    Id = entry.Required("id"),
                };
            }),
            ReferenceVideoType = reader.Enum("referenceVideoType", s_referenceVideoTypes)
                is { } referenceType
                ? (TencentVideoReferenceVideoType)
                    Array.IndexOf(s_referenceVideoTypes, referenceType)
                : null,
            Watermark = reader.Bool("watermark"),
            ExternalTaskId = reader.String("externalTaskId"),
            NegativePrompt = reader.String("negativePrompt"),
            EnhancePrompt = reader.Bool("enhancePrompt"),
            InputRegion = ParseEnum<TencentVideoInputRegion>(
                reader.Enum("inputRegion", "Oversea", "OverseaUSWest", "Mainland")
            ),
            SceneType = reader.String("sceneType"),
            PersonGeneration = ParseEnum<TencentVideoPersonGeneration>(
                reader.Enum("personGeneration", "AllowAdult", "Disallowed")
            ),
            InputComplianceCheck = reader.Bool("inputComplianceCheck"),
            OutputComplianceCheck = reader.Bool("outputComplianceCheck"),
            EnhanceSwitch = reader.Bool("enhanceSwitch"),
            OffPeak = reader.Bool("offPeak"),
            SessionId = reader.String("sessionId"),
            SessionContext = reader.String("sessionContext"),
            TasksPriority = reader.Int("tasksPriority", -10, 10),
            ExtInfo = reader.String("extInfo"),
            Assets = reader.List("assets", item =>
            {
                var entry = new Reader(item);
                return new TencentVideoAsset
                {
                    Url = entry.Required("url"),
                    Usage = ParseEnum<TencentVideoAssetUsage>(
                        entry.Enum("usage", "FirstFrame", "LastFrame", "Reference")
                    ),
                    Category = ParseEnum<TencentVideoAssetCategory>(
                        entry.Enum("category", "Image", "Video", "Audio")
                    ),
                };
            }),
        };
        return options;
    }

    /// <summary>Whether the option named <paramref name="key"/> (a camelCase option name) is set.</summary>
    internal bool IsSet(string key) =>
        key switch
        {
            "resolution" => Resolution != null,
            "audio" => Audio != null,
            "multiShot" => MultiShot != null,
            "characterOrientation" => CharacterOrientation != null,
            "elements" => Elements != null,
            "voices" => Voices != null,
            "referenceVideoType" => ReferenceVideoType != null,
            "watermark" => Watermark != null,
            "externalTaskId" => ExternalTaskId != null,
            "negativePrompt" => NegativePrompt != null,
            "enhancePrompt" => EnhancePrompt != null,
            "inputRegion" => InputRegion != null,
            "sceneType" => SceneType != null,
            "personGeneration" => PersonGeneration != null,
            "inputComplianceCheck" => InputComplianceCheck != null,
            "outputComplianceCheck" => OutputComplianceCheck != null,
            "enhanceSwitch" => EnhanceSwitch != null,
            "offPeak" => OffPeak != null,
            "sessionId" => SessionId != null,
            "sessionContext" => SessionContext != null,
            "tasksPriority" => TasksPriority != null,
            "extInfo" => ExtInfo != null,
            "assets" => Assets != null,
            _ => false,
        };

    private static InvalidArgumentException Invalid(string message)
    {
        return new InvalidArgumentException(
            "providerOptions.tencent",
            null,
            "Invalid Tencent provider options: " + message
        );
    }

    // Reads one object. A null value counts as not set, like zod `.optional()` after provider-option parsing.
    private readonly struct Reader
    {
        private readonly JsonElement _raw;

        public Reader(JsonElement raw)
        {
            if (raw.ValueKind != JsonValueKind.Object)
            {
                throw Invalid("expected an object.");
            }

            _raw = raw;
        }

        public string? String(string name)
        {
            return Get(name) is { } value
                ? value.ValueKind == JsonValueKind.String
                    ? value.GetStringValue()
                    : throw Invalid(name + " must be a string.")
                : null;
        }

        public string Required(string name)
        {
            return String(name) ?? throw Invalid(name + " is required.");
        }

        public bool? Bool(string name)
        {
            return Get(name) is { } value
                ? value.ValueKind is JsonValueKind.True or JsonValueKind.False
                    ? value.GetBoolean()
                    : throw Invalid(name + " must be a boolean.")
                : null;
        }

        public int? Int(string name, int min, int max)
        {
            if (Get(name) is not { } value)
            {
                return null;
            }

            if (
                value.ValueKind != JsonValueKind.Number
                || !value.TryGetInt32(out var number)
                || number < min
                || number > max
            )
            {
                throw Invalid(name + " must be an integer from " + min + " to " + max + ".");
            }

            return number;
        }

        public string? Enum(string name, params string[] allowed)
        {
            var value = String(name);
            if (value != null && Array.IndexOf(allowed, value) < 0)
            {
                throw Invalid(name + " must be one of " + string.Join(", ", allowed) + ".");
            }

            return value;
        }

        public IReadOnlyList<T>? List<T>(string name, Func<JsonElement, T> read)
        {
            if (Get(name) is not { } value)
            {
                return null;
            }

            if (value.ValueKind != JsonValueKind.Array)
            {
                throw Invalid(name + " must be an array.");
            }

            var items = new List<T>();
            foreach (var item in value.EnumerateArray())
            {
                items.Add(read(item));
            }

            return items;
        }

        private JsonElement? Get(string name)
        {
            return _raw.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null
                ? value
                : null;
        }
    }
}
