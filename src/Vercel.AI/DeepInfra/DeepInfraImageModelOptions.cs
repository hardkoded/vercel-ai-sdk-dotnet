// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.DeepInfra;

/// <summary>Response format of an image.</summary>
public enum DeepInfraImageResponseFormat
{
    /// <summary><c>b64_json</c>.</summary>
    B64Json,
}

/// <summary>
/// DeepInfra image options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>DeepInfraImageModelOptions</c>.
/// </summary>
public sealed class DeepInfraImageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>What to avoid in the image.</summary>
    public string? NegativePrompt { get; set; }

    /// <summary>Number of denoising steps.</summary>
    public double? NumInferenceSteps { get; set; }

    /// <summary>Classifier-free guidance scale.</summary>
    public double? GuidanceScale { get; set; }

    /// <summary>Guidance of the model.</summary>
    public double? Guidance { get; set; }

    /// <summary>Response format.</summary>
    public DeepInfraImageResponseFormat? ResponseFormat { get; set; }

    /// <summary>Quality of the image.</summary>
    public string? Quality { get; set; }

    /// <summary>Style of the image.</summary>
    public string? Style { get; set; }

    /// <summary>End-user identifier.</summary>
    public string? User { get; set; }

    /// <summary>Options this class does not model, sent as they are. A typed property wins over the same key.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>
    /// Rejects a known option of the wrong type. Other keys pass through, and each known one may be null.
    /// Maps to <c>deepInfraImageModelOptionsSchema</c>.
    /// </summary>
    internal static void DeepInfraImageModelOptionsSchema(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        if (
            providerOptions is null
            || !providerOptions.TryGetValue("deepinfra", out var options)
            || options.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined
        )
        {
            return;
        }

        if (options.ValueKind != JsonValueKind.Object)
        {
            throw Invalid(options);
        }

        foreach (var property in options.EnumerateObject())
        {
            var value = property.Value;
            var valid =
                value.ValueKind == JsonValueKind.Null
                || property.Name switch
                {
                    "negative_prompt" or "quality" or "style" or "user" => value.ValueKind
                        == JsonValueKind.String,
                    "num_inference_steps" or "guidance_scale" or "guidance" => value.ValueKind
                        == JsonValueKind.Number,
                    "response_format" => value.ValueKind == JsonValueKind.String
                        && value.GetStringValue() == "b64_json",
                    _ => true,
                };
            if (!valid)
            {
                throw Invalid(options);
            }
        }
    }

    private static InvalidArgumentException Invalid(JsonElement options) =>
        new("providerOptions", options.GetRawText(), "invalid deepinfra provider options");

    /// <summary>Returns the options under <c>deepinfra</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        if (NegativePrompt is { } negativePromptValue)
        {
            json["negative_prompt"] = negativePromptValue;
        }

        if (NumInferenceSteps is { } numInferenceStepsValue)
        {
            json["num_inference_steps"] = numInferenceStepsValue;
        }

        if (GuidanceScale is { } guidanceScaleValue)
        {
            json["guidance_scale"] = guidanceScaleValue;
        }

        if (Guidance is { } guidanceValue)
        {
            json["guidance"] = guidanceValue;
        }

        if (ResponseFormat is { } responseFormatValue)
        {
            json["response_format"] = "b64_json";
        }

        if (Quality is { } qualityValue)
        {
            json["quality"] = qualityValue;
        }

        if (Style is { } styleValue)
        {
            json["style"] = styleValue;
        }

        if (User is { } userValue)
        {
            json["user"] = userValue;
        }

        return ProviderOptionsJson.Wrap("deepinfra", json);
    }
}
