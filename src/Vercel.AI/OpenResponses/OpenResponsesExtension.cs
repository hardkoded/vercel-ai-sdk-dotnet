// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenResponses;

/// <summary>Input of <see cref="OpenResponsesExtension.EncodeTool"/> and <see cref="OpenResponsesExtension.EncodeToolChoice"/>.</summary>
public sealed class OpenResponsesToolContext
{
    /// <summary>Creates the context.</summary>
    public OpenResponsesToolContext(string name, JsonElement args)
    {
        Name = name;
        Args = args;
    }

    /// <summary>Tool name.</summary>
    public string Name { get; }

    /// <summary>Provider-tool arguments, a JSON object.</summary>
    public JsonElement Args { get; }
}

/// <summary>Whether an item is decoded from a generate response or from a stream.</summary>
public enum OpenResponsesItemMode
{
    /// <summary>A <c>DoGenerateAsync</c> response.</summary>
    Generate,

    /// <summary>A <c>DoStreamAsync</c> stream.</summary>
    Stream,
}

/// <summary>Input of <see cref="OpenResponsesExtension.DecodeItem"/>.</summary>
public sealed class OpenResponsesDecodeItemContext
{
    /// <summary>Creates the context.</summary>
    public OpenResponsesDecodeItemContext(
        JsonObject item,
        OpenResponsesItemMode mode,
        string? toolName = null,
        Func<string>? generateId = null
    )
    {
        ToolName = toolName;
        GenerateId = generateId;

        Item = item;
        Mode = mode;
    }

    /// <summary>The completed item. It has a namespaced <c>type</c>, a string <c>id</c>, and a string <c>status</c>.</summary>
    public JsonObject Item { get; }

    /// <summary>Where the item came from.</summary>
    public OpenResponsesItemMode Mode { get; }

    /// <summary>The name the caller registered for the provider tool of this extension, when it is in the call's tools.</summary>
    public string? ToolName { get; }

    /// <summary>The ID generator of the model.</summary>
    public Func<string>? GenerateId { get; }
}

/// <summary>Input of <see cref="OpenResponsesExtension.EncodeInputItem"/>.</summary>
public sealed class OpenResponsesEncodeInputItemContext
{
    /// <summary>Creates the context.</summary>
    public OpenResponsesEncodeInputItemContext(AssistantContentPart part, LanguageModelTool tool)
    {
        Part = part;
        Tool = tool;
    }

    /// <summary>The history part: an <see cref="AssistantToolCallPart"/> or an <see cref="AssistantToolResultPart"/>.</summary>
    public AssistantContentPart Part { get; }

    /// <summary>The provider-defined tool the part belongs to.</summary>
    public LanguageModelTool Tool { get; }
}

/// <summary>Input of <see cref="OpenResponsesExtension.DecodeEvent"/>.</summary>
public sealed class OpenResponsesDecodeEventContext
{
    /// <summary>Creates the context.</summary>
    public OpenResponsesDecodeEventContext(
        JsonObject @event,
        IDictionary<string, object?> state,
        string? toolName = null,
        Func<string>? generateId = null
    )
    {
        ToolName = toolName;
        GenerateId = generateId;

        Event = @event;
        State = state;
    }

    /// <summary>The event. It has a namespaced <c>type</c> and a numeric <c>sequence_number</c>.</summary>
    public JsonObject Event { get; }

    /// <summary>State that lasts for one response stream.</summary>
    public IDictionary<string, object?> State { get; }

    /// <summary>The name the caller registered for the provider tool of this extension, when it is in the call's tools.</summary>
    public string? ToolName { get; }

    /// <summary>The ID generator of the model.</summary>
    public Func<string>? GenerateId { get; }
}

/// <summary>
/// One Open Responses extension. Tool, item, and event capabilities are registered independently.
/// </summary>
public sealed class OpenResponsesExtension
{
    /// <summary>Extension id in <c>implementor.extension</c> form.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Namespaced tool type. Required together with <see cref="EncodeTool"/>, unless <see cref="BareToolType"/> is used.</summary>
    public string? ToolType { get; set; }

