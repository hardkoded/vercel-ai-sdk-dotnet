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

/// <summary>Output image resolution tier of a Kling AI image. Maps to the <c>resolution</c> enum.</summary>
public enum KlingAIImageResolution
{
    /// <summary><c>2k</c>. The default.</summary>
    K2,

    /// <summary><c>4k</c>.</summary>
    K4,

    /// <summary><c>8k</c>.</summary>
    K8,
}

/// <summary>Aspect ratio of a Kling AI image. Maps to the <c>aspectRatio</c> enum.</summary>
public enum KlingAIImageAspectRatio
{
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

    /// <summary><c>3:2</c>.</summary>
    Ratio3x2,

    /// <summary><c>2:3</c>.</summary>
    Ratio2x3,

    /// <summary><c>21:9</c>.</summary>
    Ratio21x9,

    /// <summary><c>auto</c>.</summary>
    Auto,
}

/// <summary>Output generation mode of a Kling AI image. Maps to the <c>resultType</c> enum.</summary>
public enum KlingAIImageResultType
{
    /// <summary><c>single</c>: independent images, controlled by <c>n</c> (1-9). The default.</summary>
    Single,

    /// <summary><c>series</c>: a coordinated series, controlled by <see cref="KlingAIImageModelOptions.SeriesAmount"/>.</summary>
    Series,
}

/// <summary>The size of an image series. Maps to <c>seriesAmount</c>: an integer from 2 to 10, or <c>auto</c>.</summary>
public sealed class KlingAISeriesAmount
{
    private KlingAISeriesAmount(int? count)
    {
        Count = count;
    }

    /// <summary>Lets the model choose the number of images.</summary>
    public static KlingAISeriesAmount Auto { get; } = new(null);

    /// <summary>The number of images, from 2 to 10. Null for <see cref="Auto"/>.</summary>
    public int? Count { get; }

    /// <summary>A series of <paramref name="count"/> images, from 2 to 10.</summary>
    public static KlingAISeriesAmount Of(int count) => new(count);

    /// <summary>A series of <paramref name="count"/> images.</summary>
    public static implicit operator KlingAISeriesAmount(int count) => Of(count);

    internal JsonNode ToNode() =>
        Count is { } count ? JsonValue.Create(count) : JsonValue.Create("auto");
}

/// <summary>
/// The <c>klingai</c> provider options of an image call. Assign it to <c>ProviderOptions</c> as it is.
/// Maps to <c>KlingAIImageModelOptions</c> and <c>klingaiImageModelOptionsSchema</c> in <c>klingai-image-model-options.ts</c>.
/// </summary>
public sealed class KlingAIImageModelOptions : SharedProviderOptions
{
    private static readonly string[] s_resolutions = ["2k", "4k", "8k"];

    private static readonly string[] s_aspectRatios =
    [
        "16:9",
        "9:16",
        "1:1",
        "4:3",
        "3:4",
        "3:2",
        "2:3",
        "21:9",
        "auto",
    ];

    private static readonly string[] s_resultTypes = ["single", "series"];

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Output image resolution tier.</summary>
    public KlingAIImageResolution? Resolution { get; set; }

    /// <summary>Aspect ratio. Overrides the top-level aspect ratio and additionally supports <c>auto</c>.</summary>
    public KlingAIImageAspectRatio? AspectRatio { get; set; }

    /// <summary>Single images or a coordinated series.</summary>
    public KlingAIImageResultType? ResultType { get; set; }

    /// <summary>Series size, for <see cref="KlingAIImageResultType.Series"/>.</summary>
    public KlingAISeriesAmount? SeriesAmount { get; set; }

    /// <summary>Multi-image reference elements. Reference images and elements together must not exceed 10.</summary>
    public IReadOnlyList<KlingAIElement>? Elements { get; set; }

    /// <summary>Custom reference ids, by index of the input files, for citing images as <c>@id</c> in the prompt.</summary>
    public IReadOnlyList<string>? FileIds { get; set; }

