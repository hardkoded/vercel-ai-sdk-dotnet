// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenResponses;

/// <summary>The converted prompt: input items, joined system instructions, and warnings.</summary>
internal sealed class OpenResponsesInputResult
{
    public OpenResponsesInputResult(
        JsonArray input,
        string? instructions,
        List<CallWarning> warnings
    )
    {
        Input = input;
        Instructions = instructions;
        Warnings = warnings;
    }

    /// <summary>The <c>input</c> items.</summary>
    public JsonArray Input { get; }

    /// <summary>System messages joined with newlines, or null when there are none.</summary>
    public string? Instructions { get; }

    public List<CallWarning> Warnings { get; }
}

/// <summary>Converts a prompt into Open Responses input items. Maps to <c>convertToOpenResponsesInput</c>.</summary>
internal static class OpenResponsesInput
{
    public static OpenResponsesInputResult Convert(
        IReadOnlyList<ModelMessage> prompt,
        string providerOptionsName = OpenResponsesProvider.ProviderName,
        bool strictResponseInput = false,
        OpenResponsesExtensionRegistry? extensionRegistry = null,
        IReadOnlyDictionary<string, LanguageModelTool>? providerToolsByName = null,
        string? customToolId = null,
        OpenResponsesSystemMessageMode? systemMessageMode = null,
        bool? store = null
    )
    {
        providerToolsByName ??= new Dictionary<string, LanguageModelTool>(StringComparer.Ordinal);
        var input = new JsonArray();
        var warnings = new List<CallWarning>();
        var systemMessages = new List<string>();
        var replayedExtensionItems = new HashSet<string>(StringComparer.Ordinal);

        foreach (var message in ToolModelMessage.Flatten(prompt))
        {
            switch (message)
            {
                case SystemModelMessage system:
                    switch (systemMessageMode)
                    {
                        case OpenResponsesSystemMessageMode.System:
                            input.Add(SystemItem("system", system.Content));
                            break;
                        case OpenResponsesSystemMessageMode.Developer:
                            input.Add(SystemItem("developer", system.Content));
                            break;
                        case OpenResponsesSystemMessageMode.Remove:
                            warnings.Add(
                                new CallWarning(
                                    "other",
                                    "system messages are removed for this model"
                                )
                            );
                            break;
                        default:
                            systemMessages.Add(system.Content);
                            break;
                    }

                    break;
                case UserModelMessage user:
                    input.Add(
                        new JsonObject
                        {
                            ["type"] = "message",
                            ["role"] = "user",
                            ["content"] = ConvertUser(user, providerOptionsName),
                        }
                    );
                    break;
                case AssistantModelMessage assistant:
                    ConvertAssistant(
                        assistant,
                        input,
                        warnings,
                        replayedExtensionItems,
                        providerOptionsName,
                        strictResponseInput,
                        extensionRegistry,
                        providerToolsByName,
                        customToolId
                    );
                    break;
                case ToolModelMessage tool:
                    ConvertTool(
                        tool,
                        input,
                        warnings,
                        replayedExtensionItems,
                        providerOptionsName,
                        extensionRegistry,
                        providerToolsByName,
                        customToolId
                    );
                    break;
            }
        }

        // When storage is disabled, summary-only reasoning items (without encrypted content or non-empty plaintext
        // reasoning_text content) cannot be replayed because their server-assigned IDs were not persisted.
        if (store == false && input.Any(IsUnreplayableReasoning))
        {
            warnings.Add(
                new CallWarning(
                    "other",
                    "Reasoning parts without encrypted content are not supported when store is false. Skipping reasoning parts."
                )
            );
            for (var index = input.Count - 1; index >= 0; index--)
            {
                if (IsUnreplayableReasoning(input[index]))
                {
                    input.RemoveAt(index);
                }
            }
        }

        return new OpenResponsesInputResult(
            input,
            systemMessages.Count > 0 ? string.Join("\n", systemMessages) : null,
            warnings
        );
    }

    private static JsonObject SystemItem(string role, string content) =>
        new()
        {
            ["type"] = "message",
            ["role"] = role,
            ["content"] = content,
        };

