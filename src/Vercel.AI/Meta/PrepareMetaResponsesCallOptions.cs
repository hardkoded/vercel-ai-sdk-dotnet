// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Meta;

/// <summary>The call options and warnings that <see cref="PrepareMetaResponsesCallOptions.Prepare"/> returns.</summary>
internal sealed class PreparedMetaResponsesCallOptions
{
    internal PreparedMetaResponsesCallOptions(
        LanguageModelCallOptions options,
        IReadOnlyList<CallWarning> warnings
    )
    {
        Options = options;
        Warnings = warnings;
    }

    /// <summary>Maps to <c>options</c>.</summary>
    public LanguageModelCallOptions Options { get; }

    /// <summary>Maps to <c>warnings</c>.</summary>
    public IReadOnlyList<CallWarning> Warnings { get; }
}

/// <summary>
/// Adapts call options to the parts of Meta's Responses API that differ from the OpenAI Responses API, before they
/// reach the OpenAI Responses model. Maps to <c>prepareMetaResponsesCallOptions</c> in
/// <c>prepare-meta-responses-call-options.ts</c>.
/// </summary>
internal static class PrepareMetaResponsesCallOptions
{
    /// <summary>
    /// Fixed header of the encrypted reasoning that Meta models return. It identifies Meta reasoning that was recorded
    /// under <c>providerOptions.openai</c>, which is where it lived while Meta was used through the OpenAI provider.
    /// </summary>
    private const string MetaEncryptedReasoningPrefix = "Q-PaDg";

    /// <summary>Maps to <c>prepareMetaResponsesCallOptions</c>.</summary>
    public static PreparedMetaResponsesCallOptions Prepare(
        string modelId,
        LanguageModelCallOptions options
    )
    {
        var warnings = new List<CallWarning>();
        var providerOptions = options.ProviderOptions;

        // The OpenAI Responses model reads the request options from `meta` and falls back to `openai`, so the
        // defaults go into the one it will read.
        var namespaceName =
            !HasOptions(providerOptions, "meta") && HasOptions(providerOptions, "openai")
                ? "openai"
                : "meta";
        var requestOptions = new JsonObject();
        if (
            providerOptions != null
            && providerOptions.TryGetValue(namespaceName, out var current)
            && current.ValueKind == JsonValueKind.Object
        )
        {
            foreach (var property in current.EnumerateObject())
            {
                requestOptions[property.Name] = property.Value.ToNode();
            }
        }

        var reasoning = options.Reasoning;

        // Meta models are reasoning models, which the OpenAI Responses model cannot tell from their IDs. Without this
        // it would drop the reasoning options.
        if (requestOptions["forceReasoning"] == null)
        {
            requestOptions["forceReasoning"] = true;
        }

        if (IsTrue(requestOptions["forceReasoning"]))
        {
            if (IsString(requestOptions["reasoningEffort"], "none"))
            {
                // Meta rejects `none`. Omitting the effort would use the model default of `high` or `max`, so
                // `minimal` is the closest that Meta accepts.
                requestOptions["reasoningEffort"] = "minimal";
                warnings.Add(
                    new CallWarning(
                        "compatibility",
                        "reasoningEffort",
                        "reasoningEffort \"none\" is not supported by Meta models. mapped to effort \"minimal\"."
                    )
                );
            }
            else if (requestOptions["reasoningEffort"] == null)
            {
                var modelWarnings = new List<ModelWarning>();
                var efforts = MetaModelCatalog
                    .GetMetaLanguageModelEntry(modelId)
                    .Capabilities.Reasoning.Efforts!;
                reasoning = ReasoningMap.MapReasoningToProviderEffort(
                    reasoning,
                    efforts.ToDictionary(effort => effort, effort => effort),
                    modelWarnings
                ) ?? reasoning;
                foreach (var warning in modelWarnings)
                {
                    if (ReasoningMap.ToCallWarning(warning) is { } callWarning)
                    {
                        warnings.Add(callWarning);
                    }
                }
            }

            // Meta returns reasoning text only as a summary, and only on request.
            if (!requestOptions.ContainsKey("reasoningSummary"))
            {
                requestOptions["reasoningSummary"] = "detailed";
            }
        }

        // Meta recommends replaying encrypted reasoning without storing responses. Server-managed history needs stored
        // responses, so it keeps Meta's default.
        if (!requestOptions.ContainsKey("store") && requestOptions["previousResponseId"] == null)
        {
            requestOptions["store"] = false;
        }

        var prompt = options.Prompt.Select(PrepareMessage).ToList();

        // With stored responses, the OpenAI Responses model refers to earlier assistant text and reasoning by item ID.
        // Meta accepts item references but does not resolve them, so their content would be lost without notice.
        if (
            IsTrue(requestOptions["store"])
            && requestOptions["previousResponseId"] == null
            && prompt.Any(HasStoredAssistantItems)
        )
        {
            warnings.Add(
                new CallWarning(
                    "other",
                    "store: true sends earlier assistant text and reasoning as item references, which the Meta API does not resolve, so the model does not see them. "
                        + "Leave store at its default of false, or continue from the stored response with previousResponseId."
                )
            );
        }

        var prepared = options.Copy();
        prepared.Reasoning = reasoning;
        prepared.Prompt = prompt;
        var merged = Copy(providerOptions);
        merged[namespaceName] = JsonSerializer.SerializeToElement(requestOptions);
        prepared.ProviderOptions = merged;

        return new PreparedMetaResponsesCallOptions(prepared, warnings);
    }

