// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.TogetherAI;

/// <summary>
/// Together AI image options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>TogetherAIImageModelOptions</c> of
/// <c>togetherai-image-model-options.ts</c>.
/// </summary>
public sealed class TogetherAIImageModelOptions : SharedProviderOptions
{
    /// <summary>Other keys, sent as they are. A typed property wins over a key of the same name.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries =>
        ProviderOptionsJson.Wrap(TogetherAIProvider.ProviderId, ToJson());

    /// <summary>Number of generation steps.</summary>
    public double? Steps { get; set; }

    /// <summary>Guidance scale.</summary>
    public double? Guidance { get; set; }

    /// <summary>What to avoid. Maps to <c>negative_prompt</c>.</summary>
    public string? NegativePrompt { get; set; }

    /// <summary>Disables the safety checker. Maps to <c>disable_safety_checker</c>.</summary>
    public bool? DisableSafetyChecker { get; set; }

    private JsonObject ToJson()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        if (Steps is { } stepsValue)
        {
            json["steps"] = ProviderOptionsJson.Number(stepsValue);
        }

        if (Guidance is { } guidanceValue)
        {
            json["guidance"] = ProviderOptionsJson.Number(guidanceValue);
        }

        if (NegativePrompt is { } negativePromptValue)
        {
            json["negative_prompt"] = negativePromptValue;
        }

        if (DisableSafetyChecker is { } disableSafetyCheckerValue)
        {
            json["disable_safety_checker"] = disableSafetyCheckerValue;
        }

        return json;
    }
}
