// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Anthropic;

/// <summary>
/// Schema of an Anthropic Message body and stream event. Mirrors <c>anthropicResponseSchema</c> and <c>anthropicChunkSchema</c>: required keys, value kinds, and the <c>type</c> discriminators, down to the nested result bodies.
/// Like zod, a rule returns the value it accepted: an object keeps only the keys its schema names, in the order of the schema, unless it is loose.
/// A rule receives <see langword="null"/> when the key is absent.
/// </summary>
internal static class AnthropicResponseSchema
{
    private delegate bool Rule(JsonElement? value, out JsonNode? result);

    private static readonly Rule String = Leaf(value =>
        value is { ValueKind: JsonValueKind.String }
    );

    private static readonly Rule Number = Leaf(value =>
        value is { ValueKind: JsonValueKind.Number }
    );

    private static readonly Rule Boolean = Leaf(value =>
        value is { ValueKind: JsonValueKind.True or JsonValueKind.False }
    );

    private static readonly Rule Any = Leaf(_ => true);

    private static readonly Rule NullableString = Nullable(String);

    private static readonly Rule NullishString = Nullish(String);
    private static readonly Rule NullishNumber = Nullish(Number);

    private static readonly Rule NullableNumber = Nullable(Number);

    private static readonly Rule ToolCallCaller = Union(
        ("code_execution_20250825", Object(("tool_id", String))),
        ("code_execution_20260120", Object(("tool_id", String))),
        ("direct", Object())
    );

    private static readonly Rule Citation = Union(
        (
            "web_search_result_location",
            Object(
                ("cited_text", String),
                ("url", String),
                ("title", NullableString),
                ("encrypted_index", String)
            )
        ),
        (
            "page_location",
            Object(
                ("cited_text", String),
                ("document_index", Number),
                ("document_title", NullableString),
                ("start_page_number", Number),
                ("end_page_number", Number),
                ("file_id", NullishString)
            )
        ),
        (
            "char_location",
            Object(
                ("cited_text", String),
                ("document_index", Number),
                ("document_title", NullableString),
                ("start_char_index", Number),
                ("end_char_index", Number),
                ("file_id", NullishString)
            )
        ),
        (
            "content_block_location",
            Object(
                ("cited_text", String),
                ("document_index", Number),
                ("document_title", NullableString),
                ("start_block_index", Number),
                ("end_block_index", Number),
                ("file_id", NullableString)
            )
        ),
        (
            "search_result_location",
            Object(
                ("cited_text", String),
                ("search_result_index", Number),
                ("source", String),
                ("title", NullableString),
                ("start_block_index", Number),
                ("end_block_index", Number)
            )
        )
    );

    // MCP tool-result citations are opaque pass-through data.
    private static readonly Rule McpToolResultContent = Either(
        String,
        Array(
            Either(
                String,
                Object(
                    ("type", Literal("text")),
                    ("text", String),
                    ("citations", Nullish(Array(Any)))
                ),
                Object(
                    ("type", Literal("image")),
                    (
                        "source",
                        Object(
                            ("type", Literal("base64")),
                            ("media_type", String),
                            ("data", String)
                        )
                    )
                )
            )
        )
    );

    // Anthropic reuses the original tool definitions on subsequent turns. Maps to anthropicMcpToolListingSchema().
    private static readonly Rule McpToolListing = Object(
        ("type", Literal("mcp_tool_listing")),
        ("mcp_server_name", String),
        ("tools", Array(Record(Any)))
    );

    // .optional().default([])
    private static readonly Rule CodeExecutionOutputs = DefaultEmptyArray(
        Array(Object(("type", Literal("code_execution_output")), ("file_id", String)))
    );

    private static readonly Rule BashCodeExecutionOutputs = Array(
        Object(("type", Literal("bash_code_execution_output")), ("file_id", String))
    );

    private static readonly Rule WebFetchSource = Either(
        Object(
            ("type", Literal("base64")),
            ("media_type", Literal("application/pdf")),
            ("data", String)
        ),
        Object(("type", Literal("text")), ("media_type", Literal("text/plain")), ("data", String))
    );

    private static readonly Rule StopDetails = Object(
        ("type", String),
        ("category", NullishString),
        ("explanation", NullishString),
        ("recommended_model", NullishString)
    );