    private static bool IsUnreplayableReasoning(JsonNode? item) =>
        item is JsonObject reasoning
        && (string?)reasoning["type"] == "reasoning"
        && reasoning["encrypted_content"] == null
        && reasoning["content"] is not JsonArray { Count: > 0 };

    private static JsonArray ConvertUser(UserModelMessage user, string providerOptionsName)
    {
        var content = new JsonArray();
        foreach (var part in user.Content)
        {
            switch (part)
            {
                case TextContentPart text:
                    content.Add(new JsonObject { ["type"] = "input_text", ["text"] = text.Text });
                    break;
                case FileContentPart file:
                    content.Add(ConvertFile(file, providerOptionsName));
                    break;
            }
        }

        return content;
    }

    private static JsonObject ConvertFile(FileContentPart file, string providerOptionsName)
    {
        if (file.ProviderReference != null)
        {
            const string functionality = "file parts with provider references";
            throw new UnsupportedFunctionalityException(
                functionality,
                "'" + functionality + "' functionality not supported."
            );
        }

        if (MediaTypes.GetTopLevelMediaType(file.MediaType) == "image")
        {
            return new JsonObject
            {
                ["type"] = "input_image",
                ["image_url"] = file.Url ?? DataUrl(file),
                ["detail"] = ImageDetail(file.ProviderOptions, providerOptionsName),
            };
        }

        if (file.Url != null)
        {
            return new JsonObject { ["type"] = "input_file", ["file_url"] = file.Url };
        }

        return new JsonObject
        {
            ["type"] = "input_file",
            ["filename"] = file.FileName ?? "data",
            ["file_data"] = DataUrl(file),
        };
    }

    private static string DataUrl(FileContentPart file)
    {
        var data = file.Data ?? Array.Empty<byte>();
        return "data:"
            + MediaTypes.ResolveFullMediaType(file.MediaType, data)
            + ";base64,"
            + System.Convert.ToBase64String(data);
    }

    private static string ImageDetail(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        string providerOptionsName
    )
    {
        var detail =
            ProviderData(providerOptions, providerOptionsName) is { } data
            && data.TryGetProperty("imageDetail", out var value)
            && value.ValueKind == JsonValueKind.String
                ? value.GetStringValue()
                : null;
        return detail == "low" || detail == "high" || detail == "auto" ? detail : "auto";
    }

