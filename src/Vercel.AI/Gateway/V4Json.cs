// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Gateway;

/// <summary>Serializes call options and parses results in the Language Model V4 JSON shape the Gateway expects.</summary>
public static class V4Json
{
    /// <summary>Serializes <paramref name="options"/> as a V4 call body.</summary>
    public static string CallOptions(LanguageModelCallOptions options)
    {
        return CallOptions(options, false);
    }

    internal static string CallOptions(LanguageModelCallOptions options, bool stream)
    {
        var prompt = new JsonArray();
        foreach (var message in ToolModelMessage.Flatten(options.Prompt))
        {
            prompt.Add(Message(message));
        }

        var body = new JsonObject { ["prompt"] = prompt };

        // Core passes includeRawChunks to every streamed call, and the Gateway receives the options as they are.
        if (stream)
        {
            body["includeRawChunks"] = options.IncludeRawChunks;
        }
        if (options.MaxOutputTokens is { } max)
        {
            body["maxOutputTokens"] = max;
        }

        if (options.Temperature is { } temperature)
        {
            body["temperature"] = temperature;
        }

        if (options.TopP is { } topP)
        {
            body["topP"] = topP;
        }

        if (options.TopK is { } topK)
        {
            body["topK"] = topK;
        }

        if (options.PresencePenalty is { } presence)
        {
            body["presencePenalty"] = presence;
        }

        if (options.FrequencyPenalty is { } frequency)
        {
            body["frequencyPenalty"] = frequency;
        }

        if (options.Seed is { } seed)
        {
            body["seed"] = seed;
        }

        if (options.StopSequences is { Count: > 0 })
        {
            var stop = new JsonArray();
            foreach (var sequence in options.StopSequences)
            {
                stop.Add(sequence);
            }

            body["stopSequences"] = stop;
        }

        if (options.JsonSchema is { } schema)
        {
            var format = new JsonObject
            {
                ["type"] = "json",
                ["schema"] = PrepareSchema(schema.ToNode()),
            };
            // Upstream leaves an unset name out of the body. The Gateway rejects a null one.
            if (options.JsonSchemaName is { } name)
            {
                format["name"] = name;
            }

            body["responseFormat"] = format;
        }
        else if (options.JsonResponse)
        {
            body["responseFormat"] = new JsonObject { ["type"] = "json" };
        }

        // Plain text is the default, so upstream leaves responseFormat out of the body when the call sets none.
        if (options.Tools is { Count: > 0 })
        {
            var tools = new JsonArray();
            foreach (var tool in options.Tools)
            {
                if (tool.IsProviderDefined)
                {
                    tools.Add(
                        new JsonObject
                        {
                            ["type"] = "provider",
                            ["id"] = tool.ProviderToolId,
                            ["name"] = tool.Name,
                            ["args"] = tool.Args.ToNode(),
                        }
                    );
                    continue;
                }

                tools.Add(
                    new JsonObject
                    {
                        ["type"] = "function",
                        ["name"] = tool.Name,
                        ["description"] = tool.Description,
                        ["inputSchema"] = PrepareSchema(tool.InputSchema.ToNode()),
                    }
                );
            }

            body["tools"] = tools;
        }

        if (options.ToolChoice != null)
        {
            var choice = new JsonObject { ["type"] = options.ToolChoice.Type };
            if (options.ToolChoice is ToolChoice.NamedChoice named)
            {
                choice["toolName"] = named.ToolName;
            }

            body["toolChoice"] = choice;
        }

        if (options.ProviderOptions is { Count: > 0 })
        {
            var providers = new JsonObject();
            foreach (var pair in options.ProviderOptions)
            {
                providers[pair.Key] = pair.Value.ToNode();
            }

            body["providerOptions"] = providers;
        }

        return body.StringifyJson();
    }

