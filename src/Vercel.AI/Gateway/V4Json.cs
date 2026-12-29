// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.GenerateText;
using Vercel.AI.Operations;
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
        foreach (var message in options.Prompt)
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

        var (reason, rawReason) = root.TryGetProperty("finishReason", out var finish)
            ? ReadFinishReason(finish)
            : (null, null);
        var usage = ReadUsage(root);
        var id =
            root.TryGetProperty("response", out var response)
            && response.TryGetProperty("id", out var responseId)
                ? responseId.GetStringValue()
                : null;
        return new LanguageModelGenerateResult(
            content,
            ParseUnifiedFinishReason(reason),
            usage,
            rawReason,
            ReadWarnings(root),
            responseId: id,
            providerMetadata: ReadProviderMetadata(root),
            structuredOutputText: ReadString(root, "structuredOutputText")
        );
    }

    /// <summary>Parses one SSE JSON object into a stream part.</summary>
    public static LanguageModelStreamPart? ParseStreamPart(string json)
    {
        using var document = SecureJson.ParseDocument(json);
        var root = document.RootElement;
        var part = ParseStreamPart(root);

        // Upstream passes each chunk through unchanged, so keep the fields the typed part does not model.
        part.Chunk = root.Clone();
        return part;
    }

    private static LanguageModelStreamPart ParseStreamPart(JsonElement root)
    {
        var type = root.TryGetProperty("type", out var typeElement)
            ? typeElement.GetStringValue()
            : null;
        switch (type)
        {
            case "text-start":
                return new TextStartStreamPart(
                    ReadString(root, "id") ?? "text",
                    ReadProviderMetadata(root)
                );
            case "text-delta":
                return new TextDeltaStreamPart(
                    ReadString(root, "id") ?? "text",
                    ReadDelta(root),
                    ReadProviderMetadata(root)
                );
            case "text-end":
                return new TextEndStreamPart(
                    ReadString(root, "id") ?? "text",
                    ReadCitations(root),
                    ReadProviderMetadata(root)
                );
            case "reasoning-start":
                return new ReasoningStartStreamPart(
                    ReadString(root, "id") ?? "reasoning",
                    ReadProviderMetadata(root)
                );
            case "reasoning-delta":
                return new ReasoningDeltaStreamPart(
                    ReadString(root, "id") ?? "reasoning",
                    ReadDelta(root),
                    ReadProviderMetadata(root)
                );
            case "reasoning-end":
                return new ReasoningEndStreamPart(
                    ReadString(root, "id") ?? "reasoning",
                    ReadProviderMetadata(root)
                );
            case "tool-input-start":
                return new ToolInputStartStreamPart(
                    ReadString(root, "id") ?? string.Empty,
                    ReadString(root, "toolName") ?? string.Empty,
                    ReadProviderMetadata(root),
                    ReadOptionalFlag(root, "providerExecuted"),
                    ReadOptionalFlag(root, "dynamic"),
                    ReadString(root, "title"),
                    ReadString(root, "inputEncoding") switch
                    {
                        "json" => ToolInputEncoding.Json,
                        "text" => ToolInputEncoding.Text,
                        _ => null,
                    }
                );
            case "tool-input-delta":
                return new ToolInputDeltaStreamPart(
                    ReadString(root, "id") ?? string.Empty,
                    ReadDelta(root),
                    ReadProviderMetadata(root)
                );
            case "tool-input-end":
                return new ToolInputEndStreamPart(
                    ReadString(root, "id") ?? string.Empty,
                    ReadProviderMetadata(root)
                );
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
                    Dynamic = ReadOptionalFlag(root, "dynamic"),
                    Preliminary = ReadOptionalFlag(root, "preliminary"),
                    ProviderMetadata = ReadProviderMetadata(root),
                };
            case "tool-call":
            case "tool-approval-request":
            case "custom":
            case "file":
            case "reasoning-file":
            case "source":
                return ContentStreamPart(Content(root)!);
            case "source-url":
                return ContentStreamPart(Source(root));
            case "ping":
                return new PingStreamPart();
            case "finish":
            case "finish-step":
                var (reason, rawReason) = root.TryGetProperty("finishReason", out var finish)
                    ? ReadFinishReason(finish)
                    : (null, null);
                return new FinishStreamPart(
                    ParseUnifiedFinishReason(reason ?? "stop"),
                    ReadUsage(root),
                    rawReason,
                    ReadProviderMetadata(root)
                );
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
                return new UnknownStreamPart(type ?? "undefined");
        }
    }

    // The stream shares these part types with the content of a generate result, so both are read by the same readers.
    private static LanguageModelStreamPart ContentStreamPart(GeneratedContent content)
    {
        return content switch
        {
            GeneratedToolCall call => new ToolCallStreamPart(
                call.ToolCallId,
                call.ToolName,
                call.ArgumentsJson,
                call.ProviderMetadata
            )
            {
                ProviderExecuted = call.ProviderExecuted,
                Dynamic = call.Dynamic,
            },
            GeneratedToolApprovalRequest approval => new ToolApprovalRequestStreamPart(
                approval.ApprovalId,
                approval.ToolCallId
            )
            {
                ProviderMetadata = approval.ProviderMetadata,
            },
            GeneratedCustom custom => new CustomStreamPart(custom.Kind, custom.ProviderMetadata),
            GeneratedFile file => new FileStreamPart(
                ByteEncoding.FromBase64(file.Base64),
                file.MediaType,
                file.ProviderMetadata
            ),
            GeneratedFileUrl file => new FileStreamPart(
                file.Url,
                file.MediaType,
                file.ProviderMetadata
            ),
            GeneratedReasoningFile file => new ReasoningFileStreamPart(
                file.Data,
                file.MediaType,
                file.ProviderMetadata
            ),
            GeneratedReasoningFileUrl file => new ReasoningFileStreamPart(
                file.Url,
                file.MediaType,
                file.ProviderMetadata
            ),
            GeneratedSource source => new SourceStreamPart(
                source.Id,
                source.Url,
                source.Title,
                source.ProviderMetadata
            ),
            GeneratedDocumentSource source => new DocumentSourceStreamPart(
                source.Id,
                source.MediaType,
                source.Title,
                source.Filename,
                source.ProviderMetadata
            ),
            _ => throw new InvalidOperationException(
                "No stream part for content of type " + content.Type + "."
            ),
        };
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
            return ReferenceData(reference);
        }

        return new JsonObject
        {
            ["type"] = "data",
            ["data"] = file.Base64
                ?? (file.Data is null ? null : Convert.ToBase64String(file.Data)),
        };
    }

    private static JsonObject? UserPart(UserContentPart part)
    {
        if (part is TextContentPart text)
        {
            return WithProviderOptions(
                new JsonObject { ["type"] = "text", ["text"] = text.Text },
                text.ProviderOptions
            );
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

            return WithProviderOptions(filePart, file.ProviderOptions);
        }

        return null;
    }

    private static JsonObject WithProviderOptions(
        JsonObject node,
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        if (providerOptions is null)
        {
            return node;
        }

        var options = new JsonObject();
        foreach (var pair in providerOptions)
        {
            options[pair.Key] = pair.Value.ToNode();
        }

        node["providerOptions"] = options;
        return node;
    }

    // The port keeps the options of a tool result in two places. Upstream has one providerOptions, so they are merged.
    private static IReadOnlyDictionary<string, JsonElement>? ToolResultOptions(
        ToolModelMessage result
    )
    {
        return Generation.MergeProviderOptions(
            Generation.ToProviderOptions(result.ProviderMetadata),
            result.ProviderOptions
        );
    }

    // Every part of LanguageModelV4Prompt keeps its place and its provider options. Approval requests are not part of the prompt.
    private static JsonArray AssistantParts(AssistantModelMessage assistant)
    {
        var parts = new JsonArray();
        foreach (var part in assistant.Parts)
        {
            JsonObject node;
            switch (part)
            {
                case AssistantTextPart text:
                    node = new JsonObject { ["type"] = "text", ["text"] = text.Text };
                    break;
                case AssistantReasoningPart reasoning:
                    node = new JsonObject { ["type"] = "reasoning", ["text"] = reasoning.Text };
                    break;
                case AssistantCustomPart custom:
                    node = new JsonObject { ["type"] = "custom", ["kind"] = custom.Kind };
                    break;
                case AssistantToolCallPart { ToolCall: var call }:
                    node = ToolCallPart(call);
                    break;
                case AssistantToolResultPart toolResult:
                    node = ToolResultPart(
                        toolResult.ToolCallId,
                        toolResult.ToolName,
                        toolResult.Output
                    );
                    parts.Add(
                        WithProviderOptions(
                            node,
                            Generation.MergeProviderOptions(
                                ToolResultOptions(toolResult.Output),
                                toolResult.ProviderOptions
                            )
                        )
                    );
                    continue;
                case AssistantFilePart file:
                    node = new JsonObject
                    {
                        ["type"] = file.Type,
                        ["mediaType"] = file.MediaType,
                        ["data"] = AssistantFileData(file),
                    };
                    if (file.FileName is { } fileName)
                    {
                        node["filename"] = fileName;
                    }

                    break;
                default:
                    continue;
            }

            parts.Add(WithProviderOptions(node, part.ProviderOptions));
        }

        return parts;
    }

    private static JsonObject AssistantFileData(AssistantFilePart file)
    {
        if (file.Url is { } url)
        {
            return new JsonObject { ["type"] = "url", ["url"] = url };
        }

        if (file.ProviderReference is { } reference)
        {
            return ReferenceData(reference);
        }

        return new JsonObject
        {
            ["type"] = "data",
            ["data"] = file.Base64
                ?? (file.Data is null ? null : Convert.ToBase64String(file.Data)),
        };
    }

    private static JsonObject ReferenceData(IReadOnlyDictionary<string, string> reference)
    {
        var references = new JsonObject();
        foreach (var pair in reference)
        {
            references[pair.Key] = pair.Value;
        }

        return new JsonObject { ["type"] = "reference", ["reference"] = references };
    }

    internal static JsonObject Message(ModelMessage message)
    {
        switch (message)
        {
            case SystemModelMessage system:
                return WithProviderOptions(
                    new JsonObject { ["role"] = "system", ["content"] = system.Content },
                    system.ProviderOptions
                );
            case UserModelMessage user:
                var userParts = new JsonArray();
                foreach (var part in user.Content)
                {
                    if (UserPart(part) is { } userPart)
                    {
                        userParts.Add(userPart);
                    }
                }

                return WithProviderOptions(
                    new JsonObject { ["role"] = "user", ["content"] = userParts },
                    user.ProviderOptions
                );
            case AssistantModelMessage assistant:
                return WithProviderOptions(
                    new JsonObject
                    {
                        ["role"] = "assistant",
                        ["content"] = AssistantParts(assistant),
                    },
                    assistant.ProviderOptions
                );
            case ToolModelMessage tool:
                var toolParts = new JsonArray();
                foreach (var part in tool.OrderedParts())
                {
                    toolParts.Add(
                        part is ToolModelMessage result
                            ? WithProviderOptions(
                                ToolResultPart(result.ToolCallId, result.ToolName, result),
                                ToolResultOptions(result)
                            )
                            : ToolApprovalResponsePart((ToolApprovalResponseModelMessage)part)
                    );
                }

                return WithProviderOptions(
                    new JsonObject { ["role"] = "tool", ["content"] = toolParts },
                    tool.MessageProviderOptions
                );
            case ToolApprovalResponseModelMessage approval:
                return WithProviderOptions(
                    new JsonObject
                    {
                        ["role"] = "tool",
                        ["content"] = new JsonArray { ToolApprovalResponsePart(approval) },
                    },
                    approval.MessageProviderOptions
                );
            default:
                throw new AiSdkException("Unsupported message role '" + message.Role + "'.");
        }
    }

    internal static JsonObject ToolApprovalResponsePart(ToolApprovalResponseModelMessage response)
    {
        var part = new JsonObject
        {
            ["type"] = "tool-approval-response",
            ["approvalId"] = response.ApprovalId,
            ["approved"] = response.Approved,
        };
        if (response.Reason is { } reason)
        {
            part["reason"] = reason;
        }

        return WithProviderOptions(part, response.ProviderOptions);
    }

    internal static JsonObject ToolResultPart(
        string toolCallId,
        string toolName,
        ToolModelMessage result
    )
    {
        return new JsonObject
        {
            ["type"] = "tool-result",
            ["toolCallId"] = toolCallId,
            ["toolName"] = toolName,
            ["output"] = WithProviderOptions(
                ToolMessageOutput(result),
                result.OutputProviderOptions
            ),
        };
    }

    // Reads a LanguageModelV4Content part. Upstream passes the part through, and core drops a type it does not know.
    private static GeneratedContent? Content(JsonElement part)
    {
        switch (ReadString(part, "type"))
        {
            case "text":
                return new GeneratedText(
                    part.GetProperty("text").GetStringValue() ?? string.Empty,
                    ReadCitations(part),
                    ReadProviderMetadata(part)
                );
            case "reasoning":
                return new GeneratedReasoning(
                    part.GetProperty("text").GetStringValue() ?? string.Empty,
                    ReadProviderMetadata(part)
                );
            case "custom":
                return new GeneratedCustom(
                    ReadString(part, "kind") ?? string.Empty,
                    ReadProviderMetadata(part)
                );
            case "tool-call":
                return new GeneratedToolCall(
                    part.GetProperty("toolCallId").GetStringValue() ?? "call",
                    part.GetProperty("toolName").GetStringValue() ?? string.Empty,
                    ReadToolInput(part),
                    ReadProviderMetadata(part)
                )
                {
                    ProviderExecuted = ReadFlag(part, "providerExecuted"),
                    Dynamic = ReadFlag(part, "dynamic"),
                };
            case "tool-result":
                return new GeneratedToolResult(
                    part.GetProperty("toolCallId").GetStringValue() ?? "call",
                    part.GetProperty("toolName").GetStringValue() ?? string.Empty,
                    part.TryGetProperty("result", out var result) ? result.StringifyJson() : "null",
                    ReadFlag(part, "isError")
                )
                {
                    ProviderExecuted = true,
                    Dynamic = ReadFlag(part, "dynamic"),
                    Preliminary = ReadOptionalFlag(part, "preliminary"),
                    ProviderMetadata = ReadProviderMetadata(part),
                };
            case "tool-approval-request":
                return new GeneratedToolApprovalRequest(
                    ReadString(part, "approvalId") ?? string.Empty,
                    ReadString(part, "toolCallId") ?? string.Empty
                )
                {
                    ProviderMetadata = ReadProviderMetadata(part),
                };
            case "source":
                return Source(part);
            case "file":
            {
                var mediaType = ReadString(part, "mediaType") ?? "application/octet-stream";
                var (base64, url) = ReadFileData(part);
                return url is null
                    ? new GeneratedFile(base64!, mediaType)
                    {
                        ProviderMetadata = ReadProviderMetadata(part),
                    }
                    : new GeneratedFileUrl(url, mediaType)
                    {
                        ProviderMetadata = ReadProviderMetadata(part),
                    };
            }

            case "reasoning-file":
            {
                var mediaType = ReadString(part, "mediaType") ?? "application/octet-stream";
                var (base64, url) = ReadFileData(part);
                return url is null
                    ? new GeneratedReasoningFile(
                        ByteEncoding.FromBase64(base64!),
                        mediaType,
                        ReadProviderMetadata(part)
                    )
                    : new GeneratedReasoningFileUrl(url, mediaType, ReadProviderMetadata(part));
            }

            default:
                return null;
        }
    }

    private static GeneratedContent Source(JsonElement part)
    {
        var id = ReadString(part, "id") ?? string.Empty;
        return ReadString(part, "sourceType") == "document"
            ? new GeneratedDocumentSource(
                id,
                ReadString(part, "mediaType") ?? string.Empty,
                ReadString(part, "title") ?? string.Empty,
                ReadString(part, "filename"),
                ReadProviderMetadata(part)
            )
            : new GeneratedSource(
                id,
                ReadString(part, "url") ?? string.Empty,
                ReadString(part, "title"),
                ReadProviderMetadata(part)
            );
    }

    private static List<Citation>? ReadCitations(JsonElement part)
    {
        return
            part.TryGetProperty("citations", out var citations)
            && citations.ValueKind == JsonValueKind.Array
            ? CitationJson.FromJson((JsonArray)citations.ToNode()!)
            : null;
    }

    private static JsonElement? ReadProviderMetadata(JsonElement element)
    {
        return
            element.TryGetProperty("providerMetadata", out var metadata)
            && metadata.ValueKind == JsonValueKind.Object
            ? metadata.Clone()
            : null;
    }

    // The data of a V4 file is { type: 'data', data: base64 } or { type: 'url', url }. Upstream validates the
    // response with z.any(), so other data does not fail the call: it reads as an empty file.
    private static (string? Base64, Uri? Url) ReadFileData(JsonElement part)
    {
        if (part.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Object)
        {
            if (
                ReadString(data, "type") == "url"
                && Uri.TryCreate(ReadString(data, "url"), UriKind.Absolute, out var url)
            )
            {
                return (null, url);
            }

            return (ReadString(data, "data") ?? string.Empty, null);
        }

        return (string.Empty, null);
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

        return new LanguageModelUsage(
            ReadTokenCount(usage, "inputTokens"),
            ReadTokenCount(usage, "outputTokens"),
            ReadTokenCount(usage, "totalTokens"),
            cacheReadTokens: ReadTokenDetail(usage, "inputTokens", "cacheRead"),
            cacheWriteTokens: ReadTokenDetail(usage, "inputTokens", "cacheWrite"),
            reasoningTokens: ReadTokenDetail(usage, "outputTokens", "reasoning"),
            raw: usage.TryGetProperty("raw", out var raw) && raw.ValueKind == JsonValueKind.Object
                ? raw.Clone()
                : null,
            noCacheInputTokens: ReadTokenDetail(usage, "inputTokens", "noCache"),
            textTokens: ReadTokenDetail(usage, "outputTokens", "text")
        );
    }

    private static double? ReadTokenDetail(JsonElement usage, string name, string detail)
    {
        return
            usage.TryGetProperty(name, out var counts) && counts.ValueKind == JsonValueKind.Object
            ? ReadTokenCount(counts, detail)
            : null;
    }

    /// <summary>Reads a finish reason that is either a string or <c>{ unified, raw }</c>.</summary>
    private static (string? Unified, string? Raw) ReadFinishReason(JsonElement finish)
    {
        if (finish.ValueKind == JsonValueKind.String)
        {
            var value = finish.GetStringValue();
            return (value, value);
        }

        if (finish.ValueKind != JsonValueKind.Object)
        {
            return (null, null);
        }

        var raw = ReadString(finish, "raw");
        return (ReadString(finish, "unified") ?? raw, raw);
    }

    private static FinishReason ParseUnifiedFinishReason(string? reason)
    {
        return reason == "interrupted" ? FinishReason.Interrupted : FinishReasons.Parse(reason);
    }

    /// <summary>Reads a token count that is either a number or <c>{ total }</c>.</summary>
    private static double? ReadTokenCount(JsonElement usage, string name)
    {
        if (!usage.TryGetProperty(name, out var value))
        {
            return null;
        }

        if (value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out var number))
        {
            return number;
        }

        if (
            value.ValueKind == JsonValueKind.Object
            && value.TryGetProperty("total", out var total)
            && total.ValueKind == JsonValueKind.Number
            && total.TryGetDouble(out var nested)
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
            if (part is CustomContentPart custom)
            {
                value.Add(
                    WithProviderOptions(
                        new JsonObject { ["type"] = "custom" },
                        custom.ProviderOptions
                    )
                );
            }
            else if (UserPart(part) is { } item)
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

    // The output as LanguageModelV4ToolResultOutput, with the type the message holds.
    private static JsonObject ToolMessageOutput(ToolModelMessage tool)
    {
        if (tool.OutputContent is { } content)
        {
            return ToolContentOutput(content);
        }

        var output = new JsonObject { ["type"] = tool.OutputType };
        switch (tool.OutputType)
        {
            case "execution-denied":
                if (tool.ExecutionDeniedReason is { } reason)
                {
                    output["reason"] = reason;
                }

                break;
            case "text":
            case "error-text":
                output["value"] = tool.OutputJson;
                break;
            default:
                output["value"] = JsonValue(tool.OutputJson);
                break;
        }

        return output;
    }

    private static bool ReadFlag(JsonElement part, string name)
    {
        return part.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.True;
    }

    private static bool? ReadOptionalFlag(JsonElement part, string name)
    {
        return
            part.TryGetProperty(name, out var value)
            && value.ValueKind is JsonValueKind.True or JsonValueKind.False
            ? value.GetBoolean()
            : null;
    }

    private static string ReadToolInput(JsonElement part)
    {
        if (!part.TryGetProperty("input", out var input) && !part.TryGetProperty("args", out input))
        {
            return "{}";
        }

        return input.ValueKind == JsonValueKind.String
            ? input.GetStringValue() ?? "{}"
            : input.StringifyJson();
    }
}
