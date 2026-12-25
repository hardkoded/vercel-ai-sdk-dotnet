// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.KlingAI;

/// <summary>Generation mode of a Kling AI video. Maps to the <c>mode</c> enum.</summary>
public enum KlingAIVideoMode
{
    /// <summary><c>std</c>.</summary>
    Standard,

    /// <summary><c>pro</c>.</summary>
    Pro,
}

/// <summary>Whether a Kling AI video has sound. Maps to the <c>sound</c> enum.</summary>
public enum KlingAIVideoSound
{
    /// <summary><c>on</c>.</summary>
    On,

    /// <summary><c>off</c>.</summary>
    Off,
}

/// <summary>How a multi-shot prompt is split into shots. Maps to the <c>shotType</c> enum.</summary>
public enum KlingAIShotType
{
    /// <summary><c>customize</c>: the shots come from <c>multiPrompt</c>.</summary>
    Customize,

    /// <summary><c>intelligence</c>: Kling splits the prompt.</summary>
    Intelligence,
}

/// <summary>Where the character orientation of a motion-control video comes from. Maps to the <c>characterOrientation</c> enum.</summary>
public enum KlingAICharacterOrientation
{
    /// <summary><c>image</c>.</summary>
    Image,

    /// <summary><c>video</c>.</summary>
    Video,
}

/// <summary>Whether motion control keeps the original sound. Maps to the <c>keepOriginalSound</c> enum.</summary>
public enum KlingAIKeepOriginalSound
{
    /// <summary><c>yes</c>.</summary>
    Yes,

    /// <summary><c>no</c>.</summary>
    No,
}

/// <summary>The output resolution of a Kling 4.x video. Maps to the <c>resolution</c> enum.</summary>
public enum KlingAIVideoResolution
{
    /// <summary><c>480p</c>.</summary>
    P480,

    /// <summary><c>720p</c>.</summary>
    P720,

    /// <summary><c>1080p</c>.</summary>
    P1080,

    /// <summary><c>4k</c>.</summary>
    K4,
}

/// <summary>The aspect ratio of a Kling 4.x video. Maps to the <c>aspectRatio</c> enum.</summary>
public enum KlingAIVideoAspectRatio
{
    /// <summary><c>21:9</c>.</summary>
    Ratio21x9,

    /// <summary><c>16:9</c>.</summary>
    Ratio16x9,

    /// <summary><c>9:16</c>.</summary>
    Ratio9x16,

    /// <summary><c>1:1</c>.</summary>
    Ratio1x1,

    /// <summary><c>4:3</c>.</summary>
    Ratio4x3,

    /// <summary><c>3:4</c>.</summary>
    Ratio3x4,

    /// <summary><c>adaptive</c>.</summary>
    Adaptive,
}

/// <summary>Where the audio of a Kling 4.x video comes from. Maps to the <c>audio</c> enum.</summary>
public enum KlingAIVideoAudio
{
    /// <summary><c>native</c>.</summary>
    Native,

    /// <summary><c>original</c>.</summary>
    Original,
}

/// <summary>The endpoint of a Kling 4.x video call. Maps to the <c>endpoint</c> enum.</summary>
public enum KlingAIVideoEndpoint
{
    /// <summary><c>text-to-video</c>.</summary>
    TextToVideo,

    /// <summary><c>image-to-video</c>.</summary>
    ImageToVideo,

    /// <summary><c>omni-video</c>.</summary>
    OmniVideo,

    /// <summary><c>draft-to-video</c>.</summary>
    DraftToVideo,
}

/// <summary>How a Kling 4.x prompt is read. Maps to the <c>promptMode</c> enum.</summary>
public enum KlingAIPromptMode
{
    /// <summary><c>director</c>.</summary>
    Director,

    /// <summary><c>precision</c>.</summary>
    Precision,
}

/// <summary>What a Kling 4.x reference video is for. Maps to the <c>referenceVideoType</c> enum.</summary>
public enum KlingAIReferenceVideoType
{
    /// <summary><c>feature</c>.</summary>
    Feature,

