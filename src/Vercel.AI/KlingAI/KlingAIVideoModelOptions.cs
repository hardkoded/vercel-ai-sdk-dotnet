// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.KlingAI;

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

    /// <summary>Polling interval in milliseconds.</summary>
    public double? PollIntervalMs { get; set; }

    /// <summary>Polling timeout in milliseconds.</summary>
    public double? PollTimeoutMs { get; set; }

    /// <summary><c>std</c> or <c>pro</c>.</summary>
    public string? Mode { get; set; }

    /// <summary><c>on</c> or <c>off</c>.</summary>
    public string? Sound { get; set; }

    /// <summary><c>customize</c> or <c>intelligence</c>.</summary>
    public string? ShotType { get; set; }

    /// <summary><c>image</c> or <c>video</c>.</summary>
    public string? CharacterOrientation { get; set; }

    /// <summary><c>yes</c> or <c>no</c>.</summary>
    public string? KeepOriginalSound { get; set; }

    /// <summary>Text the video should avoid.</summary>
    public string? NegativePrompt { get; set; }

    /// <summary>Flexibility of generation.</summary>
    public double? CfgScale { get; set; }

    /// <summary>Last-frame image.</summary>
    public string? ImageTail { get; set; }

    /// <summary>Static brush mask image.</summary>
    public string? StaticMask { get; set; }

    /// <summary>Whether to render several shots.</summary>
    public bool? MultiShot { get; set; }

    /// <summary>Reference video URL.</summary>
    public string? VideoUrl { get; set; }

    /// <summary>Whether to add a watermark.</summary>
    public bool? WatermarkEnabled { get; set; }

    /// <summary>Kling 4.x only: <c>480p</c>, <c>720p</c>, <c>1080p</c> or <c>4k</c>.</summary>
    public string? Resolution { get; set; }

    /// <summary>Kling 4.x only: <c>21:9</c>, <c>16:9</c>, <c>9:16</c>, <c>1:1</c>, <c>4:3</c>, <c>3:4</c> or <c>adaptive</c>.</summary>
    public string? AspectRatio { get; set; }

    /// <summary>Kling 4.x only: <c>native</c> or <c>original</c>.</summary>
    public string? Audio { get; set; }

    /// <summary>Kling 4.x only: <c>text-to-video</c>, <c>image-to-video</c>, <c>omni-video</c> or <c>draft-to-video</c>.</summary>
    public string? Endpoint { get; set; }

    /// <summary>Kling 4.x only: <c>director</c> or <c>precision</c>.</summary>
    public string? PromptMode { get; set; }

    /// <summary>Kling 4.x only: the id of a draft to render in full, before its <c>expiresAt</c>.</summary>
    public string? DraftId { get; set; }

    /// <summary>Kling 4.x only: <c>feature</c> or <c>base</c>.</summary>
    public string? ReferenceVideoType { get; set; }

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
        var json = new JsonObject
        {
            ["pollIntervalMs"] = PollIntervalMs,
            ["pollTimeoutMs"] = PollTimeoutMs,
            ["mode"] = Mode,
            ["sound"] = Sound,
            ["shotType"] = ShotType,
            ["characterOrientation"] = CharacterOrientation,
            ["keepOriginalSound"] = KeepOriginalSound,
            ["negativePrompt"] = NegativePrompt,
            ["cfgScale"] = CfgScale,
            ["imageTail"] = ImageTail,
            ["staticMask"] = StaticMask,
            ["multiShot"] = MultiShot,
            ["videoUrl"] = VideoUrl,
            ["watermarkEnabled"] = WatermarkEnabled,
            ["resolution"] = Resolution,
            ["aspectRatio"] = AspectRatio,
            ["audio"] = Audio,
            ["endpoint"] = Endpoint,
            ["promptMode"] = PromptMode,
            ["draftId"] = DraftId,
            ["referenceVideoType"] = ReferenceVideoType,
            ["callbackUrl"] = CallbackUrl,
            ["externalTaskId"] = ExternalTaskId,
        };
        foreach (
            var name in json.Where(pair => pair.Value is null).Select(pair => pair.Key).ToList()
        )
        {
            json.Remove(name);
        }

        var result = new Dictionary<string, JsonElement>
        {
            [KlingAIProvider.ProviderId] = JsonSerializer.SerializeToElement(json),
        };

        // Validates with the schema of the newest models, which accepts every option.
        Read(JsonSerializer.SerializeToElement(result), true);
        return result;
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
        options.Kind("pollIntervalMs", JsonValueKind.Number);
        options.Kind("pollTimeoutMs", JsonValueKind.Number);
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
            options.Contents();
            options.Elements();
        }

        return options;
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
        return Get(name) is { ValueKind: JsonValueKind.String } value ? value.GetString() : null;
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
            && (value.ValueKind != JsonValueKind.String || !allowed.Contains(value.GetString()))
        )
        {
            throw Invalid(name, "expected one of " + string.Join(", ", allowed) + ".");
        }
    }

    private void Kind(string name, params JsonValueKind[] kinds)
    {
        if (Get(name) is { } value && !kinds.Contains(value.ValueKind))
        {
            throw Invalid(name, "has the wrong type.");
        }
    }

    private void Contents()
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

    private void Elements()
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
            ? value.GetString()
            : throw Invalid(option, name + " must be a string.");
    }
}
