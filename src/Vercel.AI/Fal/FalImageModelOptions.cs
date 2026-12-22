// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Fal;

/// <summary>Output image format.</summary>
public enum FalImageOutputFormat
{
    /// <summary><c>jpeg</c>.</summary>
    Jpeg,

    /// <summary><c>png</c>.</summary>
    Png,
}

/// <summary>Acceleration level.</summary>
public enum FalAcceleration
{
    /// <summary><c>none</c>.</summary>
    None,

    /// <summary><c>regular</c>.</summary>
    Regular,

    /// <summary><c>high</c>.</summary>
    High,
}

/// <summary>
/// fal image options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>FalImageModelOptions</c>.
/// </summary>
public sealed class FalImageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Deprecated upstream: use the images of the prompt.</summary>
    public string? ImageUrl { get; set; }

    /// <summary>Deprecated upstream: use the mask of the prompt.</summary>
    public string? MaskUrl { get; set; }

    /// <summary>Guidance scale, 1 to 20.</summary>
    public double? GuidanceScale { get; set; }

    /// <summary>Number of inference steps, 1 to 50.</summary>
    public int? NumInferenceSteps { get; set; }

    /// <summary>Turns the safety checker on.</summary>
    public bool? EnableSafetyChecker { get; set; }

    /// <summary>Output image format.</summary>
    public FalImageOutputFormat? OutputFormat { get; set; }

    /// <summary>Uses sync mode.</summary>
    public bool? SyncMode { get; set; }

    /// <summary>Strength of an image-to-image transformation.</summary>
    public double? Strength { get; set; }

    /// <summary>Acceleration level.</summary>
    public FalAcceleration? Acceleration { get; set; }

    /// <summary>Safety tolerance, 1 to 6.</summary>
    public int? SafetyTolerance { get; set; }

    /// <summary>Sends all input images as <c>image_urls</c>.</summary>
    public bool? UseMultipleImages { get; set; }

    /// <summary>Options this class does not model, sent as they are. A typed property wins over the same key.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Returns the options under <c>fal</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        if (ImageUrl is { } imageUrlValue)
        {
            json["imageUrl"] = imageUrlValue;
        }

        if (MaskUrl is { } maskUrlValue)
        {
            json["maskUrl"] = maskUrlValue;
        }

        if (GuidanceScale is { } guidanceScaleValue)
        {
            json["guidanceScale"] = guidanceScaleValue;
        }

        if (NumInferenceSteps is { } numInferenceStepsValue)
        {
            json["numInferenceSteps"] = numInferenceStepsValue;
        }

        if (EnableSafetyChecker is { } enableSafetyCheckerValue)
        {
            json["enableSafetyChecker"] = enableSafetyCheckerValue;
        }

        if (OutputFormat is { } outputFormatValue)
        {
            json["outputFormat"] = ProviderOptionsJson.Lower(outputFormatValue);
        }

        if (SyncMode is { } syncModeValue)
        {
            json["syncMode"] = syncModeValue;
        }

        if (Strength is { } strengthValue)
        {
            json["strength"] = strengthValue;
        }

        if (Acceleration is { } accelerationValue)
        {
            json["acceleration"] = ProviderOptionsJson.Lower(accelerationValue);
        }

        if (SafetyTolerance is { } safetyToleranceValue)
        {
            json["safetyTolerance"] = safetyToleranceValue;
        }

        if (UseMultipleImages is { } useMultipleImagesValue)
        {
            json["useMultipleImages"] = useMultipleImagesValue;
        }

        return ProviderOptionsJson.Wrap(FalProvider.ProviderId, json);
    }
}
