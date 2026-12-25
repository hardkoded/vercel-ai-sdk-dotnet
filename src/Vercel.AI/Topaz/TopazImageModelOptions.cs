// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Topaz;

/// <summary>
/// Provider options for Topaz generative image models (Wonder 3.5). The documented request schema fields are sent in
/// snake_case (<c>output_width</c>, <c>output_format</c>, ...); model-specific settings are sent in camelCase, matching
/// the Topaz model reference. Assign it to <c>ProviderOptions</c> as it is.
/// </summary>
public sealed class TopazImageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Returns the options under <c>topaz</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (EnhancementStrength is { } enhancementStrengthValue)
        {
            json["enhancementStrength"] = enhancementStrengthValue;
        }

        if (Grain is { } grainValue)
        {
            json["grain"] = grainValue;
        }

        if (GrainDensity is { } grainDensityValue)
        {
            json["grainDensity"] = grainDensityValue;
        }

        if (GrainModel is { } grainModelValue)
        {
            json["grainModel"] = grainModelValue;
        }

        if (GrainSize is { } grainSizeValue)
        {
            json["grainSize"] = grainSizeValue;
        }

        if (GrainStrength is { } grainStrengthValue)
        {
            json["grainStrength"] = grainStrengthValue;
        }

        if (InputWidth is { } inputWidthValue)
        {
            json["inputWidth"] = inputWidthValue;
        }

        if (InputHeight is { } inputHeightValue)
        {
            json["inputHeight"] = inputHeightValue;
        }

        if (OutputWidth is { } outputWidthValue)
        {
            json["outputWidth"] = outputWidthValue;
        }

        if (OutputHeight is { } outputHeightValue)
        {
            json["outputHeight"] = outputHeightValue;
        }

        if (OutputFormat is { } outputFormatValue)
        {
            json["outputFormat"] = outputFormatValue;
        }

        if (CropToFill is { } cropToFillValue)
        {
            json["cropToFill"] = cropToFillValue;
        }

        if (WebhookUrl is { } webhookUrlValue)
        {
            json["webhookUrl"] = webhookUrlValue;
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

    /// <summary>How aggressively the model enhances the image. Defaults to <c>high</c>.</summary>
    public string? EnhancementStrength { get; set; }

    /// <summary>Whether to add grain to the output. Defaults to <c>false</c>.</summary>
    public bool? Grain { get; set; }

    /// <summary>Grain intensity, 0.0 to 1.0. Defaults to 0.5.</summary>
    public double? GrainDensity { get; set; }

    /// <summary>Grain model. Defaults to <c>silver</c>.</summary>
    public string? GrainModel { get; set; }

    /// <summary>Grain particle size, 1 to 5. Defaults to 1.</summary>
    public double? GrainSize { get; set; }

    /// <summary>Grain effect strength, 0.0 to 1.0. Defaults to 0.5.</summary>
    public double? GrainStrength { get; set; }

    /// <summary>Width of the input image in pixels. Topaz infers this from the upload when omitted.</summary>
    public int? InputWidth { get; set; }

    /// <summary>Height of the input image in pixels. Topaz infers this from the upload when omitted.</summary>
    public int? InputHeight { get; set; }

    /// <summary>Width of the output image in pixels, 1 to 32000. Takes precedence over the width derived from the <c>size</c> call option.</summary>
    public int? OutputWidth { get; set; }

    /// <summary>Height of the output image in pixels, 1 to 32000. Takes precedence over the height derived from the <c>size</c> call option.</summary>
    public int? OutputHeight { get; set; }

    /// <summary>Output image format. Defaults to the Topaz API default.</summary>
    public string? OutputFormat { get; set; }

    /// <summary>Whether to crop the output to fill the requested dimensions. Defaults to <c>false</c>.</summary>
    public bool? CropToFill { get; set; }

    /// <summary>URL to receive job-status webhooks.</summary>
    public string? WebhookUrl { get; set; }

    /// <summary>How often to poll the Topaz status endpoint, in milliseconds. Defaults to 2000.</summary>
    public int? PollIntervalMillis { get; set; }

    /// <summary>How long to wait for the job to finish before failing, in milliseconds. Defaults to 600000 (10 minutes).</summary>
    public int? PollTimeoutMillis { get; set; }

    /// <summary>
    /// Parses the <c>topaz</c> provider options. Unknown keys are tolerated and dropped, and a null value counts as unset.
    /// </summary>
    internal static TopazImageModelOptions Parse(JsonElement? providerOptions)
    {
        var result = new TopazImageModelOptions();
        if (
            providerOptions is not { ValueKind: JsonValueKind.Object } bag
            || !bag.TryGetProperty("topaz", out var options)
            || options.ValueKind != JsonValueKind.Object
        )
        {
            return result;
        }

        result.EnhancementStrength = EnumOption(
            options,
            "enhancementStrength",
            "low",
            "medium",
            "high"
        );
        result.Grain = BooleanOption(options, "grain");
        result.GrainDensity = NumberOption(options, "grainDensity", 0, 1);
        result.GrainModel = EnumOption(options, "grainModel", "silver", "gaussian", "grey");
        result.GrainSize = NumberOption(options, "grainSize", 1, 5);
        result.GrainStrength = NumberOption(options, "grainStrength", 0, 1);
        result.InputWidth = PositiveIntOption(options, "inputWidth");
        result.InputHeight = PositiveIntOption(options, "inputHeight");
        result.OutputWidth = IntOption(options, "outputWidth", 1, 32000);
        result.OutputHeight = IntOption(options, "outputHeight", 1, 32000);
        result.OutputFormat = EnumOption(
            options,
            "outputFormat",
            "jpeg",
            "jpg",
            "png",
            "tiff",
            "tif"
        );
        result.CropToFill = BooleanOption(options, "cropToFill");
        result.WebhookUrl = StringOption(options, "webhookUrl");
        result.PollIntervalMillis = PositiveIntOption(options, "pollIntervalMillis");
        result.PollTimeoutMillis = PositiveIntOption(options, "pollTimeoutMillis");
        return result;
    }

    private static string? StringOption(JsonElement options, string name)
    {
        if (!TryGet(options, name, out var value))
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.String)
        {
            throw Invalid(name);
        }

        return value.GetStringValue();
    }

    private static string? EnumOption(JsonElement options, string name, params string[] allowed)
    {
        var value = StringOption(options, name);
        if (value != null && Array.IndexOf(allowed, value) < 0)
        {
            throw Invalid(name);
        }

        return value;
    }

    private static bool? BooleanOption(JsonElement options, string name)
    {
        if (!TryGet(options, name, out var value))
        {
            return null;
        }

        if (value.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
        {
            throw Invalid(name);
        }

        return value.GetBoolean();
    }

    private static double? NumberOption(JsonElement options, string name, double min, double max)
    {
        if (!TryGet(options, name, out var value))
        {
            return null;
        }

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

    private static int? PositiveIntOption(JsonElement options, string name)
    {
        return IntOption(options, name, 1, int.MaxValue);
    }

    private static int? IntOption(JsonElement options, string name, int min, int max)
    {
        if (!TryGet(options, name, out var value))
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.Number)
        {
            throw Invalid(name);
        }

        var number = value.GetDouble();
        if (
            number < min
            || number > max
            || Math.Floor(number) != number
            || double.IsNaN(number)
            || double.IsInfinity(number)
        )
        {
            throw Invalid(name);
        }

        return (int)number;
    }

    private static bool TryGet(JsonElement options, string name, out JsonElement value)
    {
        if (options.TryGetProperty(name, out value) && value.ValueKind != JsonValueKind.Null)
        {
            return true;
        }

        value = default;
        return false;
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
