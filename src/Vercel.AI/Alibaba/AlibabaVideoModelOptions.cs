// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Alibaba;

/// <summary>One item of <see cref="AlibabaVideoModelOptions.Media"/>.</summary>
public sealed class AlibabaVideoModelOptionsMedia
{
    /// <summary>
    /// The media type: reference image, video or audio, first or last frame, file, or link. Reference audio, file and
    /// link are wan3-only.
    /// </summary>
    public AlibabaVideoMediaType Type { get; set; }

    /// <summary>Public URL, or a <c>data:{mime};base64,{data}</c> URI for images.</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>URL to an audio file used as voice reference for this media item.</summary>
    public string? ReferenceVoice { get; set; }
}

/// <summary>
/// Provider options for Alibaba video generation, sent under <c>providerOptions.alibaba</c>. Assign it to
/// <c>ProviderOptions</c> as it is. Maps to <c>AlibabaVideoModelOptions</c> and <c>alibabaVideoModelOptionsSchema</c>.
/// </summary>
public sealed class AlibabaVideoModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Negative prompt to specify what to avoid (max 500 chars).</summary>
    public string? NegativePrompt { get; set; }

    /// <summary>URL to audio file for audio-video sync (WAV/MP3, 3-30s, max 15MB).</summary>
    public string? AudioUrl { get; set; }

    /// <summary>Enable prompt extension/rewriting for better generation. Defaults to true.</summary>
    public bool? PromptExtend { get; set; }

    /// <summary>
    /// Shot type: single-shot or multi-shot narrative
    /// (wan2.6 and earlier; wan2.7 models describe shot structure in the prompt).
    /// </summary>
    public AlibabaVideoShotType? ShotType { get; set; }

    /// <summary>Whether to add watermark to generated video. Defaults to false.</summary>
    public bool? Watermark { get; set; }

    /// <summary>
    /// Enable audio generation (wan2.6 I2V/R2V and wan3 models; wan2.7 models always generate audio).
    /// Defaults to true on wan3.
    /// </summary>
    public bool? Audio { get; set; }

    /// <summary>
    /// Reference URLs for reference-to-video mode (wan2.6 models). Array of URLs to images (0-5) and/or
    /// videos (0-3), max 5 total. Use character identifiers (character1, character2) in prompts to reference them.
    /// </summary>
    public IReadOnlyList<string>? ReferenceUrls { get; set; }

    /// <summary>
    /// Explicit media array (wan2.7 and wan3 models). Overrides the automatic mapping from
    /// <c>inputReferences</c> and <c>frameImages</c>. Use <c>Image 1</c>, <c>Video 1</c>, etc. in prompts to
    /// reference media items (images, videos, and audio are counted separately, in array order).
    /// <c>reference_audio</c>, <c>file</c>, and <c>link</c> are wan3-only. <c>file</c> and <c>link</c> have no
    /// top-level call option, so they can only be passed here; audio references can also be passed as
    /// <c>inputReferences</c> with an <c>audio/*</c> media type. wan3 also rejects mixing <c>reference_*</c>/<c>file</c>/<c>link</c> with
    /// <c>first_frame</c>/<c>last_frame</c>.
    /// </summary>
    public IReadOnlyList<AlibabaVideoModelOptionsMedia>? Media { get; set; }

    /// <summary>
    /// Aspect ratio (wan2.7 text-to-video and reference-to-video models, and every wan3 generation).
    /// <see cref="AlibabaVideoRatio.Adaptive"/> and <see cref="AlibabaVideoRatio.Ratio21x9"/> are wan3-only, and adaptive is its default.
    /// </summary>
    public AlibabaVideoRatio? Ratio { get; set; }

    /// <summary>
    /// Task type for wan3 models such as HappyWan. <c>auto</c> (the default) infers the task from the media.
    /// <c>edit</c> changes an input video and requires <c>ratio: 'adaptive'</c> and <c>duration: -1</c>.
    /// <c>extend</c> continues an input video and requires <c>ratio: 'adaptive'</c>. Text-to-video and
    /// image-to-video requests must use <c>auto</c>. One of <c>auto</c>, <c>reference</c>, <c>edit</c>,
    /// <c>extend</c>.
    /// </summary>
    public AlibabaVideoReferenceTaskType? ReferenceTaskType { get; set; }

    /// <summary>
    /// Return the last frame of the generated video as a JPEG (wan3 models such as HappyWan). Its URL is
    /// returned as <c>providerMetadata.alibaba.lastFrameUrl</c>. Defaults to false.
    /// </summary>
    public bool? ReturnLastFrame { get; set; }

    /// <summary>Output container for wan3 models such as HappyWan: mp4 (the default) or mov.</summary>
    public AlibabaVideoOutputFormat? OutputFormat { get; set; }

    /// <summary>Polling interval in milliseconds. Defaults to 5000 (5 seconds).</summary>
    public double? PollIntervalMs { get; set; }

    /// <summary>Maximum wait time in milliseconds for video generation. Defaults to 600000 (10 minutes).</summary>
    public double? PollTimeoutMs { get; set; }

    /// <summary>Validates the options and returns them under <c>alibaba</c>. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentException">An option has the wrong value.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        if (NegativePrompt is { Length: > 500 })
        {
            throw new InvalidArgumentException(
                "providerOptions",
                "negativePrompt",
                "negativePrompt must be at most 500 characters."
            );
        }

        if (PollIntervalMs is { } interval && !(interval > 0))
        {
            throw new InvalidArgumentException(
                "providerOptions",
                "pollIntervalMs",
                "pollIntervalMs must be a positive number."
            );
        }

        if (PollTimeoutMs is { } timeout && !(timeout > 0))
        {
            throw new InvalidArgumentException(
                "providerOptions",
                "pollTimeoutMs",
                "pollTimeoutMs must be a positive number."
            );
        }

        var json = new JsonObject();
        if (NegativePrompt is not null)
        {
            json["negativePrompt"] = NegativePrompt;
        }

        if (AudioUrl is not null)
        {
            json["audioUrl"] = AudioUrl;
        }

        if (PromptExtend is { } promptExtend)
        {
            json["promptExtend"] = promptExtend;
        }

        if (ShotType is { } shotType)
        {
            json["shotType"] = shotType.ToWire();
        }

        if (Watermark is { } watermark)
        {
            json["watermark"] = watermark;
        }

        if (Audio is { } audio)
        {
            json["audio"] = audio;
        }

        if (ReferenceUrls is not null)
        {
            var urls = new JsonArray();
            foreach (var url in ReferenceUrls)
            {
                urls.Add(url);
            }

            json["referenceUrls"] = urls;
        }

        if (Media is not null)
        {
            var items = new JsonArray();
            foreach (var item in Media)
            {
                var node = new JsonObject { ["type"] = item.Type.ToWire(), ["url"] = item.Url };
                if (item.ReferenceVoice is not null)
                {
                    node["referenceVoice"] = item.ReferenceVoice;
                }

                items.Add(node);
            }

            json["media"] = items;
        }

        if (Ratio is { } ratio)
        {
            json["ratio"] = ratio.ToWire();
        }

        if (ReferenceTaskType is { } referenceTaskType)
        {
            json["referenceTaskType"] = referenceTaskType.ToWire();
        }

        if (ReturnLastFrame is { } returnLastFrame)
        {
            json["returnLastFrame"] = returnLastFrame;
        }

        if (OutputFormat is { } outputFormat)
        {
            json["outputFormat"] = outputFormat.ToWire();
        }

        if (PollIntervalMs is { } pollIntervalMs)
        {
            json["pollIntervalMs"] = pollIntervalMs;
        }

        if (PollTimeoutMs is { } pollTimeoutMs)
        {
            json["pollTimeoutMs"] = pollTimeoutMs;
        }

        return new Dictionary<string, JsonElement>
        {
            [AlibabaProvider.ProviderId] = JsonSerializer.SerializeToElement(json),
        };
    }

    /// <summary>
    /// Reads <c>providerOptions.alibaba</c>. Returns null when absent. An invalid value throws
    /// <see cref="InvalidArgumentException"/>. Unknown keys are allowed, like <c>z.looseObject</c>.
    /// </summary>
    public static AlibabaVideoModelOptions? Parse(JsonElement providerOptions)
    {
        if (
            providerOptions.ValueKind != JsonValueKind.Object
            || !providerOptions.TryGetProperty(AlibabaProvider.ProviderId, out var raw)
            || raw.ValueKind == JsonValueKind.Null
        )
        {
            return null;
        }

        try
        {
            return Read(raw);
        }
        catch (FormatException exception)
        {
            throw new InvalidArgumentException(
                "providerOptions.alibaba",
                null,
                "Invalid Alibaba video provider options: " + exception.Message
            );
        }
    }

    private static AlibabaVideoModelOptions Read(JsonElement raw)
    {
        if (raw.ValueKind != JsonValueKind.Object)
        {
            throw new FormatException("expected an object.");
        }

        var options = new AlibabaVideoModelOptions();
        foreach (var property in raw.EnumerateObject())
        {
            switch (property.Name)
            {
                case "negativePrompt":
                    options.NegativePrompt = String(property);
                    break;
                case "audioUrl":
                    options.AudioUrl = String(property);
                    break;
                case "promptExtend":
                    options.PromptExtend = Boolean(property);
                    break;
                case "shotType":
                    options.ShotType = Enum<AlibabaVideoShotType>(
                        property,
                        AlibabaOptionWire.ToWire
                    );
                    break;
                case "watermark":
                    options.Watermark = Boolean(property);
                    break;
                case "audio":
                    options.Audio = Boolean(property);
                    break;
                case "referenceUrls":
                    options.ReferenceUrls = Strings(property);
                    break;
                case "media":
                    options.Media = ReadMedia(property);
                    break;
                case "ratio":
                    options.Ratio = Enum<AlibabaVideoRatio>(property, AlibabaOptionWire.ToWire);
                    break;
                case "referenceTaskType":
                    options.ReferenceTaskType = Enum<AlibabaVideoReferenceTaskType>(
                        property,
                        AlibabaOptionWire.ToWire
                    );
                    break;
                case "returnLastFrame":
                    options.ReturnLastFrame = Boolean(property);
                    break;
                case "outputFormat":
                    options.OutputFormat = Enum<AlibabaVideoOutputFormat>(
                        property,
                        AlibabaOptionWire.ToWire
                    );
                    break;
                case "pollIntervalMs":
                    options.PollIntervalMs = Positive(property);
                    break;
                case "pollTimeoutMs":
                    options.PollTimeoutMs = Positive(property);
                    break;
            }
        }

        return options;
    }

    private static string? String(JsonProperty property)
    {
        return property.Value.ValueKind switch
        {
            JsonValueKind.Null => null,
            JsonValueKind.String => property.Value.GetStringValue(),
            _ => throw new FormatException(property.Name + " must be a string."),
        };
    }

    private static bool? Boolean(JsonProperty property)
    {
        return property.Value.ValueKind switch
        {
            JsonValueKind.Null => null,
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => throw new FormatException(property.Name + " must be a boolean."),
        };
    }

    private static double? Positive(JsonProperty property)
    {
        return property.Value.ValueKind switch
        {
            JsonValueKind.Null => null,
            JsonValueKind.Number when property.Value.GetDouble() > 0 => property.Value.GetDouble(),
            _ => throw new FormatException(property.Name + " must be a positive number."),
        };
    }

    private static T? Enum<T>(JsonProperty property, Func<T, string> toWire)
        where T : struct, Enum
    {
        if (property.Value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        var allowed = System.Enum.GetValues(typeof(T)).Cast<T>().Select(toWire).ToArray();
        return
            property.Value.ValueKind == JsonValueKind.String
            && AlibabaOptionWire.FromWire(property.Value.GetStringValue(), toWire) is { } value
            ? value
            : throw new FormatException(
                property.Name + " must be one of " + string.Join(", ", allowed) + "."
            );
    }

    private static List<string>? Strings(JsonProperty property)
    {
        if (property.Value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (property.Value.ValueKind != JsonValueKind.Array)
        {
            throw new FormatException(property.Name + " must be an array of strings.");
        }

        var items = new List<string>();
        foreach (var item in property.Value.EnumerateArray())
        {
            items.Add(
                item.ValueKind == JsonValueKind.String
                    ? item.GetStringValue()!
                    : throw new FormatException(property.Name + " entries must be strings.")
            );
        }

        return items;
    }

    private static List<AlibabaVideoModelOptionsMedia>? ReadMedia(JsonProperty property)
    {
        if (property.Value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (property.Value.ValueKind != JsonValueKind.Array)
        {
            throw new FormatException("media must be an array.");
        }

        var media = new List<AlibabaVideoModelOptionsMedia>();
        foreach (var item in property.Value.EnumerateArray())
        {
            if (
                item.ValueKind != JsonValueKind.Object
                || !item.TryGetProperty("type", out var type)
                || type.ValueKind != JsonValueKind.String
                || AlibabaOptionWire.FromWire<AlibabaVideoMediaType>(
                    type.GetStringValue(),
                    AlibabaOptionWire.ToWire
                )
                    is not { } mediaType
                || !item.TryGetProperty("url", out var url)
                || url.ValueKind != JsonValueKind.String
            )
            {
                throw new FormatException("media entries need a valid type and a string url.");
            }

            string? referenceVoice = null;
            if (item.TryGetProperty("referenceVoice", out var voice))
            {
                referenceVoice = voice.ValueKind switch
                {
                    JsonValueKind.Null => null,
                    JsonValueKind.String => voice.GetStringValue(),
                    _ => throw new FormatException("media referenceVoice must be a string."),
                };
            }

            media.Add(
                new AlibabaVideoModelOptionsMedia
                {
                    Type = mediaType,
                    Url = url.GetStringValue()!,
                    ReferenceVoice = referenceVoice,
                }
            );
        }

        return media;
    }
}
