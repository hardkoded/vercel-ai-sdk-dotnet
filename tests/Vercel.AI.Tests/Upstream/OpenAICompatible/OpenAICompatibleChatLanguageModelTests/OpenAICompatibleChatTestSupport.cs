// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>
/// Answers every request with a JSON body, like the upstream <c>json-value</c> test server response:
/// <c>content-type: application/json</c>, a content length and the extra headers of the test.
/// </summary>
internal sealed class JsonValueHandler : HttpMessageHandler
{
    private readonly byte[] _body;
    private readonly IReadOnlyDictionary<string, string>? _headers;

    public JsonValueHandler(string body, IReadOnlyDictionary<string, string>? headers = null)
    {
        _body = Encoding.UTF8.GetBytes(body);
        _headers = headers;
    }

    public List<CapturedRequest> Calls { get; } = new();

    /// <summary>The body of the last request.</summary>
    public string Body => Calls[^1].Body;

    /// <summary>The headers of the last request, as the HTTP client sends them.</summary>
    public Dictionary<string, string> RequestHeaders => Calls[^1].Headers;

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in request.Headers)
        {
            headers[header.Key] = string.Join(",", header.Value);
        }

        if (request.Content != null)
        {
            foreach (var header in request.Content.Headers)
            {
                headers[header.Key] = string.Join(",", header.Value);
            }
        }

        var body = request.Content is null
            ? string.Empty
            : await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        Calls.Add(new CapturedRequest(request.RequestUri, request.Method.Method, body, headers));
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent(_body),
        };
        response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        if (_headers != null)
        {
            foreach (var header in _headers)
            {
                response.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }

        return response;
    }
}

/// <summary>Shared setup of <c>openai-compatible-chat-language-model.test.ts</c>: the provider, the model, the fixtures and the response helpers.</summary>
internal static class OpenAICompatibleChatTestSupport
{
    public const string ChatCompletionsUrl = "https://my.api.com/v1/chat/completions";

    private static readonly JsonSerializerOptions JsStringify = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static string Fixture(string name) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", name));

    /// <summary>Mirrors <c>prepareJsonFixtureResponse</c>: the fixture is parsed and sent back as compact JSON.</summary>
    public static JsonValueHandler JsonFixture(
        string name,
        IReadOnlyDictionary<string, string>? headers = null
    ) => JsonBody(Fixture(name + ".json"), headers);

    /// <summary>Mirrors a <c>json-value</c> response: <c>JSON.stringify</c> of the body.</summary>
    public static JsonValueHandler JsonBody(
        string body,
        IReadOnlyDictionary<string, string>? headers = null
    ) => new(JsonNode.Parse(body)!.ToJsonString(JsStringify), headers);

    /// <summary>Mirrors <c>prepareChunksFixtureResponse</c>: one <c>data:</c> event per fixture line and a final <c>[DONE]</c>.</summary>
    public static SseStreamHandler ChunksFixture(
        string name,
        IReadOnlyDictionary<string, string>? headers = null
    ) => new(SseStreamHandler.FixtureChunks(name, done: true), headers);

    /// <summary>Mirrors <c>prepareSseFixtureResponse</c>: the whole fixture is one chunk.</summary>
    public static SseStreamHandler SseFixture(string name) => new(new[] { Fixture(name + ".sse") });

    /// <summary>Stream chunks sent as written: each argument is one raw chunk, such as <c>data: {...}\n\n</c>.</summary>
    public static SseStreamHandler RawChunks(params string[] chunks) => new(chunks);

    /// <summary>A <c>data:</c> event for each JSON line and a final <c>data: [DONE]</c>.</summary>
    public static SseStreamHandler Chunks(params string[] data) =>
        new(data.Select(item => "data: " + item + "\n\n").Append("data: [DONE]\n\n"));