    /// <summary>
    /// Explicitly enables non-portable bare discriminator registration for this extension. It must be true exactly when
    /// <see cref="BareToolType"/>, <see cref="BareItemTypes"/>, or <see cref="BareEventTypes"/> is set.
    /// </summary>
    public bool AllowBareTypes { get; set; }

    /// <summary>
    /// Exact non-namespaced tool type used by a documented implementation extension. Must be provided together with
    /// <see cref="EncodeTool"/> and cannot be used together with <see cref="ToolType"/>.
    /// </summary>
    public string? BareToolType { get; set; }

    /// <summary>Exact non-namespaced item types decoded by a documented implementation extension. Must be provided together with <see cref="DecodeItem"/>.</summary>
    public IReadOnlyList<string>? BareItemTypes { get; set; }

    /// <summary>Exact non-namespaced streaming event types decoded by this extension. Must be provided together with <see cref="DecodeEvent"/>.</summary>
    public IReadOnlyList<string>? BareEventTypes { get; set; }

    /// <summary>Namespaced item types. Required together with <see cref="DecodeItem"/>, unless <see cref="BareItemTypes"/> is used.</summary>
    public IReadOnlyList<string>? ItemTypes { get; set; }

    /// <summary>Namespaced event types. Required together with <see cref="DecodeEvent"/>, unless <see cref="BareEventTypes"/> is used.</summary>
    public IReadOnlyList<string>? EventTypes { get; set; }

    /// <summary>Encodes a provider tool. Return null when its arguments cannot be encoded. The model adds <see cref="ToolType"/> and omits a tool choice that selects the omitted tool. Present or absent together with <see cref="ToolType"/>.</summary>
    public Func<OpenResponsesToolContext, JsonObject?>? EncodeTool { get; set; }

    /// <summary>Encodes a specific tool choice. The model adds <see cref="ToolType"/>. The default is an object holding only <see cref="ToolType"/>. Requires a tool encoder.</summary>
    public Func<OpenResponsesToolContext, JsonObject?>? EncodeToolChoice { get; set; }

    /// <summary>Decodes a completed item into content parts. The model adds a <c>open-responses.extension-replay</c> custom part holding the original item. Present or absent together with <see cref="ItemTypes"/>.</summary>
    public Func<
        OpenResponsesDecodeItemContext,
        IReadOnlyList<GeneratedContent>?
    >? DecodeItem { get; set; }

    /// <summary>Encodes a history part when no original wire item is available. Every returned item must use one of <see cref="ItemTypes"/>. Requires an item decoder.</summary>
    public Func<
        OpenResponsesEncodeInputItemContext,
        IReadOnlyList<JsonObject>?
    >? EncodeInputItem { get; set; }

    /// <summary>Decodes a streaming event into stream parts. Present or absent together with <see cref="EventTypes"/>.</summary>
    public Func<
        OpenResponsesDecodeEventContext,
        IReadOnlyList<LanguageModelStreamPart>?
    >? DecodeEvent { get; set; }
}

/// <summary>Indexes extensions by id and by wire type.</summary>
public sealed class OpenResponsesExtensionRegistry
{
    /// <summary>Creates an empty registry.</summary>
    public OpenResponsesExtensionRegistry()
    {
        ByEventType = new Dictionary<string, OpenResponsesExtension>(StringComparer.Ordinal);
        ByExtensionId = new Dictionary<string, OpenResponsesExtension>(StringComparer.Ordinal);
        ByItemType = new Dictionary<string, OpenResponsesExtension>(StringComparer.Ordinal);
        ByProviderToolId = new Dictionary<string, OpenResponsesExtension>(StringComparer.Ordinal);
        ByToolType = new Dictionary<string, OpenResponsesExtension>(StringComparer.Ordinal);
    }

    /// <summary>Event type to the extension that decodes it.</summary>
    public IDictionary<string, OpenResponsesExtension> ByEventType { get; }

    /// <summary>Extension id to the extension.</summary>
    public IDictionary<string, OpenResponsesExtension> ByExtensionId { get; }

