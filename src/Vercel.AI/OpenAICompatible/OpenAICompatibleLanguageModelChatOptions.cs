// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.OpenAICompatible;

/// <summary>
/// OpenAI-compatible chat options, sent under <c>openaiCompatible</c>. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>OpenAICompatibleLanguageModelChatOptions</c>.
/// </summary>
public sealed class OpenAICompatibleLanguageModelChatOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>An identifier of your end user, which helps the provider to detect abuse.</summary>
    public string? User { get; set; }

    /// <summary>Reasoning effort of reasoning models.</summary>
    public string? ReasoningEffort { get; set; }

    /// <summary>Sends <c>reasoningEffort: null</c>, which some providers treat differently from an omitted field.</summary>
    public bool SendNullReasoningEffort { get; set; }

    /// <summary>The verbosity of the generated text.</summary>
    public string? TextVerbosity { get; set; }

    /// <summary>Whether to use strict JSON schema validation. The default is true.</summary>
    public bool? StrictJsonSchema { get; set; }

    /// <summary>Builds the provider options entry. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        ProviderOptionsJson.Set(json, "user", User);
        if (ReasoningEffort is not null)
        {
            json["reasoningEffort"] = ReasoningEffort;
        }
        else if (SendNullReasoningEffort)
        {
            json["reasoningEffort"] = null;
        }

        ProviderOptionsJson.Set(json, "textVerbosity", TextVerbosity);
        ProviderOptionsJson.Set(json, "strictJsonSchema", StrictJsonSchema);

        return ProviderOptionsJson.Wrap("openaiCompatible", json);
    }
}