    private static void ConvertAssistant(
        AssistantModelMessage assistant,
        JsonArray input,
        List<CallWarning> warnings,
        HashSet<string> replayedExtensionItems,
        string providerOptionsName,
        bool strictResponseInput,
        OpenResponsesExtensionRegistry? extensionRegistry,
        IReadOnlyDictionary<string, LanguageModelTool> providerToolsByName,
        string? customToolId
    )
    {
        var content = new JsonArray();
        string? messageId = null;
        string? phase = null;

        void Flush()
        {
            if (content.Count == 0)
            {
                return;
            }

            if (strictResponseInput && messageId == null)
            {
                // Assistant text without an item id is sent as an easy input message.
                var easy = new JsonObject
                {
                    ["type"] = "message",
                    ["role"] = "assistant",
                    ["content"] = string.Concat(content.Select(part => (string?)part!["text"])),
                };
                ProviderOptionsJson.Set(easy, "phase", phase);
                input.Add(easy);
            }
            else if (strictResponseInput)
            {
                foreach (var part in content)
                {
                    part!["annotations"] ??= new JsonArray();
                    part["logprobs"] ??= new JsonArray();
                }

                var strict = new JsonObject
                {
                    ["id"] = messageId,
                    ["type"] = "message",
                    ["status"] = "completed",
                    ["role"] = "assistant",
                    ["content"] = content,
                };
                ProviderOptionsJson.Set(strict, "phase", phase);
                input.Add(strict);
            }
            else
            {
                var item = new JsonObject
                {
                    ["type"] = "message",
                    ["role"] = "assistant",
                    ["content"] = content,
                };
                if (messageId != null)
                {
                    item["id"] = messageId;
                }

                ProviderOptionsJson.Set(item, "phase", phase);
                input.Add(item);
            }

            content = new JsonArray();
            messageId = null;
            phase = null;
        }

        foreach (var part in assistant.Parts)
        {
            var providerData = ProviderData(part.ProviderOptions, providerOptionsName);
            if (GetExtensionReplay(providerData, extensionRegistry) is { } replay)
            {
                Flush();
                AddReplayItem(replay.Item, input, replayedExtensionItems);
                continue;
            }

            var toolName = part switch
            {
                AssistantToolCallPart toolCallPart => toolCallPart.ToolCall.ToolName,
                AssistantToolResultPart toolResultPart => toolResultPart.ToolName,
                _ => null,
            };
            if (
                toolName != null
                && TryEncodeProviderToolPart(
                    part,
                    toolName,
                    providerToolsByName,
                    extensionRegistry,
                    input,
                    warnings
                )
            )
            {
                Flush();
                continue;
            }

            switch (part)
            {
                case AssistantReasoningPart reasoning
                    when reasoning.Text.Length > 0 || providerData != null:
                    Flush();
                    AddReasoning(input, ReasoningItem(reasoning.Text, providerData));
                    break;
                case AssistantTextPart text:
                    var itemId = ItemId(providerData);
                    var textPhase = GetMessagePhase(Child(providerData, "phase"));
                    if (content.Count > 0 && (messageId != itemId || phase != textPhase))
                    {
                        Flush();
                    }

                    messageId = itemId;
                    phase = textPhase;
                    var outputText = new JsonObject
                    {
                        ["type"] = "output_text",
                        ["text"] = text.Text,
                    };
                    if (Annotations(Child(providerData, "annotations")) is { } annotations)
                    {
                        outputText["annotations"] = annotations;
                    }

                    content.Add(outputText);
                    break;
                case AssistantToolCallPart toolCall:
                    Flush();
                    var call = toolCall.ToolCall;
                    var isCustomCall =
                        customToolId != null
                        && providerToolsByName.TryGetValue(call.ToolName, out var callTool)
                        && callTool.ProviderToolId == customToolId;
                    var item = new JsonObject
                    {
                        ["type"] = isCustomCall ? "custom_tool_call" : "function_call",
                    };
                    if (ItemId(providerData) is { } callItemId)
                    {
                        item["id"] = callItemId;
                    }

                    item["call_id"] = call.ToolCallId;
                    item["name"] = call.ToolName;
                    item[isCustomCall ? "input" : "arguments"] = call.ArgumentsJson;
                    input.Add(item);
                    break;
            }
        }

        Flush();
    }

    /// <summary>Adds a reasoning item, or appends its content to the previous item when both have the same id.</summary>
    private static void AddReasoning(JsonArray input, JsonObject item)
    {
        if (
            item["id"] is { } id
            && input.Count > 0
            && input[input.Count - 1] is JsonObject previous
            && (string?)previous["type"] == "reasoning"
            && (string?)previous["id"] == (string?)id
        )
        {
            var addedSummary = (JsonArray)item["summary"]!;
            var previousSummary = (JsonArray)previous["summary"]!;
            if (addedSummary.Count > 0 && (item["content"] == null || previousSummary.Count == 0))
            {
                foreach (var entry in addedSummary)
                {
                    previousSummary.Add(entry!.DeepClone());
                }
            }

            if (item["content"] is JsonArray added)
            {
                var merged = previous["content"] as JsonArray ?? new JsonArray();
                foreach (var entry in added)
                {
                    merged.Add(entry!.DeepClone());
                }

                previous["content"] = merged;
            }

            if (item["encrypted_content"] is { } encryptedContent)
            {
                previous["encrypted_content"] = encryptedContent.DeepClone();
            }

            return;
        }

        input.Add(item);
    }