    /// <summary>Parses a V4 generate result.</summary>
    public static LanguageModelGenerateResult ParseGenerate(JsonElement root)
    {
        var content = new List<GeneratedContent>();
        if (root.TryGetProperty("content", out var parts))
        {
            foreach (var part in parts.EnumerateArray())
            {
                var parsed = Content(part);
                if (parsed != null)
                {
                    content.Add(parsed);
                }
            }
        }

        var raw = root.TryGetProperty("finishReason", out var finish)
            ? ReadFinishReason(finish)
            : null;
        var usage = ReadUsage(root);
        var id =
            root.TryGetProperty("response", out var response)
            && response.TryGetProperty("id", out var responseId)
                ? responseId.GetStringValue()
                : null;
        return new LanguageModelGenerateResult(
            content,
            FinishReasons.Parse(raw),
            usage,
            raw,
            ReadWarnings(root),
            responseId: id
        );
    }

    /// <summary>Parses one SSE JSON object into a stream part.</summary>
    public static LanguageModelStreamPart? ParseStreamPart(string json)
    {
        using var document = SecureJson.ParseDocument(json);
        var root = document.RootElement;
        var part = ParseStreamPart(root);
        if (part != null)
        {
            // Upstream passes each chunk through unchanged, so keep the fields the typed part does not model.
            part.Chunk = root.Clone();
        }

        return part;
    }

    private static LanguageModelStreamPart? ParseStreamPart(JsonElement root)
    {
        var type = root.TryGetProperty("type", out var typeElement)
            ? typeElement.GetStringValue()
            : null;
        switch (type)
        {
            case "text-delta":
                return new TextDeltaStreamPart(
                    root.TryGetProperty("id", out var id) ? id.GetStringValue() ?? "text" : "text",
                    ReadDelta(root)
                );
            case "reasoning-delta":
                return new ReasoningDeltaStreamPart(
                    root.TryGetProperty("id", out var reasoningId)
                        ? reasoningId.GetStringValue() ?? "reasoning"
                        : "reasoning",
                    ReadDelta(root)
                );
            case "tool-call":
                return new ToolCallStreamPart(
                    root.GetProperty("toolCallId").GetStringValue() ?? "call",
                    root.GetProperty("toolName").GetStringValue() ?? string.Empty,
                    ReadToolInput(root)
                )
                {
                    ProviderExecuted = ReadFlag(root, "providerExecuted"),
                };
            case "tool-result":
                return new ToolResultStreamPart(
                    root.GetProperty("toolCallId").GetStringValue() ?? "call",
                    root.GetProperty("toolName").GetStringValue() ?? string.Empty,
                    root.TryGetProperty("result", out var streamResult)
                        ? streamResult.Clone()
                        : JsonStrings.SerializeToElement<object?>(null)
                )
                {
                    IsError = ReadFlag(root, "isError"),
                };
            case "source":
            case "source-url":
                return new SourceStreamPart(
                    root.TryGetProperty("id", out var sourceId)
                        ? sourceId.GetStringValue() ?? string.Empty
                        : string.Empty,
                    root.TryGetProperty("url", out var url)
                        ? url.GetStringValue() ?? string.Empty
                        : string.Empty,
                    root.TryGetProperty("title", out var title) ? title.GetStringValue() : null
                );
            case "finish":
            case "finish-step":
                var raw = root.TryGetProperty("finishReason", out var finish)
                    ? ReadFinishReason(finish) ?? "stop"
                    : "stop";
                return new FinishStreamPart(FinishReasons.Parse(raw), ReadUsage(root), raw);
            case "error":
                return ParseError(root);
            case "stream-start":
                return new StreamStartStreamPart(ReadWarnings(root));
            case "raw":
                return new RawStreamPart(
                    root.TryGetProperty("rawValue", out var rawValue)
                        ? rawValue.GetRawText()
                        : "null"
                );
            case "response-metadata":
                return new ResponseMetadataStreamPart(
                    ReadString(root, "id"),
                    ReadString(root, "modelId"),
                    root.TryGetProperty("timestamp", out var timestamp)
                    && timestamp.ValueKind == JsonValueKind.String
                    && DateTimeOffset.TryParse(
                        timestamp.GetStringValue(),
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.AssumeUniversal,
                        out var parsed
                    )
                        ? parsed
                        : null
                );
            default:
                return null;
        }
    }