    /// <summary><c>base</c>.</summary>
    Base,
}

/// <summary>Type of a camera movement. Maps to the <c>type</c> enum of <c>cameraControl</c>.</summary>
public enum KlingAICameraControlType
{
    /// <summary><c>simple</c>: set the movement in <see cref="KlingAICameraControlConfig"/>.</summary>
    Simple,

    /// <summary><c>down_back</c>.</summary>
    DownBack,

    /// <summary><c>forward_up</c>.</summary>
    ForwardUp,

    /// <summary><c>right_turn_forward</c>.</summary>
    RightTurnForward,

    /// <summary><c>left_turn_forward</c>.</summary>
    LeftTurnForward,
}

/// <summary>The movement of a <see cref="KlingAICameraControlType.Simple"/> camera. Maps to <c>cameraControl.config</c>.</summary>
public sealed class KlingAICameraControlConfig
{
    /// <summary>Horizontal movement.</summary>
    public double? Horizontal { get; set; }

    /// <summary>Vertical movement.</summary>
    public double? Vertical { get; set; }

    /// <summary>Pan.</summary>
    public double? Pan { get; set; }

    /// <summary>Tilt.</summary>
    public double? Tilt { get; set; }

    /// <summary>Roll.</summary>
    public double? Roll { get; set; }

    /// <summary>Zoom.</summary>
    public double? Zoom { get; set; }
}

/// <summary>Camera movement. Maps to <c>cameraControl</c>.</summary>
public sealed class KlingAICameraControl
{
    /// <summary>The type of movement.</summary>
    public KlingAICameraControlType Type { get; set; }

    /// <summary>The movement of a <see cref="KlingAICameraControlType.Simple"/> camera.</summary>
    public KlingAICameraControlConfig? Config { get; set; }
}

/// <summary>A point on the trajectory of a dynamic mask.</summary>
public sealed class KlingAITrajectoryPoint
{
    /// <summary>The x coordinate.</summary>
    public double X { get; set; }

    /// <summary>The y coordinate.</summary>
    public double Y { get; set; }
}

/// <summary>A dynamic brush mask. Maps to an item of <c>dynamicMasks</c>.</summary>
public sealed class KlingAIDynamicMask
{
    /// <summary>The mask image.</summary>
    public string Mask { get; set; } = string.Empty;

    /// <summary>The motion trajectory of the mask.</summary>
    public IReadOnlyList<KlingAITrajectoryPoint> Trajectories { get; set; } = [];
}

/// <summary>The prompt of one shot. Maps to an item of <c>multiPrompt</c>.</summary>
public sealed class KlingAIMultiPromptItem
{
    /// <summary>The index of the shot.</summary>
    public double Index { get; set; }

    /// <summary>The prompt of the shot.</summary>
    public string Prompt { get; set; } = string.Empty;

    /// <summary>The duration of the shot in seconds, as text.</summary>
    public string Duration { get; set; } = string.Empty;
}

/// <summary>An element of the element list. Maps to an item of <c>elementList</c>, <c>element_id</c> on the wire.</summary>
public sealed class KlingAIElementListItem
{
    /// <summary>The id of the element.</summary>
    public double ElementId { get; set; }
}

/// <summary>A voice of the voice list. Maps to an item of <c>voiceList</c>, <c>voice_id</c> on the wire.</summary>
public sealed class KlingAIVoiceListItem
{
    /// <summary>The id of the voice.</summary>
    public string VoiceId { get; set; } = string.Empty;
}

/// <summary>An element and the id that the prompt cites it by. Maps to an item of <c>elements</c>.</summary>
public sealed class KlingAIElement
{
    /// <summary>The id of the element.</summary>
    public string ElementId { get; set; } = string.Empty;

    /// <summary>The id that the prompt uses.</summary>
    public string Id { get; set; } = string.Empty;
}

/// <summary>The type of a <see cref="KlingAIV4VideoContent"/>. Maps to the <c>type</c> of <c>KlingAIV4VideoContent</c>.</summary>
public enum KlingAIV4VideoContentType
{
    /// <summary><c>prompt</c>: set <see cref="KlingAIV4VideoContent.Text"/>.</summary>
    Prompt,

