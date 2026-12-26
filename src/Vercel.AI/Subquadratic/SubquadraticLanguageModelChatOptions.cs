// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Subquadratic;

/// <summary>Known SubQ chat model ids. Maps to <c>SubquadraticChatModelId</c>; any other string is accepted too.</summary>
public static class SubquadraticChatModelId
{
    /// <summary><c>subq-savant-1.4</c>.</summary>
    public const string Savant14 = "subq-savant-1.4";

    /// <summary><c>subq-savant-latest</c>.</summary>
    public const string SavantLatest = "subq-savant-latest";
}

/// <summary>
/// The <c>subquadratic</c> provider options of a chat call: the OpenAI-compatible chat options. Other keys under
/// <c>providerOptions.subquadratic</c> are forwarded to the request body unchanged. Maps to
/// <c>SubquadraticLanguageModelChatOptions</c> (an alias of <c>OpenAICompatibleLanguageModelChatOptions</c>).
/// </summary>
public sealed class SubquadraticLanguageModelChatOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>A unique identifier representing your end-user, which can help providers monitor and detect abuse.</summary>
    public string? User { get; set; }

    /// <summary>
    /// Reasoning effort sent as <c>reasoning_effort</c>, unchanged. SubQ accepts <c>low</c>, <c>high</c> and <c>max</c>;
    /// <c>minimal</c>, <c>medium</c> and <c>xhigh</c> run as <c>low</c>, <c>high</c> and <c>max</c>. Reasoning cannot be
    /// disabled, so <c>none</c> and null are rejected. Defaults to <c>medium</c> upstream.
    /// </summary>
    public string? ReasoningEffort { get; set; }

    /// <summary>Controls the verbosity of the generated text. Defaults to <c>medium</c>.</summary>
    public string? TextVerbosity { get; set; }

    /// <summary>
    /// Whether to use strict JSON schema validation. When true, the model uses constrained decoding to guarantee schema
    /// compliance. Only used when a schema is provided. Defaults to true upstream.
    /// </summary>
    public bool? StrictJsonSchema { get; set; }

    /// <summary>
    /// Returns the options as call provider options under <paramref name="providerOptionsName"/>
    /// (<c>subquadratic</c> by default), ready for <c>LanguageModelCallOptions.ProviderOptions</c>. Options that are not
    /// set are omitted.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(
        string providerOptionsName = SubquadraticProvider.ProviderId
    )
    {
        var json = new JsonObject();
        Set(json, "user", User);
        Set(json, "reasoningEffort", ReasoningEffort);
        Set(json, "textVerbosity", TextVerbosity);
        if (StrictJsonSchema is { } strictJsonSchema)
        {
            json["strictJsonSchema"] = strictJsonSchema;
        }

        return new Dictionary<string, JsonElement>
        {
            [providerOptionsName] = JsonStrings.SerializeToElement(json),
        };
    }

    private static void Set(JsonObject json, string name, string? value)
    {
        if (value is not null)
        {
            json[name] = value;
        }
    }
}
