// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.AmazonBedrock;

/// <summary>Converts V4 prompt messages into Converse <c>system</c> and <c>messages</c> arrays.</summary>
public static class AmazonBedrockMessages
{
    /// <summary>
    /// Groups leading system messages, merges adjacent user and tool messages, and emits assistant tool uses.
    /// A system message after another role throws.
    /// </summary>
    public static void Convert(
        string modelId,
        IReadOnlyList<ModelMessage> prompt,
        out JsonArray? system,
        out JsonArray messages
    ) => Convert(modelId, prompt, out system, out messages, []);

    // Upstream's `warnings` argument. Internal, so the public signature stays as it was.
    internal static void Convert(
        string modelId,
        IReadOnlyList<ModelMessage> prompt,
        out JsonArray? system,
        out JsonArray messages,
        List<CallWarning> warnings
    )
    {
        var isMistral = AmazonBedrockToolIds.IsMistralModel(modelId);
        system = null;
        var built = new JsonArray();
        JsonArray? userContent = null;
        JsonArray? assistantContent = null;
        JsonArray? toolResultContent = null;
        var documentNames = new DocumentNames();

        void FlushUser()
        {
            if (userContent == null)
            {
                return;
            }

            AppendToUserMessage(built, userContent);
            userContent = null;
        }

        void FlushToolResult()
        {
            if (toolResultContent == null)
            {
                return;
            }

            AppendToUserMessage(built, toolResultContent);
            toolResultContent = null;
        }

        void FlushAssistant()
        {
            if (assistantContent == null)
            {
                return;
            }

            if (HasContentBlock(assistantContent))
            {
                built.Add(
                    new JsonObject { ["role"] = "assistant", ["content"] = assistantContent }
                );
            }

            assistantContent = null;
        }

        for (var messageIndex = 0; messageIndex < prompt.Count; messageIndex++)
        {
            var message = prompt[messageIndex];
            if (message is SystemModelMessage systemMessage)
            {
                if (
                    built.Count > 0
                    || userContent != null
                    || assistantContent != null
                    || toolResultContent != null
                )
                {
                    throw new AiSdkException(
                        "Multiple system messages that are separated by user/assistant messages are not supported."
                    );
                }

                system ??= new JsonArray();
                system.Add(new JsonObject { ["text"] = systemMessage.Content });
                if (CachePoint(systemMessage.ProviderOptions) is { } cachePoint)
                {
                    system.Add(cachePoint);
                }

                continue;
            }

            if (message is UserModelMessage user)
            {
                FlushToolResult();
                FlushAssistant();
                userContent ??= new JsonArray();
                foreach (var part in user.Content)
                {
                    if (part is TextContentPart text)
                    {
                        userContent.Add(TextBlock(text));
                    }
                    else if (part is FileContentPart file)
                    {
                        var block = FileBlock(file, documentNames);
                        var guardImage =
                            (file.Data != null || file.Base64 != null)
                            && block.ContainsKey("image")
                            && GuardContent(file.ProviderOptions) is true;
                        userContent.Add(
                            guardImage ? new JsonObject { ["guardContent"] = block } : block
                        );
                    }

                    if (
                        CachePoint(
                            part is TextContentPart t
                                ? t.ProviderOptions
                                : (part as FileContentPart)?.ProviderOptions
                        ) is
                        { } partCachePoint
                    )
                    {
                        userContent.Add(partCachePoint);
                    }
                }

                if (CachePoint(user.ProviderOptions) is { } userContentCachePoint)
                {
                    userContent.Add(userContentCachePoint);
                }

                continue;
            }

            // A message with approval responses only has nothing to send, and Bedrock rejects empty content.
            if (message is ToolModelMessage { Results.Count: 0 })
            {
                continue;
            }

            if (message is ToolModelMessage tool)
            {
                FlushToolResult();
                FlushAssistant();
                userContent ??= new JsonArray();
                foreach (var result in tool.Results)
                {
                    userContent.Add(ToolResultBlock(result, isMistral, documentNames));
                    if (CachePoint(result.ProviderOptions) is { } resultCachePoint)
                    {
                        userContent.Add(resultCachePoint);
                    }
                }

                if (CachePoint(tool.MessageProviderOptions) is { } toolCachePoint)
                {
                    userContent.Add(toolCachePoint);
                }

                continue;
            }

            if (message is AssistantModelMessage assistant)
            {
                FlushUser();
                var isLastMessage = messageIndex == prompt.Count - 1;
                // Foreign empty text is metadata only. Remove it before determining
                // the last part so assistant prefill trimming still applies.
                var parts = assistant
                    .Parts.Where(part =>
                        part
                            is not AssistantTextPart
                            {
                                Text.Length: 0,
                                ProviderOptions: { } options
                            }
                        || HasNativeOptions(options, "amazonBedrock")
                        || HasNativeOptions(options, "bedrock")
                    )
                    .ToList();
                var hasReasoningBlocks = parts.Any(p => p is AssistantReasoningPart);
                for (var partIndex = 0; partIndex < parts.Count; partIndex++)
                {
                    var part = parts[partIndex];
                    var isLastPart = partIndex == parts.Count - 1;
                    if (part is not AssistantToolResultPart)
                    {
                        FlushToolResult();
                    }

                    if (part is AssistantTextPart text)
                    {
                        // Skip empty text blocks unless reasoning blocks are present.
                        if (!string.IsNullOrWhiteSpace(text.Text) || hasReasoningBlocks)
                        {
                            // Bedrock does not allow trailing whitespace in a pre-filled assistant response.
                            assistantContent ??= new JsonArray();
                            assistantContent.Add(
                                new JsonObject
                                {
                                    ["text"] =
                                        isLastMessage && isLastPart ? text.Text.Trim() : text.Text,
                                }
                            );
                        }
                    }
                    else if (
                        part is AssistantReasoningPart reasoning
                        && ReasoningBlock(reasoning) is { } reasoningBlock
                    )
                    {
                        (assistantContent ??= new JsonArray()).Add(reasoningBlock);
                    }
                    else if (part is AssistantToolCallPart toolCall)
                    {
                        var call = toolCall.ToolCall;
                        assistantContent ??= new JsonArray();
                        assistantContent.Add(
                            new JsonObject
                            {
                                ["toolUse"] = new JsonObject
                                {
                                    ["toolUseId"] = AmazonBedrockToolIds.Normalize(
                                        call.ToolCallId,
                                        isMistral
                                    ),
                                    ["name"] = SanitizeToolName(call.ToolName),
                                    ["input"] = ToolInput(call.ArgumentsJson),
                                },
                            }
                        );
                    }
                    else if (part is AssistantCustomPart custom)
                    {
                        // Converse has no block for provider-specific custom content
                        // (e.g. an OpenAI compaction item), so it cannot be replayed.
                        // Warn instead of dropping it silently: the content it stands
                        // for is lost from the conversation.
                        warnings.Add(
                            new CallWarning(
                                "unsupported",
                                $"custom content part '{custom.Kind}'",
                                $"Amazon Bedrock cannot replay custom content of kind '{custom.Kind}'. It was removed from the assistant message."
                            )
                        );
                    }
                    else if (part is AssistantToolResultPart toolResult)
                    {
                        FlushAssistant();
                        toolResultContent ??= new JsonArray();
                        toolResultContent.Add(
                            ToolResultBlock(
                                toolResult.Output,
                                isMistral,
                                documentNames,
                                toolResult.ToolCallId
                            )
                        );
                    }

                    var partOptions =
                        part
                            is AssistantToolResultPart { Output.ProviderOptions: { } outputOptions }
                        && CachePoint(part.ProviderOptions) is null
                            ? outputOptions
                            : part.ProviderOptions;
                    if (CachePoint(partOptions) is { } partCachePoint)
                    {
                        if (part is AssistantToolResultPart)
                        {
                            (toolResultContent ??= new JsonArray()).Add(partCachePoint);
                        }
                        else
                        {
                            (assistantContent ??= new JsonArray()).Add(partCachePoint);
                        }
                    }
                }

                if (CachePoint(assistant.ProviderOptions) is { } assistantContentCachePoint)
                {
                    if (
                        assistant.Parts.Count > 0
                        && assistant.Parts[assistant.Parts.Count - 1] is AssistantToolResultPart
                    )
                    {
                        (toolResultContent ??= new JsonArray()).Add(assistantContentCachePoint);
                    }
                    else
                    {
                        (assistantContent ??= new JsonArray()).Add(assistantContentCachePoint);
                    }
                }
            }
        }

        FlushUser();
        FlushToolResult();
        FlushAssistant();
        messages = built;
    }

