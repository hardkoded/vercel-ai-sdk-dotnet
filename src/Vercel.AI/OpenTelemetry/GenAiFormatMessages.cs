// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.GenerateText;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenTelemetry;

/// <summary>Maps to <c>gen-ai-format-messages.ts</c>. Each method returns the GenAI SemConv value of a message list.</summary>
internal static class GenAiFormatMessages
{
    /// <summary>Maps to <c>formatSystemInstructions</c>.</summary>
    public static List<Dictionary<string, object?>> FormatSystemInstructions(Instructions system) =>
        system.Text is { } text
            ? [TextInstruction(text)]
            : [.. (system.Messages ?? []).Select(message => TextInstruction(message.Content))];

    /// <summary>Maps to <c>formatModelMessages</c>.</summary>
    public static List<Dictionary<string, object?>> FormatModelMessages(
        string? prompt,
        IReadOnlyList<ModelMessage>? messages
    )
    {
        var result = new List<Dictionary<string, object?>>();
        if (prompt is not null)
        {
            result.Add(Message("user", [Text(prompt)]));
        }

        if (messages is not null)
        {
            foreach (var message in messages)
            {
                result.AddRange(ConvertModelMessageToSemConv(message));
            }
        }

        return result;
    }

    /// <summary>Maps to <c>formatModelMessages</c> when <c>prompt</c> is a message list.</summary>
    public static List<Dictionary<string, object?>> FormatModelMessages(
        IReadOnlyList<ModelMessage>? prompt,
        IReadOnlyList<ModelMessage>? messages
    ) =>
        [
            .. FormatModelMessages((string?)null, prompt),
            .. FormatModelMessages((string?)null, messages),
        ];

    /// <summary>Maps to <c>formatInputMessages</c> for the prompt messages of a model call.</summary>
    public static List<Dictionary<string, object?>> FormatInputMessages(
        IEnumerable<ModelMessage> prompt
    ) => [.. prompt.SelectMany(ConvertModelMessageToSemConv)];

    /// <summary>Maps to <c>extractSystemFromPrompt</c>.</summary>
    public static string? ExtractSystemFromPrompt(IEnumerable<ModelMessage> prompt) =>
        prompt.OfType<SystemModelMessage>().FirstOrDefault()?.Content;

    /// <summary>Maps to <c>formatOutputContent</c>. Parts keep the order the model produced them in.</summary>
    public static List<Dictionary<string, object?>> FormatOutputContent(
        IEnumerable<GeneratedContent> content,
        FinishReason finishReason
    )
    {
        var parts = new List<Dictionary<string, object?>>();
        foreach (var part in content)
        {
            switch (part)
            {
                case GeneratedText text:
                    // Empty text without provider metadata is skipped, like in the response messages.
                    if (text.Text.Length > 0 || text.ProviderMetadata is not null)
                    {
                        parts.Add(FormatTextPart("assistant", text.Text, text.ProviderMetadata));
                    }

                    break;
                case GeneratedReasoning reasoning:
                    parts.Add(Reasoning(reasoning.Text));
                    break;
                case GeneratedFile file:
                    parts.Add(File(file.MediaType, null, Convert.ToBase64String(file.Data)));
                    break;
                case GeneratedFileUrl file:
                    parts.Add(Uri(Modality(file.MediaType), file.MediaType, file.Url.ToString()));
                    break;
                case GeneratedReasoningFile file:
                    parts.Add(File(file.MediaType, null, Convert.ToBase64String(file.Data)));
                    break;
                case GeneratedReasoningFileUrl file:
                    parts.Add(Uri(Modality(file.MediaType), file.MediaType, file.Url.ToString()));
                    break;
                case GeneratedCustom custom:
                    parts.Add(Custom(custom.Kind));
                    break;
                case GeneratedToolCall call:
                    parts.Add(ToolCall(call.ToolCallId, call.ToolName, call.ArgumentsJson));
                    break;
                case GeneratedToolResult result:
                    parts.Add(
                        new(StringComparer.Ordinal)
                        {
                            ["type"] = "tool_call_response",
                            ["id"] = result.ToolCallId,
                            ["response"] =
                                !result.IsError ? ParseJson(result.ResultJson)
                                : result.ProviderExecuted ? ParseJson(result.ResultJson)
                                : ErrorMessage.GetErrorMessage(
                                    result.Error ?? (object)result.ResultJson
                                ),
                        }
                    );
                    break;
                case GeneratedToolApprovalRequest request:
                    parts.Add(
                        new(StringComparer.Ordinal)
                        {
                            ["type"] = "tool_approval_request",
                            ["approval_id"] = request.ApprovalId,
                            ["tool_call_id"] = request.ToolCall?.ToolCallId ?? request.ToolCallId,
                            ["reason"] = request.Reason,
                        }
                    );
                    break;
                case GeneratedToolApprovalResponse response:
                    parts.Add(
                        new(StringComparer.Ordinal)
                        {
                            ["type"] = "tool_approval_response",
                            ["approval_id"] = response.ApprovalId,
                            ["approved"] = response.Approved,
                            ["reason"] = response.Reason,
                        }
                    );
                    break;
                case GeneratedSource or GeneratedDocumentSource:
                    // Sources are response metadata, not message parts.
                    break;
                default:
                    parts.Add(new(StringComparer.Ordinal) { ["type"] = part.Type });
                    break;
            }
        }

        return [AssistantMessage(parts, finishReason)];
    }