    /// <summary>Mirrors <c>prepareStreamResponse</c> of the <c>doStream</c> describe.</summary>
    public static SseStreamHandler StreamResponse(
        string[]? content = null,
        string finishReason = "stop",
        IReadOnlyDictionary<string, string>? headers = null
    )
    {
        const string Head =
            "{\"id\":\"chatcmpl-e7f8e220-656c-4455-a132-dacfc1370798\",\"object\":\"chat.completion.chunk\",\"created\":1702657020,\"model\":\"grok-3\",\"system_fingerprint\":null,";
        var chunks = new List<string>
        {
            "data: "
                + Head
                + "\"choices\":[{\"index\":0,\"delta\":{\"role\":\"assistant\",\"content\":\"\"},\"finish_reason\":null}]}\n\n",
        };
        foreach (var text in content ?? Array.Empty<string>())
        {
            chunks.Add(
                "data: "
                    + Head
                    + "\"choices\":[{\"index\":1,\"delta\":{\"content\":\""
                    + text
                    + "\"},\"finish_reason\":null}]}\n\n"
            );
        }

        chunks.Add(
            "data: "
                + Head
                + "\"choices\":[{\"index\":0,\"delta\":{},\"finish_reason\":\""
                + finishReason
                + "\"}]}\n\n"
        );
        chunks.Add(
            "data: {\"id\":\"chatcmpl-e7f8e220-656c-4455-a132-dacfc1370798\",\"object\":\"chat.completion.chunk\",\"created\":1729171479,\"model\":\"grok-3\",\"system_fingerprint\":\"fp_10c08bf97d\",\"choices\":[{\"index\":0,\"delta\":{},\"finish_reason\":\""
                + finishReason
                + "\"}],\"usage\":{\"queue_time\":0.061348671,\"prompt_tokens\":18,\"prompt_time\":0.000211569,\"completion_tokens\":439,\"completion_time\":0.798181818,\"total_tokens\":457,\"total_time\":0.798393387}}\n\n"
        );
        chunks.Add("data: [DONE]\n\n");
        return new SseStreamHandler(chunks, headers);
    }

    /// <summary>
    /// Mirrors <c>prepareJsonResponse</c> of the <c>doGenerate</c> describe. Pass <c>content</c> as a JSON string literal
    /// (<c>"\"text\""</c>) or a JSON array. A null JSON argument keeps the upstream default.
    /// </summary>
    public static JsonValueHandler JsonResponse(
        string? content = null,
        string? refusal = null,
        string reasoningContent = "",
        string reasoning = "",
        string? toolCalls = null,
        string? usage = null,
        string finishReason = "stop",
        string id = "chatcmpl-95ZTZkhr0mHNKqerQfiwkuox3PHAd",
        long created = 1711115037,
        string model = "grok-3",
        IReadOnlyDictionary<string, string>? headers = null
    )
    {
        var message = new JsonObject
        {
            ["role"] = "assistant",
            ["content"] = content == null ? "" : JsonNode.Parse(content),
            ["refusal"] = refusal,
            ["reasoning_content"] = reasoningContent,
            ["reasoning"] = reasoning,
        };
        if (toolCalls != null)
        {
            message["tool_calls"] = JsonNode.Parse(toolCalls);
        }

        var body = new JsonObject
        {
            ["id"] = id,
            ["object"] = "chat.completion",
            ["created"] = created,
            ["model"] = model,
            ["choices"] = new JsonArray(
                new JsonObject
                {
                    ["index"] = 0,
                    ["message"] = message,
                    ["finish_reason"] = finishReason,
                }
            ),
            ["usage"] = JsonNode.Parse(
                usage ?? "{\"prompt_tokens\":4,\"total_tokens\":34,\"completion_tokens\":30}"
            ),
            ["system_fingerprint"] = "fp_3bc1b5746c",
        };
        return JsonBody(body.ToJsonString(), headers);
    }

    /// <summary>The provider of the test file: <c>createOpenAICompatible({ baseURL, name: 'test-provider', headers })</c>.</summary>
    public static OpenAICompatibleProvider CreateProvider(
        HttpMessageHandler handler,
        Action<OpenAICompatibleOptions>? configure = null,
        string baseUrl = "https://my.api.com/v1/"
    )
    {
        var options = new OpenAICompatibleOptions
        {
            ProviderName = "test-provider",
            BaseUrl = baseUrl,
            ApiKey = "test-api-key",
        };
        configure?.Invoke(options);
        return OpenAICompatibleProvider.Create(options, handler);
    }

    /// <summary><c>provider('grok-3')</c>, or a model built with its own config.</summary>
    public static OpenAICompatibleLanguageModel Model(
        HttpMessageHandler handler,
        string modelId = "grok-3",
        Action<OpenAICompatibleOptions>? configure = null
    ) => (OpenAICompatibleLanguageModel)CreateProvider(handler, configure).LanguageModel(modelId);

    public static LanguageModelCallOptions TestPrompt(string text = "Hello") =>
        ChatTestSupport.Prompt(text);

    public static LanguageModelTool Tool(string name, string schema) =>
        new(name, null, ChatTestSupport.Json(schema));

    /// <summary>The input schema most tests of the file use for a <c>value</c> string.</summary>
    public const string ValueSchema =
        "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}";

