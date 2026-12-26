// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Cohere;

/// <summary>Safety instruction inserted into the prompt. Maps to the <c>safetyMode</c> enum.</summary>
public enum CohereSafetyMode
{
    /// <summary><c>CONTEXTUAL</c>.</summary>
    Contextual,

    /// <summary><c>STRICT</c>.</summary>
    Strict,

    /// <summary><c>OFF</c>.</summary>
    Off,
}

/// <summary>Citation mode. Maps to the <c>citationOptions.mode</c> enum.</summary>
public enum CohereCitationMode
{
    /// <summary><c>ENABLED</c>.</summary>
    Enabled,

    /// <summary><c>DISABLED</c>.</summary>
    Disabled,

    /// <summary><c>FAST</c>.</summary>
    Fast,

    /// <summary><c>ACCURATE</c>.</summary>
    Accurate,

    /// <summary><c>OFF</c>.</summary>
    Off,
}

/// <summary>
/// Cohere chat options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>CohereLanguageModelChatOptions</c> of
/// <c>cohere-chat-options.ts</c>.
/// </summary>
public sealed class CohereLanguageModelChatOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Safety instruction that is inserted into the prompt.</summary>
    public CohereSafetyMode? SafetyMode { get; set; }

    /// <summary>The citation mode.</summary>
    public CohereCitationMode? CitationMode { get; set; }

    /// <summary>Whether tool calls follow their schemas strictly.</summary>
    public bool? StrictTools { get; set; }

    /// <summary>Whether the response includes token log probabilities.</summary>
    public bool? Logprobs { get; set; }

    /// <summary>Request priority. Lower values are handled first.</summary>
    public int? Priority { get; set; }

    /// <summary>Validates the options and returns them under <c>cohere</c>. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentException">An option has a value Cohere does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        if (Priority is < 0 or > 999)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                "priority",
                "priority must be between 0 and 999."
            );
        }

        var json = new JsonObject();
        if (SafetyMode is { } safetyMode)
        {
            json["safetyMode"] = safetyMode.ToString().ToUpperInvariant();
        }

        if (CitationMode is { } citationMode)
        {
            json["citationOptions"] = new JsonObject
            {
                ["mode"] = citationMode.ToString().ToUpperInvariant(),
            };
        }

        if (StrictTools is { } strictTools)
        {
            json["strictTools"] = strictTools;
        }

        if (Logprobs is { } logprobs)
        {
            json["logprobs"] = logprobs;
        }

        if (Priority is { } priority)
        {
            json["priority"] = priority;
        }

        return new Dictionary<string, JsonElement>
        {
            [CohereProvider.ProviderName] = JsonStrings.SerializeToElement(json),
        };
    }
}
