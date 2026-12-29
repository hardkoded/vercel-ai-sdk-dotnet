// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>One prompt message converted into an OpenAI chat message.</summary>
public sealed class OpenAIChatPromptMessage
{
    /// <summary>Creates a message.</summary>
    public OpenAIChatPromptMessage(string role)
    {
        Role = role;
    }

    /// <summary><c>system</c>, <c>user</c>, <c>assistant</c>, or <c>tool</c>.</summary>
    public string Role { get; }

    /// <summary>System text, or assistant text when there are no parts.</summary>
    public string? Text { get; set; }

    /// <summary>User or assistant parts.</summary>
    public IReadOnlyList<OpenAIChatPromptPart>? Parts { get; set; }

    /// <summary>Assistant tool calls.</summary>
    public IReadOnlyList<GeneratedToolCall>? ToolCalls { get; set; }

    /// <summary>Tool result id.</summary>
    public string? ToolCallId { get; set; }

    /// <summary>Tool result text.</summary>
    public string? ToolOutput { get; set; }

    /// <summary>
    /// Tool result type: <c>text</c>, <c>json</c>, <c>error-text</c>, <c>error-json</c>, or <c>execution-denied</c>.
    /// Error types are sent as <c>{"error": value}</c>. When it is null, <see cref="ToolOutput"/> is sent as is.
    /// </summary>
    public string? ToolOutputType { get; set; }

    /// <summary>Provider options for this message. The <c>openai</c> object is read.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }

    internal JsonElement? ProviderOptionsElement => OperationJson.ToElement(ProviderOptions);

    /// <summary>
    /// Message-level provider options of a tool message, where <c>openai.name</c> is read and then dropped with a warning.
    /// Other roles read <see cref="ProviderOptions"/>.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement>? MessageProviderOptions { get; set; }

    // A tool message with approval responses only. It is not sent, but its options are still read.
    internal bool ApprovalResponsesOnly { get; init; }
}

/// <summary>One user or assistant content part.</summary>
public sealed class OpenAIChatPromptPart
{
    /// <summary>Creates a part. <paramref name="type"/> is <c>text</c> or <c>file</c>.</summary>
    public OpenAIChatPromptPart(string type)
    {
        Type = type;
    }

    /// <summary>Part type.</summary>
    public string Type { get; }

    /// <summary>Text, when <see cref="Type"/> is <c>text</c>.</summary>
    public string? Text { get; set; }

    /// <summary>IANA media type for a file part.</summary>
    public string? MediaType { get; set; }

    /// <summary>Remote URL for a file part.</summary>
    public string? Url { get; set; }

    /// <summary>Inline file bytes.</summary>
    public byte[]? Data { get; set; }

    /// <summary>Base64 payload used as-is when <see cref="Data"/> is null.</summary>
    public string? Base64 { get; set; }

    /// <summary>OpenAI file id.</summary>
    public string? FileId { get; set; }

    /// <summary>File ids by provider. The <c>openai</c> entry is sent as the file id; a missing entry throws.</summary>
    public IReadOnlyDictionary<string, string>? ProviderReference { get; set; }

    /// <summary>File name for PDF data.</summary>
    public string? FileName { get; set; }

    /// <summary>Provider options for this part.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }

    internal JsonElement? ProviderOptionsElement => OperationJson.ToElement(ProviderOptions);
}

/// <summary>Chat Completions messages and the warnings produced while converting them.</summary>
public sealed class OpenAIChatMessageResult
{
    internal OpenAIChatMessageResult(JsonArray messages, IReadOnlyList<OpenAICallWarning> warnings)
    {
        Messages = messages;
        Warnings = warnings;
    }

    /// <summary>OpenAI <c>messages</c> array.</summary>
    public JsonArray Messages { get; }

    /// <summary>Warnings produced while converting the prompt.</summary>
    public IReadOnlyList<OpenAICallWarning> Warnings { get; }
}

/// <summary>Converts prompts into OpenAI Chat Completions messages.</summary>
public static class OpenAIChatMessages
{
    private static readonly string[] DefaultBreakpointNamespaces = { "openai" };

