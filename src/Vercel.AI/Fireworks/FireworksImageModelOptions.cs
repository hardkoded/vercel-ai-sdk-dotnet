// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Fireworks;

/// <summary>Output image format.</summary>
public enum FireworksImageOutputFormat
{
    /// <summary><c>jpeg</c>.</summary>
    Jpeg,

    /// <summary><c>png</c>.</summary>
    Png,
}

/// <summary>
/// Fireworks image options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>FireworksImageModelOptions</c>.
/// </summary>
public sealed class FireworksImageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Classifier-free guidance scale.</summary>
    public double? GuidanceScale { get; set; }

    /// <summary>Number of denoising steps.</summary>
    public int? NumInferenceSteps { get; set; }

    /// <summary>Output image format.</summary>
    public FireworksImageOutputFormat? OutputFormat { get; set; }

    /// <summary>Webhook URL of an async Kontext request.</summary>
    public string? WebhookUrl { get; set; }

    /// <summary>Secret that verifies the webhook signature.</summary>
    public string? WebhookSecret { get; set; }

    /// <summary>Lets Fireworks rewrite the prompt.</summary>
    public bool? PromptUpsampling { get; set; }

    /// <summary>Moderation tolerance, 0 to 6.</summary>
    public int? SafetyTolerance { get; set; }

    /// <summary>Guidance scale of legacy <c>image_generation</c> models.</summary>
    public double? CfgScale { get; set; }

    /// <summary>Number of steps of legacy <c>image_generation</c> models.</summary>
    public int? Steps { get; set; }

    /// <summary>Options this class does not model, sent as they are. A typed property wins over the same key.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Returns the options under <c>fireworks</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        if (GuidanceScale is { } guidanceScaleValue)
        {
            json["guidance_scale"] = guidanceScaleValue;
        }

        if (NumInferenceSteps is { } numInferenceStepsValue)
        {
            json["num_inference_steps"] = numInferenceStepsValue;
        }

        if (OutputFormat is { } outputFormatValue)
        {
            json["output_format"] = ProviderOptionsJson.Lower(outputFormatValue);
        }

        if (WebhookUrl is { } webhookUrlValue)
        {
            json["webhook_url"] = webhookUrlValue;
        }

        if (WebhookSecret is { } webhookSecretValue)
        {
            json["webhook_secret"] = webhookSecretValue;
        }

        if (PromptUpsampling is { } promptUpsamplingValue)
        {
            json["prompt_upsampling"] = promptUpsamplingValue;
        }

        if (SafetyTolerance is { } safetyToleranceValue)
        {
            json["safety_tolerance"] = safetyToleranceValue;
        }

        if (CfgScale is { } cfgScaleValue)
        {
            json["cfg_scale"] = cfgScaleValue;
        }

        if (Steps is { } stepsValue)
        {
            json["steps"] = stepsValue;
        }

        return ProviderOptionsJson.Wrap("fireworks", json);
    }
}
