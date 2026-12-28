// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Alibaba;

/// <summary>Converts a prompt to Alibaba chat messages. Maps to <c>convertToAlibabaChatMessages</c>.</summary>
internal static class AlibabaChatMessages
{
    private const string ExecutionDeniedText = "Tool call execution denied.";

    public static JsonArray Convert(
        IReadOnlyList<ModelMessage> prompt,
        bool preserveThinking,
        AlibabaCacheControlValidator? cacheControlValidator = null
    )
    {
        var messages = new JsonArray();
        prompt ??= Array.Empty<ModelMessage>();
        var lastUserMessageIndex = -1;
        for (var i = prompt.Count - 1; i >= 0; i--)
        {
            if (prompt[i] is UserModelMessage)
            {
                lastUserMessageIndex = i;
                break;
            }
        }

        for (var index = 0; index < prompt.Count; index++)
        {
            switch (prompt[index])
            {
                case SystemModelMessage system:
                    messages.Add(
                        new JsonObject
                        {
                            ["role"] = "system",
                            ["content"] = TextContent(
                                system.Content,
                                cacheControlValidator?.GetCacheControl(system.ProviderOptions)
                            ),
                        }
                    );
                    break;
                case UserModelMessage user:
                    messages.Add(
                        new JsonObject
                        {
                            ["role"] = "user",
                            ["content"] = MapUserContent(
                                user,
                                cacheControlValidator,
                                cacheControlValidator?.GetCacheControl(user.ProviderOptions)
                            ),
                        }
                    );
                    break;
                case AssistantModelMessage assistant:
                    var assistantCacheControl = cacheControlValidator?.GetCacheControl(
                        assistant.ProviderOptions
                    );
                    if (
                        MapAssistant(
                            assistant,
                            preserveThinking || index > lastUserMessageIndex,
                            assistantCacheControl
                        ) is
                        { } mapped
                    )
                    {
                        messages.Add(mapped);
                    }

                    break;
                case ToolModelMessage tool:
                    var toolCacheControl = cacheControlValidator?.GetCacheControl(
                        tool.MessageProviderOptions
                    );
                    var results = tool.Results;
                    for (var i = 0; i < results.Count; i++)
                    {
                        var partCacheControl = cacheControlValidator?.GetCacheControl(
                            results[i].ProviderOptions
                        ) ?? (i == results.Count - 1 ? toolCacheControl : null);
                        messages.Add(
                            new JsonObject
                            {
                                ["role"] = "tool",
                                ["tool_call_id"] = results[i].ToolCallId,
                                ["content"] = TextContent(
                                    ToolContent(results[i]),
                                    partCacheControl
                                ),
                            }
                        );
                    }

                    break;
                case ToolApprovalResponseModelMessage:
                    break;
                default:
                    throw new AiSdkException("Unsupported role: " + prompt[index].Role + ".");
            }
        }

        return messages;
    }

    // A plain string, or one text block that carries the cache control.
    private static JsonNode? TextContent(string text, JsonNode? cacheControl)
    {
        return cacheControl == null
            ? JsonValue.Create(text)
            : new JsonArray(
                new JsonObject
                {
                    ["type"] = "text",
                    ["text"] = text,
                    ["cache_control"] = cacheControl,
                }
            );
    }

    private static JsonArray MapUserContent(
        UserModelMessage user,
        AlibabaCacheControlValidator? cacheControlValidator,
        JsonNode? messageCacheControl
    )
    {
        var parts = new JsonArray();
        for (var i = 0; i < user.Content.Count; i++)
        {
            var part = user.Content[i];
            var providerOptions = part switch
            {
                TextContentPart text => text.ProviderOptions,
                FileContentPart file => file.ProviderOptions,
                _ => null,
            };
            var partCacheControl = cacheControlValidator?.GetCacheControl(providerOptions)
                ?? (i == user.Content.Count - 1 ? messageCacheControl : null);
            var mapped = part switch
            {
                TextContentPart text => new JsonObject { ["type"] = "text", ["text"] = text.Text },
                FileContentPart file => MapFile(file),
                _ => null,
            };
            if (mapped == null)
            {
                continue;
            }

            if (partCacheControl != null)
            {
                mapped["cache_control"] = partCacheControl;
            }

            parts.Add(mapped);
        }

        return parts;
    }

