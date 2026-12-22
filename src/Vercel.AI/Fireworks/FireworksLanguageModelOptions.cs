// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Fireworks;

/// <summary>Serving path.</summary>
public enum FireworksServiceTier
{
    /// <summary><c>priority</c>.</summary>
    Priority,
}

/// <summary>Whether the model thinks.</summary>
public enum FireworksThinkingType
{
    /// <summary><c>enabled</c>.</summary>
    Enabled,

    /// <summary><c>disabled</c>.</summary>
    Disabled,
}

/// <summary>How earlier reasoning is kept.</summary>
public enum FireworksReasoningHistory
{
    /// <summary><c>disabled</c>.</summary>
    Disabled,

    /// <summary><c>interleaved</c>.</summary>
    Interleaved,

    /// <summary><c>preserved</c>.</summary>
    Preserved,
}

/// <summary>Thinking settings of a Fireworks language model.</summary>
public sealed class FireworksThinkingOptions
{
    /// <summary>Whether the model thinks.</summary>
    public FireworksThinkingType? Type { get; set; }

    /// <summary>Token budget of the thinking, at least 1024.</summary>
    public int? BudgetTokens { get; set; }
}

/// <summary>
/// Fireworks language model options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>FireworksLanguageModelOptions</c>.
/// </summary>
public sealed class FireworksLanguageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Routes requests with a shared prompt prefix to the same prompt cache.</summary>
    public string? PromptCacheKey { get; set; }

    /// <summary>Serving path.</summary>
    public FireworksServiceTier? ServiceTier { get; set; }

    /// <summary>Thinking settings.</summary>
    public FireworksThinkingOptions? Thinking { get; set; }

    /// <summary>How earlier reasoning is kept.</summary>
    public FireworksReasoningHistory? ReasoningHistory { get; set; }

    /// <summary>Returns the options under <c>fireworks</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (PromptCacheKey is { } promptCacheKeyValue)
        {
            json["promptCacheKey"] = promptCacheKeyValue;
        }

        if (ServiceTier is { } serviceTierValue)
        {
            json["serviceTier"] = ProviderOptionsJson.Lower(serviceTierValue);
        }

        if (Thinking is { } thinkingValue)
        {
            json["thinking"] = ThinkingJson(thinkingValue);
        }

        if (ReasoningHistory is { } reasoningHistoryValue)
        {
            json["reasoningHistory"] = ProviderOptionsJson.Lower(reasoningHistoryValue);
        }

        return ProviderOptionsJson.Wrap("fireworks", json);
    }

    private static JsonObject ThinkingJson(FireworksThinkingOptions thinking)
    {
        var json = new JsonObject();
        if (thinking.Type is { } type)
        {
            json["type"] = ProviderOptionsJson.Lower(type);
        }

        if (thinking.BudgetTokens is { } budgetTokens)
        {
            json["budgetTokens"] = budgetTokens;
        }

        return json;
    }
}