    private static readonly Rule SafeguardResult = Object(
        ("type", String),
        (
            "status",
            Object(
                ("type", String),
                (
                    "tool_uses",
                    Nullish(
                        Record(
                            Object(
                                ("type", String),
                                ("outcome", NullishString),
                                ("explanation", NullishString)
                            )
                        )
                    )
                )
            )
        )
    );

    private static readonly Rule InputTransformation = Object(
        ("type", String),
        ("path", String),
        ("reason", String)
    );

    private static readonly Rule UsageIteration = Object(
        ("type", Enum("compaction", "message", "advisor_message", "fallback_message")),
        ("model", NullishString),
        ("input_tokens", Number),
        ("output_tokens", Number),
        ("cache_creation_input_tokens", Nullish(Number)),
        ("cache_read_input_tokens", Nullish(Number)),
        ("cache_creation", Optional(Any))
    );

    private static readonly Rule Usage = LooseObject(
        ("service_tier", NullishString),
        ("input_tokens", Number),
        ("output_tokens", Number),
        ("output_tokens_details", Nullish(Object(("thinking_tokens", Nullish(Number))))),
        ("cache_creation_input_tokens", Nullish(Number)),
        ("cache_read_input_tokens", Nullish(Number)),
        ("iterations", Nullish(Array(UsageIteration)))
    );

    private static readonly Rule Container = Nullish(
        Object(
            ("expires_at", String),
            ("id", String),
            (
                "skills",
                Nullish(
                    Array(
                        Object(
                            ("type", Enum("anthropic", "custom")),
                            ("skill_id", String),
                            ("version", String)
                        )
                    )
                )
            )
        )
    );

    private static readonly Rule ContextManagement = Nullish(
        Object(
            (
                "applied_edits",
                Array(
                    Union(
                        (
                            "clear_tool_uses_20250919",
                            Object(("cleared_tool_uses", Number), ("cleared_input_tokens", Number))
                        ),
                        (
                            "clear_thinking_20251015",
                            Object(
                                ("cleared_thinking_turns", Number),
                                ("cleared_input_tokens", Number)
                            )
                        ),
                        ("compact_20260112", Object())
                    )
                )
            )
        )
    );

    /// <summary>Maps to anthropicMcpToolListingValidator.</summary>
    public static bool IsMcpToolListing(JsonElement value) => McpToolListing(value, out _);