    /// <summary><c>first_frame</c>: set <see cref="KlingAIV4VideoContent.Url"/>.</summary>
    FirstFrame,

    /// <summary><c>middle_frame</c>: set <see cref="KlingAIV4VideoContent.Url"/>.</summary>
    MiddleFrame,

    /// <summary><c>last_frame</c>: set <see cref="KlingAIV4VideoContent.Url"/>.</summary>
    LastFrame,

    /// <summary><c>refer_image</c>: set <see cref="KlingAIV4VideoContent.Url"/>.</summary>
    ReferImage,

    /// <summary><c>feature_video</c>: set <see cref="KlingAIV4VideoContent.Url"/>.</summary>
    FeatureVideo,

    /// <summary><c>base_video</c>: set <see cref="KlingAIV4VideoContent.Url"/>.</summary>
    BaseVideo,

    /// <summary><c>element</c>: set <see cref="KlingAIV4VideoContent.ElementId"/> and <see cref="KlingAIV4VideoContent.Id"/>.</summary>
    Element,
}

/// <summary>One content of a Kling 4.x request. Maps to <c>KlingAIV4VideoContent</c>.</summary>
public sealed class KlingAIV4VideoContent
{
    /// <summary>The type of the content. It decides which of the other members are used.</summary>
    public KlingAIV4VideoContentType Type { get; set; }

    /// <summary>The prompt text of a <see cref="KlingAIV4VideoContentType.Prompt"/> content.</summary>
    public string? Text { get; set; }

    /// <summary>The URL of a frame, image or video content.</summary>
    public string? Url { get; set; }

    /// <summary>The id of an element content. Optional for a frame, image or video content.</summary>
    public string? ElementId { get; set; }

    /// <summary>The id that the prompt cites the content by.</summary>
    public string? Id { get; set; }
}

