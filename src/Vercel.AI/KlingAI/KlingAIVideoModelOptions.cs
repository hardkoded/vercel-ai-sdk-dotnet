// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;

namespace Vercel.AI.KlingAI;

/// <summary>
/// The <c>klingai</c> provider options of a video call. A null value counts as not set.
/// Maps to <c>KlingAIVideoModelOptions</c> and its schemas in <c>klingai-video-model-options.ts</c>.
/// </summary>
internal sealed class KlingAIVideoModelOptions
{
    private KlingAIVideoModelOptions(JsonElement raw)
    {
        Raw = raw;
    }

    /// <summary>The raw <c>klingai</c> object. Default when the call has no <c>klingai</c> options.</summary>
    public JsonElement Raw { get; }

    /// <summary>
    /// Reads and validates the options. Maps to <c>klingaiLegacyVideoModelOptionsSchema</c> when
    /// <paramref name="isV4"/> is false and to <c>klingaiVideoModelOptionsSchema</c> when it is true.
    /// </summary>
    public static KlingAIVideoModelOptions Read(JsonElement providerOptions, bool isV4)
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

    public JsonElement? Get(string name)
    {
        return
            Raw.ValueKind == JsonValueKind.Object
            && Raw.TryGetProperty(name, out var value)
            && value.ValueKind != JsonValueKind.Null
            ? value
            : null;
    }

    public string? String(string name)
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