    /// <summary>Whether to generate watermarked results simultaneously.</summary>
    public bool? WatermarkEnabled { get; set; }

    /// <summary>User-defined external task id.</summary>
    public string? ExternalTaskId { get; set; }

    /// <summary>Callback URL for asynchronous task status notifications.</summary>
    public string? CallbackUrl { get; set; }

    /// <summary>Polling interval in milliseconds. Must be positive.</summary>
    public double? PollIntervalMs { get; set; }

    /// <summary>Maximum time in milliseconds to wait for image generation. Must be positive.</summary>
    public double? PollTimeoutMs { get; set; }

    internal string? ResolutionWire => Resolution is { } value ? s_resolutions[(int)value] : null;

    internal string? AspectRatioWire =>
        AspectRatio is { } value ? s_aspectRatios[(int)value] : null;

    internal string? ResultTypeWire => ResultType is { } value ? s_resultTypes[(int)value] : null;

    /// <summary>
    /// Validates the options and builds the <c>klingai</c> provider options entry. Options that are not set are omitted.
    /// </summary>
    /// <exception cref="InvalidArgumentException">An option has a value that Kling AI does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (ResolutionWire is { } resolution)
        {
            json["resolution"] = resolution;
        }

        if (AspectRatioWire is { } aspectRatio)
        {
            json["aspectRatio"] = aspectRatio;
        }

        if (ResultTypeWire is { } resultType)
        {
            json["resultType"] = resultType;
        }

        if (SeriesAmount is { } seriesAmount)
        {
            json["seriesAmount"] = seriesAmount.ToNode();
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

        if (FileIds is not null)
        {
            json["fileIds"] = new JsonArray([
                .. FileIds.Select(id => (JsonNode?)JsonValue.Create(id)),
            ]);
        }

        if (WatermarkEnabled is { } watermarkEnabled)
        {
            json["watermarkEnabled"] = watermarkEnabled;
        }

        if (ExternalTaskId is not null)
        {
            json["externalTaskId"] = ExternalTaskId;
        }

        if (CallbackUrl is not null)
        {
            json["callbackUrl"] = CallbackUrl;
        }

        if (PollIntervalMs is { } pollIntervalMs)
        {
            json["pollIntervalMs"] = pollIntervalMs;
        }

        if (PollTimeoutMs is { } pollTimeoutMs)
        {
            json["pollTimeoutMs"] = pollTimeoutMs;
        }

        var result = new Dictionary<string, JsonElement>
        {
            [KlingAIProvider.ProviderId] = JsonSerializer.SerializeToElement(json),
        };

        // The read path is the one validator of the option shape, so the options that are built here are the ones the model reads.
        Read(JsonSerializer.SerializeToElement(result));
        return result;
    }

