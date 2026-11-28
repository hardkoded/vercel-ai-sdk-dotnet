// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAICompatible;

/// <summary>Converts a prompt to Chat Completions messages. Maps to <c>convert-to-openai-compatible-chat-messages.ts</c>.</summary>
internal static class ConvertToOpenAICompatibleChatMessages
{
    private static readonly JsonSerializerOptions s_compactOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>
    /// Returns the tool call arguments as JSON text: valid JSON is kept as it is and any other text is sent as a JSON string.
    /// Maps to <c>serializeToolCallArguments</c>.
    /// </summary>
    public static string SerializeToolCallArguments(string input)
    {
        try
        {
            SecureJson.Parse(input);
            return input;
        }
        catch (JsonException)
        {
            return JsonSerializer.Serialize(input, s_compactOptions);
        }
    }

    /// <summary>Converts the prompt. Maps to <c>convertToOpenAICompatibleChatMessages</c>.</summary>
    public static JsonArray Convert(
        IReadOnlyList<ModelMessage> prompt,
        string provider = "openaiCompatible",
        string providerOptionsKey = "google",
        bool supportsMultiPartToolContent = false
    )
    {
        var messages = new JsonArray();
        if (prompt == null)
        {
            return messages;
        }

        foreach (var message in ToolModelMessage.Flatten(prompt))
        {
            switch (message)
            {
                case SystemModelMessage system:
                {
                    var json = new JsonObject { ["role"] = "system", ["content"] = system.Content };
                    AddMetadata(json, system.ProviderOptions);
                    messages.Add(json);
                    break;
                }

                case UserModelMessage user:
                {
                    var json = new JsonObject { ["role"] = "user" };
                    if (user.Content.Count == 1 && user.Content[0] is TextContentPart only)
                    {
                        json["content"] = only.Text;
                        AddMetadata(json, only.ProviderOptions);
                    }
                    else
                    {
                        var parts = new JsonArray();
                        foreach (var part in user.Content)
                        {
                            if (part is TextContentPart text)
                            {
                                parts.Add(ConvertText(text));
                            }
                            else if (part is FileContentPart file)
                            {
                                parts.Add(ConvertFile(file, provider));
                            }
                        }

                        json["content"] = parts;
                        AddMetadata(json, user.ProviderOptions);
                    }

                    messages.Add(json);
                    break;
                }

                case AssistantModelMessage assistant:
                    messages.Add(ConvertAssistant(assistant, providerOptionsKey));
                    break;
                case ToolModelMessage tool:
                {
                    var json = new JsonObject
                    {
                        ["role"] = "tool",
                        ["tool_call_id"] = tool.ToolCallId,
                        ["content"] = ConvertToolOutput(
                            tool,
                            provider,
                            supportsMultiPartToolContent
                        ),
                    };
                    AddMetadata(json, tool.ProviderOptions);
                    messages.Add(json);
                    break;
                }

                case ToolApprovalResponseModelMessage:
                    break;
                default:
                    throw new AiSdkException("Unsupported role: " + message?.Role + ".");
            }
        }

        return messages;
    }

    /// <summary>Copies <c>providerOptions.openaiCompatible</c> onto the message. Maps to <c>getOpenAIMetadata</c>.</summary>
    private static void AddMetadata(
        JsonObject target,
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        if (
            providerOptions != null
            && providerOptions.TryGetValue("openaiCompatible", out var metadata)
            && metadata.ValueKind == JsonValueKind.Object
        )
        {
            foreach (var property in metadata.EnumerateObject())
            {
                target[property.Name] = JsonNode.Parse(property.Value.GetRawText());
            }
        }
    }

    private static string? GetAudioFormat(string mediaType)
    {
        return mediaType switch
        {
            "audio/wav" => "wav",
            "audio/mp3" or "audio/mpeg" => "mp3",
            _ => null,
        };
    }

    private static JsonObject ConvertText(TextContentPart text)
    {
        var json = new JsonObject { ["type"] = "text", ["text"] = text.Text };
        AddMetadata(json, text.ProviderOptions);
        return json;
    }

    /// <summary>Maps to <c>convertToOpenAICompatibleContentPart</c>.</summary>
    private static JsonObject ConvertFile(FileContentPart part, string provider)
    {
        var json = ConvertFileCore(part, provider);
        AddMetadata(json, part.ProviderOptions);
        return json;
    }