    private static readonly Rule ContentPart = Union(
        ("text", Object(("text", String), ("citations", Nullish(Array(Citation))))),
        ("thinking", Object(("thinking", String), ("signature", String))),
        ("redacted_thinking", Object(("data", String))),
        ("compaction", Object(("content", NullishString), ("signature", NullishString))),
        (
            "tool_use",
            Object(
                ("id", String),
                ("name", String),
                ("input", Any),
                ("caller", Optional(ToolCallCaller)),
                ("toolset_name", NullishString)
            )
        ),
        (
            "server_tool_use",
            Object(
                ("id", String),
                ("name", String),
                ("input", Nullish(Record(Any))),
                ("caller", Optional(ToolCallCaller))
            )
        ),
        ("mcp_tool_listing", McpToolListing),
        (
            "mcp_tool_use",
            Object(("id", String), ("name", String), ("input", Any), ("server_name", String))
        ),
        (
            "mcp_tool_result",
            Object(
                ("tool_use_id", String),
                ("is_error", Boolean),
                ("content", McpToolResultContent)
            )
        ),
        (
            "web_fetch_tool_result",
            Object(
                ("tool_use_id", String),
                ("caller", Optional(ToolCallCaller)),
                (
                    "content",
                    Either(
                        Object(
                            ("type", Literal("web_fetch_result")),
                            ("url", String),
                            ("retrieved_at", NullableString),
                            (
                                "content",
                                Object(
                                    ("type", Literal("document")),
                                    ("title", NullableString),
                                    ("citations", Optional(Object(("enabled", Boolean)))),
                                    ("source", WebFetchSource)
                                )
                            )
                        ),
                        Object(
                            ("type", Literal("web_fetch_tool_result_error")),
                            ("error_code", String)
                        )
                    )
                )
            )
        ),
        (
            "web_search_tool_result",
            Object(
                ("tool_use_id", String),
                ("caller", Optional(ToolCallCaller)),
                (
                    "content",
                    Either(
                        Array(
                            Object(
                                ("type", Literal("web_search_result")),
                                ("url", String),
                                ("title", NullableString),
                                ("encrypted_content", String),
                                ("page_age", NullishString)
                            )
                        ),
                        Object(
                            ("type", Literal("web_search_tool_result_error")),
                            ("error_code", String)
                        )
                    )
                )
            )
        ),
        (
            "code_execution_tool_result",
            Object(
                ("tool_use_id", String),
                (
                    "content",
                    Union(
                        (
                            "code_execution_result",
                            Object(
                                ("stdout", String),
                                ("stderr", String),
                                ("return_code", Number),
                                ("content", CodeExecutionOutputs)
                            )
                        ),
                        (
                            "encrypted_code_execution_result",
                            Object(
                                ("encrypted_stdout", String),
                                ("stderr", String),
                                ("return_code", Number),
                                ("content", CodeExecutionOutputs)
                            )
                        ),
                        ("code_execution_tool_result_error", Object(("error_code", String)))
                    )
                )
            )
        ),
        (
            "bash_code_execution_tool_result",
            Object(
                ("tool_use_id", String),
                (
                    "content",
                    Union(
                        (
                            "bash_code_execution_result",
                            Object(
                                ("content", BashCodeExecutionOutputs),
                                ("stdout", String),
                                ("stderr", String),
                                ("return_code", Number)
                            )
                        ),
                        ("bash_code_execution_tool_result_error", Object(("error_code", String)))
                    )
                )
            )
        ),
        (
            "text_editor_code_execution_tool_result",
            Object(
                ("tool_use_id", String),
                (
                    "content",
                    Union(
                        (
                            "text_editor_code_execution_tool_result_error",
                            Object(("error_code", String))
                        ),
                        (
                            "text_editor_code_execution_view_result",
                            Object(
                                ("content", String),
                                ("file_type", String),
                                ("num_lines", NullableNumber),
                                ("start_line", NullableNumber),
                                ("total_lines", NullableNumber)
                            )
                        ),
                        (
                            "text_editor_code_execution_create_result",
                            Object(("is_file_update", Boolean))
                        ),
                        (
                            "text_editor_code_execution_str_replace_result",
                            Object(
                                ("lines", Nullable(Array(String))),
                                ("new_lines", NullableNumber),
                                ("new_start", NullableNumber),
                                ("old_lines", NullableNumber),
                                ("old_start", NullableNumber)
                            )
                        )
                    )
                )
            )
        ),
        (
            "tool_search_tool_result",
            Object(
                ("tool_use_id", String),
                (
                    "content",
                    Union(
                        (
                            "tool_search_tool_search_result",
                            Object(
                                (
                                    "tool_references",
                                    Array(
                                        Object(
                                            ("type", Literal("tool_reference")),
                                            ("tool_name", String)
                                        )
                                    )
                                )
                            )
                        ),
                        ("tool_search_tool_result_error", Object(("error_code", String)))
                    )
                )
            )
        ),
        ("container_upload", Object(("file_id", String))),
        (
            "advisor_tool_result",
            Object(
                ("tool_use_id", String),
                (
                    "content",
                    Union(
                        (
                            "advisor_result",
                            Object(("text", String), ("stop_reason", NullishString))
                        ),
                        (
                            "advisor_redacted_result",
                            Object(("encrypted_content", String), ("stop_reason", NullishString))
                        ),
                        ("advisor_tool_result_error", Object(("error_code", String)))
                    )
                )
            )
        ),
        ("fallback", Object(("from", Object(("model", String))), ("to", Object(("model", String)))))
    );

    // The content array is parsed part by part, see ParseContentPart.
    private static readonly Rule Message = Object(
        ("type", Literal("message")),
        ("id", NullishString),
        ("model", NullishString),
        ("content", Array(Any)),
        ("stop_reason", NullishString),
        ("stop_sequence", NullishString),
        ("service_tier", NullishString),
        ("stop_details", Nullish(StopDetails)),
        ("input_transformations", Nullish(Array(InputTransformation))),
        ("safeguard_results", Nullish(Array(SafeguardResult))),
        ("usage", Usage),
        ("container", Container),
        ("context_management", ContextManagement)
    );