    /// <summary>Converts SDK messages. <paramref name="systemMessageMode"/> is <c>system</c>, <c>developer</c>, or <c>remove</c>.</summary>
    public static OpenAIChatMessageResult Convert(
        IReadOnlyList<ModelMessage> prompt,
        string systemMessageMode = "system",
        IReadOnlyList<string>? providerOptionsNames = null
    )
    {
        var namespaces = providerOptionsNames ?? DefaultBreakpointNamespaces;
        var messages = new List<OpenAIChatPromptMessage>();
        foreach (var message in prompt)
        {
            switch (message)
            {
                case SystemModelMessage system:
                    messages.Add(
                        new OpenAIChatPromptMessage("system")
                        {
                            Text = system.Content,
                            ProviderOptions = OperationJson.ToDictionary(
                                Options(system.ProviderOptions)
                            ),
                        }
                    );
                    break;
                case UserModelMessage user:
                    messages.Add(
                        new OpenAIChatPromptMessage("user")
                        {
                            Parts = Parts(user),
                            ProviderOptions = OperationJson.ToDictionary(
                                Options(user.ProviderOptions)
                            ),
                        }
                    );
                    break;
                case AssistantModelMessage assistant:
                    messages.Add(
                        new OpenAIChatPromptMessage("assistant")
                        {
                            Text = assistant.Text,
                            Parts = AssistantParts(assistant),
                            ToolCalls = assistant.ToolCalls,
                            ProviderOptions = OperationJson.ToDictionary(
                                Options(assistant.ProviderOptions)
                            ),
                        }
                    );
                    break;
                case ToolModelMessage tool:
                    // The message-level options belong to the whole tool message, so they are read once, before its results are split.
                    var first = true;
                    foreach (var result in tool.Results)
                    {
                        messages.Add(
                            new OpenAIChatPromptMessage("tool")
                            {
                                ToolCallId = result.ToolCallId,
                                ToolOutput =
                                    result.OutputType == "execution-denied"
                                        ? result.ExecutionDeniedReason
                                        : result.OutputJson,
                                ToolOutputType = result.OutputType,
                                ProviderOptions = OperationJson.ToDictionary(
                                    ToolOptions(result, namespaces)
                                ),
                                MessageProviderOptions = first ? tool.MessageProviderOptions : null,
                            }
                        );
                        first = false;
                    }

                    if (first)
                    {
                        messages.Add(ApprovalResponsesOnly(tool.MessageProviderOptions));
                    }

                    break;
                case ToolApprovalResponseModelMessage approval:
                    messages.Add(ApprovalResponsesOnly(approval.MessageProviderOptions));
                    break;
                default:
                    throw new AiSdkException("Unsupported message role '" + message.Role + "'.");
            }
        }

        return Convert(messages, systemMessageMode, providerOptionsNames);
    }

    /// <summary>Converts prepared messages. <paramref name="systemMessageMode"/> is <c>system</c>, <c>developer</c>, or <c>remove</c>.</summary>
    public static OpenAIChatMessageResult Convert(
        IReadOnlyList<OpenAIChatPromptMessage> prompt,
        string systemMessageMode = "system",
        IReadOnlyList<string>? providerOptionsNames = null
    )
    {
        var namespaces = providerOptionsNames ?? DefaultBreakpointNamespaces;
        var messages = new JsonArray();
        var warnings = new List<OpenAICallWarning>();
        foreach (var message in prompt)
        {
            switch (message.Role)
            {
                case "system":
                    ConvertSystem(messages, warnings, message, systemMessageMode, namespaces);
                    break;
                case "user":
                    messages.Add(
                        WithName(ConvertUser(message, namespaces), Name(message.ProviderOptions))
                    );
                    break;
                case "assistant":
                    messages.Add(
                        WithName(
                            ConvertAssistant(message, namespaces),
                            Name(message.ProviderOptions)
                        )
                    );
                    break;
                case "tool":
                    if (Name(message.MessageProviderOptions) != null)
                    {
                        warnings.Add(
                            new OpenAICallWarning(
                                "unsupported",
                                "message name on tool messages",
                                null
                            )
                        );
                    }

                    if (!message.ApprovalResponsesOnly)
                    {
                        messages.Add(ConvertTool(message, namespaces));
                    }

                    break;
                default:
                    throw new AiSdkException("Unsupported role: " + message.Role);
            }
        }

        return new OpenAIChatMessageResult(messages, warnings);
    }

    private static OpenAIChatPromptMessage ApprovalResponsesOnly(
        IReadOnlyDictionary<string, JsonElement>? messageProviderOptions
    ) =>
        new("tool")
        {
            MessageProviderOptions = messageProviderOptions,
            ApprovalResponsesOnly = true,
        };

