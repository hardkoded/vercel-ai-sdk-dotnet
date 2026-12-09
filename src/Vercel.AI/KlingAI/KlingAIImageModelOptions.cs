// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using Vercel.AI.Operations;

namespace Vercel.AI.KlingAI;

/// <summary>A reference element of an image request. Maps to an item of <c>elements</c>.</summary>
internal sealed class KlingAIImageElement
{
    public string ElementId { get; init; } = string.Empty;

    public string Id { get; init; } = string.Empty;
}

/// <summary>
/// The <c>klingai</c> provider options of an image call. Maps to <c>KlingAIImageModelOptions</c> and
/// <c>klingaiImageModelOptionsSchema</c> in <c>klingai-image-model-options.ts</c>.
/// </summary>
internal sealed class KlingAIImageModelOptions
{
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

    /// <summary>Output image resolution tier: <c>2k</c>, <c>4k</c> or <c>8k</c>.</summary>
    public string? Resolution { get; private init; }

    /// <summary>Aspect ratio. Overrides the top-level aspect ratio and additionally supports <c>auto</c>.</summary>
    public string? AspectRatio { get; private init; }

    /// <summary><c>single</c> or <c>series</c>.</summary>
    public string? ResultType { get; private init; }

    /// <summary>Series size: an integer from 2 to 10 or <c>auto</c>. Kept as the JSON value.</summary>
    public JsonElement? SeriesAmount { get; private init; }

    /// <summary>Multi-image reference elements.</summary>
    public IReadOnlyList<KlingAIImageElement>? Elements { get; private init; }

    /// <summary>Custom reference ids, by index of the input files.</summary>
    public IReadOnlyList<string>? FileIds { get; private init; }

    /// <summary>Whether to generate watermarked results simultaneously.</summary>
    public bool? WatermarkEnabled { get; private init; }

    /// <summary>User-defined external task id.</summary>
    public string? ExternalTaskId { get; private init; }

    /// <summary>Callback URL for asynchronous task status notifications.</summary>
    public string? CallbackUrl { get; private init; }

    /// <summary>Polling interval in milliseconds.</summary>
    public double? PollIntervalMs { get; private init; }

    /// <summary>Maximum time in milliseconds to wait for image generation.</summary>
    public double? PollTimeoutMs { get; private init; }

    /// <summary>
    /// Reads and validates the <c>klingai</c> object of the provider options. Returns null when there is none.
    /// Maps to <c>parseProviderOptions</c> with <c>klingaiImageModelOptionsSchema</c>.
    /// </summary>
    public static KlingAIImageModelOptions? Read(JsonElement? providerOptions)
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

        JsonElement? seriesAmount = null;
        if (Get(klingai, "seriesAmount") is { } series)
        {
            if (
                !(
                    series.ValueKind == JsonValueKind.String && series.GetString() == "auto"
                    || series.ValueKind == JsonValueKind.Number
                        && series.TryGetInt32(out var amount)
                        && amount is >= 2 and <= 10
                )
            )
            {
                throw Invalid("seriesAmount", "expected an integer from 2 to 10 or 'auto'.");
            }

            seriesAmount = series.Clone();
        }

        List<KlingAIImageElement>? elements = null;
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
                    new KlingAIImageElement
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
                        ? item.GetString()!
                        : throw Invalid("fileIds", "each item must be a string.")
                );
            }
        }

        return new KlingAIImageModelOptions
        {
            Resolution = EnumValue(klingai, "resolution", "2k", "4k", "8k"),
            AspectRatio = EnumValue(klingai, "aspectRatio", s_aspectRatios),
            ResultType = EnumValue(klingai, "resultType", "single", "series"),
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
                ? value.GetString()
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
            ? value.GetString()!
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