    private static readonly Rule ChunkMessageUsage = LooseObject(
        ("service_tier", NullishString),
        ("input_tokens", Number),
        ("cache_creation_input_tokens", Nullish(Number)),
        ("cache_read_input_tokens", Nullish(Number))
    );

    private static readonly Rule ChunkMessageDeltaUsage = LooseObject(
        ("service_tier", NullishString),
        ("input_tokens", Nullish(Number)),
        ("output_tokens", Number),
        ("output_tokens_details", Nullish(Object(("thinking_tokens", Nullish(Number))))),
        ("cache_creation_input_tokens", Nullish(Number)),
        ("cache_read_input_tokens", Nullish(Number)),
        ("iterations", Nullish(Array(UsageIteration)))
    );

    private static readonly Rule ChunkTextBlock = Object(("type", String), ("text", String));

    private static readonly Rule ChunkThinkingBlock = Object(
        ("type", String),
        ("thinking", String)
    );

    private static readonly Rule ChunkToolUseBlock = Object(
        ("type", String),
        ("id", String),
        ("name", String),
        ("input", Optional(Record(Any))),
        ("caller", Optional(ToolCallCaller)),
        ("toolset_name", NullishString)
    );

    // A streamed content block is the content part of a Message with a thinner text, thinking and tool_use block.
    private static readonly Rule ChunkContentBlock = Switch(type =>
        type switch
        {
            "text" => ChunkTextBlock,
            "thinking" => ChunkThinkingBlock,
            "tool_use" => ChunkToolUseBlock,
            "container_upload" => null,
            _ => ContentPart,
        }
    );

    private static readonly Rule MessageStartToolUse = Object(
        ("type", String),
        ("id", String),
        ("name", String),
        ("input", Any),
        ("caller", Optional(ToolCallCaller)),
        ("toolset_name", NullishString)
    );

    // Resumed responses may contain deferred tool calls and server tool results. Maps to anthropicToolResultSchemas().
    private static readonly Rule MessageStartContentPart = Switch(type =>
        type switch
        {
            "tool_use" => MessageStartToolUse,
            "mcp_tool_listing" => McpToolListing,
            "mcp_tool_result"
            or "web_fetch_tool_result"
            or "web_search_tool_result"
            or "code_execution_tool_result"
            or "bash_code_execution_tool_result"
            or "text_editor_code_execution_tool_result"
            or "tool_search_tool_result"
            or "advisor_tool_result" => ContentPart,
            _ => null,
        }
    );

    private static readonly Rule Chunk = Union(
        (
            "message_start",
            Object(
                (
                    "message",
                    Object(
                        ("id", NullishString),
                        ("model", NullishString),
                        ("role", NullishString),
                        ("service_tier", NullishString),
                        ("usage", ChunkMessageUsage),
                        ("content", Nullish(Array(MessageStartContentPart))),
                        ("stop_reason", NullishString),
                        ("input_transformations", Nullish(Array(InputTransformation))),
                        ("container", Nullish(Object(("expires_at", String), ("id", String))))
                    )
                )
            )
        ),
        ("content_block_start", Object(("index", Number), ("content_block", ChunkContentBlock))),
        (
            "content_block_delta",
            Object(
                ("index", Number),
                (
                    "delta",
                    Union(
                        ("input_json_delta", Object(("partial_json", String))),
                        ("text_delta", Object(("text", String))),
                        (
                            "thinking_delta",
                            Object(("thinking", String), ("estimated_tokens", NullishNumber))
                        ),
                        ("signature_delta", Object(("signature", String))),
                        ("compaction_delta", Object(("content", NullishString))),
                        ("citations_delta", Object(("citation", Citation)))
                    )
                )
            )
        ),
        ("content_block_stop", Object(("index", Number))),
        (
            "error",
            Object(
                (
                    "error",
                    Object(
                        ("type", String),
                        ("message", String),
                        ("code", Nullish(Either(String, Number))),
                        ("statusCode", Nullish(Number)),
                        ("isRetryable", Nullish(Boolean)),
                        ("data", Any)
                    )
                )
            )
        ),
        (
            "message_delta",
            Object(
                (
                    "delta",
                    Object(
                        ("stop_reason", NullishString),
                        ("stop_sequence", NullishString),
                        ("stop_details", Nullish(StopDetails)),
                        ("safeguard_results", Nullish(Array(SafeguardResult))),
                        ("container", Container)
                    )
                ),
                ("usage", ChunkMessageDeltaUsage),
                ("input_transformations", Nullish(Array(InputTransformation))),
                ("context_management", ContextManagement)
            )
        ),
        ("message_stop", Object()),
        ("ping", Object())
    );