    private static JsonObject ReasoningItem(string text, JsonElement? providerData)
    {
        var encryptedContent = Child(providerData, "reasoningEncryptedContent")
            is { ValueKind: JsonValueKind.String } encrypted
            ? encrypted.GetStringValue()
            : null;
        var summary = TypedTexts(Child(providerData, "reasoningSummary"), "summary_text");
        if (summary == null)
        {
            summary = new JsonArray();
            if (encryptedContent != null && text.Length > 0)
            {
                summary.Add(new JsonObject { ["type"] = "summary_text", ["text"] = text });
            }
        }

        var item = new JsonObject { ["type"] = "reasoning", ["summary"] = summary };
        if (ItemId(providerData) is { } itemId)
        {
            item["id"] = itemId;
        }

        var hasReasoningContent =
            providerData is { } data && data.TryGetProperty("reasoningContent", out _);
        if (TypedTexts(Child(providerData, "reasoningContent"), "reasoning_text") is { } content)
        {
            item["content"] = content;
        }
        else if (!hasReasoningContent && encryptedContent == null && text.Length > 0)
        {
            item["content"] = new JsonArray(
                new JsonObject { ["type"] = "reasoning_text", ["text"] = text }
            );
        }

        if (encryptedContent != null)
        {
            item["encrypted_content"] = encryptedContent;
        }

        return item;
    }

    /// <summary>Copies an array whose parts all have <paramref name="type"/> and a string <c>text</c>, or returns null.</summary>
    private static JsonArray? TypedTexts(JsonElement? value, string type)
    {
        if (value is not { ValueKind: JsonValueKind.Array } array)
        {
            return null;
        }

        var parts = new JsonArray();
        foreach (var part in array.EnumerateArray())
        {
            if (
                part.ValueKind != JsonValueKind.Object
                || !part.TryGetProperty("type", out var partType)
                || partType.ValueKind != JsonValueKind.String
                || partType.GetStringValue() != type
                || !part.TryGetProperty("text", out var text)
                || text.ValueKind != JsonValueKind.String
            )
            {
                return null;
            }

            parts.Add(new JsonObject { ["type"] = type, ["text"] = text.GetStringValue() });
        }

        return parts;
    }

    /// <summary>Copies the <c>url_citation</c> annotations, or returns null when any annotation is not a valid citation.</summary>
    private static JsonArray? Annotations(JsonElement? value)
    {
        if (value is not { ValueKind: JsonValueKind.Array } array)
        {
            return null;
        }

        var annotations = new JsonArray();
        foreach (var annotation in array.EnumerateArray())
        {
            if (
                Child(annotation, "type") is not { ValueKind: JsonValueKind.String } type
                || type.GetStringValue() != "url_citation"
                || Child(annotation, "start_index") is not { ValueKind: JsonValueKind.Number } start
                || Child(annotation, "end_index") is not { ValueKind: JsonValueKind.Number } end
                || Child(annotation, "url") is not { ValueKind: JsonValueKind.String } url
                || Child(annotation, "title") is not { ValueKind: JsonValueKind.String } title
            )
            {
                return null;
            }

            annotations.Add(
                new JsonObject
                {
                    ["type"] = "url_citation",
                    ["start_index"] = start.ToNode(),
                    ["end_index"] = end.ToNode(),
                    ["url"] = url.GetStringValue(),
                    ["title"] = title.GetStringValue(),
                }
            );
        }

        return annotations;
    }

    private static void ConvertTool(
        ToolModelMessage tool,
        JsonArray input,
        List<CallWarning> warnings,
        HashSet<string> replayedExtensionItems,
        string providerOptionsName,
        OpenResponsesExtensionRegistry? extensionRegistry,
        IReadOnlyDictionary<string, LanguageModelTool> providerToolsByName,
        string? customToolId
    )
    {
        if (
            GetExtensionReplay(
                ProviderData(tool.ProviderMetadata, providerOptionsName),
                extensionRegistry
            ) is
            { } replay
        )
        {
            AddReplayItem(replay.Item, input, replayedExtensionItems);
            return;
        }

        var resultPart = new AssistantToolResultPart(tool.ToolCallId, tool.ToolName, tool);
        if (
            TryEncodeProviderToolPart(
                resultPart,
                tool.ToolName,
                providerToolsByName,
                extensionRegistry,
                input,
                warnings
            )
        )
        {
            return;
        }

        var isCustomResult =
            customToolId != null
            && providerToolsByName.TryGetValue(tool.ToolName, out var resultTool)
            && resultTool.ProviderToolId == customToolId;
        input.Add(
            new JsonObject
            {
                ["type"] = isCustomResult ? "custom_tool_call_output" : "function_call_output",
                ["call_id"] = tool.ToolCallId,
                ["output"] =
                    tool.OutputContent != null
                        ? ToolContentOutput(tool.OutputContent, warnings, providerOptionsName)
                        : ToolOutput(tool),
            }
        );
    }