    private static void ConvertSystem(
        JsonArray messages,
        List<OpenAICallWarning> warnings,
        OpenAIChatPromptMessage message,
        string systemMessageMode,
        IReadOnlyList<string> namespaces
    )
    {
        // Upstream validates the message options before it picks the role or the remove mode.
        var name = Name(message.ProviderOptions);
        switch (systemMessageMode)
        {
            case "remove":
                warnings.Add(
                    new OpenAICallWarning(
                        "other",
                        null,
                        null,
                        "system messages are removed for this model"
                    )
                );
                return;
            case "system":
            case "developer":
                var breakpoint = OpenAIJson.PromptCacheBreakpoint(
                    message.ProviderOptionsElement,
                    namespaces
                );
                JsonNode content =
                    breakpoint == null
                        ? JsonValue.Create(message.Text ?? string.Empty)!
                        : new JsonArray(TextBlock(message.Text ?? string.Empty, breakpoint));
                messages.Add(
                    WithName(
                        new JsonObject { ["role"] = systemMessageMode, ["content"] = content },
                        name
                    )
                );
                return;
            default:
                throw new AiSdkException("Unsupported system message mode: " + systemMessageMode);
        }
    }

    private static JsonObject ConvertUser(
        OpenAIChatPromptMessage message,
        IReadOnlyList<string> namespaces
    )
    {
        var parts = message.Parts ?? Array.Empty<OpenAIChatPromptPart>();
        if (
            parts.Count == 1
            && parts[0].Type == "text"
            && OpenAIJson.PromptCacheBreakpoint(parts[0].ProviderOptionsElement, namespaces) == null
        )
        {
            return new JsonObject
            {
                ["role"] = "user",
                ["content"] = parts[0].Text ?? string.Empty,
            };
        }

        var content = new JsonArray();
        for (var index = 0; index < parts.Count; index++)
        {
            content.Add(ConvertUserPart(parts[index], index, namespaces));
        }

        return new JsonObject { ["role"] = "user", ["content"] = content };
    }

    private static JsonObject ConvertUserPart(
        OpenAIChatPromptPart part,
        int index,
        IReadOnlyList<string> namespaces
    )
    {
        var breakpoint = OpenAIJson.PromptCacheBreakpoint(part.ProviderOptionsElement, namespaces);
        if (part.Type == "text")
        {
            return TextBlock(part.Text ?? string.Empty, breakpoint);
        }

        var fileId =
            part.ProviderReference != null
                ? ProviderReferences.ResolveProviderReference(part.ProviderReference, "openai")
                : part.FileId;
        if (!string.IsNullOrEmpty(fileId))
        {
            var reference = new JsonObject
            {
                ["type"] = "file",
                ["file"] = new JsonObject { ["file_id"] = fileId },
            };
            AddBreakpoint(reference, breakpoint);
            return reference;
        }

        var mediaType = part.MediaType ?? "application/octet-stream";
        var inline = part.Data != null || part.Base64 != null;
        var bytes = part.Data;
        if (bytes == null && part.Base64 != null)
        {
            bytes = ByteEncoding.FromBase64(part.Base64);
        }

        var topLevel = OpenAIJson.TopLevel(mediaType);
        if (topLevel == "image")
        {
            string url;
            if (!string.IsNullOrEmpty(part.Url))
            {
                url = part.Url!;
            }
            else
            {
                var payload = part.Base64
                    ?? System.Convert.ToBase64String(bytes ?? Array.Empty<byte>());
                url =
                    "data:"
                    + OpenAIJson.ResolveFullMediaType(mediaType, bytes, inline)
                    + ";base64,"
                    + payload;
            }

            var image = new JsonObject
            {
                ["type"] = "image_url",
                ["image_url"] = new JsonObject { ["url"] = url },
            };
            var detail = OpenAIJson.GetProviderOption(
                part.ProviderOptionsElement,
                namespaces,
                "imageDetail"
            );
            if (!string.IsNullOrEmpty(detail))
            {
                ((JsonObject)image["image_url"]!)["detail"] = detail;
            }

            AddBreakpoint(image, breakpoint);
            return image;
        }

        if (topLevel == "audio")
        {
            if (!string.IsNullOrEmpty(part.Url))
            {
                throw new AiSdkException("audio file parts with URLs");
            }

            var fullMediaType = OpenAIJson.ResolveFullMediaType(mediaType, bytes, inline);
            string? format = fullMediaType switch
            {
                "audio/wav" => "wav",
                "audio/mp3" => "mp3",
                "audio/mpeg" => "mp3",
                _ => null,
            };
            if (format == null)
            {
                throw new AiSdkException("audio content parts with media type " + fullMediaType);
            }

            var audio = new JsonObject
            {
                ["type"] = "input_audio",
                ["input_audio"] = new JsonObject
                {
                    ["data"] = part.Base64
                        ?? System.Convert.ToBase64String(bytes ?? Array.Empty<byte>()),
                    ["format"] = format,
                },
            };
            AddBreakpoint(audio, breakpoint);
            return audio;
        }

        var fileMediaType = OpenAIJson.ResolveFullMediaType(
            mediaType,
            bytes,
            inline && part.Url == null
        );
        if (fileMediaType != "application/pdf")
        {
            throw new AiSdkException("file part media type " + fileMediaType);
        }

        if (!string.IsNullOrEmpty(part.Url))
        {
            throw new AiSdkException("PDF file parts with URLs");
        }

        var fileName = string.IsNullOrEmpty(part.FileName)
            ? "part-" + index.ToString() + ".pdf"
            : part.FileName;
        var pdf = new JsonObject
        {
            ["type"] = "file",
            ["file"] = new JsonObject
            {
                ["filename"] = fileName,
                ["file_data"] =
                    "data:application/pdf;base64,"
                    + (part.Base64 ?? System.Convert.ToBase64String(bytes ?? Array.Empty<byte>())),
            },
        };
        AddBreakpoint(pdf, breakpoint);
        return pdf;
    }