    /// <summary>Whether <c>anthropicResponseSchema</c> accepts a whole Message body.</summary>
    public static bool IsValidResponse(JsonElement response) => ParseResponse(response) is not null;

    /// <summary>Whether <c>anthropicChunkSchema</c> accepts a streamed event.</summary>
    public static bool IsValidChunk(JsonElement chunk) => ParseChunk(chunk) is not null;

    /// <summary>
    /// Parses a whole Message body, the message and every content part, and returns what the schema keeps of it. Maps to <c>anthropicResponseSchema</c>.
    /// </summary>
    public static JsonElement? ParseResponse(JsonElement response)
    {
        if (!Message(response, out var message))
        {
            return null;
        }

        var content = new JsonArray();
        foreach (var part in response.GetProperty("content").EnumerateArray())
        {
            if (!ContentPart(part, out var parsed))
            {
                return null;
            }

            content.Add(parsed);
        }

        message!["content"] = content;
        return ToElement(message);
    }

    /// <summary>A parsed value as an element. Its raw text is that of <c>JSON.stringify</c>, which the tool results return.</summary>
    public static JsonElement ToElement(JsonNode parsed)
    {
#pragma warning disable RS0030 // JSON the SDK wrote.
        using var document = JsonStrings.ParseDocument(AnthropicJson.Compact(parsed));
#pragma warning restore RS0030
        return document.RootElement.Clone();
    }

    /// <summary>
    /// <see cref="ParseResponse"/> as the schema of <see cref="ResponseHandlers.ParseJsonResponse{T}(string, int, string, IReadOnlyDictionary{string, string}, Func{JsonElement, T}, object, bool)"/>: returns the parsed body or throws.
    /// </summary>
    public static JsonElement ValidateResponse(JsonElement response) =>
        ParseResponse(response)
        ?? throw new InvalidDataException(
            "The response is not a valid Anthropic Messages response."
        );

    /// <summary>Parses one streamed event, or returns <see langword="null"/>. Maps to <c>anthropicChunkSchema</c>.</summary>
    public static JsonObject? ParseChunk(JsonElement chunk) =>
        Chunk(chunk, out var parsed) ? (JsonObject?)parsed : null;

    /// <summary>Parses everything of a message except its content parts, which it keeps as they are.</summary>
    public static JsonObject? ParseMessage(JsonElement message) =>
        Message(message, out var parsed) ? (JsonObject?)parsed : null;

    /// <summary>Parses one content part with the discriminated union of known blocks, or returns <see langword="null"/>.</summary>
    public static JsonNode? ParseContentPart(JsonElement part) =>
        ContentPart(part, out var parsed) ? parsed : null;

    private static Rule Leaf(Func<JsonElement?, bool> check) =>
        (JsonElement? value, out JsonNode? result) =>
        {
            var valid = check(value);
            result = valid ? value?.ToNode() : null;
            return valid;
        };

    private static Rule Optional(Rule rule) =>
        (JsonElement? value, out JsonNode? result) =>
        {
            result = null;
            return value is null || rule(value, out result);
        };

    private static Rule DefaultEmptyArray(Rule rule) =>
        (JsonElement? value, out JsonNode? result) =>
        {
            if (value is null)
            {
                result = new JsonArray();
                return true;
            }

            return rule(value, out result);
        };

    private static Rule Nullable(Rule rule) =>
        (JsonElement? value, out JsonNode? result) =>
        {
            result = null;
            return value is { ValueKind: JsonValueKind.Null } || rule(value, out result);
        };