    private static ModelMessage PrepareMessage(ModelMessage message)
    {
        if (message is not AssistantModelMessage assistant)
        {
            return message;
        }

        var parts = assistant.Parts;
        var lastToolCallIndex = -1;
        for (var index = parts.Count - 1; index >= 0; index--)
        {
            if (parts[index].Type == "tool-call")
            {
                lastToolCallIndex = index;
                break;
            }
        }

        var metaReasoningItemIds = GetMetaReasoningItemIds(parts);

        var changed = false;
        var content = new List<AssistantContentPart>(parts.Count);
        for (var index = 0; index < parts.Count; index++)
        {
            var part = parts[index];
            if (part is AssistantReasoningPart reasoning)
            {
                var adopted = AdoptOpenAIReasoningState(
                    reasoning.ProviderOptions,
                    metaReasoningItemIds
                );
                if (adopted != null)
                {
                    changed = true;
                    content.Add(new AssistantReasoningPart(reasoning.Text, adopted));
                    continue;
                }
            }
            else if (
                part is AssistantTextPart text
                && Option(text.ProviderOptions, "meta", "phase") == null
            )
            {
                var phase = GetOpenAIPhase(text.ProviderOptions)
                    // Meta reads assistant text without a phase as a final answer, and a model can end its turn after
                    // one line of narration when its earlier narration looks final. Meta's own models mark text before
                    // a tool call as commentary.
                    ?? (index < lastToolCallIndex ? "commentary" : null);

                if (phase != null)
                {
                    changed = true;
                    var providerOptions = Copy(text.ProviderOptions);
                    var meta = new JsonObject();
                    if (
                        providerOptions.TryGetValue("meta", out var existing)
                        && existing.ValueKind == JsonValueKind.Object
                    )
                    {
                        foreach (var property in existing.EnumerateObject())
                        {
                            meta[property.Name] = property.Value.ToNode();
                        }
                    }

                    meta["phase"] = phase;
                    providerOptions["meta"] = JsonSerializer.SerializeToElement(meta);
                    content.Add(new AssistantTextPart(text.Text, providerOptions));
                    continue;
                }
            }

            content.Add(part);
        }

        return changed ? assistant.CopyWithParts(content, true) : message;
    }

    private static bool HasStoredAssistantItems(ModelMessage message) =>
        message is AssistantModelMessage assistant
        && assistant.Parts.Any(part =>
            part is AssistantTextPart or AssistantReasoningPart
            && Option(part.ProviderOptions, "meta", "itemId") is { ValueKind: JsonValueKind.String }
        );

