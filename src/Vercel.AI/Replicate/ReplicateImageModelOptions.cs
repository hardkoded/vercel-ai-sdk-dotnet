// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Replicate;

/// <summary>Output image format.</summary>
public enum ReplicateImageOutputFormat
{
    /// <summary><c>png</c>.</summary>
    Png,

    /// <summary><c>jpg</c>.</summary>
    Jpg,

    /// <summary><c>webp</c>.</summary>
    Webp,
}

/// <summary>
/// Replicate image options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>ReplicateImageModelOptions</c>.
/// </summary>
public sealed class ReplicateImageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Maximum wait of the sync mode in seconds.</summary>
    public int? MaxWaitTimeInSeconds { get; set; }

    /// <summary>Polling interval in milliseconds. Defaults to 500.</summary>
    public int? PollIntervalMillis { get; set; }

    /// <summary>Maximum number of polling attempts. Defaults to 240.</summary>
    public int? MaxPollAttempts { get; set; }

    /// <summary>Classifier-free guidance scale.</summary>
    public double? GuidanceScale { get; set; }

    /// <summary>Number of denoising steps.</summary>
    public double? NumInferenceSteps { get; set; }

    /// <summary>What to avoid in the image.</summary>
    public string? NegativePrompt { get; set; }

    /// <summary>Output image format.</summary>
    public ReplicateImageOutputFormat? OutputFormat { get; set; }

    /// <summary>Quality of <c>jpg</c> and <c>webp</c> output, 1 to 100.</summary>
    public double? OutputQuality { get; set; }

    /// <summary>Strength of an image-to-image transformation, 0 to 1.</summary>
    public double? Strength { get; set; }

    /// <summary>Options this class does not model, sent as they are. A typed property wins over the same key.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Returns the options under <c>replicate</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        if (MaxWaitTimeInSeconds is { } maxWaitTimeInSecondsValue)
        {
            json["maxWaitTimeInSeconds"] = maxWaitTimeInSecondsValue;
        }

        if (PollIntervalMillis is { } pollIntervalMillisValue)
        {
            json["pollIntervalMillis"] = pollIntervalMillisValue;
        }

        if (MaxPollAttempts is { } maxPollAttemptsValue)
        {
            json["maxPollAttempts"] = maxPollAttemptsValue;
        }

        if (GuidanceScale is { } guidanceScaleValue)
        {
            json["guidance_scale"] = guidanceScaleValue;
        }

        if (NumInferenceSteps is { } numInferenceStepsValue)
        {
            json["num_inference_steps"] = numInferenceStepsValue;
        }

        if (NegativePrompt is { } negativePromptValue)
        {
            json["negative_prompt"] = negativePromptValue;
        }

        if (OutputFormat is { } outputFormatValue)
        {
            json["output_format"] = ProviderOptionsJson.Lower(outputFormatValue);
        }

        if (OutputQuality is { } outputQualityValue)
        {
            json["output_quality"] = outputQualityValue;
        }

        if (Strength is { } strengthValue)
        {
            json["strength"] = strengthValue;
        }

        return ProviderOptionsJson.Wrap(ReplicateProvider.ProviderId, json);
    }
}