    /// <summary>Item type to the extension that decodes it.</summary>
    public IDictionary<string, OpenResponsesExtension> ByItemType { get; }

    /// <summary>Provider-tool id to the extension that encodes it.</summary>
    public IDictionary<string, OpenResponsesExtension> ByProviderToolId { get; }

    /// <summary>Tool type to the extension that encodes it.</summary>
    public IDictionary<string, OpenResponsesExtension> ByToolType { get; }
}

/// <summary>Builds an <see cref="OpenResponsesExtensionRegistry"/>.</summary>
public static class OpenResponsesExtensions
{
    private static readonly HashSet<string> CoreToolTypes = new HashSet<string>(
        StringComparer.Ordinal
    )
    {
        "allowed_tools",
        "function",
    };

    private static readonly HashSet<string> CoreItemTypes = new HashSet<string>(
        StringComparer.Ordinal
    )
    {
        "function_call",
        "function_call_output",
        "item_reference",
        "message",
        "reasoning",
    };

    private static readonly HashSet<string> CoreEventTypes = new HashSet<string>(
        StringComparer.Ordinal
    )
    {
        "error",
        "response.completed",
        "response.content_part.added",
        "response.content_part.done",
        "response.created",
        "response.failed",
        "response.function_call_arguments.delta",
        "response.function_call_arguments.done",
        "response.in_progress",
        "response.incomplete",
        "response.output_item.added",
        "response.output_item.done",
        "response.output_text.annotation.added",
        "response.output_text.delta",
        "response.output_text.done",
        "response.reasoning_summary_part.added",
        "response.reasoning_summary_part.done",
        "response.reasoning_summary_text.delta",
        "response.reasoning_summary_text.done",
        "response.reasoning_text.delta",
        "response.refusal.delta",
        "response.refusal.done",
    };