    private static Rule Nullish(Rule rule) => Optional(Nullable(rule));

    // A zod union: the output is the one of the first rule that accepts the value.
    private static Rule Either(params Rule[] rules) =>
        (JsonElement? value, out JsonNode? result) =>
        {
            foreach (var rule in rules)
            {
                if (rule(value, out result))
                {
                    return true;
                }
            }

            result = null;
            return false;
        };

    private static Rule Literal(string expected) =>
        Leaf(value =>
            value is { ValueKind: JsonValueKind.String } && value.Value.GetStringValue() == expected
        );

    private static Rule Enum(params string[] allowed) =>
        Leaf(value =>
            value is { ValueKind: JsonValueKind.String }
            && allowed.Contains(value.Value.GetStringValue())
        );

    private static Rule Array(Rule item) =>
        (JsonElement? value, out JsonNode? result) =>
        {
            result = null;
            if (value is not { ValueKind: JsonValueKind.Array } array)
            {
                return false;
            }

            var items = new JsonArray();
            foreach (var element in array.EnumerateArray())
            {
                if (!item(element, out var parsed))
                {
                    return false;
                }

                items.Add(parsed);
            }

            result = items;
            return true;
        };

    private static Rule Record(Rule item) =>
        (JsonElement? value, out JsonNode? result) =>
        {
            result = null;
            if (value is not { ValueKind: JsonValueKind.Object } element)
            {
                return false;
            }

            var record = new JsonObject();
            foreach (var property in element.EnumerateObject())
            {
                if (!item(property.Value, out var parsed))
                {
                    return false;
                }

                record[property.Name] = parsed;
            }

            result = record;
            return true;
        };

    /// <summary>A <c>z.object</c>: unknown keys are stripped.</summary>
    private static Rule Object(params (string Name, Rule Rule)[] properties) =>
        Object(loose: false, properties);

    /// <summary>A <c>z.looseObject</c>: unknown keys are kept, after the named ones.</summary>
    private static Rule LooseObject(params (string Name, Rule Rule)[] properties) =>
        Object(loose: true, properties);

    private static Rule Object(bool loose, (string Name, Rule Rule)[] properties) =>
        (JsonElement? value, out JsonNode? result) =>
        {
            result = null;
            if (value is not { ValueKind: JsonValueKind.Object } element)
            {
                return false;
            }

            var output = new JsonObject();
            foreach (var (name, rule) in properties)
            {
                var present = element.TryGetProperty(name, out var child);
                if (!rule(present ? child : null, out var parsed))
                {
                    return false;
                }

                // An absent key stays absent, unless the rule has a default.
                if (present || parsed is not null)
                {
                    output[name] = parsed;
                }
            }

            if (loose)
            {
                foreach (var property in element.EnumerateObject())
                {
                    if (!properties.Any(known => known.Name == property.Name))
                    {
                        output[property.Name] = property.Value.ToNode();
                    }
                }
            }

            result = output;
            return true;
        };

    /// <summary>Picks the rule of an object by its <c>type</c>. The rule checks the other keys of the object.</summary>
    private static Rule Switch(Func<string, Rule?> select) =>
        (JsonElement? value, out JsonNode? result) =>
        {
            result = null;
            return value is { ValueKind: JsonValueKind.Object } element
                && element.TryGetProperty("type", out var type)
                && type.ValueKind == JsonValueKind.String
                && select(type.GetStringValue()!) is { } rule
                && rule(value, out result);
        };

    /// <summary>A zod discriminated union on <c>type</c>, which every variant keeps as its first key.</summary>
    private static Rule Union(params (string Type, Rule Rule)[] variants)
    {
        var select = Switch(type => variants.FirstOrDefault(variant => variant.Type == type).Rule);
        return (JsonElement? value, out JsonNode? result) =>
        {
            if (!select(value, out result))
            {
                return false;
            }

            var variant = (JsonObject)result!;
            if (!variant.ContainsKey("type"))
            {
                var keys = variant.ToList();
                variant.Clear();
                variant["type"] = value!.Value.GetProperty("type").ToNode();
                foreach (var pair in keys)
                {
                    variant[pair.Key] = pair.Value;
                }
            }

            return true;
        };
    }
}
