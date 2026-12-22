// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.OpenAI;

/// <summary>
/// OpenAI decision options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>OpenAIDecisionModelOptions</c>.
/// </summary>
public sealed class OpenAIDecisionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>An opaque end-user identifier for safety monitoring, up to 128 characters.</summary>
    public string? SafetyIdentifier { get; set; }

    /// <summary>The key of the prompt cache.</summary>
    public string? PromptCacheKey { get; set; }

    /// <summary>Builds the provider options entry. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentException"><see cref="SafetyIdentifier"/> is too long.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (SafetyIdentifier is { Length: > 128 })
        {
            throw new InvalidArgumentException(
                "providerOptions",
                "safetyIdentifier",
                "safetyIdentifier must be at most 128 characters."
            );
        }

        ProviderOptionsJson.Set(json, "safetyIdentifier", SafetyIdentifier);
        ProviderOptionsJson.Set(json, "promptCacheKey", PromptCacheKey);

        return ProviderOptionsJson.Wrap("openai", json);
    }
}