    /// <summary>Indexes <paramref name="extensions"/> and rejects incomplete or colliding registrations.</summary>
    public static OpenResponsesExtensionRegistry CreateRegistry(
        IReadOnlyList<OpenResponsesExtension>? extensions
    )
    {
        var registry = new OpenResponsesExtensionRegistry();
        if (extensions == null)
        {
            return registry;
        }

        foreach (var extension in extensions)
        {
            if (extension == null)
            {
                throw new ArgumentNullException(nameof(extensions));
            }

            var separator = extension.Id == null ? -1 : extension.Id.IndexOf('.');
            if (separator <= 0)
            {
                throw new InvalidOperationException(
                    "Open Responses extension ID "
                        + extension.Id
                        + " must use <implementor>.<extension> format."
                );
            }

            var ns = extension.Id!.Substring(0, separator);
            Register(registry.ByExtensionId, extension.Id, extension, "id");

            var hasBareTypes =
                extension.BareToolType != null
                || extension.BareItemTypes != null
                || extension.BareEventTypes != null;
            if (hasBareTypes != extension.AllowBareTypes)
            {
                throw new InvalidOperationException(
                    "Open Responses extension "
                        + extension.Id
                        + " must set allowBareTypes to true exactly when registering bare types."
                );
            }

            if (extension.ToolType != null && extension.BareToolType != null)
            {
                throw new InvalidOperationException(
                    "Open Responses extension "
                        + extension.Id
                        + " cannot provide toolType and bareToolType together."
                );
            }

            var toolType = GetOpenResponsesExtensionToolType(extension);
            var hasToolType = toolType != null;
            var hasToolEncoder = extension.EncodeTool != null;
            if (hasToolType != hasToolEncoder)
            {
                var typeField = extension.BareToolType != null ? "bareToolType" : "toolType";
                throw new InvalidOperationException(
                    "Open Responses extension "
                        + extension.Id
                        + " must provide "
                        + typeField
                        + " and encodeTool together."
                );
            }

            if (extension.EncodeToolChoice != null && !hasToolEncoder)
            {
                throw new InvalidOperationException(
                    "Open Responses extension "
                        + extension.Id
                        + " cannot provide encodeToolChoice without a tool type and encodeTool."
                );
            }

            if (hasToolType && hasToolEncoder)
            {
                if (extension.ToolType != null)
                {
                    AssertNamespaced(extension.Id, ns, extension.ToolType, "toolType");
                }
                else
                {
                    AssertBare(
                        CoreToolTypes,
                        extension.Id,
                        extension.BareToolType!,
                        "bareToolType"
                    );
                }

                Register(registry.ByProviderToolId, extension.Id, extension, "provider-tool id");
                Register(registry.ByToolType, toolType!, extension, "tool type");
            }

            var hasItemTypes = extension.ItemTypes != null || extension.BareItemTypes != null;
            var hasItemDecoder = extension.DecodeItem != null;
            if (hasItemTypes != hasItemDecoder)
            {
                throw new InvalidOperationException(
                    "Open Responses extension "
                        + extension.Id
                        + " must provide itemTypes or bareItemTypes together with decodeItem."
                );
            }

            if (extension.EncodeInputItem != null && !hasItemDecoder)
            {
                throw new InvalidOperationException(
                    "Open Responses extension "
                        + extension.Id
                        + " cannot provide encodeInputItem without itemTypes or bareItemTypes and decodeItem."
                );
            }

            if (hasItemTypes && hasItemDecoder)
            {
                if (GetOpenResponsesExtensionItemTypes(extension).Count == 0)
                {
                    throw new InvalidOperationException(
                        "Open Responses extension "
                            + extension.Id
                            + " must register at least one item type."
                    );
                }

                foreach (var itemType in extension.ItemTypes ?? Array.Empty<string>())
                {
                    AssertNamespaced(extension.Id, ns, itemType, "itemTypes");
                    Register(registry.ByItemType, itemType, extension, "item type");
                }

                foreach (var itemType in extension.BareItemTypes ?? Array.Empty<string>())
                {
                    AssertBare(CoreItemTypes, extension.Id, itemType, "bareItemTypes");
                    Register(registry.ByItemType, itemType, extension, "item type");
                }
            }

            var hasEventTypes = extension.EventTypes != null || extension.BareEventTypes != null;
            var hasEventDecoder = extension.DecodeEvent != null;
            if (hasEventTypes != hasEventDecoder)
            {
                throw new InvalidOperationException(
                    "Open Responses extension "
                        + extension.Id
                        + " must provide eventTypes or bareEventTypes together with decodeEvent."
                );
            }

            if (hasEventTypes && hasEventDecoder)
            {
                if (
                    (extension.EventTypes?.Count ?? 0) + (extension.BareEventTypes?.Count ?? 0)
                    == 0
                )
                {
                    throw new InvalidOperationException(
                        "Open Responses extension "
                            + extension.Id
                            + " must register at least one event type."
                    );
                }

                foreach (var eventType in extension.EventTypes ?? Array.Empty<string>())
                {
                    AssertNamespaced(extension.Id, ns, eventType, "eventTypes");
                    Register(registry.ByEventType, eventType, extension, "event type");
                }

                foreach (var eventType in extension.BareEventTypes ?? Array.Empty<string>())
                {
                    AssertBare(CoreEventTypes, extension.Id, eventType, "bareEventTypes");
                    Register(registry.ByEventType, eventType, extension, "event type");
                }
            }

            if (!hasToolEncoder && !hasItemDecoder && !hasEventDecoder)
            {
                throw new InvalidOperationException(
                    "Open Responses extension "
                        + extension.Id
                        + " must register a tool, item, or event capability."
                );
            }
        }

        return registry;
    }

    internal static IReadOnlyList<string> GetOpenResponsesExtensionItemTypes(
        OpenResponsesExtension extension
    )
    {
        return (extension.ItemTypes ?? Array.Empty<string>())
            .Concat(extension.BareItemTypes ?? Array.Empty<string>())
            .ToList();
    }

    internal static string? GetOpenResponsesExtensionToolType(OpenResponsesExtension extension)
    {
        return extension.ToolType ?? extension.BareToolType;
    }

