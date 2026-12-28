// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Perplexity;

/// <summary>Port of <c>convert-to-perplexity-input.ts</c>.</summary>
internal static class PerplexityInput
{
    public static (JsonArray Input, List<CallWarning> Warnings) ConvertToPerplexityInput(
        IReadOnlyList<ModelMessage> prompt
    )
    {
        var input = new JsonArray();
        var warnings = new List<CallWarning>();
        foreach (var message in ToolModelMessage.Flatten(prompt))
        {
            switch (message)
            {
                case SystemModelMessage system:
                    input.Add(
                        new JsonObject
                        {
                            ["type"] = "message",
                            ["role"] = "system",
                            ["content"] = system.Content,
                        }
                    );
                    break;
                case UserModelMessage user:
                    input.Add(ConvertUser(user));
                    break;
                case AssistantModelMessage assistant:
                    ConvertAssistant(assistant, input, warnings);
                    break;
                case ToolModelMessage tool:
                    input.Add(
                        FunctionOutput(
                            tool.ToolCallId,
                            tool.ToolName,
                            SerializeToolOutput(tool),
                            tool.ProviderMetadata
                        )
                    );
                    break;
                case ToolApprovalResponseModelMessage:
                    throw new UnsupportedFunctionalityException(
                        "tool approval responses",
                        "'tool approval responses' functionality not supported."
                    );
                default:
                    throw new AiSdkException("Unsupported prompt role '" + message.Role + "'.");
            }
        }

        return (input, warnings);
    }

    private static JsonObject ConvertUser(UserModelMessage user)
    {
        var parts = new JsonArray();
        var textOnly = true;
        foreach (var part in user.Content)
        {
            switch (part)
            {
                case TextContentPart textPart:
                    parts.Add(new JsonObject { ["type"] = "input_text", ["text"] = textPart.Text });
                    break;
                case FileContentPart file:
                    textOnly = false;
                    parts.Add(
                        new JsonObject { ["type"] = "input_image", ["image_url"] = ImageUrl(file) }
                    );
                    break;
                default:
                    throw new AiSdkException("Unsupported user content part.");
            }
        }

        if (!textOnly)
        {
            return new JsonObject
            {
                ["type"] = "message",
                ["role"] = "user",
                ["content"] = parts,
            };
        }

        var text = string.Empty;
        foreach (var part in user.Content)
        {
            if (part is TextContentPart textPart)
            {
                text += textPart.Text;
            }
        }

        return new JsonObject
        {
            ["type"] = "message",
            ["role"] = "user",
            ["content"] = text,
        };
    }

    private static void ConvertAssistant(
        AssistantModelMessage assistant,
        JsonArray input,
        List<CallWarning> warnings
    )
    {
        if (!string.IsNullOrEmpty(assistant.Text))
        {
            input.Add(
                new JsonObject
                {
                    ["type"] = "message",
                    ["role"] = "assistant",
                    ["content"] = assistant.Text,
                }
            );
        }

        if (!string.IsNullOrEmpty(assistant.Reasoning))
        {
            warnings.Add(new CallWarning("unsupported", "reasoning content in prompt", null));
        }

        foreach (var call in assistant.ToolCalls)
        {
            var item = new JsonObject
            {
                ["type"] = "function_call",
                ["call_id"] = call.ToolCallId,
                ["name"] = call.ToolName,
                ["arguments"] = string.IsNullOrEmpty(call.ArgumentsJson)
                    ? "{}"
                    : call.ArgumentsJson,
            };
            var signature = PerplexityAgent.ThoughtSignature(call.ProviderMetadata);
            if (!string.IsNullOrEmpty(signature))
            {
                item["thought_signature"] = signature;
            }

            input.Add(item);
        }
    }

    private static string SerializeToolOutput(ToolModelMessage tool)
    {
        if (tool.OutputType == "execution-denied")
        {
            return tool.ExecutionDeniedReason ?? "Tool call execution denied.";
        }

        if (tool.OutputContent is null)
        {
            return tool.OutputJson;
        }

        var text = new System.Text.StringBuilder();
        foreach (var part in tool.OutputContent)
        {
            if (part is not TextContentPart)
            {
                throw new UnsupportedFunctionalityException(
                    "file and custom tool result content",
                    "'file and custom tool result content' functionality not supported."
                );
            }
        }

        foreach (var part in tool.OutputContent)
        {
            text.Append(((TextContentPart)part).Text);
        }

        return text.ToString();
    }

    private static JsonObject FunctionOutput(
        string callId,
        string name,
        string output,
        JsonElement? metadata
    )
    {
        var item = new JsonObject
        {
            ["type"] = "function_call_output",
            ["call_id"] = callId,
            ["name"] = name,
            ["output"] = output ?? "null",
        };
        var signature = PerplexityAgent.ThoughtSignature(metadata);
        if (!string.IsNullOrEmpty(signature))
        {
            item["thought_signature"] = signature;
        }

        return item;
    }

    private static string ImageUrl(FileContentPart file)
    {
        var top = TopLevelMediaType(file.MediaType);
        if (!string.Equals(top, "image", StringComparison.OrdinalIgnoreCase))
        {
            if (
                string.Equals(top, "video", StringComparison.OrdinalIgnoreCase)
                || IsPdf(file.MediaType)
            )
            {
                throw new UnsupportedFunctionalityException(
                    "file part media type " + file.MediaType,
                    "The Perplexity Agent API has no equivalent for Sonar PDF or video input (file part media type "
                        + file.MediaType
                        + ")."
                );
            }

            throw new AiSdkException("Unsupported file part media type " + file.MediaType + ".");
        }

        if (file.Data != null)
        {
            return "data:"
                + DataMediaType(file.MediaType)
                + ";base64,"
                + Convert.ToBase64String(file.Data);
        }

        if (!string.IsNullOrEmpty(file.Url))
        {
            return file.Url!;
        }

        throw new AiSdkException("Image input requires a URL or inline bytes.");
    }

    private static string TopLevelMediaType(string? mediaType)
    {
        var value = mediaType ?? string.Empty;
        var semi = value.IndexOf(';');
        if (semi >= 0)
        {
            value = value.Substring(0, semi);
        }

        value = value.Trim();
        var slash = value.IndexOf('/');
        return (slash < 0 ? value : value.Substring(0, slash)).Trim();
    }

    private static string DataMediaType(string? mediaType)
    {
        var value = (mediaType ?? string.Empty).Trim();
        var semi = value.IndexOf(';');
        if (semi >= 0)
        {
            value = value.Substring(0, semi).Trim();
        }

        return value.IndexOf('/') < 0 ? "image/png" : value;
    }

    private static bool IsPdf(string? mediaType)
    {
        var value = mediaType ?? string.Empty;
        return value.IndexOf("pdf", StringComparison.OrdinalIgnoreCase) >= 0;
    }
}
