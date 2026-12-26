// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Meta;

/// <summary>
/// Options for Meta language models on the Responses API, set under <c>providerOptions.meta</c>. Meta's Responses API
/// follows the OpenAI Responses API, so these are the OpenAI Responses options that the Meta Model API documents. Maps
/// to <c>MetaLanguageModelResponsesOptions</c>.
/// </summary>
public sealed class MetaLanguageModelResponsesOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// Additional output to include in the response. <c>reasoning.encrypted_content</c> returns the encrypted reasoning
    /// of stored responses (<c>store: true</c>). Requests with <c>store: false</c> include it automatically. Meta
    /// rejects it together with <see cref="PreviousResponseId"/>.
    /// </summary>
    public IReadOnlyList<string>? Include { get; set; }

    /// <summary>Developer-level instructions for the request.</summary>
    public string? Instructions { get; set; }

    /// <summary>Maximum number of built-in tool calls.</summary>
    public int? MaxToolCalls { get; set; }

    /// <summary>Metadata to store with the response.</summary>
    public IReadOnlyDictionary<string, string>? Metadata { get; set; }

    /// <summary>Allow multiple tool calls in a single turn.</summary>
    public bool? ParallelToolCalls { get; set; }

    /// <summary>Previous response ID to continue from.</summary>
    public string? PreviousResponseId { get; set; }

    /// <summary>Groups similar requests to improve cache hit rates.</summary>
    public string? PromptCacheKey { get; set; }

    /// <summary>Prompt cache retention policy: <c>in_memory</c> or <c>24h</c>.</summary>
    public string? PromptCacheRetention { get; set; }

    /// <summary>Reasoning effort. Reasoning cannot be disabled; <c>none</c> is sent as <c>minimal</c>.</summary>
    public string? ReasoningEffort { get; set; }

    /// <summary>Reasoning summary level. Defaults to <c>detailed</c>.</summary>
    public string? ReasoningSummary { get; set; }

    /// <summary>Stable end-user identifier for abuse detection.</summary>
    public string? SafetyIdentifier { get; set; }

    /// <summary>Store the response for later retrieval. Defaults to <c>false</c>.</summary>
    public bool? Store { get; set; }

    /// <summary>Use strict JSON schema validation.</summary>
    public bool? StrictJsonSchema { get; set; }

    /// <summary>Role used for system messages: <c>system</c>, <c>developer</c> or <c>remove</c>.</summary>
    public string? SystemMessageMode { get; set; }

    /// <summary>Returns the options as call provider options under <c>meta</c>, ready for <c>LanguageModelCallOptions.ProviderOptions</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (Include != null)
        {
            json["include"] = new JsonArray(Include.Select(value => (JsonNode?)value).ToArray());
        }

        Set(json, "instructions", Instructions);
        Set(json, "maxToolCalls", MaxToolCalls);
        if (Metadata != null)
        {
            var metadata = new JsonObject();
            foreach (var pair in Metadata)
            {
                metadata[pair.Key] = pair.Value;
            }

            json["metadata"] = metadata;
        }

        Set(json, "parallelToolCalls", ParallelToolCalls);
        Set(json, "previousResponseId", PreviousResponseId);
        Set(json, "promptCacheKey", PromptCacheKey);
        Set(json, "promptCacheRetention", PromptCacheRetention);
        Set(json, "reasoningEffort", ReasoningEffort);
        Set(json, "reasoningSummary", ReasoningSummary);
        Set(json, "safetyIdentifier", SafetyIdentifier);
        Set(json, "store", Store);
        Set(json, "strictJsonSchema", StrictJsonSchema);
        Set(json, "systemMessageMode", SystemMessageMode);

        return new Dictionary<string, JsonElement>
        {
            [MetaProvider.ProviderId] = JsonStrings.SerializeToElement(json),
        };
    }

    private static void Set<T>(JsonObject json, string name, T? value)
        where T : struct
    {
        if (value.HasValue)
        {
            json[name] = JsonValue.Create(value.Value);
        }
    }

    private static void Set(JsonObject json, string name, string? value)
    {
        if (value != null)
        {
            json[name] = value;
        }
    }
}