    private static void AssertNamespaced(string extensionId, string ns, string type, string field)
    {
        var colon = type == null ? -1 : type.IndexOf(':');
        if (colon <= 0 || type!.Substring(0, colon) != ns)
        {
            throw new InvalidOperationException(
                "Open Responses extension "
                    + extensionId
                    + " has invalid "
                    + field
                    + " value "
                    + type
                    + ". Extension wire types must use the "
                    + ns
                    + ": namespace."
            );
        }
    }

    private static void AssertBare(
        HashSet<string> coreTypes,
        string extensionId,
        string type,
        string field
    )
    {
        if (string.IsNullOrEmpty(type) || type.IndexOf(':') >= 0)
        {
            throw new InvalidOperationException(
                "Open Responses extension "
                    + extensionId
                    + " has invalid "
                    + field
                    + " value "
                    + type
                    + ". Bare extension wire types must be non-empty and must not contain a colon."
            );
        }

        if (coreTypes.Contains(type))
        {
            throw new InvalidOperationException(
                "Open Responses extension "
                    + extensionId
                    + " cannot register core "
                    + field
                    + " value "
                    + type
                    + "."
            );
        }
    }

    private static void Register(
        IDictionary<string, OpenResponsesExtension> map,
        string key,
        OpenResponsesExtension extension,
        string field
    )
    {
        OpenResponsesExtension? existing;
        if (map.TryGetValue(key, out existing) && existing != null)
        {
            throw new InvalidOperationException(
                "Open Responses extension "
                    + extension.Id
                    + " cannot register "
                    + field
                    + " "
                    + key
                    + " because it is already registered by "
                    + existing.Id
                    + "."
            );
        }

        map[key] = extension;
    }
}

/// <summary>Decodes extension items and events for generate and stream.</summary>
internal static class OpenResponsesExtensionItems
{
    /// <summary>Kind of the custom part that holds an extension item for replay.</summary>
    public const string ReplayKind = "open-responses.extension-replay";

    /// <summary>
    /// Decodes a completed extension item. Returns null when no extension decodes it. Otherwise the result starts with a replay
    /// part that holds the original item, followed by the decoded parts, each tagged with the extension id and item id.
    /// </summary>
    public static List<GeneratedContent>? Decode(
        OpenResponsesExtensionRegistry registry,
        string providerOptionsName,
        JsonObject item,
        OpenResponsesItemMode mode,
        string? toolName,
        Func<string> generateId
    )
    {
        var type = (string)item["type"]!;
        if (
            !registry.ByItemType.TryGetValue(type, out var extension)
            || extension.DecodeItem == null
        )
        {
            return null;
        }

        var decoded = extension.DecodeItem(
            new OpenResponsesDecodeItemContext(item, mode, toolName, generateId)
        );
        if (decoded == null)
        {
            return null;
        }

        var result = new List<GeneratedContent>
        {
            new GeneratedCustom(
                ReplayKind,
                ProviderMetadata(
                    providerOptionsName,
                    new JsonObject
                    {
                        ["openResponsesExtension"] = new JsonObject
                        {
                            ["id"] = extension.Id,
                            ["item"] = item.DeepClone(),
                        },
                    }
                )
            ),
        };
        foreach (var part in decoded)
        {
            result.Add(WithExtensionReference(part, providerOptionsName, extension, item));
        }

        return result;
    }

    private static JsonElement ToolResultElement(string resultJson)
    {
        if (string.IsNullOrWhiteSpace(resultJson))
        {
            return JsonValues.EmptyObject();
        }

#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
        using var document = JsonStrings.ParseDocument(resultJson);
#pragma warning restore RS0030
        return document.RootElement.Clone();
    }