    private static JsonArray ToolContentOutput(
        IReadOnlyList<UserContentPart> content,
        List<CallWarning> warnings,
        string providerOptionsName
    )
    {
        var output = new JsonArray();
        foreach (var item in content)
        {
            switch (item)
            {
                case TextContentPart text:
                    output.Add(new JsonObject { ["type"] = "input_text", ["text"] = text.Text });
                    break;
                case FileContentPart file:
                    var isImage = MediaTypes.GetTopLevelMediaType(file.MediaType) == "image";
                    if (file.Text != null)
                    {
                        warnings.Add(
                            new CallWarning(
                                "other",
                                "unsupported tool content part type: file with data type: text"
                            )
                        );
                    }
                    else if (file.ProviderReference != null)
                    {
                        warnings.Add(
                            new CallWarning(
                                "other",
                                "unsupported tool content part type: file with data type: reference"
                            )
                        );
                    }
                    else if (file.Url != null)
                    {
                        output.Add(
                            isImage
                                ? new JsonObject
                                {
                                    ["type"] = "input_image",
                                    ["image_url"] = file.Url,
                                    ["detail"] = ImageDetail(
                                        file.ProviderOptions,
                                        providerOptionsName
                                    ),
                                }
                                : new JsonObject
                                {
                                    ["type"] = "input_file",
                                    ["file_url"] = file.Url,
                                }
                        );
                    }
                    else
                    {
                        output.Add(
                            isImage
                                ? new JsonObject
                                {
                                    ["type"] = "input_image",
                                    ["image_url"] = DataUrl(file),
                                    ["detail"] = ImageDetail(
                                        file.ProviderOptions,
                                        providerOptionsName
                                    ),
                                }
                                : new JsonObject
                                {
                                    ["type"] = "input_file",
                                    ["filename"] = file.FileName ?? "data",
                                    ["file_data"] = DataUrl(file),
                                }
                        );
                    }

                    break;
                case CustomContentPart:
                    warnings.Add(
                        new CallWarning("other", "unsupported tool content part type: custom")
                    );
                    break;
            }
        }

        return output;
    }

    /// <summary>
    /// Encodes a tool call or tool result of a provider-defined tool through its extension and adds the items. Returns false
    /// when the part does not belong to a registered provider tool. A part that the extension cannot encode is dropped with a warning.
    /// </summary>
    private static bool TryEncodeProviderToolPart(
        AssistantContentPart part,
        string toolName,
        IReadOnlyDictionary<string, LanguageModelTool> providerToolsByName,
        OpenResponsesExtensionRegistry? extensionRegistry,
        JsonArray input,
        List<CallWarning> warnings
    )
    {
        if (
            !providerToolsByName.TryGetValue(toolName, out var providerTool)
            || extensionRegistry == null
            || providerTool.ProviderToolId == null
            || !extensionRegistry.ByProviderToolId.TryGetValue(
                providerTool.ProviderToolId,
                out var extension
            )
        )
        {
            return false;
        }

        List<JsonObject>? encoded = null;
        var itemTypes = OpenResponsesExtensions.GetOpenResponsesExtensionItemTypes(extension);
        if (extension.EncodeInputItem != null && itemTypes.Count > 0)
        {
            try
            {
                var items = extension.EncodeInputItem(
                    new OpenResponsesEncodeInputItemContext(part, providerTool)
                );
                if (
                    items != null
                    && items.All(item =>
                        item != null
                        && OpenResponsesJson.IsExtensionItem(item)
                        && itemTypes.Contains((string)item["type"]!)
                    )
                )
                {
                    encoded = items.Select(item => item.DeepClone().AsObject()).ToList();
                }
            }
            catch (Exception)
            {
                // Encoding failures are reported as unsupported below.
            }
        }

        if (encoded == null)
        {
            warnings.Add(
                new CallWarning(
                    "unsupported",
                    "provider-defined tool "
                        + providerTool.ProviderToolId
                        + " "
                        + part.Type
                        + " history",
                    null
                )
            );
            return true;
        }

        foreach (var item in encoded)
        {
            input.Add(item);
        }

        return true;
    }