    public static IReadOnlyDictionary<string, JsonElement> ProviderOptions(
        string key,
        string json
    ) => ChatTestSupport.Bag(key, json);

    public static JsonNode Body(string body) => JsonNode.Parse(body)!;

    /// <summary>Compares two JSON values, like <c>toMatchInlineSnapshot</c> of a plain object.</summary>
    public static void AssertJson(string expected, JsonNode? actual)
    {
        var normalized = actual is null ? null : JsonNode.Parse(actual.ToJsonString(JsStringify));
        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(expected), normalized),
            "Expected: " + expected + "\nActual:   " + actual?.ToJsonString(JsStringify)
        );
    }

    /// <summary>
    /// Compares the request headers with the upstream snapshot. The upstream test server does not report <c>user-agent</c>,
    /// and the .NET HTTP client adds the <c>content-length</c> of the body, so those two are left out. The <c>charset</c> of the
    /// content type is ignored.
    /// </summary>
    public static void AssertRequestHeaders(
        string expected,
        IReadOnlyDictionary<string, string> headers
    )
    {
        var actual = new JsonObject();
        foreach (
            var header in headers
                .Where(pair =>
                    !pair.Key.Equals("user-agent", StringComparison.OrdinalIgnoreCase)
                    && !pair.Key.Equals("content-length", StringComparison.OrdinalIgnoreCase)
                )
                .OrderBy(pair => pair.Key, StringComparer.OrdinalIgnoreCase)
        )
        {
            actual[header.Key.ToLowerInvariant()] = header.Value;
        }

        // The .NET JSON content declares its charset: `application/json; charset=utf-8`.
        if (actual["content-type"] is JsonValue contentType)
        {
            actual["content-type"] = contentType
                .GetValue<string>()
                .Replace("; charset=utf-8", "", StringComparison.Ordinal);
        }

        AssertJson(expected, actual);
    }

    /// <summary>Like <c>toMatchObject</c>: every expected property must match, extra actual properties are fine.</summary>
    public static void AssertMatchObject(string expected, JsonNode? actual)
    {
        var normalized = actual is null ? null : JsonNode.Parse(actual.ToJsonString(JsStringify));
        Assert.True(
            Matches(JsonNode.Parse(expected), normalized),
            "Expected to match: " + expected + "\nActual:   " + actual?.ToJsonString(JsStringify)
        );
    }

    private static bool Matches(JsonNode? expected, JsonNode? actual)
    {
        switch (expected)
        {
            case JsonObject expectedObject:
                if (actual is not JsonObject actualObject)
                {
                    return false;
                }

                foreach (var pair in expectedObject)
                {
                    if (!actualObject.TryGetPropertyValue(pair.Key, out var value))
                    {
                        return false;
                    }

                    if (!Matches(pair.Value, value))
                    {
                        return false;
                    }
                }

                return true;
            case JsonArray expectedArray:
                if (actual is not JsonArray actualArray || actualArray.Count != expectedArray.Count)
                {
                    return false;
                }

                for (var i = 0; i < expectedArray.Count; i++)
                {
                    if (!Matches(expectedArray[i], actualArray[i]))
                    {
                        return false;
                    }
                }

                return true;
            default:
                return JsonNode.DeepEquals(expected, actual);
        }
    }

    public static string Unified(FinishReason reason) =>
        reason switch
        {
            FinishReason.Stop => "stop",
            FinishReason.Length => "length",
            FinishReason.ContentFilter => "content-filter",
            FinishReason.ToolCalls => "tool-calls",
            FinishReason.Error => "error",
            FinishReason.Interrupted => "interrupted",
            _ => "other",
        };

    public static JsonObject FinishReasonJson(FinishReason reason, string? raw)
    {
        var result = new JsonObject { ["unified"] = Unified(reason) };
        if (raw != null)
        {
            result["raw"] = raw;
        }

        return result;
    }

    /// <summary>The usage in the shape of the upstream <c>LanguageModelV4Usage</c>. Unset values are omitted, like <c>undefined</c>.</summary>
    public static JsonObject UsageJson(LanguageModelUsage usage)
    {
        var input = new JsonObject();
        Set(input, "total", usage.InputTokens);
        Set(input, "noCache", usage.NoCacheInputTokens);
        Set(input, "cacheRead", usage.CacheReadTokens);
        Set(input, "cacheWrite", usage.CacheWriteTokens);
        var output = new JsonObject();
        Set(output, "total", usage.OutputTokens);
        Set(output, "text", usage.TextTokens);
        Set(output, "reasoning", usage.ReasoningTokens);
        var result = new JsonObject { ["inputTokens"] = input, ["outputTokens"] = output };
        if (usage.Raw is { } raw)
        {
            result["raw"] = JsonNode.Parse(raw.GetRawText());
        }

        return result;
    }

    public static JsonNode? Node(JsonElement? element) =>
        element is { } value ? JsonNode.Parse(value.GetRawText()) : null;

    public static JsonArray WarningsJson(IReadOnlyList<CallWarning> warnings)
    {
        var result = new JsonArray();
        foreach (var warning in warnings)
        {
            var item = new JsonObject { ["type"] = warning.Type };
            if (warning.Setting != null)
            {
                item["setting"] = warning.Setting;
                item["message"] = warning.Message;
            }
            else if (warning.Feature != null)
            {
                item["feature"] = warning.Feature;
                if (warning.Message != warning.Feature)
                {
                    item["details"] = warning.Message;
                }
            }
            else
            {
                item["message"] = warning.Message;
            }

            result.Add(item);
        }

        return result;
    }

    public static JsonArray ContentJson(IEnumerable<GeneratedContent> content)
    {
        var result = new JsonArray();
        foreach (var part in content)
        {
            switch (part)
            {
                case GeneratedText text:
                    result.Add(new JsonObject { ["type"] = "text", ["text"] = text.Text });
                    break;
                case GeneratedReasoning reasoning:
                    result.Add(
                        new JsonObject { ["type"] = "reasoning", ["text"] = reasoning.Text }
                    );
                    break;
                case GeneratedToolCall call:
                    var item = new JsonObject
                    {
                        ["type"] = "tool-call",
                        ["toolCallId"] = call.ToolCallId,
                        ["toolName"] = call.ToolName,
                        ["input"] = call.ArgumentsJson,
                    };
                    if (call.ProviderMetadata is { } metadata)
                    {
                        item["providerMetadata"] = Node(metadata);
                    }

                    result.Add(item);
                    break;
                default:
                    result.Add(new JsonObject { ["type"] = part.Type });
                    break;
            }
        }

        return result;
    }

    /// <summary>One stream part in the shape of the upstream stream part, so a test can compare a whole stream at once.</summary>
    public static JsonObject PartJson(LanguageModelStreamPart part)
    {
        switch (part)
        {
            case StreamStartStreamPart start:
                return new JsonObject
                {
                    ["type"] = "stream-start",
                    ["warnings"] = WarningsJson(start.Warnings),
                };
            case ResponseMetadataStreamPart meta:
                var metadata = new JsonObject { ["type"] = "response-metadata" };
                if (meta.Id != null)
                {
                    metadata["id"] = meta.Id;
                }

                if (meta.ModelId != null)
                {
                    metadata["modelId"] = meta.ModelId;
                }

                if (meta.Timestamp is { } timestamp)
                {
                    metadata["timestamp"] = timestamp.UtcDateTime.ToString(
                        "yyyy-MM-dd'T'HH:mm:ss.fff'Z'",
                        System.Globalization.CultureInfo.InvariantCulture
                    );
                }

                return metadata;
            case TextStartStreamPart textStart:
                return new JsonObject { ["type"] = "text-start", ["id"] = textStart.Id };
            case TextDeltaStreamPart textDelta:
                return new JsonObject
                {
                    ["type"] = "text-delta",
                    ["id"] = textDelta.Id,
                    ["delta"] = textDelta.Delta,
                };
            case TextEndStreamPart textEnd:
                return new JsonObject { ["type"] = "text-end", ["id"] = textEnd.Id };
            case ReasoningStartStreamPart reasoningStart:
                return new JsonObject { ["type"] = "reasoning-start", ["id"] = reasoningStart.Id };
            case ReasoningDeltaStreamPart reasoningDelta:
                return new JsonObject
                {
                    ["type"] = "reasoning-delta",
                    ["id"] = reasoningDelta.Id,
                    ["delta"] = reasoningDelta.Delta,
                };
            case ReasoningEndStreamPart reasoningEnd:
                return new JsonObject { ["type"] = "reasoning-end", ["id"] = reasoningEnd.Id };
            case ToolInputStartStreamPart inputStart:
                return new JsonObject
                {
                    ["type"] = "tool-input-start",
                    ["id"] = inputStart.Id,
                    ["toolName"] = inputStart.ToolName,
                };
            case ToolInputDeltaStreamPart inputDelta:
                return new JsonObject
                {
                    ["type"] = "tool-input-delta",
                    ["id"] = inputDelta.Id,
                    ["delta"] = inputDelta.Delta,
                };
            case ToolInputEndStreamPart inputEnd:
                return new JsonObject { ["type"] = "tool-input-end", ["id"] = inputEnd.Id };
            case ToolCallStreamPart call:
                var toolCall = new JsonObject
                {
                    ["type"] = "tool-call",
                    ["toolCallId"] = call.ToolCallId,
                    ["toolName"] = call.ToolName,
                    ["input"] = call.ArgumentsJson,
                };
                if (call.ProviderMetadata is { } callMetadata)
                {
                    toolCall["providerMetadata"] = Node(callMetadata);
                }

                return toolCall;
            case RawStreamPart raw:
                return new JsonObject
                {
                    ["type"] = "raw",
                    ["rawValue"] = JsonNode.Parse(raw.RawJson),
                };
            case ErrorStreamPart error:
                var errorPart = new JsonObject { ["type"] = "error" };
                errorPart["error"] =
                    error.Error?.Data is JsonNode data ? data.DeepClone()
                    : error.Error != null ? error.Error.Message
                    : error.Exception != null ? error.Exception.Message
                    : error.Message;
                return errorPart;
            case FinishStreamPart finish:
                var result = new JsonObject
                {
                    ["type"] = "finish",
                    ["finishReason"] = FinishReasonJson(
                        finish.FinishReason,
                        finish.RawFinishReason
                    ),
                    ["usage"] = UsageJson(finish.Usage),
                };
                if (finish.ProviderMetadata is { } finishMetadata)
                {
                    result["providerMetadata"] = Node(finishMetadata);
                }

                return result;
            default:
                return new JsonObject { ["type"] = part.Type };
        }
    }

    public static JsonArray PartsJson(IEnumerable<LanguageModelStreamPart> parts)
    {
        var result = new JsonArray();
        foreach (var part in parts)
        {
            result.Add(PartJson(part));
        }

        return result;
    }

    /// <summary>The parts of one type, as upstream <c>events.filter(event =&gt; event.type === type)</c>.</summary>
    public static JsonArray OfType(IEnumerable<LanguageModelStreamPart> parts, string type)
    {
        var result = new JsonArray();
        foreach (var part in parts.Where(part => part.Type == type))
        {
            result.Add(PartJson(part));
        }

        return result;
    }

    public static async Task<List<LanguageModelStreamPart>> Stream(
        ILanguageModel model,
        LanguageModelCallOptions options
    )
    {
        await using var result = await model.DoStreamAsync(options, CancellationToken.None);
        return await ChatTestSupport.Read(result.Stream);
    }

    /// <summary>The parsed snapshot of the upstream test, converted from the vitest snapshot file.</summary>
    public static JsonNode Snapshot(string name) =>
        JsonNode.Parse(Fixture("openai-compatible-chat-language-model." + name + ".snap.json"))!;

    /// <summary>Compares a whole <c>doGenerate</c> result with a converted vitest snapshot.</summary>
    public static JsonObject ResultJson(LanguageModelGenerateResult result)
    {
        var request = new JsonObject();
        if (result.Request?.Body is { } requestBody)
        {
            request["body"] = requestBody.GetRawText();
        }

        var response = new JsonObject();
        if (result.RawResponse != null)
        {
            response["body"] = JsonNode.Parse(result.RawResponse);
        }

        var headers = new JsonObject();
        foreach (
            var header in result.ResponseHeaders.OrderBy(pair => pair.Key, StringComparer.Ordinal)
        )
        {
            headers[header.Key.ToLowerInvariant()] = header.Value;
        }

        response["headers"] = headers;
        if (result.ResponseId != null)
        {
            response["id"] = result.ResponseId;
        }

        if (result.ResponseModelId != null)
        {
            response["modelId"] = result.ResponseModelId;
        }

        if (result.ResponseTimestamp is { } timestamp)
        {
            response["timestamp"] = timestamp.UtcDateTime.ToString(
                "yyyy-MM-dd'T'HH:mm:ss.fff'Z'",
                System.Globalization.CultureInfo.InvariantCulture
            );
        }

        var json = new JsonObject
        {
            ["content"] = ContentJson(result.Content),
            ["finishReason"] = FinishReasonJson(result.FinishReason, result.RawFinishReason),
            ["request"] = request,
            ["response"] = response,
            ["usage"] = UsageJson(result.Usage),
            ["warnings"] = WarningsJson(result.Warnings),
        };
        if (result.ProviderMetadata is { } metadata)
        {
            json["providerMetadata"] = Node(metadata);
        }

        return json;
    }

    private static void Set(JsonObject target, string name, int? value)
    {
        if (value is { } number)
        {
            target[name] = number;
        }
    }
}
