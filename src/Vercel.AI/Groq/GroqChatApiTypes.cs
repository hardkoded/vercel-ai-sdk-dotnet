// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Groq;

/// <summary>A tool call of a validated Groq chat response.</summary>
internal sealed record GroqChatToolCall(string? Id, string Name, string Arguments);

/// <summary>A choice of a validated Groq chat response. Maps to the <c>choices</c> item of <c>groqChatResponseSchema</c>.</summary>
internal sealed record GroqChatChoice(
    string? Content,
    string? Reasoning,
    IReadOnlyList<GroqChatToolCall>? ToolCalls,
    string? FinishReason
);

/// <summary>A validated Groq chat response. Maps to <c>groqChatResponseSchema</c>.</summary>
internal sealed record GroqChatResponse(
    string? Id,
    double? Created,
    string? Model,
    IReadOnlyList<GroqChatChoice> Choices,
    JsonElement? Usage
);

/// <summary>A tool call delta of a validated Groq chat chunk.</summary>
internal sealed record GroqChatToolCallDelta(
    int Index,
    string? Id,
    string? Type,
    string? Name,
    string? Arguments
);

/// <summary>A choice of a validated Groq chat chunk. Maps to the <c>choices</c> item of <c>groqChatChunkSchema</c>.</summary>
internal sealed record GroqChatChunkChoice(
    bool HasDelta,
    string? Content,
    string? Reasoning,
    IReadOnlyList<GroqChatToolCallDelta>? ToolCalls,
    string? FinishReason
);

/// <summary>A validated Groq chat chunk. Maps to <c>groqChatChunkSchema</c>: a chunk, or an error.</summary>
internal sealed class GroqChatChunk
{
    /// <summary>Creates an error chunk. Maps to <c>groqErrorDataSchema</c>.</summary>
    public GroqChatChunk(JsonElement error)
    {
        Error = error;
        Choices = [];
    }

    /// <summary>Creates a content chunk.</summary>
    public GroqChatChunk(
        string? id,
        double? created,
        string? model,
        IReadOnlyList<GroqChatChunkChoice> choices,
        JsonElement? usage
    )
    {
        Id = id;
        Created = created;
        Model = model;
        Choices = choices;
        Usage = usage;
    }

    /// <summary>The whole chunk when it is an error object (<c>'error' in value</c>), else null.</summary>
    public JsonElement? Error { get; }

    /// <summary>Response id.</summary>
    public string? Id { get; }

    /// <summary>Creation time, in seconds.</summary>
    public double? Created { get; }

    /// <summary>Response model id.</summary>
    public string? Model { get; }

    /// <summary>The chunk's choices.</summary>
    public IReadOnlyList<GroqChatChunkChoice> Choices { get; }

    /// <summary><c>x_groq.usage</c>, limited to the known fields.</summary>
    public JsonElement? Usage { get; }
}

/// <summary>Groq chat response shapes. Maps to the schemas in <c>groq-chat-language-model.ts</c>.</summary>
internal static class GroqChatApiTypes
{
    /// <summary>
    /// Validates a response like <c>groqChatResponseSchema</c>. Unknown properties are dropped, like a zod object.
    /// </summary>
    /// <exception cref="TypeValidationException">The body does not match the schema.</exception>
    public static GroqChatResponse ParseResponse(JsonElement root)
    {
        RequireObject(root, root, "The response");
        var choices = new List<GroqChatChoice>();
        foreach (var choiceElement in RequireArray(root, "choices", root))
        {
            RequireObject(choiceElement, root, "A choice");
            var message = Required(choiceElement, "message", root);
            RequireObject(message, root, "'message'");
            List<GroqChatToolCall>? toolCalls = null;
            if (Nullish(message, "tool_calls") is { } toolCallsElement)
            {
                if (toolCallsElement.ValueKind != JsonValueKind.Array)
                {
                    throw Invalid("'tool_calls' must be an array.", root);
                }

                toolCalls = [];
                foreach (var call in toolCallsElement.EnumerateArray())
                {
                    RequireObject(call, root, "A tool call");
                    if (RequireString(call, "type", root) != "function")
                    {
                        throw Invalid("Expected 'function' type.", root);
                    }

                    var function = Required(call, "function", root);
                    RequireObject(function, root, "'function'");
                    toolCalls.Add(
                        new GroqChatToolCall(
                            NullishString(call, "id", root),
                            RequireString(function, "name", root),
                            RequireString(function, "arguments", root)
                        )
                    );
                }
            }

            RequireNumber(choiceElement, "index", root);
            choices.Add(
                new GroqChatChoice(
                    NullishString(message, "content", root),
                    NullishString(message, "reasoning", root),
                    toolCalls,
                    NullishString(choiceElement, "finish_reason", root)
                )
            );
        }

        return new GroqChatResponse(
            NullishString(root, "id", root),
            NullishNumber(root, "created", root),
            NullishString(root, "model", root),
            choices,
            Nullish(root, "usage") is { } usage ? ParseValidatedUsage(usage, root) : null
        );
    }