/// <summary>
/// The <c>klingai</c> provider options of a video call. A null value counts as not set.
/// Maps to <c>KlingAIVideoModelOptions</c> and its schemas in <c>klingai-video-model-options.ts</c>.
/// </summary>
public sealed class KlingAIVideoModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Creates options to set and pass to <see cref="ToProviderOptions"/>.</summary>
    public KlingAIVideoModelOptions() { }

    private KlingAIVideoModelOptions(JsonElement raw)
    {
        Raw = raw;
    }

    /// <summary>The raw <c>klingai</c> object. Default when the call has no <c>klingai</c> options.</summary>
    internal JsonElement Raw { get; }

    private static readonly string[] s_modes = ["std", "pro"];
    private static readonly string[] s_sounds = ["on", "off"];
    private static readonly string[] s_shotTypes = ["customize", "intelligence"];
    private static readonly string[] s_characterOrientations = ["image", "video"];
    private static readonly string[] s_keepOriginalSounds = ["yes", "no"];
    private static readonly string[] s_resolutions = ["480p", "720p", "1080p", "4k"];
    private static readonly string[] s_aspectRatios =
    [
        "21:9",
        "16:9",
        "9:16",
        "1:1",
        "4:3",
        "3:4",
        "adaptive",
    ];
    private static readonly string[] s_audios = ["native", "original"];
    private static readonly string[] s_endpoints =
    [
        "text-to-video",
        "image-to-video",
        "omni-video",
        "draft-to-video",
    ];
    private static readonly string[] s_promptModes = ["director", "precision"];
    private static readonly string[] s_referenceVideoTypes = ["feature", "base"];
    private static readonly string[] s_cameraControlTypes =
    [
        "simple",
        "down_back",
        "forward_up",
        "right_turn_forward",
        "left_turn_forward",
    ];
    private static readonly string[] s_contentTypes =
    [
        "prompt",
        "first_frame",
        "middle_frame",
        "last_frame",
        "refer_image",
        "feature_video",
        "base_video",
        "element",
    ];

    /// <summary>Polling interval in milliseconds.</summary>
    public double? PollIntervalMs { get; set; }

    /// <summary>Polling timeout in milliseconds.</summary>
    public double? PollTimeoutMs { get; set; }

    /// <summary>Generation mode: standard or professional.</summary>
    public KlingAIVideoMode? Mode { get; set; }

    /// <summary>Whether the video has generated sound.</summary>
    public KlingAIVideoSound? Sound { get; set; }

    /// <summary>How multi-shot prompts are split into shots.</summary>
    public KlingAIShotType? ShotType { get; set; }

    /// <summary>Where the orientation of the character comes from, for motion control.</summary>
    public KlingAICharacterOrientation? CharacterOrientation { get; set; }

    /// <summary>Whether motion control keeps the sound of the reference video.</summary>
    public KlingAIKeepOriginalSound? KeepOriginalSound { get; set; }

    /// <summary>Text the video should avoid.</summary>
    public string? NegativePrompt { get; set; }

    /// <summary>Flexibility of generation.</summary>
    public double? CfgScale { get; set; }

    /// <summary>Camera movement of a text-to-video or image-to-video call.</summary>
    public KlingAICameraControl? CameraControl { get; set; }

    /// <summary>Last-frame image.</summary>
    public string? ImageTail { get; set; }

    /// <summary>Static brush mask image.</summary>
    public string? StaticMask { get; set; }

    /// <summary>Dynamic brush masks with their motion trajectories.</summary>
    public IReadOnlyList<KlingAIDynamicMask>? DynamicMasks { get; set; }

    /// <summary>Whether to render several shots.</summary>
    public bool? MultiShot { get; set; }

    /// <summary>The prompt, index and duration of each shot, for a multi-shot call.</summary>
    public IReadOnlyList<KlingAIMultiPromptItem>? MultiPrompt { get; set; }

    /// <summary>Element control: the elements that appear in the video.</summary>
    public IReadOnlyList<KlingAIElementListItem>? ElementList { get; set; }

    /// <summary>Voice control: the voices of the video.</summary>
    public IReadOnlyList<KlingAIVoiceListItem>? VoiceList { get; set; }

    /// <summary>Reference video URL.</summary>
    public string? VideoUrl { get; set; }

    /// <summary>Whether to add a watermark.</summary>
    public bool? WatermarkEnabled { get; set; }

    /// <summary>Kling 4.x only: the output resolution.</summary>
    public KlingAIVideoResolution? Resolution { get; set; }

    /// <summary>Kling 4.x only: the aspect ratio. It takes precedence over the top-level aspect ratio.</summary>
    public KlingAIVideoAspectRatio? AspectRatio { get; set; }

    /// <summary>Kling 4.x only: where the audio comes from.</summary>
    public KlingAIVideoAudio? Audio { get; set; }

    /// <summary>Kling 4.x only: the endpoint to call, instead of the one picked from the inputs.</summary>
    public KlingAIVideoEndpoint? Endpoint { get; set; }

    /// <summary>Kling 4.x only: how the prompt is read.</summary>
    public KlingAIPromptMode? PromptMode { get; set; }

    /// <summary>Kling 4.x only: the id of a draft to render in full, before its <c>expiresAt</c>.</summary>
    public string? DraftId { get; set; }

    /// <summary>Kling 4.x only: whether a reference video gives a feature or the base of an edit.</summary>
    public KlingAIReferenceVideoType? ReferenceVideoType { get; set; }

    /// <summary>Kling 4.x only: the ordered contents of the request: prompt text, frames, reference media and elements.</summary>
    public IReadOnlyList<KlingAIV4VideoContent>? Contents { get; set; }

    /// <summary>Kling 4.x only: elements of the request.</summary>
    public IReadOnlyList<KlingAIElement>? Elements { get; set; }

    /// <summary>Kling 4.x only: URL that Kling calls when the task changes.</summary>
    public string? CallbackUrl { get; set; }

    /// <summary>Kling 4.x only: your own task id.</summary>
    public string? ExternalTaskId { get; set; }

    /// <summary>
    /// Validates the options and builds the <c>klingai</c> provider options entry. Options that are not set are omitted.
    /// </summary>
    /// <exception cref="InvalidArgumentException">An option has a value that Kling AI does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        Set(json, "pollIntervalMs", PollIntervalMs);
        Set(json, "pollTimeoutMs", PollTimeoutMs);
        Set(json, "mode", Mode, s_modes);
        Set(json, "sound", Sound, s_sounds);
        Set(json, "shotType", ShotType, s_shotTypes);
        Set(json, "characterOrientation", CharacterOrientation, s_characterOrientations);
        Set(json, "keepOriginalSound", KeepOriginalSound, s_keepOriginalSounds);
        Set(json, "negativePrompt", NegativePrompt);
        Set(json, "cfgScale", CfgScale);
        if (CameraControl is { } camera)
        {
            var cameraJson = new JsonObject { ["type"] = s_cameraControlTypes[(int)camera.Type] };
            if (camera.Config is { } config)
            {
                var configJson = new JsonObject();
                Set(configJson, "horizontal", config.Horizontal);
                Set(configJson, "vertical", config.Vertical);
                Set(configJson, "pan", config.Pan);
                Set(configJson, "tilt", config.Tilt);
                Set(configJson, "roll", config.Roll);
                Set(configJson, "zoom", config.Zoom);
                cameraJson["config"] = configJson;
            }

            json["cameraControl"] = cameraJson;
        }

        Set(json, "imageTail", ImageTail);
        Set(json, "staticMask", StaticMask);
        if (DynamicMasks is not null)
        {
            var masks = new JsonArray();
            foreach (var mask in DynamicMasks)
            {
                var trajectories = new JsonArray();
                foreach (var point in mask.Trajectories)
                {
                    trajectories.Add(new JsonObject { ["x"] = point.X, ["y"] = point.Y });
                }

                masks.Add(new JsonObject { ["mask"] = mask.Mask, ["trajectories"] = trajectories });
            }

            json["dynamicMasks"] = masks;
        }

        if (MultiShot is { } multiShot)
        {
            json["multiShot"] = multiShot;
        }

        if (MultiPrompt is not null)
        {
            var prompts = new JsonArray();
            foreach (var item in MultiPrompt)
            {
                prompts.Add(
                    new JsonObject
                    {
                        ["index"] = item.Index,
                        ["prompt"] = item.Prompt,
                        ["duration"] = item.Duration,
                    }
                );
            }

            json["multiPrompt"] = prompts;
        }

        if (ElementList is not null)
        {
            var list = new JsonArray();
            foreach (var item in ElementList)
            {
                list.Add(new JsonObject { ["element_id"] = item.ElementId });
            }

            json["elementList"] = list;
        }

        if (VoiceList is not null)
        {
            var list = new JsonArray();
            foreach (var item in VoiceList)
            {
                list.Add(new JsonObject { ["voice_id"] = item.VoiceId });
            }

            json["voiceList"] = list;
        }

        Set(json, "videoUrl", VideoUrl);
        if (WatermarkEnabled is { } watermarkEnabled)
        {
            json["watermarkEnabled"] = watermarkEnabled;
        }

        Set(json, "resolution", Resolution, s_resolutions);
        Set(json, "aspectRatio", AspectRatio, s_aspectRatios);
        Set(json, "audio", Audio, s_audios);
        Set(json, "endpoint", Endpoint, s_endpoints);
        Set(json, "promptMode", PromptMode, s_promptModes);
        Set(json, "draftId", DraftId);
        Set(json, "referenceVideoType", ReferenceVideoType, s_referenceVideoTypes);
        if (Contents is not null)
        {
            var contents = new JsonArray();
            foreach (var content in Contents)
            {
                var item = new JsonObject { ["type"] = s_contentTypes[(int)content.Type] };
                Set(item, "text", content.Text);
                Set(item, "url", content.Url);
                Set(item, "elementId", content.ElementId);
                Set(item, "id", content.Id);
                contents.Add(item);
            }

            json["contents"] = contents;
        }

        if (Elements is not null)
        {
            var elements = new JsonArray();
            foreach (var element in Elements)
            {
                elements.Add(
                    new JsonObject { ["elementId"] = element.ElementId, ["id"] = element.Id }
                );
            }

            json["elements"] = elements;
        }

        Set(json, "callbackUrl", CallbackUrl);
        Set(json, "externalTaskId", ExternalTaskId);

        var result = new Dictionary<string, JsonElement>();
        try
        {
            result[KlingAIProvider.ProviderId] = JsonSerializer.SerializeToElement(json);
        }
        catch (ArgumentException)
        {
            // JSON has no NaN or infinity, so the serializer rejects them before the schema can.
            throw Invalid(KlingAIProvider.ProviderId, "numbers must be finite.");
        }

        // Validates with the schema of the newest models, which accepts every option.
        Read(JsonSerializer.SerializeToElement(result), true);
        return result;
    }

    private static void Set(JsonObject json, string name, string? value)
    {
        if (value is not null)
        {
            json[name] = value;
        }
    }

    private static void Set(JsonObject json, string name, double? value)
    {
        if (value is { } number)
        {
            json[name] = number;
        }
    }

    private static void Set<T>(JsonObject json, string name, T? value, string[] wire)
        where T : struct, Enum
    {
        if (value is { } item)
        {
            json[name] = wire[Convert.ToInt32(item, CultureInfo.InvariantCulture)];
        }
    }

    /// <summary>
    /// Reads and validates the options. Maps to <c>klingaiLegacyVideoModelOptionsSchema</c> when
    /// <paramref name="isV4"/> is false and to <c>klingaiVideoModelOptionsSchema</c> when it is true.
    /// </summary>
    internal static KlingAIVideoModelOptions Read(JsonElement providerOptions, bool isV4)
    {
        if (
            providerOptions.ValueKind != JsonValueKind.Object
            || !providerOptions.TryGetProperty(KlingAIProvider.ProviderId, out var klingai)
            || klingai.ValueKind == JsonValueKind.Null
        )
        {
            return new KlingAIVideoModelOptions(default);
        }

        if (klingai.ValueKind != JsonValueKind.Object)
        {
            throw Invalid("klingai", "expected an object.");
        }

        var options = new KlingAIVideoModelOptions(klingai);
        options.Enum("mode", "std", "pro");
        options.Enum("sound", "on", "off");
        options.Enum("shotType", "customize", "intelligence");
        options.Enum("characterOrientation", "image", "video");
        options.Enum("keepOriginalSound", "yes", "no");
        options.Positive("pollIntervalMs");
        options.Positive("pollTimeoutMs");
        options.Kind("negativePrompt", JsonValueKind.String);
        options.Kind("cfgScale", JsonValueKind.Number);
        options.Kind("cameraControl", JsonValueKind.Object);
        options.Kind("imageTail", JsonValueKind.String);
        options.Kind("staticMask", JsonValueKind.String);
        options.Kind("dynamicMasks", JsonValueKind.Array);
        options.Kind("multiShot", JsonValueKind.True, JsonValueKind.False);
        options.Kind("multiPrompt", JsonValueKind.Array);
        options.Kind("elementList", JsonValueKind.Array);
        options.Kind("voiceList", JsonValueKind.Array);
        options.Kind("videoUrl", JsonValueKind.String);
        options.Kind("watermarkEnabled", JsonValueKind.True, JsonValueKind.False);
        if (isV4)
        {
            options.Enum("resolution", "480p", "720p", "1080p", "4k");
            options.Enum("aspectRatio", "21:9", "16:9", "9:16", "1:1", "4:3", "3:4", "adaptive");
            options.Enum("audio", "native", "original");
            options.Enum(
                "endpoint",
                "text-to-video",
                "image-to-video",
                "omni-video",
                "draft-to-video"
            );
            options.Enum("promptMode", "director", "precision");
            options.Kind("draftId", JsonValueKind.String);
            options.Enum("referenceVideoType", "feature", "base");
            options.Kind("callbackUrl", JsonValueKind.String);
            options.Kind("externalTaskId", JsonValueKind.String);
            options.ValidateContents();
            options.ValidateElements();
        }

        return options.ParseNested();
    }

    internal JsonElement? Get(string name)
    {
        return
            Raw.ValueKind == JsonValueKind.Object
            && Raw.TryGetProperty(name, out var value)
            && value.ValueKind != JsonValueKind.Null
            ? value
            : null;
    }

    internal string? String(string name)
    {
        return Get(name) is { ValueKind: JsonValueKind.String } value
            ? value.GetStringValue()
            : null;
    }

    private static InvalidArgumentException Invalid(string name, string message)
    {
        return new InvalidArgumentException(
            "providerOptions." + name,
            null,
            "Invalid KlingAI provider options: " + message
        );
    }

    private void Enum(string name, params string[] allowed)
    {
        if (
            Get(name) is { } value
            && (
                value.ValueKind != JsonValueKind.String || !allowed.Contains(value.GetStringValue())
            )
        )
        {
            throw Invalid(name, "expected one of " + string.Join(", ", allowed) + ".");
        }
    }

    private void Kind(string name, params JsonValueKind[] kinds)
    {
        if (
            Get(name) is { } value
            && (!kinds.Contains(value.ValueKind) || !IsFiniteIfNumber(value))
        )
        {
            throw Invalid(name, "has the wrong type.");
        }
    }

    // z.number() rejects infinity. 1e999 reads as infinity, or does not read at all on .NET Framework.
    private static bool IsFiniteIfNumber(JsonElement value)
    {
        return value.ValueKind != JsonValueKind.Number
            || value.TryGetDouble(out var number) && !double.IsInfinity(number);
    }

    private void Positive(string name)
    {
        Kind(name, JsonValueKind.Number);
        if (Get(name) is { } value && value.GetDouble() <= 0)
        {
            throw Invalid(name, "must be a positive number.");
        }
    }

    // Stands in for the nested z.object schemas: it validates the fields and, like zod, drops unknown keys.
    private KlingAIVideoModelOptions ParseNested()
    {
        var parsed = new JsonObject();
        foreach (var property in Raw.EnumerateObject())
        {
            // GetProperty reads the last of a duplicated key, as upstream's JSON.parse does.
            var value = Raw.GetProperty(property.Name);
            parsed[property.Name] =
                value.ValueKind == JsonValueKind.Null
                    ? null
                    : property.Name switch
                    {
                        "cameraControl" => ParseCameraControl(value),
                        "multiPrompt" => ParseArray(value, property.Name, item =>
                            ParseObject(
                                item,
                                property.Name,
                                Required("index", JsonValueKind.Number),
                                Required("prompt", JsonValueKind.String),
                                Required("duration", JsonValueKind.String)
                            )
                        ),
                        "elementList" => ParseArray(value, property.Name, item =>
                            ParseObject(
                                item,
                                property.Name,
                                Required("element_id", JsonValueKind.Number)
                            )
                        ),
                        "voiceList" => ParseArray(value, property.Name, item =>
                            ParseObject(
                                item,
                                property.Name,
                                Required("voice_id", JsonValueKind.String)
                            )
                        ),
                        "dynamicMasks" => ParseArray(value, property.Name, ParseDynamicMask),
                        _ => value.ToNode(),
                    };
        }

        return new KlingAIVideoModelOptions(JsonSerializer.SerializeToElement(parsed));
    }

    private static JsonObject ParseCameraControl(JsonElement value)
    {
        const string Option = "cameraControl";
        var camera = ParseObject(
            value,
            Option,
            Required("type", JsonValueKind.String),
            Optional("config", JsonValueKind.Object)
        );
        if (!s_cameraControlTypes.Contains((string?)camera["type"]))
        {
            throw Invalid(
                Option,
                "type must be one of " + string.Join(", ", s_cameraControlTypes) + "."
            );
        }

        if (camera["config"] is not null)
        {
            camera["config"] = ParseObject(
                value.GetProperty("config"),
                Option,
                Optional("horizontal", JsonValueKind.Number),
                Optional("vertical", JsonValueKind.Number),
                Optional("pan", JsonValueKind.Number),
                Optional("tilt", JsonValueKind.Number),
                Optional("roll", JsonValueKind.Number),
                Optional("zoom", JsonValueKind.Number)
            );
        }

        return camera;
    }

    private static JsonObject ParseDynamicMask(JsonElement value)
    {
        const string Option = "dynamicMasks";
        var mask = ParseObject(
            value,
            Option,
            Required("mask", JsonValueKind.String),
            Required("trajectories", JsonValueKind.Array)
        );
        mask["trajectories"] = ParseArray(value.GetProperty("trajectories"), Option, point =>
            ParseObject(
                point,
                Option,
                Required("x", JsonValueKind.Number),
                Required("y", JsonValueKind.Number)
            )
        );
        return mask;
    }

    private static JsonArray ParseArray(
        JsonElement value,
        string option,
        Func<JsonElement, JsonObject> parse
    )
    {
        if (value.ValueKind != JsonValueKind.Array)
        {
            throw Invalid(option, "has the wrong type.");
        }

        var array = new JsonArray();
        foreach (var item in value.EnumerateArray())
        {
            array.Add((JsonNode)parse(item));
        }

        return array;
    }

    private static (string Name, JsonValueKind Kind, bool IsRequired) Required(
        string name,
        JsonValueKind kind
    )
    {
        return (name, kind, true);
    }

    private static (string Name, JsonValueKind Kind, bool IsRequired) Optional(
        string name,
        JsonValueKind kind
    )
    {
        return (name, kind, false);
    }

    private static JsonObject ParseObject(
        JsonElement value,
        string option,
        params (string Name, JsonValueKind Kind, bool IsRequired)[] fields
    )
    {
        if (value.ValueKind != JsonValueKind.Object)
        {
            throw Invalid(option, "expected an object.");
        }

        var parsed = new JsonObject();
        foreach (var (name, kind, isRequired) in fields)
        {
            var found = value.TryGetProperty(name, out var field);
            if (!found || field.ValueKind == JsonValueKind.Null)
            {
                if (isRequired)
                {
                    throw Invalid(option, name + " is required.");
                }

                if (found)
                {
                    parsed[name] = null;
                }
            }
            else if (field.ValueKind != kind || !IsFiniteIfNumber(field))
            {
                throw Invalid(option, name + " has the wrong type.");
            }
            else
            {
                parsed[name] = field.ToNode();
            }
        }

        return parsed;
    }

    private void ValidateContents()
    {
        if (Get("contents") is not { } contents)
        {
            return;
        }

        if (contents.ValueKind != JsonValueKind.Array)
        {
            throw Invalid("contents", "has the wrong type.");
        }

        foreach (var item in contents.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object)
            {
                throw Invalid("contents", "each item must be an object.");
            }

            var type = ItemString(item, "type", "contents");
            switch (type)
            {
                case "prompt":
                    ItemString(item, "text", "contents");
                    break;
                case "first_frame":
                case "middle_frame":
                case "last_frame":
                case "refer_image":
                case "feature_video":
                case "base_video":
                    ItemString(item, "url", "contents");
                    ItemString(item, "id", "contents", required: false);
                    break;
                case "element":
                    ItemString(item, "elementId", "contents");
                    ItemString(item, "id", "contents");
                    break;
                default:
                    throw Invalid("contents", "unknown content type.");
            }
        }
    }

    private void ValidateElements()
    {
        if (Get("elements") is not { } elements)
        {
            return;
        }

        if (elements.ValueKind != JsonValueKind.Array)
        {
            throw Invalid("elements", "has the wrong type.");
        }

        foreach (var item in elements.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object)
            {
                throw Invalid("elements", "each item must be an object.");
            }

            ItemString(item, "elementId", "elements");
            ItemString(item, "id", "elements");
        }
    }

    private static string? ItemString(
        JsonElement item,
        string name,
        string option,
        bool required = true
    )
    {
        if (!item.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return required ? throw Invalid(option, name + " is required.") : null;
        }

        return value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : throw Invalid(option, name + " must be a string.");
    }
}
