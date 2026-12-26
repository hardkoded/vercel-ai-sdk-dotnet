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
/// Adapts call options to the parts of Meta's Responses API that differ from the Open Responses defaults, before
/// they reach the Open Responses model. Maps to <c>prepareMetaResponsesCallOptions</c> in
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

        // Normalize the `providerOptions.openai` fallback into `providerOptions.meta`, so callers that move from the
        // OpenAI provider keep working.
        var source = HasOptions(providerOptions, "meta") ? "meta" : "openai";
        var requestOptions = new JsonObject();
        if (
            providerOptions != null
            && providerOptions.TryGetValue(source, out var current)
            && current.ValueKind == JsonValueKind.Object
        )
        {
            foreach (var property in current.EnumerateObject())
            {
                // `null` means omitted, except for `reasoningSummary`, where it disables summaries.
                if (
                    property.Value.ValueKind != JsonValueKind.Null
                    || property.Name == "reasoningSummary"
                )
                {
                    requestOptions[property.Name] = property.Value.ToNode();
                }
            }
        }

        var reasoning = options.Reasoning;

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
            var mappedEffort = ReasoningMap.MapReasoningToProviderEffort(
                reasoning,
                efforts.ToDictionary(effort => effort, effort => effort),
                modelWarnings
            );
            foreach (var warning in modelWarnings)
            {
                if (ReasoningMap.ToCallWarning(warning) is { } callWarning)
                {
                    warnings.Add(callWarning);
                }
            }

            if (mappedEffort != null)
            {
                requestOptions["reasoningEffort"] = mappedEffort;
                reasoning = null;
            }
        }

        // Meta returns reasoning text only as a summary, and only on request.
        if (!requestOptions.ContainsKey("reasoningSummary"))
        {
            requestOptions["reasoningSummary"] = "detailed";
        }

        // Default system messages to `developer` role items in `input`.
        if (!requestOptions.ContainsKey("systemMessageMode"))
        {
            requestOptions["systemMessageMode"] = "developer";
        }

        // Meta recommends replaying encrypted reasoning without storing responses. Server-managed history needs stored
        // responses, so it keeps Meta's default.
        if (!requestOptions.ContainsKey("store") && requestOptions["previousResponseId"] == null)
        {
            requestOptions["store"] = false;
        }

        // Request encrypted reasoning when `store: false`, unless continuing from `previousResponseId`, which Meta
        // rejects in combination.
        if (IsFalse(requestOptions["store"]) && requestOptions["previousResponseId"] == null)
        {
            var include = requestOptions["include"] is JsonArray existing
                ? existing
                    .Where(item => item is JsonValue value && value.TryGetValue<string>(out _))
                    .Select(item => item!.GetValue<string>())
                    .ToList()
                : [];
            const string encrypted = "reasoning.encrypted_content";
            if (!include.Contains(encrypted))
            {
                include.Add(encrypted);
                requestOptions["include"] = new JsonArray(
                    include.Select(item => (JsonNode?)item).ToArray()
                );
            }
        }

        var prompt = options.Prompt.Select(message => PrepareMessage(message, warnings)).ToList();

        var prepared = options.Copy();
        prepared.Reasoning = reasoning;
        prepared.Prompt = prompt;
        var merged = Copy(providerOptions);
        merged["meta"] = JsonStrings.SerializeToElement(requestOptions);
        prepared.ProviderOptions = merged;

        return new PreparedMetaResponsesCallOptions(prepared, warnings);
    }

    private static ModelMessage PrepareMessage(ModelMessage message, List<CallWarning> warnings)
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

        // Web search history saved before the move to Open Responses has provider-executed `tool-call` /
        // `tool-result` pairs (under `web_search` or a caller alias) without an `openResponsesExtension` replay
        // carrier. Attach the carrier so they replay as `web_search_call` items even when `tools` is omitted.
        var legacyWebSearchResultIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var part in parts)
        {
            if (
                part is AssistantToolResultPart result
                && !HasReplayCarrier(result)
                && MetaWebSearchExtension.IsMetaWebSearchToolResult(result)
            )
            {
                legacyWebSearchResultIds.Add(result.ToolCallId);
            }
        }

        var changed = false;
        var content = new List<AssistantContentPart>(parts.Count);
        for (var index = 0; index < parts.Count; index++)
        {
            var part = parts[index];

            if (
                part is AssistantToolCallPart call
                && call.ToolCall.ProviderExecuted == true
                && !HasReplayCarrier(call)
                && legacyWebSearchResultIds.Contains(call.ToolCall.ToolCallId)
            )
            {
                changed = true;
                content.Add(AddReplayCarrier(call, call.ToolCall.ToolCallId, null));
                continue;
            }

            if (
                part is AssistantToolResultPart toolResult
                && !HasReplayCarrier(toolResult)
                && legacyWebSearchResultIds.Contains(toolResult.ToolCallId)
            )
            {
                changed = true;
                content.Add(
                    AddReplayCarrier(
                        toolResult,
                        toolResult.ToolCallId,
                        MetaWebSearchExtension.EncodeMetaWebSearchCallItem(toolResult)
                    )
                );
                continue;
            }

            if (part is AssistantReasoningPart reasoning)
            {
                var prepared = PrepareReasoningPart(reasoning, metaReasoningItemIds);
                if (prepared == null)
                {
                    changed = true;
                    warnings.Add(
                        new CallWarning(
                            "other",
                            "Skipping reasoning part without Meta encrypted reasoning content."
                        )
                    );
                    continue;
                }

                changed |= !ReferenceEquals(prepared, part);
                content.Add(prepared);
                continue;
            }

            if (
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
                    var meta = MetaOptionsOf(text.ProviderOptions);
                    meta["phase"] = phase;
                    content.Add(
                        new AssistantTextPart(text.Text, WithMeta(text.ProviderOptions, meta))
                    );
                    continue;
                }
            }

            content.Add(part);
        }

        return changed ? assistant.CopyWithParts(content, true) : message;
    }

    private static bool HasReplayCarrier(AssistantContentPart part) =>
        Option(part.ProviderOptions, "meta", "openResponsesExtension") != null;

    private static AssistantContentPart AddReplayCarrier(
        AssistantContentPart part,
        string itemId,
        JsonObject? item
    )
    {
        var carrier = new JsonObject { ["id"] = "meta.web_search", ["itemId"] = itemId };
        if (item != null)
        {
            carrier["item"] = item;
        }

        var meta = MetaOptionsOf(part.ProviderOptions);
        meta["openResponsesExtension"] = carrier;
        return part.CopyWithProviderOptions(WithMeta(part.ProviderOptions, meta));
    }

    private static JsonObject MetaOptionsOf(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var meta = new JsonObject();
        if (
            providerOptions != null
            && providerOptions.TryGetValue("meta", out var existing)
            && existing.ValueKind == JsonValueKind.Object
        )
        {
            foreach (var property in existing.EnumerateObject())
            {
                meta[property.Name] = property.Value.ToNode();
            }
        }

        return meta;
    }

    private static Dictionary<string, JsonElement> WithMeta(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        JsonObject meta
    )
    {
        var copy = Copy(providerOptions);
        copy["meta"] = JsonStrings.SerializeToElement(meta);
        return copy;
    }

    // Returns null when the part carries no Meta reasoning, so it is skipped.
    private static AssistantReasoningPart? PrepareReasoningPart(
        AssistantReasoningPart part,
        HashSet<string> metaReasoningItemIds
    )
    {
        var providerOptions = HasOptions(part.ProviderOptions, "meta")
            ? part.ProviderOptions
            : AdoptOpenAIReasoningState(part.ProviderOptions, metaReasoningItemIds);

        if (!HasOptions(providerOptions, "meta"))
        {
            return null;
        }

        var hasEncrypted =
            Option(providerOptions, "meta", "reasoningEncryptedContent") is
            { ValueKind: JsonValueKind.String };
        var itemId = Option(providerOptions, "meta", "itemId")
            is { ValueKind: JsonValueKind.String } id
            ? id.GetStringValue()
            : null;
        if (!hasEncrypted && (itemId == null || !metaReasoningItemIds.Contains(itemId)))
        {
            return null;
        }

        // Meta reasoning items carry summary text and encrypted content, never raw `reasoning_text` content. Set
        // `reasoningSummary` and `reasoningContent: null` so the input does not get `reasoning_text`.
        var meta = MetaOptionsOf(providerOptions);
        var needsSummary = meta["reasoningSummary"] == null && part.Text.Length > 0;
        if (meta.ContainsKey("reasoningContent") && !needsSummary)
        {
            return ReferenceEquals(providerOptions, part.ProviderOptions)
                ? part
                : new AssistantReasoningPart(part.Text, providerOptions);
        }

        meta["reasoningContent"] = null;
        if (needsSummary)
        {
            meta["reasoningSummary"] = new JsonArray(
                new JsonObject { ["type"] = "summary_text", ["text"] = part.Text }
            );
        }

        return new AssistantReasoningPart(part.Text, WithMeta(providerOptions, meta));
    }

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
    /// Returns the IDs of the reasoning items that carry encrypted Meta reasoning, under <c>providerOptions.meta</c> or
    /// <c>providerOptions.openai</c>. A streamed reasoning item with several summary parts has one reasoning part per
    /// summary, and only the last one carries the encrypted content.
    /// </summary>
    private static HashSet<string> GetMetaReasoningItemIds(
        IReadOnlyList<AssistantContentPart> parts
    )
    {
        var itemIds = new HashSet<string>(StringComparer.Ordinal);

        foreach (var part in parts)
        {
            if (part is not AssistantReasoningPart)
            {
                continue;
            }

            if (HasOptions(part.ProviderOptions, "meta"))
            {
                if (
                    Option(part.ProviderOptions, "meta", "itemId")
                        is { ValueKind: JsonValueKind.String } metaItemId
                    && Option(part.ProviderOptions, "meta", "reasoningEncryptedContent")
                        is { ValueKind: JsonValueKind.String }
                )
                {
                    itemIds.Add(metaItemId.GetStringValue()!);
                }

                continue;
            }

            if (
                Option(part.ProviderOptions, "openai", "itemId")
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
    /// that existing conversations keep their reasoning. Reasoning from other providers is skipped.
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
            adopted["meta"] = JsonStrings.SerializeToElement(meta);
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
            adopted["meta"] = JsonStrings.SerializeToElement(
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

    private static bool IsFalse(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<bool>(out var flag) && !flag;

    private static bool IsString(JsonNode? node, string expected) =>
        node is JsonValue value && value.TryGetValue<string>(out var text) && text == expected;
}