    /// <summary>Adds an original extension item once per prompt.</summary>
    private static void AddReplayItem(JsonObject? item, JsonArray input, HashSet<string> replayed)
    {
        if (item != null && replayed.Add((string)item["type"]! + ":" + (string)item["id"]!))
        {
            input.Add(item.DeepClone());
        }
    }

    /// <summary>
    /// Reads the <c>openResponsesExtension</c> reference of a part. Returns null when the part has none or its extension is not
    /// registered. The result holds the original item when the part stores it, and no item when it only references one.
    /// </summary>
    private static ExtensionReplay? GetExtensionReplay(
        JsonElement? providerData,
        OpenResponsesExtensionRegistry? extensionRegistry
    )
    {
        if (
            extensionRegistry == null
            || Child(providerData, "openResponsesExtension")
                is not { ValueKind: JsonValueKind.Object } extensionData
            || Child(extensionData, "id") is not { ValueKind: JsonValueKind.String } id
            || !extensionRegistry.ByExtensionId.TryGetValue(id.GetStringValue()!, out var extension)
        )
        {
            return null;
        }

        if (
            Child(extensionData, "item") is { ValueKind: JsonValueKind.Object } itemElement
            && itemElement.ToNode() is JsonObject item
            && OpenResponsesJson.IsExtensionItem(item)
            && OpenResponsesExtensions
                .GetOpenResponsesExtensionItemTypes(extension)
                .Contains((string)item["type"]!)
        )
        {
            return new ExtensionReplay(item);
        }

        return Child(extensionData, "itemId") is { ValueKind: JsonValueKind.String }
            ? new ExtensionReplay(null)
            : null;
    }

    private static JsonNode ToolOutput(ToolModelMessage tool)
    {
        return tool.OutputType == "execution-denied"
            ? tool.ExecutionDeniedReason ?? "Tool call execution denied."
            : tool.OutputJson;
    }

    private static string? GetMessagePhase(JsonElement? value) =>
        value is { ValueKind: JsonValueKind.String } text
        && text.GetStringValue() is "commentary" or "final_answer"
            ? text.GetStringValue()
            : null;

    private static string? ItemId(JsonElement? providerData)
    {
        return Child(providerData, "itemId") is { ValueKind: JsonValueKind.String } itemId
            ? itemId.GetStringValue()
            : null;
    }

    private static JsonElement? Child(JsonElement? element, string name)
    {
        return
            element is { ValueKind: JsonValueKind.Object } value
            && value.TryGetProperty(name, out var child)
            ? child
            : null;
    }

    private static JsonElement? ProviderData(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        string providerOptionsName
    )
    {
        return
            providerOptions != null
            && providerOptions.TryGetValue(providerOptionsName, out var data)
            && data.ValueKind == JsonValueKind.Object
            ? data
            : null;
    }

    private static JsonElement? ProviderData(
        JsonElement? providerMetadata,
        string providerOptionsName
    )
    {
        return
            Child(providerMetadata, providerOptionsName) is { ValueKind: JsonValueKind.Object } data
            ? data
            : null;
    }

    private sealed class ExtensionReplay
    {
        public ExtensionReplay(JsonObject? item)
        {
            Item = item;
        }

        public JsonObject? Item { get; }
    }
}

/// <summary>JSON shape checks for Open Responses extension records.</summary>
internal static class OpenResponsesJson
{
    public static bool IsExtensionRecord(JsonObject value)
    {
        return IsString(value["type"]);
    }

    public static bool IsExtensionItem(JsonObject value)
    {
        return IsExtensionRecord(value) && IsString(value["id"]) && IsString(value["status"]);
    }

    public static bool IsExtensionEvent(JsonObject value)
    {
        return IsExtensionRecord(value)
            && value["sequence_number"] is JsonValue number
            && number.TryGetValue<double>(out _);
    }

    private static bool IsString(JsonNode? node)
    {
        return node is JsonValue value && value.TryGetValue<string>(out _);
    }
}