    private static string? ReadString(JsonElement root, string name)
    {
        return
            root.ValueKind == JsonValueKind.Object
            && root.TryGetProperty(name, out var value)
            && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;
    }

    private static IReadOnlyList<CallWarning> ReadWarnings(JsonElement root)
    {
        var warnings = new List<CallWarning>();
        if (
            root.TryGetProperty("warnings", out var items)
            && items.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var item in items.EnumerateArray())
            {
                var type = ReadString(item, "type") ?? "other";
                var feature = ReadString(item, "feature");
                var setting = ReadString(item, "setting");
                warnings.Add(
                    feature is null
                        ? new CallWarning(type, ReadString(item, "message") ?? string.Empty)
                        {
                            Setting = setting,
                        }
                        : new CallWarning(type, feature, ReadString(item, "details"))
                        {
                            Setting = setting,
                        }
                );
            }
        }

        return warnings;
    }

    private static ErrorStreamPart ParseError(JsonElement root)
    {
        if (!root.TryGetProperty("error", out var error))
        {
            return new ErrorStreamPart("Provider stream error.");
        }

        if (error.ValueKind != JsonValueKind.Object)
        {
            return new ErrorStreamPart(error.ToString() ?? "Provider stream error.");
        }

        return new ErrorStreamPart(
            new ProviderStreamError(
                ReadString(error, "message") ?? error.GetRawText(),
                error.Clone(),
                ReadString(error, "type"),
                ReadErrorCode(error),
                error.TryGetProperty("statusCode", out var status)
                && status.ValueKind == JsonValueKind.Number
                && status.TryGetInt32(out var code)
                    ? code
                    : null,
                error.TryGetProperty("isRetryable", out var retryable)
                && retryable.ValueKind is JsonValueKind.True or JsonValueKind.False
                    ? retryable.GetBoolean()
                    : null
            )
        );
    }

    private static object? ReadErrorCode(JsonElement error)
    {
        if (!error.TryGetProperty("code", out var code))
        {
            return null;
        }

        return code.ValueKind switch
        {
            JsonValueKind.String => code.GetStringValue(),
            JsonValueKind.Number when code.TryGetInt64(out var number) => number,
            _ => null,
        };
    }

    private static JsonObject FileData(FileContentPart file)
    {
        if (file.Url is { } url)
        {
            return new JsonObject { ["type"] = "url", ["url"] = url };
        }

        if (file.Data is null && file.Text is { } text)
        {
            return new JsonObject { ["type"] = "text", ["text"] = text };
        }

        if (file.Data is null && file.ProviderReference is { } reference)
        {
            var references = new JsonObject();
            foreach (var pair in reference)
            {
                references[pair.Key] = pair.Value;
            }

            return new JsonObject { ["type"] = "reference", ["reference"] = references };
        }

        return new JsonObject
        {
            ["type"] = "data",
            ["data"] = file.Data is null ? null : Convert.ToBase64String(file.Data),
        };
    }

    private static JsonObject? UserPart(UserContentPart part)
    {
        if (part is TextContentPart text)
        {
            return new JsonObject { ["type"] = "text", ["text"] = text.Text };
        }

        if (part is FileContentPart file)
        {
            var filePart = new JsonObject
            {
                ["type"] = "file",
                ["mediaType"] = file.MediaType,
                ["data"] = FileData(file),
            };
            if (file.FileName is { } fileName)
            {
                filePart["filename"] = fileName;
            }

            if (file.ProviderOptions is { Count: > 0 } fileOptions)
            {
                var options = new JsonObject();
                foreach (var pair in fileOptions)
                {
                    options[pair.Key] = pair.Value.ToNode();
                }

                filePart["providerOptions"] = options;
            }

            return filePart;
        }

        return null;
    }

    // Assistant files and provider-executed tool results keep their place among the other parts, with inline bytes as base64.
    private static JsonArray AssistantParts(AssistantModelMessage assistant)
    {
        var parts = new JsonArray();
        foreach (var part in assistant.Parts)
        {
            switch (part)
            {
                case AssistantTextPart text:
                    parts.Add(new JsonObject { ["type"] = "text", ["text"] = text.Text });
                    break;
                case AssistantReasoningPart reasoning:
                    parts.Add(new JsonObject { ["type"] = "reasoning", ["text"] = reasoning.Text });
                    break;
                case AssistantToolCallPart { ToolCall: var call }:
                    parts.Add(ToolCallPart(call));
                    break;
                case AssistantToolResultPart toolResult:
                    parts.Add(
                        new JsonObject
                        {
                            ["type"] = "tool-result",
                            ["toolCallId"] = toolResult.ToolCallId,
                            ["toolName"] = toolResult.ToolName,
                            ["output"] = ToolMessageOutput(toolResult.Output),
                        }
                    );
                    break;
                case AssistantFilePart file:
                    var filePart = new JsonObject
                    {
                        ["type"] = file.Type,
                        ["mediaType"] = file.MediaType,
                        ["data"] = file.Url is { } url
                            ? new JsonObject { ["type"] = "url", ["url"] = url }
                            : new JsonObject
                            {
                                ["type"] = "data",
                                ["data"] = file.Base64
                                    ?? (
                                        file.Data is null ? null : Convert.ToBase64String(file.Data)
                                    ),
                            },
                    };
                    if (file.FileName is { } fileName)
                    {
                        filePart["filename"] = fileName;
                    }

                    parts.Add(filePart);
                    break;
            }
        }

        return parts;
    }

    internal static JsonObject Message(ModelMessage message)
    {
        switch (message)
        {
            case SystemModelMessage system:
                return new JsonObject { ["role"] = "system", ["content"] = system.Content };
            case UserModelMessage user:
                var userParts = new JsonArray();
                foreach (var part in user.Content)
                {
                    if (UserPart(part) is { } userPart)
                    {
                        userParts.Add(userPart);
                    }
                }

                return new JsonObject { ["role"] = "user", ["content"] = userParts };
            case AssistantModelMessage assistant
                when assistant.Parts.Any(part =>
                    part is AssistantFilePart or AssistantToolResultPart
                ):
                return new JsonObject
                {
                    ["role"] = "assistant",
                    ["content"] = AssistantParts(assistant),
                };
            case AssistantModelMessage assistant:
                var assistantParts = new JsonArray();
                if (!string.IsNullOrEmpty(assistant.Reasoning))
                {
                    assistantParts.Add(
                        new JsonObject { ["type"] = "reasoning", ["text"] = assistant.Reasoning }
                    );
                }

                if (!string.IsNullOrEmpty(assistant.Text))
                {
                    assistantParts.Add(
                        new JsonObject { ["type"] = "text", ["text"] = assistant.Text }
                    );
                }

                foreach (var call in assistant.ToolCalls)
                {
                    assistantParts.Add(ToolCallPart(call));
                }

                return new JsonObject { ["role"] = "assistant", ["content"] = assistantParts };
            case ToolModelMessage tool:
                return new JsonObject
                {
                    ["role"] = "tool",
                    ["content"] = new JsonArray
                    {
                        new JsonObject
                        {
                            ["type"] = "tool-result",
                            ["toolCallId"] = tool.ToolCallId,
                            ["toolName"] = tool.ToolName,
                            ["output"] = ToolMessageOutput(tool),
                        },
                    },
                };
            default:
                throw new AiSdkException("Unsupported message role '" + message.Role + "'.");
        }
    }

    private static GeneratedContent? Content(JsonElement part)
    {
        var type = part.TryGetProperty("type", out var typeElement)
            ? typeElement.GetStringValue()
            : null;
        switch (type)
        {
            case "text":
                return new GeneratedText(part.GetProperty("text").GetStringValue() ?? string.Empty);
            case "reasoning":
                return new GeneratedReasoning(
                    part.GetProperty("text").GetStringValue() ?? string.Empty
                );
            case "tool-call":
                var args = ReadToolInput(part);
                return new GeneratedToolCall(
                    part.GetProperty("toolCallId").GetStringValue() ?? "call",
                    part.GetProperty("toolName").GetStringValue() ?? string.Empty,
                    args
                )
                {
                    ProviderExecuted = ReadFlag(part, "providerExecuted"),
                };
            case "tool-result":
                return new GeneratedToolResult(
                    part.GetProperty("toolCallId").GetStringValue() ?? "call",
                    part.GetProperty("toolName").GetStringValue() ?? string.Empty,
                    part.TryGetProperty("result", out var result) ? result.GetRawText() : "null",
                    ReadFlag(part, "isError")
                )
                {
                    ProviderExecuted = true,
                };
            case "source":
                return new GeneratedSource(
                    part.TryGetProperty("id", out var id)
                        ? id.GetStringValue() ?? string.Empty
                        : string.Empty,
                    part.TryGetProperty("url", out var url)
                        ? url.GetStringValue() ?? string.Empty
                        : string.Empty,
                    part.TryGetProperty("title", out var title) ? title.GetStringValue() : null
                );
            case "file":
                var mediaType = part.TryGetProperty("mediaType", out var media)
                    ? media.GetStringValue() ?? "application/octet-stream"
                    : "application/octet-stream";
                var data = part.TryGetProperty("data", out var dataElement)
                    ? dataElement.GetStringValue()
                    : null;
                return new GeneratedFile(
                    data is null ? Array.Empty<byte>() : Convert.FromBase64String(data),
                    mediaType,
                    part.TryGetProperty("providerMetadata", out var fileMetadata)
                    && fileMetadata.ValueKind == JsonValueKind.Object
                        ? fileMetadata.Clone()
                        : null
                );
            case "reasoning-file":
                var reasoningMediaType = part.TryGetProperty("mediaType", out var reasoningMedia)
                    ? reasoningMedia.GetStringValue() ?? "application/octet-stream"
                    : "application/octet-stream";
                var reasoningData = part.TryGetProperty("data", out var reasoningDataElement)
                    ? reasoningDataElement.GetStringValue()
                    : null;
                return new GeneratedReasoningFile(
                    reasoningData is null
                        ? Array.Empty<byte>()
                        : Convert.FromBase64String(reasoningData),
                    reasoningMediaType,
                    part.TryGetProperty("providerMetadata", out var reasoningMetadata)
                    && reasoningMetadata.ValueKind == JsonValueKind.Object
                        ? reasoningMetadata.Clone()
                        : null
                );
            default:
                return null;
        }
    }

    private static string ReadDelta(JsonElement root)
    {
        if (root.TryGetProperty("delta", out var delta))
        {
            return delta.GetStringValue() ?? string.Empty;
        }

        if (root.TryGetProperty("textDelta", out var textDelta))
        {
            return textDelta.GetStringValue() ?? string.Empty;
        }

        return string.Empty;
    }

    private static LanguageModelUsage ReadUsage(JsonElement root)
    {
        if (!root.TryGetProperty("usage", out var usage) || usage.ValueKind != JsonValueKind.Object)
        {
            return LanguageModelUsage.Empty;
        }

        int? input = ReadTokenCount(usage, "inputTokens");
        int? output = ReadTokenCount(usage, "outputTokens");
        int? total = ReadTokenCount(usage, "totalTokens");
        return new LanguageModelUsage(input, output, total);
    }

    /// <summary>Reads a finish reason that is either a string or <c>{ unified, raw }</c>.</summary>
    private static string? ReadFinishReason(JsonElement finish)
    {
        if (finish.ValueKind == JsonValueKind.String)
        {
            return finish.GetStringValue();
        }

        if (finish.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        if (
            finish.TryGetProperty("unified", out var unified)
            && unified.ValueKind == JsonValueKind.String
        )
        {
            return unified.GetStringValue();
        }

        if (finish.TryGetProperty("raw", out var raw) && raw.ValueKind == JsonValueKind.String)
        {
            return raw.GetStringValue();
        }

        return null;
    }

    /// <summary>Reads a token count that is either a number or <c>{ total }</c>.</summary>
    private static int? ReadTokenCount(JsonElement usage, string name)
    {
        if (!usage.TryGetProperty(name, out var value))
        {
            return null;
        }

        if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number))
        {
            return number;
        }

        if (
            value.ValueKind == JsonValueKind.Object
            && value.TryGetProperty("total", out var total)
            && total.ValueKind == JsonValueKind.Number
            && total.TryGetInt32(out var nested)
        )
        {
            return nested;
        }

        return null;
    }

    /// <summary>Adds <c>additionalProperties: false</c> on object schemas, which providers require for tools.</summary>
    private static JsonNode? PrepareSchema(JsonNode? node)
    {
        if (node is not JsonObject schema)
        {
            return node;
        }

        var typeName =
            schema["type"] is JsonValue typeValue && typeValue.TryGetValue<string>(out var type)
                ? type
                : null;
        if (typeName == "object" || schema["properties"] is JsonObject)
        {
            if (schema["additionalProperties"] == null)
            {
                schema["additionalProperties"] = false;
            }

            if (schema["properties"] is JsonObject properties)
            {
                foreach (var property in properties.ToList())
                {
                    if (property.Value != null)
                    {
                        properties[property.Key] = PrepareSchema(property.Value);
                    }
                }

                if (schema["required"] == null && properties.Count > 0)
                {
                    var required = new JsonArray();
                    foreach (var property in properties)
                    {
                        required.Add(property.Key);
                    }

                    schema["required"] = required;
                }
            }
        }

        return schema;
    }

    private static JsonNode? JsonValue(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new JsonObject();
        }

        try
        {
#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
            return JsonStrings.ParseNode(json);
#pragma warning restore RS0030
        }
        catch (JsonException)
        {
            return json;
        }
    }

    internal static JsonObject ToolContentOutput(IReadOnlyList<UserContentPart> content)
    {
        var value = new JsonArray();
        foreach (var part in content)
        {
            if (UserPart(part) is { } item)
            {
                value.Add(item);
            }
        }

        return new JsonObject { ["type"] = "content", ["value"] = value };
    }

    internal static JsonObject ToolOutput(string? outputJson, bool isError)
    {
        JsonNode? value = null;
        var json = false;
        if (!string.IsNullOrWhiteSpace(outputJson))
        {
            try
            {
#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
                value = JsonStrings.ParseNode(outputJson);
#pragma warning restore RS0030
                json = true;
            }
            catch (JsonException)
            {
                value = outputJson;
            }
        }

        var type = isError ? (json ? "error-json" : "error-text") : (json ? "json" : "text");
        return new JsonObject { ["type"] = type, ["value"] = value };
    }

    private static JsonObject ToolCallPart(GeneratedToolCall call)
    {
        var part = new JsonObject
        {
            ["type"] = "tool-call",
            ["toolCallType"] = "function",
            ["toolCallId"] = call.ToolCallId,
            ["toolName"] = call.ToolName,
            ["input"] = JsonValue(call.ArgumentsJson),
        };
        if (call.ProviderExecuted)
        {
            part["providerExecuted"] = true;
        }

        return part;
    }

    private static JsonNode ToolMessageOutput(ToolModelMessage tool)
    {
        return tool.OutputContent is { } content
            ? ToolContentOutput(content)
            : ToolOutput(tool.OutputJson, tool.IsError);
    }

    private static bool ReadFlag(JsonElement part, string name)
    {
        return part.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.True;
    }

    private static string ReadToolInput(JsonElement part)
    {
        if (!part.TryGetProperty("input", out var input) && !part.TryGetProperty("args", out input))
        {
            return "{}";
        }

        return input.ValueKind == JsonValueKind.String
            ? input.GetStringValue() ?? "{}"
            : input.GetRawText();
    }
}