    /// <summary>
    /// Validates a stream chunk like <c>groqChatChunkSchema</c>: a chunk object, or else an error object.
    /// </summary>
    /// <exception cref="TypeValidationException">The chunk matches neither schema.</exception>
    public static GroqChatChunk ParseChunk(JsonElement root)
    {
        try
        {
            return ParseChunkObject(root);
        }
        catch (TypeValidationException)
        {
            if (IsErrorData(root))
            {
                return new GroqChatChunk(root.Clone());
            }

            throw;
        }
    }

    /// <summary>
    /// Limits a usage object to the fields the Groq chat schemas keep. Upstream parses it with a limited zod schema,
    /// which drops every other field, so <c>raw</c> holds only the known fields.
    /// </summary>
    public static JsonElement? ParseUsage(JsonElement usage)
    {
        if (usage.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        var result = new JsonObject();
        foreach (var name in new[] { "prompt_tokens", "completion_tokens", "total_tokens" })
        {
            if (usage.TryGetProperty(name, out var value) && IsNumberOrNull(value))
            {
                result[name] = JsonNode.Parse(value.GetRawText());
            }
        }

        CopyDetails(usage, result, "prompt_tokens_details", "cached_tokens");
        CopyDetails(usage, result, "completion_tokens_details", "reasoning_tokens");
        return JsonDocument.Parse(result.ToJsonString()).RootElement.Clone();
    }

    private static void CopyDetails(JsonElement usage, JsonObject result, string name, string field)
    {
        if (!usage.TryGetProperty(name, out var details))
        {
            return;
        }

        if (details.ValueKind == JsonValueKind.Null)
        {
            result[name] = null;
            return;
        }

        if (details.ValueKind != JsonValueKind.Object)
        {
            return;
        }

        var copy = new JsonObject();
        if (details.TryGetProperty(field, out var value) && IsNumberOrNull(value))
        {
            copy[field] = JsonNode.Parse(value.GetRawText());
        }

        result[name] = copy;
    }

    private static bool IsNumberOrNull(JsonElement value)
    {
        return value.ValueKind is JsonValueKind.Number or JsonValueKind.Null;
    }

    private static GroqChatChunk ParseChunkObject(JsonElement root)
    {
        RequireObject(root, root, "The chunk");
        var choices = new List<GroqChatChunkChoice>();
        foreach (var choice in RequireArray(root, "choices", root))
        {
            RequireObject(choice, root, "A choice");
            var hasDelta = false;
            string? content = null;
            string? reasoning = null;
            List<GroqChatToolCallDelta>? toolCalls = null;
            if (Nullish(choice, "delta") is { } delta)
            {
                RequireObject(delta, root, "'delta'");
                hasDelta = true;
                content = NullishString(delta, "content", root);
                reasoning = NullishString(delta, "reasoning", root);
                if (Nullish(delta, "tool_calls") is { } toolCallsElement)
                {
                    if (toolCallsElement.ValueKind != JsonValueKind.Array)
                    {
                        throw Invalid("'tool_calls' must be an array.", root);
                    }

                    toolCalls = [];
                    foreach (var call in toolCallsElement.EnumerateArray())
                    {
                        RequireObject(call, root, "A tool call");
                        var index = RequireNumber(call, "index", root);

                        // `type` is `z.literal('function').optional()`: absent is fine, null is not.
                        string? type = null;
                        if (call.TryGetProperty("type", out var typeElement))
                        {
                            if (
                                typeElement.ValueKind != JsonValueKind.String
                                || typeElement.GetString() != "function"
                            )
                            {
                                throw Invalid("Expected 'function' type.", root);
                            }

                            type = "function";
                        }

                        var function = Required(call, "function", root);
                        RequireObject(function, root, "'function'");
                        toolCalls.Add(
                            new GroqChatToolCallDelta(
                                (int)index,
                                NullishString(call, "id", root),
                                type,
                                NullishString(function, "name", root),
                                NullishString(function, "arguments", root)
                            )
                        );
                    }
                }
            }

            RequireNumber(choice, "index", root);
            choices.Add(
                new GroqChatChunkChoice(
                    hasDelta,
                    content,
                    reasoning,
                    toolCalls,
                    NullishString(choice, "finish_reason", root)
                )
            );
        }

        JsonElement? usage = null;
        if (Nullish(root, "x_groq") is { } xGroq)
        {
            RequireObject(xGroq, root, "'x_groq'");
            if (Nullish(xGroq, "usage") is { } xGroqUsage)
            {
                usage = ParseValidatedUsage(xGroqUsage, root);
            }
        }

        return new GroqChatChunk(
            NullishString(root, "id", root),
            NullishNumber(root, "created", root),
            NullishString(root, "model", root),
            choices,
            usage
        );
    }

    /// <summary>Whether the value matches <c>groqErrorDataSchema</c>.</summary>
    private static bool IsErrorData(JsonElement root)
    {
        return root.ValueKind == JsonValueKind.Object
            && root.TryGetProperty("error", out var error)
            && error.ValueKind == JsonValueKind.Object
            && error.TryGetProperty("message", out var message)
            && message.ValueKind == JsonValueKind.String
            && error.TryGetProperty("type", out var type)
            && type.ValueKind == JsonValueKind.String;
    }

    /// <summary>Validates a usage object, then limits it to the known fields.</summary>
    private static JsonElement? ParseValidatedUsage(JsonElement usage, JsonElement root)
    {
        RequireObject(usage, root, "'usage'");
        foreach (var name in new[] { "prompt_tokens", "completion_tokens", "total_tokens" })
        {
            NullishNumber(usage, name, root);
        }

        ValidateDetails(usage, "prompt_tokens_details", "cached_tokens", root);
        ValidateDetails(usage, "completion_tokens_details", "reasoning_tokens", root);
        return ParseUsage(usage);
    }

    private static void ValidateDetails(
        JsonElement usage,
        string name,
        string field,
        JsonElement root
    )
    {
        if (Nullish(usage, name) is { } details)
        {
            RequireObject(details, root, "'" + name + "'");
            NullishNumber(details, field, root);
        }
    }

    private static TypeValidationException Invalid(string message, JsonElement value)
    {
        return new TypeValidationException(
            "Type validation failed: " + message,
            value.ValueKind == JsonValueKind.Undefined ? null : value.Clone()
        );
    }

    private static void RequireObject(JsonElement element, JsonElement root, string what)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            throw Invalid(what + " must be an object.", root);
        }
    }

    private static JsonElement Required(JsonElement owner, string name, JsonElement root)
    {
        return owner.TryGetProperty(name, out var value)
            ? value
            : throw Invalid("'" + name + "' is required.", root);
    }

    private static JsonElement.ArrayEnumerator RequireArray(
        JsonElement owner,
        string name,
        JsonElement root
    )
    {
        var value = Required(owner, name, root);
        return value.ValueKind == JsonValueKind.Array
            ? value.EnumerateArray()
            : throw Invalid("'" + name + "' must be an array.", root);
    }

    private static string RequireString(JsonElement owner, string name, JsonElement root)
    {
        var value = Required(owner, name, root);
        return value.ValueKind == JsonValueKind.String
            ? value.GetString()!
            : throw Invalid("'" + name + "' must be a string.", root);
    }

    private static double RequireNumber(JsonElement owner, string name, JsonElement root)
    {
        var value = Required(owner, name, root);
        return value.ValueKind == JsonValueKind.Number
            ? value.GetDouble()
            : throw Invalid("'" + name + "' must be a number.", root);
    }

    /// <summary>The property, or null when it is absent or null (<c>.nullish()</c>).</summary>
    private static JsonElement? Nullish(JsonElement owner, string name)
    {
        return owner.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null
            ? value
            : null;
    }

    private static string? NullishString(JsonElement owner, string name, JsonElement root)
    {
        return Nullish(owner, name) is { } value
            ? value.ValueKind == JsonValueKind.String
                ? value.GetString()
                : throw Invalid("'" + name + "' must be a string.", root)
            : null;
    }

    private static double? NullishNumber(JsonElement owner, string name, JsonElement root)
    {
        return Nullish(owner, name) is { } value
            ? value.ValueKind == JsonValueKind.Number
                ? value.GetDouble()
                : throw Invalid("'" + name + "' must be a number.", root)
            : null;
    }
}