    private static JsonObject ConvertAssistant(
        OpenAIChatPromptMessage message,
        IReadOnlyList<string> namespaces
    )
    {
        var toolCalls = message.ToolCalls ?? Array.Empty<GeneratedToolCall>();
        var text = message.Text ?? string.Empty;
        var textParts = new JsonArray();
        var hasBreakpoint = false;
        if (message.Parts != null)
        {
            var builder = new StringBuilder();
            foreach (var part in message.Parts)
            {
                if (part.Type != "text")
                {
                    continue;
                }

                var partText = part.Text ?? string.Empty;
                builder.Append(partText);
                var breakpoint = OpenAIJson.PromptCacheBreakpoint(
                    part.ProviderOptionsElement,
                    namespaces
                );
                if (breakpoint != null)
                {
                    hasBreakpoint = true;
                }

                textParts.Add(TextBlock(partText, breakpoint));
            }

            text = builder.ToString();
        }

        var json = new JsonObject { ["role"] = "assistant" };
        if (hasBreakpoint)
        {
            json["content"] = textParts;
        }
        else if (toolCalls.Count > 0)
        {
            json["content"] = text.Length == 0 ? JsonStrings.ParseLiteral("null") : text;
        }
        else
        {
            json["content"] = text;
        }

        if (toolCalls.Count > 0)
        {
            var calls = new JsonArray();
            foreach (var call in toolCalls)
            {
                calls.Add(
                    new JsonObject
                    {
                        ["id"] = call.ToolCallId,
                        ["type"] = "function",
                        ["function"] = new JsonObject
                        {
                            ["name"] = call.ToolName,
                            ["arguments"] = ToolArguments(call.ArgumentsJson),
                        },
                    }
                );
            }

            json["tool_calls"] = calls;
        }

        return json;
    }

    private static string ToolArguments(string? arguments)
    {
        if (string.IsNullOrEmpty(arguments))
        {
            return "{}";
        }

        try
        {
            using var document = SecureJson.ParseDocument(arguments);
            if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                return arguments;
            }
        }
        catch (JsonException) { }