    /// <summary>
    /// Maps to <c>formatOutputMessages</c>. Upstream deprecates it in favor of <see cref="FormatOutputContent"/>: it groups the parts by
    /// type and does not keep the order they were produced in.
    /// </summary>
    public static List<Dictionary<string, object?>> FormatOutputMessages(
        string? text,
        IEnumerable<string?>? reasoning,
        IEnumerable<GeneratedToolCall>? toolCalls,
        IEnumerable<GeneratedToolResult>? toolResults,
        IEnumerable<(string MediaType, string Base64)>? files,
        FinishReason finishReason
    )
    {
        var parts = new List<Dictionary<string, object?>>();
        foreach (var item in reasoning ?? [])
        {
            if (!string.IsNullOrEmpty(item))
            {
                parts.Add(Reasoning(item!));
            }
        }

        if (!string.IsNullOrEmpty(text))
        {
            parts.Add(Text(text!));
        }

        foreach (var call in toolCalls ?? [])
        {
            parts.Add(ToolCall(call.ToolCallId, call.ToolName, call.ArgumentsJson));
        }

        foreach (var result in toolResults ?? [])
        {
            parts.Add(
                new(StringComparer.Ordinal)
                {
                    ["type"] = "tool_call_response",
                    ["id"] = result.ToolCallId,
                    ["response"] = ParseJson(result.ResultJson),
                }
            );
        }

        foreach (var file in files ?? [])
        {
            parts.Add(Blob(Modality(file.MediaType), file.MediaType, file.Base64));
        }

        return [AssistantMessage(parts, finishReason)];
    }

    /// <summary>Maps to <c>formatObjectOutputMessages</c>.</summary>
    public static List<Dictionary<string, object?>> FormatObjectOutputMessages(
        string objectText,
        FinishReason finishReason
    ) => [AssistantMessage([Text(objectText)], finishReason)];

    /// <summary>Maps to <c>mapFinishReason</c>.</summary>
    private static string MapFinishReason(FinishReason finishReason) =>
        finishReason switch
        {
            FinishReason.Length => "length",
            FinishReason.ContentFilter => "content_filter",
            FinishReason.ToolCalls => "tool_call",
            FinishReason.Error => "error",
            FinishReason.Interrupted => "interrupted",
            _ => "stop",
        };

    private static Dictionary<string, object?> AssistantMessage(
        List<Dictionary<string, object?>> parts,
        FinishReason finishReason
    ) =>
        new(StringComparer.Ordinal)
        {
            ["role"] = "assistant",
            ["parts"] = parts,
            ["finish_reason"] = MapFinishReason(finishReason),
        };

    private static Dictionary<string, object?> Reasoning(string content) =>
        new(StringComparer.Ordinal) { ["type"] = "reasoning", ["content"] = content };

    private static Dictionary<string, object?> Custom(string kind) =>
        new(StringComparer.Ordinal) { ["type"] = "custom", ["kind"] = kind };

    private static Dictionary<string, object?> ToolCall(
        string id,
        string name,
        string argumentsJson
    ) =>
        new(StringComparer.Ordinal)
        {
            ["type"] = "tool_call",
            ["id"] = id,
            ["name"] = name,
            ["arguments"] = ParseJson(argumentsJson),
        };

    private static Dictionary<string, object?> TextInstruction(string content) =>
        new(StringComparer.Ordinal) { ["type"] = "text", ["content"] = content };

    private static Dictionary<string, object?> Text(string content) =>
        new(StringComparer.Ordinal) { ["type"] = "text", ["content"] = content };