    // Maps to getAlibabaAudioFormat.
    private static string GetAlibabaAudioFormat(string mediaType)
    {
        switch (mediaType)
        {
            case "audio/mp3":
            case "audio/mpeg":
                return "mp3";
            case "audio/vnd.wave":
            case "audio/wave":
            case "audio/x-wav":
                return "wav";
            default:
                return mediaType.Substring("audio/".Length);
        }
    }

    private static JsonObject MapFile(FileContentPart file)
    {
        if (file.Text != null)
        {
            throw OpenAICompatibleChat.Unsupported("text file parts");
        }

        if (file.Url == null && file.Data == null)
        {
            throw OpenAICompatibleChat.Unsupported("file parts with provider references");
        }

        var mediaType = file.MediaType ?? string.Empty;
        var topLevelMediaType = MediaTypes.GetTopLevelMediaType(mediaType);
        if (topLevelMediaType == "audio")
        {
            return new JsonObject
            {
                ["type"] = "input_audio",
                ["input_audio"] = new JsonObject
                {
                    // Model Studio expects inline audio as a data URL with an empty media type;
                    // "format" carries it.
                    ["data"] =
                        file.Url != null && file.Data == null
                            ? file.Url
                            : "data:;base64,"
                                + System.Convert.ToBase64String(file.Data ?? Array.Empty<byte>()),
                    ["format"] = GetAlibabaAudioFormat(
                        MediaTypes.ResolveFullMediaType(mediaType, file.Data)
                    ),
                },
            };
        }

        if (topLevelMediaType != "image" && topLevelMediaType != "video")
        {
            throw OpenAICompatibleChat.Unsupported(
                "Only image, audio, and video file parts are supported"
            );
        }

        // Maps to formatFileUrl: a URL passes through, inline data gets its full media type.
        var url =
            file.Url != null && file.Data == null
                ? file.Url
                : "data:"
                    + MediaTypes.ResolveFullMediaType(mediaType, file.Data)
                    + ";base64,"
                    + System.Convert.ToBase64String(file.Data ?? Array.Empty<byte>());
        var type = topLevelMediaType == "video" ? "video_url" : "image_url";
        return new JsonObject
        {
            ["type"] = type,
            [type] = new JsonObject { ["url"] = url },
        };
    }

    // Reasoning from the current round (after the last user message) always accompanies tool calls.
    // Earlier rounds are replayed only when preserved thinking is enabled.
    private static JsonObject? MapAssistant(
        AssistantModelMessage assistant,
        bool includeReasoning,
        JsonNode? cacheControl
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
                case AssistantToolCallPart callPart:
                    toolCalls.Add(
                        new JsonObject
                        {
                            ["id"] = callPart.ToolCall.ToolCallId,
                            ["type"] = "function",
                            ["function"] = new JsonObject
                            {
                                ["name"] = callPart.ToolCall.ToolName,
                                ["arguments"] = callPart.ToolCall.ArgumentsJson ?? string.Empty,
                            },
                        }
                    );
                    break;
                case AssistantReasoningPart reasoningPart when includeReasoning:
                    reasoning.Append(reasoningPart.Text);
                    break;
            }
        }

        if (text.Length == 0 && toolCalls.Count == 0 && reasoning.Length == 0)
        {
            return null;
        }

        var reasoningOnly = text.Length == 0 && toolCalls.Count == 0;
        var message = new JsonObject
        {
            ["role"] = "assistant",
            ["content"] =
                reasoningOnly ? null
                : cacheControl != null ? TextContent(text.ToString(), cacheControl)
                : text.Length > 0 ? JsonValue.Create(text.ToString())
                : null,
        };
        if (reasoning.Length > 0)
        {
            message["reasoning_content"] = reasoning.ToString();
        }

        if (toolCalls.Count > 0)
        {
            message["tool_calls"] = toolCalls;
        }

        return message;
    }

    private static string ToolContent(ToolModelMessage tool)
    {
        return tool.OutputType == "execution-denied"
            ? tool.ExecutionDeniedReason ?? ExecutionDeniedText
            : tool.OutputJson;
    }
}