        return "{}";
    }

    private static JsonObject ConvertTool(
        OpenAIChatPromptMessage message,
        IReadOnlyList<string> namespaces
    )
    {
        var breakpoint = OpenAIJson.PromptCacheBreakpoint(
            message.ProviderOptionsElement,
            namespaces
        );
        var text = OpenAIJson.ToolOutputText(message.ToolOutputType, message.ToolOutput);
        JsonNode content =
            breakpoint == null
                ? JsonValue.Create(text)!
                : new JsonArray(TextBlock(text, breakpoint));
        return new JsonObject
        {
            ["role"] = "tool",
            ["tool_call_id"] = message.ToolCallId,
            ["content"] = content,
        };
    }

    private static JsonElement? Options(IReadOnlyDictionary<string, JsonElement>? options)
    {
        if (options == null)
        {
            return null;
        }

        var json = new JsonObject();
        foreach (var option in options)
        {
            json[option.Key] = option.Value.ToNode();
        }

        return JsonStrings.SerializeToElement(json);
    }

    /// <summary>Reads <c>openai.name</c> from message options. Only the <c>openai</c> namespace counts; a name that is not a string is invalid.</summary>
    private static string? Name(JsonElement? providerOptions)
    {
        if (
            providerOptions is not { ValueKind: JsonValueKind.Object } options
            || !options.TryGetProperty("openai", out var openai)
            || openai.ValueKind != JsonValueKind.Object
        )
        {
            return null;
        }

        return NameOf(openai);
    }

    private static string? NameOf(JsonElement openai)
    {
        if (!openai.TryGetProperty("name", out var name))
        {
            return null;
        }

        if (name.ValueKind != JsonValueKind.String)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                name.GetRawText(),
                "invalid openai provider options"
            );
        }

        return name.GetStringValue();
    }

    private static string? Name(IReadOnlyDictionary<string, JsonElement>? providerOptions)
    {
        if (
            providerOptions == null
            || !providerOptions.TryGetValue("openai", out var openai)
            || openai.ValueKind != JsonValueKind.Object
        )
        {
            return null;
        }

        return NameOf(openai);
    }

    private static JsonObject WithName(JsonObject message, string? name)
    {
        if (name == null)
        {
            return message;
        }

        // Upstream puts name right after role.
        var named = new JsonObject();
        foreach (var property in message.ToList())
        {
            message.Remove(property.Key);
            named[property.Key] = property.Value;
            if (property.Key == "role")
            {
                named["name"] = name;
            }
        }

        return named;
    }

    private static JsonObject TextBlock(string text, JsonObject? breakpoint)
    {
        var block = new JsonObject { ["type"] = "text", ["text"] = text };
        AddBreakpoint(block, breakpoint);
        return block;
    }

    private static void AddBreakpoint(JsonObject block, JsonObject? breakpoint)
    {
        if (breakpoint != null)
        {
            block["prompt_cache_breakpoint"] = breakpoint;
        }
    }

    private static IReadOnlyList<OpenAIChatPromptPart> Parts(UserModelMessage user)
    {
        var parts = new List<OpenAIChatPromptPart>();
        foreach (var part in user.Content)
        {
            if (part is TextContentPart text)
            {
                parts.Add(
                    new OpenAIChatPromptPart("text")
                    {
                        Text = text.Text,
                        ProviderOptions = OperationJson.ToDictionary(Options(text.ProviderOptions)),
                    }
                );
            }
            else if (part is FileContentPart file)
            {
                parts.Add(
                    new OpenAIChatPromptPart("file")
                    {
                        MediaType = file.MediaType,
                        Url = file.Url,
                        Data = file.Data,
                        FileName = file.FileName,
                        ProviderReference = file.ProviderReference,
                        ProviderOptions = OperationJson.ToDictionary(Options(file.ProviderOptions)),
                    }
                );
            }
        }

        return parts;
    }

    /// <summary>Keeps the text parts of an assistant message when one of them carries provider options, so a prompt cache breakpoint survives.</summary>
    private static IReadOnlyList<OpenAIChatPromptPart>? AssistantParts(
        AssistantModelMessage assistant
    )
    {
        var parts = new List<OpenAIChatPromptPart>();
        var carriesOptions = false;
        foreach (var part in assistant.Parts)
        {
            if (part is AssistantTextPart text)
            {
                carriesOptions |= text.ProviderOptions != null;
                parts.Add(
                    new OpenAIChatPromptPart("text")
                    {
                        Text = text.Text,
                        ProviderOptions = OperationJson.ToDictionary(Options(text.ProviderOptions)),
                    }
                );
            }
        }

        return carriesOptions ? parts : null;
    }

    /// <summary>Upstream reads the breakpoint from the output provider options first, then from the tool result's own.</summary>
    private static JsonElement? ToolOptions(
        ToolModelMessage result,
        IReadOnlyList<string> namespaces
    )
    {
        if (
            OpenAIJson.PromptCacheBreakpoint(result.OutputProviderOptionsElement, namespaces)
            != null
        )
        {
            return result.OutputProviderOptionsElement;
        }

        var own = Options(result.ProviderOptions);
        if (OpenAIJson.PromptCacheBreakpoint(own, namespaces) != null)
        {
            return own;
        }

        return result.ProviderMetadata;
    }
}