    /// <summary>Converts decoded extension content to a stream part.</summary>
    public static LanguageModelStreamPart ToStreamPart(GeneratedContent part)
    {
        switch (part)
        {
            case GeneratedToolCall call:
                return new ToolCallStreamPart(
                    call.ToolCallId,
                    call.ToolName,
                    call.ArgumentsJson,
                    call.ProviderMetadata
                )
                {
                    ProviderExecuted = call.ProviderExecuted,
                    Dynamic = call.Dynamic,
                };
            case GeneratedToolResult toolResult:
                return new ToolResultStreamPart(
                    toolResult.ToolCallId,
                    toolResult.ToolName,
                    ToolResultElement(toolResult.ResultJson)
                )
                {
                    IsError = toolResult.IsError,
                    ProviderMetadata = toolResult.ProviderMetadata,
                };
            case GeneratedSource source:
                return new SourceStreamPart(
                    source.Id,
                    source.Url,
                    source.Title,
                    source.ProviderMetadata
                );
            case GeneratedDocumentSource documentSource:
                return new DocumentSourceStreamPart(
                    documentSource.Id,
                    documentSource.MediaType,
                    documentSource.Title,
                    documentSource.Filename,
                    documentSource.ProviderMetadata
                );
            case GeneratedCustom custom:
                return new CustomStreamPart(custom.Kind, custom.ProviderMetadata);
            case GeneratedReasoning reasoning:
                return new ReasoningDeltaStreamPart(string.Empty, reasoning.Text);
            case GeneratedText text:
                return new TextDeltaStreamPart(string.Empty, text.Text, text.ProviderMetadata);
            default:
                throw new InvalidOperationException(
                    "Open Responses extension content of type " + part.Type + " cannot be streamed."
                );
        }
    }

    private static GeneratedContent WithExtensionReference(
        GeneratedContent part,
        string providerOptionsName,
        OpenResponsesExtension extension,
        JsonObject item
    )
    {
        JsonElement? existing;
        switch (part)
        {
            case GeneratedText text:
                existing = text.ProviderMetadata;
                break;
            case GeneratedReasoning reasoning:
                existing = reasoning.ProviderMetadata;
                break;
            case GeneratedToolCall call:
                existing = call.ProviderMetadata;
                break;
            case GeneratedToolResult toolResult:
                existing = toolResult.ProviderMetadata;
                break;
            case GeneratedSource source:
                existing = source.ProviderMetadata;
                break;
            case GeneratedDocumentSource documentSource:
                existing = documentSource.ProviderMetadata;
                break;
            case GeneratedCustom custom:
                existing = custom.ProviderMetadata;
                break;
            default:
                return part;
        }

        var metadata = existing is { ValueKind: JsonValueKind.Object } element
            ? element.ToNode()!.AsObject()
            : new JsonObject();
        var inner = metadata[providerOptionsName] as JsonObject ?? new JsonObject();
        inner["openResponsesExtension"] = new JsonObject
        {
            ["id"] = extension.Id,
            ["itemId"] = (string)item["id"]!,
        };
        metadata[providerOptionsName] = inner;
        var merged = JsonStrings.SerializeToElement(metadata);

        switch (part)
        {
            case GeneratedText text:
                return new GeneratedText(text.Text, text.Citations, merged);
            case GeneratedReasoning reasoning:
                return new GeneratedReasoning(reasoning.Text, merged);
            case GeneratedToolCall call:
                return new GeneratedToolCall(
                    call.ToolCallId,
                    call.ToolName,
                    call.ArgumentsJson,
                    merged
                )
                {
                    ProviderExecuted = call.ProviderExecuted,
                    Dynamic = call.Dynamic,
                };
            case GeneratedToolResult toolResult:
                return new GeneratedToolResult(
                    toolResult.ToolCallId,
                    toolResult.ToolName,
                    toolResult.ResultJson,
                    toolResult.IsError
                )
                {
                    ProviderMetadata = merged,
                };
            case GeneratedSource source:
                return new GeneratedSource(source.Id, source.Url, source.Title, merged);
            case GeneratedDocumentSource documentSource:
                return new GeneratedDocumentSource(
                    documentSource.Id,
                    documentSource.MediaType,
                    documentSource.Title,
                    documentSource.Filename,
                    merged
                );
            default:
                return new GeneratedCustom(((GeneratedCustom)part).Kind, merged);
        }
    }

    private static JsonElement ProviderMetadata(string providerOptionsName, JsonObject inner)
    {
        return JsonStrings.SerializeToElement(new JsonObject { [providerOptionsName] = inner });
    }
}