    /// <summary>
    /// Maps to <c>formatTextPart</c>. Compaction summaries keep the text part shape and gain only the compaction
    /// marker; every other provider metadata stays out of the recorded messages. Anthropic only sends compaction blocks
    /// in assistant messages, so a marked part of another role is recorded as ordinary text.
    /// </summary>
    private static Dictionary<string, object?> FormatTextPart(
        string role,
        string text,
        JsonElement? partMetadata
    ) =>
        BuildTextPart(
            role,
            text,
            (JsonElement?)(
                partMetadata is { ValueKind: JsonValueKind.Object } metadata
                && metadata.TryGetProperty("anthropic", out var anthropic)
                    ? anthropic
                    : null
            )
        );

    private static Dictionary<string, object?> FormatTextPart(
        string role,
        string text,
        IReadOnlyDictionary<string, JsonElement>? partMetadata
    ) =>
        BuildTextPart(
            role,
            text,
            (JsonElement?)(
                partMetadata is not null && partMetadata.TryGetValue("anthropic", out var anthropic)
                    ? anthropic
                    : null
            )
        );

    private static Dictionary<string, object?> BuildTextPart(
        string role,
        string text,
        JsonElement? anthropic
    )
    {
        var part = Text(text);
        if (role == "assistant" && IsAnthropicCompaction(anthropic))
        {
            part["providerMetadata"] = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["anthropic"] = new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["type"] = "compaction",
                },
            };
        }

        return part;
    }

    /// <summary>
    /// Maps to <c>isAnthropicCompaction</c>: true when the <c>anthropic</c> entry of part provider metadata or provider
    /// options carries the context-compaction discriminator.
    /// </summary>
    private static bool IsAnthropicCompaction(JsonElement? anthropic) =>
        anthropic is { ValueKind: JsonValueKind.Object } value
        && value.TryGetProperty("type", out var type)
        && type.ValueKind == JsonValueKind.String
        && type.GetStringValue() == "compaction";

    private static Dictionary<string, object?> Message(
        string role,
        List<Dictionary<string, object?>> parts
    ) => new(StringComparer.Ordinal) { ["role"] = role, ["parts"] = parts };

    private static IEnumerable<Dictionary<string, object?>> ConvertModelMessageToSemConv(
        ModelMessage message
    )
    {
        switch (message)
        {
            case SystemModelMessage system:
                yield return Message("system", [Text(system.Content)]);
                break;
            case UserModelMessage user:
                yield return Message("user", [.. user.Content.Select(UserPart)]);
                break;
            case AssistantModelMessage assistant:
                yield return Message("assistant", [.. assistant.Parts.Select(AssistantPart)]);
                break;
            case ToolModelMessage tool:
                var parts = new List<Dictionary<string, object?>>();
                foreach (var part in tool.OrderedParts())
                {
                    if (part is ToolApprovalResponseModelMessage response)
                    {
                        parts.Add(ApprovalResponse(response));
                    }
                    else if (part is ToolModelMessage { ToolCallId.Length: > 0 } result)
                    {
                        parts.Add(ToolResult(result));
                    }
                }

                yield return Message("tool", parts);
                break;
            case ToolApprovalResponseModelMessage approval:
                yield return Message("tool", [ApprovalResponse(approval)]);
                break;
        }
    }

    private static Dictionary<string, object?> ApprovalResponse(
        ToolApprovalResponseModelMessage approval
    ) =>
        new(StringComparer.Ordinal)
        {
            ["type"] = "tool_approval_response",
            ["approval_id"] = approval.ApprovalId,
            ["approved"] = approval.Approved,
            ["reason"] = approval.Reason,
        };

    private static Dictionary<string, object?> ToolResult(ToolModelMessage result) =>
        new(StringComparer.Ordinal)
        {
            ["type"] = "tool_call_response",
            ["id"] = result.ToolCallId,
            ["response"] = ConvertToolResultOutputToResponse(result),
        };

    /// <summary>Maps to <c>convertToolResultOutputToResponse</c>.</summary>
    private static object? ConvertToolResultOutputToResponse(ToolModelMessage result) =>
        result.OutputType switch
        {
            "text" or "error-text" => result.OutputJson,
            "json" or "error-json" when result.OutputContent is { } content =>
                Gateway.V4Json.ToolContentOutput(content),
            "json" or "error-json" => ParseJson(result.OutputJson),
            "execution-denied" => new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["denied"] = true,
                ["reason"] = result.ExecutionDeniedReason,
            },
            _ => result.OutputJson,
        };

    private static object? ParseJson(string json)
    {
        try
        {
#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
            return JsonStrings.ParseDocument(json).RootElement.Clone();
#pragma warning restore RS0030
        }
        catch (JsonException)
        {
            return json;
        }
    }

    private static Dictionary<string, object?> AssistantPart(AssistantContentPart part) =>
        part switch
        {
            AssistantTextPart text => FormatTextPart("assistant", text.Text, text.ProviderOptions),
            AssistantReasoningPart reasoning => new(StringComparer.Ordinal)
            {
                ["type"] = "reasoning",
                ["content"] = reasoning.Text,
            },
            AssistantFilePart file => File(
                file.MediaType,
                file.Url,
                file.Base64 ?? (file.Data is { } data ? Convert.ToBase64String(data) : null)
            ),
            AssistantCustomPart custom => new(StringComparer.Ordinal)
            {
                ["type"] = "custom",
                ["kind"] = custom.Kind,
            },
            AssistantToolCallPart call => new(StringComparer.Ordinal)
            {
                ["type"] = "tool_call",
                ["id"] = call.ToolCall.ToolCallId,
                ["name"] = call.ToolCall.ToolName,
                ["arguments"] = ParseJson(call.ToolCall.ArgumentsJson),
            },
            AssistantToolResultPart result => new(StringComparer.Ordinal)
            {
                ["type"] = "tool_call_response",
                ["id"] = result.ToolCallId,
                ["response"] = ConvertToolResultOutputToResponse(result.Output),
            },
            AssistantToolApprovalRequestPart request => new(StringComparer.Ordinal)
            {
                ["type"] = "tool_approval_request",
                ["approval_id"] = request.ApprovalId,
                ["tool_call_id"] = request.ToolCallId,
                ["reason"] = request.Reason,
            },
            _ => new(StringComparer.Ordinal) { ["type"] = part.Type },
        };

    private static Dictionary<string, object?> UserPart(UserContentPart part) =>
        part switch
        {
            TextContentPart text => Text(text.Text),
            ImageUrlContentPart image => Uri("image", null, image.Url),
            ImageDataContentPart image => IsHttp(image.Data)
                ? Uri("image", image.MediaType, image.Data)
                : Blob("image", image.MediaType, image.Data),
            FileContentPart file => File(
                file.MediaType,
                file.Url,
                file.Data is { } data ? Convert.ToBase64String(data) : file.Text
            ),
            FileUrlContentPart file => Uri(Modality(file.MediaType), file.MediaType, file.Url),
            FileDataContentPart file => IsHttp(file.Data)
                ? Uri(Modality(file.MediaType), file.MediaType, file.Data)
                : Blob(Modality(file.MediaType), file.MediaType, file.Data),
            _ => new(StringComparer.Ordinal) { ["type"] = part.Type },
        };

    /// <summary>Maps to <c>convertFileDataToSemConv</c>.</summary>
    private static Dictionary<string, object?> File(
        string? mediaType,
        string? url,
        string? content
    ) =>
        url is not null ? Uri(Modality(mediaType), mediaType, url)
        : IsHttp(content) ? Uri(Modality(mediaType), mediaType, content!)
        : Blob(Modality(mediaType), mediaType, content ?? string.Empty);

    private static Dictionary<string, object?> Uri(
        string modality,
        string? mediaType,
        string uri
    ) =>
        new(StringComparer.Ordinal)
        {
            ["type"] = "uri",
            ["modality"] = modality,
            ["mime_type"] = mediaType,
            ["uri"] = uri,
        };

    private static Dictionary<string, object?> Blob(
        string modality,
        string? mediaType,
        string content
    ) =>
        new(StringComparer.Ordinal)
        {
            ["type"] = "blob",
            ["modality"] = modality,
            ["mime_type"] = mediaType,
            ["content"] = content,
        };

    private static bool IsHttp(string? data) =>
        data is not null
        && (
            data.StartsWith("http://", StringComparison.Ordinal)
            || data.StartsWith("https://", StringComparison.Ordinal)
        );

    /// <summary>Maps to <c>getModality</c>.</summary>
    private static string Modality(string? mediaType) =>
        string.IsNullOrEmpty(mediaType) ? "image"
        : mediaType.StartsWith("video/", StringComparison.Ordinal) ? "video"
        : mediaType.StartsWith("audio/", StringComparison.Ordinal) ? "audio"
        : "image";
}