    // A native namespace counts only when its value is not null.
    private static bool HasNativeOptions(
        IReadOnlyDictionary<string, JsonElement> options,
        string name
    ) =>
        options.TryGetValue(name, out var value)
        && value.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined);

    private static JsonObject ToolResultBlock(
        ToolModelMessage result,
        bool isMistral,
        DocumentNames documentNames,
        string? toolCallId = null
    )
    {
        var content = new JsonArray();
        if (result.OutputContent != null)
        {
            foreach (var part in result.OutputContent)
            {
                content.Add(ToolResultContentPart(part, documentNames));
            }
        }
        else
        {
            var text =
                result.OutputType == "execution-denied"
                    ? result.ExecutionDeniedReason ?? "Tool call execution denied."
                    : result.OutputJson;
            content.Add(new JsonObject { ["text"] = text });
        }

        return new JsonObject
        {
            ["toolResult"] = new JsonObject
            {
                ["toolUseId"] = AmazonBedrockToolIds.Normalize(
                    toolCallId ?? result.ToolCallId,
                    isMistral
                ),
                ["content"] = content,
            },
        };
    }

    /// <summary>Upstream <c>convertToolResultOutput</c> for a <c>content</c> output: text, image, video, and document blocks.</summary>
    private static JsonObject ToolResultContentPart(
        UserContentPart part,
        DocumentNames documentNames
    )
    {
        if (part is TextContentPart text)
        {
            return new JsonObject { ["text"] = text.Text };
        }

        if (part is not FileContentPart file)
        {
            throw new AiSdkException("unsupported tool content part type: " + part.Type);
        }

        var dataType =
            file.Data != null || file.Base64 != null ? "data"
            : file.Text != null ? "text"
            : file.ProviderReference != null ? "reference"
            : "url";
        var functionality = "tool result file data of type \"" + dataType + "\"";
        if (dataType != "data" && !(dataType == "url" && IsS3Url(file.Url)))
        {
            throw Unsupported(functionality);
        }

        var mediaType = ResolveFullMediaType(file);
        switch (TopLevel(mediaType))
        {
            case "image":
                return new JsonObject
                {
                    ["image"] = new JsonObject
                    {
                        ["format"] = ImageFormat(mediaType),
                        ["source"] = MediaSource(file, functionality),
                    },
                };
            case "video":
                return new JsonObject
                {
                    ["video"] = new JsonObject
                    {
                        ["format"] = VideoFormat(mediaType),
                        ["source"] = MediaSource(file, functionality),
                    },
                };
            default:
                if (dataType != "data")
                {
                    throw Unsupported(functionality);
                }

                return DocumentBlock(
                    file,
                    file.Base64 ?? System.Convert.ToBase64String(file.Data!),
                    DocumentFormat(mediaType),
                    documentNames
                );
        }
    }

    /// <summary>A trailing assistant tool result and the following user content share one user message so roles keep alternating.</summary>
    private static void AppendToUserMessage(JsonArray messages, JsonArray content)
    {
        if (
            messages.Count > 0
            && messages[messages.Count - 1] is JsonObject { } last
            && last["role"]?.GetValue<string>() == "user"
            && last["content"] is JsonArray lastContent
        )
        {
            var hasToolResult = false;
            foreach (var block in lastContent)
            {
                if (block is JsonObject o && o.ContainsKey("toolResult"))
                {
                    hasToolResult = true;
                    break;
                }
            }

            if (hasToolResult)
            {
                foreach (var block in content.ToArray())
                {
                    content.Remove(block);
                    lastContent.Add(block);
                }

                return;
            }
        }

        messages.Add(new JsonObject { ["role"] = "user", ["content"] = content });
    }

    /// <summary>
    /// Replays signed or redacted reasoning. Unsigned reasoning is not replayed: some Bedrock models (for example OpenAI gpt-oss)
    /// return reasoning without a signature, and sending it back in multi-turn tool use can leak raw reasoning into the visible response.
    /// The reasoning text is not trimmed, because the signature validates the original bytes.
    /// </summary>
    private static JsonObject? ReasoningBlock(AssistantReasoningPart part)
    {
        var options = BedrockOptions(part.ProviderOptions);
        var signature = ReasoningString(options, "signature");
        if (signature != null)
        {
            return new JsonObject
            {
                ["reasoningContent"] = new JsonObject
                {
                    ["reasoningText"] = new JsonObject
                    {
                        ["text"] = part.Text,
                        ["signature"] = signature,
                    },
                },
            };
        }

        if (ReasoningString(options, "redactedContent") is { } redactedContent)
        {
            return new JsonObject
            {
                ["reasoningContent"] = new JsonObject { ["redactedContent"] = redactedContent },
            };
        }

        if (ReasoningString(options, "redactedData") is { } redactedData)
        {
            return new JsonObject
            {
                ["reasoningContent"] = new JsonObject
                {
                    ["redactedReasoning"] = new JsonObject { ["data"] = redactedData },
                },
            };
        }

        return null;
    }

    private static string? ReasoningString(JsonElement? options, string name)
    {
        if (
            options is not { } bag
            || !bag.TryGetProperty(name, out var value)
            || value.ValueKind == JsonValueKind.Null
        )
        {
            return null;
        }

        return value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : throw new ArgumentException("Bedrock reasoning " + name + " must be a string.");
    }

    private static bool HasContentBlock(JsonArray content)
    {
        foreach (var block in content)
        {
            if (block is JsonObject o && !o.ContainsKey("cachePoint"))
            {
                return true;
            }
        }

        return false;
    }

    private static JsonObject TextBlock(TextContentPart part)
    {
        var options = BedrockOptions(part.ProviderOptions);
        if (GuardContent(options) is not true)
        {
            return new JsonObject { ["text"] = part.Text };
        }

        var text = new JsonObject { ["text"] = part.Text };
        if (
            options!.Value.TryGetProperty("guardContentQualifiers", out var qualifiers)
            && qualifiers.ValueKind != JsonValueKind.Null
        )
        {
            if (qualifiers.ValueKind != JsonValueKind.Array)
            {
                throw new ArgumentException(
                    "Bedrock guardContentQualifiers must be an array of grounding_source, query, or guard_content."
                );
            }

            var list = new JsonArray();
            foreach (var qualifier in qualifiers.EnumerateArray())
            {
                var value =
                    qualifier.ValueKind == JsonValueKind.String ? qualifier.GetStringValue() : null;
                if (value is not ("grounding_source" or "query" or "guard_content"))
                {
                    throw new ArgumentException(
                        "Bedrock guardContentQualifiers must be an array of grounding_source, query, or guard_content."
                    );
                }

                list.Add(value);
            }

            text["qualifiers"] = list;
        }

        return new JsonObject { ["guardContent"] = new JsonObject { ["text"] = text } };
    }

    /// <summary>Reads the options bag from <c>amazonBedrock</c>, then <c>bedrock</c>.</summary>
    private static JsonElement? BedrockOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        foreach (var key in new[] { "amazonBedrock", "bedrock" })
        {
            if (
                providerOptions != null
                && providerOptions.TryGetValue(key, out var bag)
                && bag.ValueKind == JsonValueKind.Object
            )
            {
                return bag;
            }
        }

        return null;
    }

    private static bool? GuardContent(IReadOnlyDictionary<string, JsonElement>? providerOptions) =>
        GuardContent(BedrockOptions(providerOptions));

    private static bool? GuardContent(JsonElement? options)
    {
        if (
            options is not { } bag
            || !bag.TryGetProperty("guardContent", out var value)
            || value.ValueKind == JsonValueKind.Null
        )
        {
            return null;
        }

        if (value.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
        {
            throw new ArgumentException("Bedrock guardContent must be a boolean.");
        }

        return value.GetBoolean();
    }

    /// <summary>Reads <c>cachePoint</c> from <c>amazonBedrock</c>, then <c>bedrock</c>, and wraps it as a content block.</summary>
    private static JsonObject? CachePoint(IReadOnlyDictionary<string, JsonElement>? providerOptions)
    {
        foreach (var key in new[] { "amazonBedrock", "bedrock" })
        {
            if (
                providerOptions != null
                && providerOptions.TryGetValue(key, out var bag)
                && bag.ValueKind == JsonValueKind.Object
                && bag.TryGetProperty("cachePoint", out var cachePoint)
                && cachePoint.ValueKind == JsonValueKind.Object
            )
            {
                return new JsonObject { ["cachePoint"] = cachePoint.ToNode() };
            }
        }

        return null;
    }

    /// <summary>Converts a user file part, as the <c>file</c> case of upstream <c>convertToAmazonBedrockChatMessages</c> does.</summary>
    private static JsonObject FileBlock(FileContentPart file, DocumentNames documentNames)
    {
        if (file.ProviderReference != null)
        {
            throw Unsupported("file parts with provider references");
        }

        if (file.Text != null)
        {
            // Inline text is always a document. A media type that is not full counts as text/plain.
            var textMediaType = MediaTypes.IsFullMediaType(file.MediaType ?? string.Empty)
                ? file.MediaType!
                : "text/plain";
            return DocumentBlock(
                file,
                System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(file.Text)),
                DocumentFormat(textMediaType),
                documentNames
            );
        }

        // Rejects a URL that is not s3: before the media type is resolved.
        var source = MediaSource(file, "File URL data");
        var mediaType = ResolveFullMediaType(file);
        switch (TopLevel(mediaType))
        {
            case "image":
                return new JsonObject
                {
                    ["image"] = new JsonObject
                    {
                        ["format"] = ImageFormat(mediaType),
                        ["source"] = source,
                    },
                };
            case "video":
                return new JsonObject
                {
                    ["video"] = new JsonObject
                    {
                        ["format"] = VideoFormat(mediaType),
                        ["source"] = source,
                    },
                };
            default:
                // A document cannot come from a URL.
                if (source["bytes"] is not { } bytes)
                {
                    throw Unsupported("File URL data");
                }

                return DocumentBlock(
                    file,
                    bytes.GetValue<string>(),
                    DocumentFormat(mediaType),
                    documentNames
                );
        }
    }

    private static JsonObject DocumentBlock(
        FileContentPart file,
        string base64,
        string format,
        DocumentNames documentNames
    )
    {
        var enableCitations = CitationsEnabled(file.ProviderOptions);
        var document = new JsonObject
        {
            ["format"] = format,
            ["name"] = documentNames.Next(file.FileName),
            ["source"] = DocumentSource(base64, format, enableCitations),
        };
        if (enableCitations)
        {
            document["citations"] = new JsonObject { ["enabled"] = true };
        }

        return new JsonObject { ["document"] = document };
    }

    private static UnsupportedFunctionalityException Unsupported(string functionality) =>
        new(functionality, "'" + functionality + "' functionality not supported.");

    /// <summary>
    /// Maps to <c>resolveFullMediaType</c>: a top-level-only media type such as <c>image</c> takes its subtype from
    /// the inline bytes. Base64 data is decoded only when the declared type is not already full.
    /// </summary>
    private static string ResolveFullMediaType(FileContentPart file)
    {
        var mediaType = file.MediaType ?? string.Empty;
        var data = file.Data;
        if (file.Base64 != null && !MediaTypes.IsFullMediaType(mediaType))
        {
            data = ByteEncoding.FromBase64(file.Base64);
        }

        return MediaTypes.ResolveFullMediaType(mediaType, data);
    }

    /// <summary>
    /// Maps to <c>getAmazonBedrockDocumentSource</c>. Bedrock parses the bytes of a citation-enabled document as a
    /// PDF, so plain text has to be sent as text. Without citations it only accepts bytes.
    /// </summary>
    private static JsonObject DocumentSource(string base64, string format, bool enableCitations)
    {
        if (enableCitations && format == "txt")
        {
            var text = System.Text.Encoding.UTF8.GetString(ByteEncoding.FromBase64(base64));
            // TextDecoder drops a byte order mark.
            if (text.Length > 0 && text[0] == '\uFEFF')
            {
                text = text.Substring(1);
            }

            return new JsonObject { ["text"] = text };
        }

        return BytesSource(base64);
    }

    private static JsonObject BytesSource(string base64) => new() { ["bytes"] = base64 };

    /// <summary>Maps to <c>shouldEnableCitations</c>: <c>citations.enabled</c> from <c>amazonBedrock</c>, then <c>bedrock</c>.</summary>
    private static bool CitationsEnabled(IReadOnlyDictionary<string, JsonElement>? providerOptions)
    {
        return BedrockOptions(providerOptions) is { } options
            && options.TryGetProperty("citations", out var citations)
            && citations.ValueKind == JsonValueKind.Object
            && citations.TryGetProperty("enabled", out var enabled)
            && enabled.ValueKind == JsonValueKind.True;
    }

    private static JsonObject MediaSource(FileContentPart file, string functionality)
    {
        if (file.Data != null)
        {
            return BytesSource(System.Convert.ToBase64String(file.Data));
        }

        if (file.Base64 != null)
        {
            return BytesSource(file.Base64);
        }

        if (IsS3Url(file.Url))
        {
            return new JsonObject { ["s3Location"] = new JsonObject { ["uri"] = file.Url } };
        }

        throw Unsupported(functionality);
    }

    private static bool IsS3Url(string? url) =>
        url?.StartsWith("s3:", StringComparison.OrdinalIgnoreCase) == true;

    private static string ImageFormat(string mediaType)
    {
        switch (mediaType)
        {
            case "image/jpeg":
                return "jpeg";
            case "image/png":
                return "png";
            case "image/gif":
                return "gif";
            case "image/webp":
                return "webp";
            default:
                throw new UnsupportedFunctionalityException(
                    "image mime type: " + mediaType,
                    "Unsupported image mime type: "
                        + mediaType
                        + ", expected one of: image/jpeg, image/png, image/gif, image/webp"
                );
        }
    }

    private static string VideoFormat(string mediaType)
    {
        switch (mediaType)
        {
            case "video/x-matroska":
                return "mkv";
            case "video/quicktime":
                return "mov";
            case "video/mp4":
                return "mp4";
            case "video/webm":
                return "webm";
            case "video/x-flv":
                return "flv";
            case "video/mpeg":
                return "mpeg";
            case "video/mpg":
                return "mpg";
            case "video/wmv":
            case "video/x-ms-wmv":
                return "wmv";
            case "video/3gpp":
                return "three_gp";
            default:
                throw new UnsupportedFunctionalityException(
                    "video mime type: " + mediaType,
                    "Unsupported video mime type: "
                        + mediaType
                        + ", expected one of: video/x-matroska, video/quicktime, video/mp4, video/webm, video/x-flv, video/mpeg, video/mpg, video/wmv, video/x-ms-wmv, video/3gpp"
                );
        }
    }

    private static string DocumentFormat(string mediaType)
    {
        switch (mediaType)
        {
            case "application/pdf":
                return "pdf";
            case "text/csv":
                return "csv";
            case "application/msword":
                return "doc";
            case "application/vnd.openxmlformats-officedocument.wordprocessingml.document":
                return "docx";
            case "application/vnd.ms-excel":
                return "xls";
            case "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet":
                return "xlsx";
            case "text/html":
                return "html";
            case "text/plain":
                return "txt";
            case "text/markdown":
                return "md";
            default:
                throw new UnsupportedFunctionalityException(
                    "file mime type: " + mediaType,
                    "Unsupported file mime type: "
                        + mediaType
                        + ", expected one of: application/pdf, text/csv, application/msword, application/vnd.openxmlformats-officedocument.wordprocessingml.document, application/vnd.ms-excel, application/vnd.openxmlformats-officedocument.spreadsheetml.sheet, text/html, text/plain, text/markdown"
                );
        }
    }

    private static string SanitizeDocumentName(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return string.Empty;
        }

        var name = fileName!;
        // Upstream stripFileExtension cuts at the first dot.
        var dot = name.IndexOf('.');
        if (dot >= 0)
        {
            name = name.Substring(0, dot);
        }

        var builder = new StringBuilder(name.Length);
        var pendingSpace = false;
        foreach (var character in name)
        {
            if (character == ' ' || character == '\t' || character == '\n' || character == '\r')
            {
                pendingSpace = builder.Length > 0;
                continue;
            }

            var allowed =
                (character >= 'a' && character <= 'z')
                || (character >= 'A' && character <= 'Z')
                || (character >= '0' && character <= '9')
                || character == '('
                || character == ')'
                || character == '['
                || character == ']'
                || character == '-';
            if (!allowed)
            {
                continue;
            }

            if (pendingSpace)
            {
                builder.Append(' ');
                pendingSpace = false;
            }

            builder.Append(character);
            if (builder.Length >= 200)
            {
                break;
            }
        }

        return builder.ToString().Trim();
    }

    private static string SanitizeToolName(string toolName)
    {
        if (string.IsNullOrEmpty(toolName))
        {
            return "_";
        }

        var builder = new StringBuilder(toolName.Length);
        foreach (var character in toolName)
        {
            if (
                (character >= 'a' && character <= 'z')
                || (character >= 'A' && character <= 'Z')
                || (character >= '0' && character <= '9')
                || character == '_'
                || character == '-'
            )
            {
                builder.Append(character);
            }
        }

        return builder.Length == 0 ? "_" : builder.ToString();
    }

    private static JsonNode ToolInput(string argumentsJson)
    {
        if (string.IsNullOrWhiteSpace(argumentsJson))
        {
            return new JsonObject();
        }

        try
        {
            var node = SecureJson.ParseNode(argumentsJson);
            if (node is JsonObject)
            {
                return node;
            }

            return new JsonObject { ["rawInvalidInput"] = node };
        }
        catch (System.Text.Json.JsonException)
        {
            return new JsonObject { ["rawInvalidInput"] = argumentsJson };
        }
    }

    private static string TopLevel(string mediaType)
    {
        var slash = mediaType.IndexOf('/');
        return slash < 0 ? mediaType : mediaType.Substring(0, slash);
    }

    /// <summary>Upstream <c>getDocumentName</c>: sanitized names, <c>document-N</c> fallbacks, and a <c> (N)</c> suffix because Bedrock rejects duplicate names.</summary>
    private sealed class DocumentNames
    {
        private readonly HashSet<string> _used = new(StringComparer.Ordinal);
        private int _counter;

        public string Next(string? fileName)
        {
            var baseName = SanitizeDocumentName(fileName);
            if (baseName.Length == 0)
            {
                baseName =
                    "document-"
                    + (++_counter).ToString(System.Globalization.CultureInfo.InvariantCulture);
            }

            var name = baseName;
            for (var suffix = 2; _used.Contains(name); suffix++)
            {
                var suffixText =
                    " (" + suffix.ToString(System.Globalization.CultureInfo.InvariantCulture) + ")";
                var head =
                    baseName.Length > 200 - suffixText.Length
                        ? baseName.Substring(0, 200 - suffixText.Length)
                        : baseName;
                name = head.Trim() + suffixText;
            }

            _used.Add(name);
            return name;
        }
    }
}