    private static JsonObject ConvertFileCore(FileContentPart part, string provider)
    {
        if (part.ProviderReference != null)
        {
            return new JsonObject
            {
                ["type"] = "file",
                ["file"] = new JsonObject
                {
                    ["file_id"] = ProviderReferences.ResolveProviderReference(
                        part.ProviderReference,
                        provider
                    ),
                },
            };
        }

        if (part.Text != null)
        {
            if (MediaTypes.GetTopLevelMediaType(part.MediaType ?? string.Empty) == "text")
            {
                return new JsonObject { ["type"] = "text", ["text"] = part.Text };
            }

            throw OpenAICompatibleChat.Unsupported("text file parts");
        }

        var isUrl = part.Url != null && part.Data == null;
        var mediaType = part.MediaType ?? string.Empty;
        var topLevel = MediaTypes.GetTopLevelMediaType(mediaType);

        if (topLevel == "image")
        {
            return new JsonObject
            {
                ["type"] = "image_url",
                ["image_url"] = new JsonObject { ["url"] = ConvertUrl(part, isUrl) },
            };
        }

        if (topLevel == "video")
        {
            return new JsonObject
            {
                ["type"] = "video_url",
                ["video_url"] = new JsonObject { ["url"] = ConvertUrl(part, isUrl) },
            };
        }

        if (topLevel == "audio")
        {
            if (isUrl)
            {
                throw OpenAICompatibleChat.Unsupported("audio file parts with URLs");
            }

            var fullMediaType = MediaTypes.ResolveFullMediaType(mediaType, part.Data);
            var format = GetAudioFormat(fullMediaType);
            if (format == null)
            {
                throw OpenAICompatibleChat.Unsupported("audio media type " + fullMediaType);
            }

            return new JsonObject
            {
                ["type"] = "input_audio",
                ["input_audio"] = new JsonObject
                {
                    ["data"] = System.Convert.ToBase64String(part.Data ?? []),
                    ["format"] = format,
                },
            };
        }

        if (topLevel == "application")
        {
            if (isUrl)
            {
                throw OpenAICompatibleChat.Unsupported("PDF file parts with URLs");
            }

            var fullMediaType = MediaTypes.ResolveFullMediaType(mediaType, part.Data);
            if (fullMediaType != "application/pdf")
            {
                throw OpenAICompatibleChat.Unsupported("file part media type " + fullMediaType);
            }

            return new JsonObject
            {
                ["type"] = "file",
                ["file"] = new JsonObject
                {
                    ["filename"] = part.FileName ?? "document.pdf",
                    ["file_data"] =
                        "data:application/pdf;base64,"
                        + System.Convert.ToBase64String(part.Data ?? []),
                },
            };
        }

        if (topLevel == "text")
        {
            return new JsonObject
            {
                ["type"] = "text",
                ["text"] = isUrl ? part.Url : Encoding.UTF8.GetString(part.Data ?? []),
            };
        }

        throw OpenAICompatibleChat.Unsupported("file part media type " + mediaType);
    }

    private static string? ConvertUrl(FileContentPart part, bool isUrl)
    {
        if (isUrl)
        {
            return part.Url;
        }

        return "data:"
            + MediaTypes.ResolveFullMediaType(part.MediaType ?? string.Empty, part.Data)
            + ";base64,"
            + System.Convert.ToBase64String(part.Data ?? []);
    }

    /// <summary>Maps to <c>convertToolContentPart</c>.</summary>
    private static JsonObject ConvertToolContentPart(UserContentPart part, string provider)
    {
        return part switch
        {
            TextContentPart text => ConvertText(text),
            FileContentPart file => ConvertFile(file, provider),
            _ => throw OpenAICompatibleChat.Unsupported("custom tool content parts"),
        };
    }

    private static JsonNode? ConvertToolOutput(
        ToolModelMessage tool,
        string provider,
        bool supportsMultiPartToolContent
    )
    {
        if (tool.OutputType == "execution-denied")
        {
            return tool.ExecutionDeniedReason ?? "Tool call execution denied.";
        }

        if (supportsMultiPartToolContent && tool.OutputContent != null)
        {
            var parts = new JsonArray();
            foreach (var part in tool.OutputContent)
            {
                parts.Add(ConvertToolContentPart(part, provider));
            }

            return parts;
        }

        return tool.OutputJson;
    }

    private static JsonObject ConvertAssistant(
        AssistantModelMessage assistant,
        string providerOptionsKey
    )
    {
        var text = new StringBuilder();
        var reasoning = new StringBuilder();
        var toolCalls = new JsonArray();
        foreach (var part in assistant.Parts)
        {
            switch (part)
            {
                case AssistantTextPart textPart:
                    text.Append(textPart.Text);
                    break;
                case AssistantReasoningPart reasoningPart:
                    reasoning.Append(reasoningPart.Text);
                    break;
                case AssistantToolCallPart call:
                {
                    var tool = new JsonObject
                    {
                        ["id"] = call.ToolCall.ToolCallId,
                        ["type"] = "function",
                        ["function"] = new JsonObject
                        {
                            ["name"] = call.ToolCall.ToolName,
                            ["arguments"] = SerializeToolCallArguments(
                                call.ToolCall.ArgumentsJson ?? string.Empty
                            ),
                        },
                    };
                    AddMetadata(tool, call.ProviderOptions);
                    var thoughtSignature = ReadThoughtSignature(
                        call.ProviderOptions,
                        providerOptionsKey
                    );
                    if (!string.IsNullOrEmpty(thoughtSignature))
                    {
                        tool["extra_content"] = new JsonObject
                        {
                            ["google"] = new JsonObject
                            {
                                ["thought_signature"] = thoughtSignature,
                            },
                        };
                    }

                    toolCalls.Add(tool);
                    break;
                }
            }
        }

        var json = new JsonObject
        {
            ["role"] = "assistant",
            ["content"] =
                toolCalls.Count > 0 && text.Length == 0 ? null : JsonValue.Create(text.ToString()),
        };
        if (reasoning.Length > 0)
        {
            json["reasoning_content"] = reasoning.ToString();
        }

        if (toolCalls.Count > 0)
        {
            json["tool_calls"] = toolCalls;
        }

        AddMetadata(json, assistant.ProviderOptions);
        return json;
    }

    private static string? ReadThoughtSignature(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        string providerOptionsKey
    )
    {
        if (providerOptions == null)
        {
            return null;
        }

        var signature = ReadSignature(providerOptions, providerOptionsKey);
        return signature ?? ReadSignature(providerOptions, "google");
    }

    private static string? ReadSignature(
        IReadOnlyDictionary<string, JsonElement> providerOptions,
        string key
    )
    {
        if (
            string.IsNullOrEmpty(key)
            || !providerOptions.TryGetValue(key, out var bag)
            || bag.ValueKind != JsonValueKind.Object
            || !bag.TryGetProperty("thoughtSignature", out var signature)
            || signature.ValueKind == JsonValueKind.Null
        )
        {
            return null;
        }

        return signature.ValueKind == JsonValueKind.String
            ? signature.GetString()
            : signature.GetRawText();
    }
}
