// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenResponses;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Meta;

/// <summary>
/// Open Responses extension for Meta's built-in <c>web_search</c> tool. Maps to <c>meta-web-search-extension.ts</c>.
/// </summary>
internal static class MetaWebSearchExtension
{
    private const string Id = "meta.web_search";
    private const string ToolName = "web_search";
    private const string StartedKey = "meta.web_search.startedItemIds";

    /// <summary>Maps to <c>metaWebSearchExtension</c>.</summary>
    public static OpenResponsesExtension Instance { get; } =
        new()
        {
            Id = Id,
            AllowBareTypes = true,
            BareToolType = "web_search",
            BareItemTypes = ["web_search_call"],
            BareEventTypes =
            [
                "response.web_search_call.in_progress",
                "response.web_search_call.searching",
                "response.web_search_call.completed",
            ],
            EncodeTool = EncodeTool,
            DecodeItem = DecodeItem,
            DecodeEvent = DecodeEvent,
            EncodeInputItem = EncodeInputItem,
        };

    /// <summary>Maps to <c>isMetaWebSearchToolResult</c>.</summary>
    public static bool IsMetaWebSearchToolResult(AssistantToolResultPart part) =>
        part.ToolName == ToolName
        || (JsonOutput(part) is { } value && EncodeWebSearchAction(value) != null);

    /// <summary>Maps to <c>encodeMetaWebSearchCallItem</c>.</summary>
    public static JsonObject EncodeMetaWebSearchCallItem(AssistantToolResultPart part)
    {
        var item = new JsonObject
        {
            ["type"] = "web_search_call",
            ["id"] = part.ToolCallId,
            ["status"] = "completed",
        };
        if (JsonOutput(part) is { } value && EncodeWebSearchAction(value) is { } action)
        {
            item["action"] = action;
        }

        return item;
    }

    private static JsonObject? JsonOutput(AssistantToolResultPart part)
    {
        if (part.Output.OutputType != "json")
        {
            return null;
        }

#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
        using var document = JsonStrings.ParseDocument(part.Output.OutputJson);
#pragma warning restore RS0030
        return document.RootElement.ToNode() as JsonObject;
    }

    private static string? Text(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

    // Reads a wire action into the `action` and `sources` of the tool result.
    private static JsonObject DecodeWebSearchAction(JsonNode? rawAction)
    {
        var result = new JsonObject();
        if (rawAction is not JsonObject raw || Text(raw["type"]) is not { } type)
        {
            return result;
        }

        var action = type switch
        {
            "search" => SearchAction(raw),
            "open_page" => PageAction(raw, "openPage", "url"),
            "find_in_page" => PageAction(raw, "findInPage", "url", "pattern"),
            _ => null,
        };
        if (action != null)
        {
            result["action"] = action;
        }

        if (raw["sources"] is JsonArray sources)
        {
            result["sources"] = sources.DeepClone();
        }

        return result;
    }

    private static JsonObject? EncodeWebSearchAction(JsonObject value)
    {
        if (value["action"] is not JsonObject raw || Text(raw["type"]) is not { } type)
        {
            return null;
        }

        var action = type switch
        {
            "search" => SearchAction(raw),
            "openPage" => PageAction(raw, "open_page", "url"),
            "findInPage" => PageAction(raw, "find_in_page", "url", "pattern"),
            _ => null,
        };
        if (action != null && value["sources"] is JsonArray sources)
        {
            action["sources"] = sources.DeepClone();
        }

        return action;
    }

    private static JsonObject SearchAction(JsonObject raw)
    {
        var action = new JsonObject { ["type"] = "search" };
        if (Text(raw["query"]) is { } query)
        {
            action["query"] = query;
        }

        if (raw["queries"] is JsonArray queries)
        {
            action["queries"] = queries.DeepClone();
        }

        return action;
    }

    // Copies the named members that are present, including null ones.
    private static JsonObject PageAction(JsonObject raw, string type, params string[] names)
    {
        var action = new JsonObject { ["type"] = type };
        foreach (var name in names)
        {
            if (raw.ContainsKey(name))
            {
                action[name] = raw[name]?.DeepClone();
            }
        }

        return action;
    }

    // Returns null for arguments outside `metaWebSearchArgsSchema`. Unknown keys are dropped, as a Zod object does.
    private static JsonObject? EncodeTool(OpenResponsesToolContext context)
    {
        var args = context.Args;
        if (args.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        var encoded = new JsonObject();
        if (args.TryGetProperty("searchContextSize", out var size))
        {
            if (
                size.ValueKind != JsonValueKind.String
                || size.GetStringValue() is not ("low" or "medium" or "high")
            )
            {
                return null;
            }

            encoded["search_context_size"] = size.GetStringValue();
        }

        if (args.TryGetProperty("userLocation", out var location))
        {
            if (
                location.ValueKind != JsonValueKind.Object
                || !location.TryGetProperty("type", out var type)
                || type.ValueKind != JsonValueKind.String
                || type.GetStringValue() != "approximate"
            )
            {
                return null;
            }

            var userLocation = new JsonObject { ["type"] = "approximate" };
            foreach (var name in (string[])["country", "city", "region", "timezone"])
            {
                if (!location.TryGetProperty(name, out var value))
                {
                    continue;
                }

                if (value.ValueKind != JsonValueKind.String)
                {
                    return null;
                }

                userLocation[name] = value.GetStringValue();
            }

            encoded["user_location"] = userLocation;
        }

        return encoded;
    }

    private static List<GeneratedContent> DecodeItem(OpenResponsesDecodeItemContext context)
    {
        var id = Text(context.Item["id"])!;
        var toolName = context.ToolName ?? ToolName;
        var generateId = context.GenerateId ?? IdGenerator.Generate;
        var result = DecodeWebSearchAction(context.Item["action"]);

        var parts = new List<GeneratedContent>
        {
            new GeneratedToolCall(id, toolName, "{}") { ProviderExecuted = true },
            new GeneratedToolResult(id, toolName, result.StringifyJson()),
        };

        if (result["sources"] is JsonArray sources)
        {
            foreach (var source in sources)
            {
                if (
                    source is JsonObject entry
                    && Text(entry["type"]) == "url"
                    && Text(entry["url"]) is { } url
                )
                {
                    parts.Add(new GeneratedSource(generateId(), url, null));
                }
            }
        }

        return parts;
    }

    private static List<LanguageModelStreamPart> DecodeEvent(
        OpenResponsesDecodeEventContext context
    )
    {
        if (Text(context.Event["item_id"]) is not { } itemId)
        {
            return [];
        }

        if (
            !context.State.TryGetValue(StartedKey, out var state)
            || state is not HashSet<string> started
        )
        {
            started = new HashSet<string>(StringComparer.Ordinal);
            context.State[StartedKey] = started;
        }

        if (!started.Add(itemId))
        {
            return [];
        }

        return
        [
            new ToolInputStartStreamPart(
                itemId,
                context.ToolName ?? ToolName,
                providerExecuted: true
            ),
            new ToolInputEndStreamPart(itemId),
        ];
    }

    private static IReadOnlyList<JsonObject> EncodeInputItem(
        OpenResponsesEncodeInputItemContext context
    ) =>
        // Paired manual history contains a `tool-call` followed by a `tool-result`. Skip the `tool-call` and emit the
        // combined `web_search_call` item from `tool-result`.
        context.Part
            is AssistantToolResultPart result
            ? [EncodeMetaWebSearchCallItem(result)]
            : [];
}