    /// <summary>
    /// Reads and validates the <c>klingai</c> object of the provider options. Returns null when there is none.
    /// Maps to <c>parseProviderOptions</c> with <c>klingaiImageModelOptionsSchema</c>.
    /// </summary>
    internal static KlingAIImageModelOptions? Read(JsonElement? providerOptions)
    {
        if (
            providerOptions is not { ValueKind: JsonValueKind.Object } bag
            || !bag.TryGetProperty(KlingAIProvider.ProviderId, out var klingai)
            || klingai.ValueKind == JsonValueKind.Null
        )
        {
            return null;
        }

        if (klingai.ValueKind != JsonValueKind.Object)
        {
            throw Invalid("klingai", "expected an object.");
        }

        KlingAISeriesAmount? seriesAmount = null;
        if (Get(klingai, "seriesAmount") is { } series)
        {
            if (
                !(
                    series.ValueKind == JsonValueKind.String && series.GetStringValue() == "auto"
                    || series.ValueKind == JsonValueKind.Number
                        && series.TryGetInt32(out var amount)
                        && amount is >= 2 and <= 10
                )
            )
            {
                throw Invalid("seriesAmount", "expected an integer from 2 to 10 or 'auto'.");
            }

            seriesAmount =
                series.ValueKind == JsonValueKind.String
                    ? KlingAISeriesAmount.Auto
                    : KlingAISeriesAmount.Of(series.GetInt32());
        }

        List<KlingAIElement>? elements = null;
        if (Get(klingai, "elements") is { } elementArray)
        {
            if (elementArray.ValueKind != JsonValueKind.Array)
            {
                throw Invalid("elements", "has the wrong type.");
            }

            elements = [];
            foreach (var item in elementArray.EnumerateArray())
            {
                elements.Add(
                    new KlingAIElement
                    {
                        ElementId = RequiredString(item, "elementId", "elements"),
                        Id = RequiredString(item, "id", "elements"),
                    }
                );
            }
        }

        List<string>? fileIds = null;
        if (Get(klingai, "fileIds") is { } idArray)
        {
            if (idArray.ValueKind != JsonValueKind.Array)
            {
                throw Invalid("fileIds", "has the wrong type.");
            }

            fileIds = [];
            foreach (var item in idArray.EnumerateArray())
            {
                fileIds.Add(
                    item.ValueKind == JsonValueKind.String
                        ? item.GetStringValue()!
                        : throw Invalid("fileIds", "each item must be a string.")
                );
            }
        }

        return new KlingAIImageModelOptions
        {
            Resolution = EnumValue(klingai, "resolution", s_resolutions) is { } resolution
                ? (KlingAIImageResolution)Array.IndexOf(s_resolutions, resolution)
                : null,
            AspectRatio = EnumValue(klingai, "aspectRatio", s_aspectRatios) is { } aspectRatio
                ? (KlingAIImageAspectRatio)Array.IndexOf(s_aspectRatios, aspectRatio)
                : null,
            ResultType = EnumValue(klingai, "resultType", s_resultTypes) is { } resultType
                ? (KlingAIImageResultType)Array.IndexOf(s_resultTypes, resultType)
                : null,
            SeriesAmount = seriesAmount,
            Elements = elements,
            FileIds = fileIds,
            WatermarkEnabled = Get(klingai, "watermarkEnabled") is { } watermark
                ? watermark.ValueKind is JsonValueKind.True or JsonValueKind.False
                    ? watermark.GetBoolean()
                    : throw Invalid("watermarkEnabled", "has the wrong type.")
                : null,
            ExternalTaskId = StringValue(klingai, "externalTaskId"),
            CallbackUrl = StringValue(klingai, "callbackUrl"),
            PollIntervalMs = PositiveNumber(klingai, "pollIntervalMs"),
            PollTimeoutMs = PositiveNumber(klingai, "pollTimeoutMs"),
        };
    }

    private static JsonElement? Get(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null
            ? value
            : null;

    private static string? StringValue(JsonElement element, string name) =>
        Get(element, name) is { } value
            ? value.ValueKind == JsonValueKind.String
                ? value.GetStringValue()
                : throw Invalid(name, "has the wrong type.")
            : null;

    private static string? EnumValue(JsonElement element, string name, params string[] allowed)
    {
        var value = StringValue(element, name);
        return value == null || allowed.Contains(value)
            ? value
            : throw Invalid(name, "expected one of " + string.Join(", ", allowed) + ".");
    }

    private static double? PositiveNumber(JsonElement element, string name)
    {
        if (Get(element, name) is not { } value)
        {
            return null;
        }

        return value.ValueKind == JsonValueKind.Number && value.GetDouble() > 0
            ? value.GetDouble()
            : throw Invalid(name, "expected a positive number.");
    }

    private static string RequiredString(JsonElement item, string name, string option) =>
        item.ValueKind == JsonValueKind.Object
        && item.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()!
            : throw Invalid(option, name + " must be a string.");

    private static InvalidArgumentException Invalid(string name, string message) =>
        new(
            "providerOptions." + name,
            null,
            string.Format(
                CultureInfo.InvariantCulture,
                "Invalid KlingAI provider options: {0}",
                message
            )
        );
}