    /// <summary>
    /// Returns the phase that was recorded under <c>providerOptions.openai</c>, which is where it lived while Meta was
    /// used through the OpenAI provider. Options under <c>meta</c> take its place as a whole.
    /// </summary>
    private static string? GetOpenAIPhase(IReadOnlyDictionary<string, JsonElement>? providerOptions)
    {
        var phase = Option(providerOptions, "openai", "phase");

        return
            !HasOptions(providerOptions, "meta")
            && phase is { ValueKind: JsonValueKind.String } value
            && value.GetStringValue() is "commentary" or "final_answer"
            ? value.GetStringValue()
            : null;
    }

    private static bool IsMetaEncryptedReasoning(JsonElement? value) =>
        value is { ValueKind: JsonValueKind.String } text
        && text.GetStringValue()!
            .StartsWith(MetaEncryptedReasoningPrefix, StringComparison.Ordinal);

    /// <summary>
    /// Returns the IDs of the reasoning items under <c>providerOptions.openai</c> that Meta encrypted. A streamed
    /// reasoning item with several summary parts has one reasoning part per summary, and only the last one carries the
    /// encrypted content.
    /// </summary>
    private static HashSet<string> GetMetaReasoningItemIds(
        IReadOnlyList<AssistantContentPart> parts
    )
    {
        var itemIds = new HashSet<string>(StringComparer.Ordinal);

        foreach (var part in parts)
        {
            if (
                part is AssistantReasoningPart
                && !HasOptions(part.ProviderOptions, "meta")
                && Option(part.ProviderOptions, "openai", "itemId")
                    is { ValueKind: JsonValueKind.String } itemId
                && IsMetaEncryptedReasoning(
                    Option(part.ProviderOptions, "openai", "reasoningEncryptedContent")
                )
            )
            {
                itemIds.Add(itemId.GetStringValue()!);
            }
        }

        return itemIds;
    }

    /// <summary>
    /// Moves Meta reasoning that was recorded under <c>providerOptions.openai</c> to <c>providerOptions.meta</c>, so
    /// that existing conversations keep their reasoning. Reasoning from other providers is left as is and is not sent
    /// to Meta.
    /// </summary>
    private static Dictionary<string, JsonElement>? AdoptOpenAIReasoningState(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        HashSet<string> metaReasoningItemIds
    )
    {
        if (HasOptions(providerOptions, "meta"))
        {
            return null;
        }

        var encryptedContent = Option(providerOptions, "openai", "reasoningEncryptedContent");
        var itemId = Option(providerOptions, "openai", "itemId")
            is { ValueKind: JsonValueKind.String } id
            ? id.GetStringValue()
            : null;

        if (IsMetaEncryptedReasoning(encryptedContent))
        {
            var meta = new JsonObject
            {
                ["reasoningEncryptedContent"] = encryptedContent!.Value.GetStringValue(),
            };
            if (itemId != null)
            {
                meta["itemId"] = itemId;
            }

            var adopted = Copy(providerOptions);
            adopted["meta"] = JsonSerializer.SerializeToElement(meta);
            return adopted;
        }

        // an earlier summary part of a reasoning item that Meta encrypted:
        if (
            encryptedContent is null or { ValueKind: JsonValueKind.Null }
            && itemId != null
            && metaReasoningItemIds.Contains(itemId)
        )
        {
            var adopted = Copy(providerOptions);
            adopted["meta"] = JsonSerializer.SerializeToElement(
                new JsonObject { ["itemId"] = itemId }
            );
            return adopted;
        }

        return null;
    }

    private static Dictionary<string, JsonElement> Copy(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var copy = new Dictionary<string, JsonElement>();
        if (providerOptions != null)
        {
            foreach (var pair in providerOptions)
            {
                copy[pair.Key] = pair.Value;
            }
        }

        return copy;
    }

    private static bool HasOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        string name
    ) =>
        providerOptions != null
        && providerOptions.TryGetValue(name, out var value)
        && value.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined);

    private static JsonElement? Option(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        string name,
        string property
    ) =>
        providerOptions != null
        && providerOptions.TryGetValue(name, out var value)
        && value.ValueKind == JsonValueKind.Object
        && value.TryGetProperty(property, out var inner)
        && inner.ValueKind != JsonValueKind.Null
            ? inner
            : null;

    private static bool IsTrue(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<bool>(out var flag) && flag;

    private static bool IsString(JsonNode? node, string expected) =>
        node is JsonValue value && value.TryGetValue<string>(out var text) && text == expected;
}
