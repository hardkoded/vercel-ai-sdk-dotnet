// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.OpenAICompatibleChatTestSupport;
using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.StreamExpectations;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Port of <c>openai-compatible-chat-language-model.test.ts</c> &gt; <c>doStream</c>.</summary>
public sealed class DoStreamTests
{
    private const string Prefix =
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doStream::";

    private const string ChatId = "chatcmpl-e7f8e220-656c-4455-a132-dacfc1370798";
    private const string Metadata = "2024-03-25T09:06:38.000Z";

    private const string TimingsUsage =
        ",\"usage\":{\"queue_time\":0.061348671,\"prompt_tokens\":18,\"prompt_time\":0.000211569,\"completion_tokens\":439,\"completion_time\":0.798181818,\"total_tokens\":457,\"total_time\":0.798393387}";

    private static string Chunk(
        string delta,
        string finishReason = "null",
        string? usage = null,
        string created = "1711357598",
        string id = ChatId,
        string fingerprint = "fp_3bc1b5746c"
    ) =>
        $$"""{"id":"{{id}}","object":"chat.completion.chunk","created":{{created}},"model":"grok-3","system_fingerprint":"{{fingerprint}}","choices":[{"index":0,"delta":{{delta}},"finish_reason":{{finishReason}}}]{{usage}}}""";

    private static string ToolCallChunk(string toolCalls, string finishReason = "null") =>
        Chunk("{\"tool_calls\":" + toolCalls + "}", finishReason);

    private static string Args(string arguments) =>
        ToolCallChunk("[{\"index\":0,\"function\":{\"arguments\":" + Json(arguments) + "}}]");

    private static string TimingsFinish() =>
        Chunk("{}", "\"tool_calls\"", TimingsUsage, "1729171479", fingerprint: "fp_10c08bf97d");

    private static LanguageModelCallOptions ToolPrompt(string name, string schema = ValueSchema)
    {
        var options = TestPrompt();
        options.Tools = new[] { Tool(name, schema) };
        return options;
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose the raw response headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_the_raw_response_headers()
    {
        var handler = ChunksFixture(
            "xai-text",
            new Dictionary<string, string> { ["test-header"] = "test-value" }
        );

        await using var result = await Model(handler)
            .DoStreamAsync(TestPrompt(), CancellationToken.None);

        var headers = new JsonObject();
        foreach (
            var header in result.Response!.Headers.OrderBy(pair => pair.Key, StringComparer.Ordinal)
        )
        {
            headers[header.Key.ToLowerInvariant()] = header.Value;
        }

        AssertJson(
            """
            {
              "cache-control": "no-cache",
              "connection": "keep-alive",
              "content-type": "text/event-stream",
              "test-header": "test-value"
            }
            """,
            headers
        );
    }

    [Theory]
    [InlineData("the connection closes", false)]
    [InlineData("[DONE] is received", true)]
    [UpstreamTest(
        Prefix + "should report an error when $scenario without a finish reason",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_report_an_error_when_scenario_without_a_finish_reason(
        string scenario,
        bool sendsDone
    )
    {
        var chunks = new List<string>
        {
            "data: "
                + """{"id":"chatcmpl-test","object":"chat.completion.chunk","created":1702657020,"model":"grok-3","choices":[{"index":0,"delta":{"role":"assistant","content":"Hello"},"finish_reason":null}]}"""
                + "\n\n",
            "data: "
                + """{"id":"chatcmpl-test","object":"chat.completion.chunk","created":1702657020,"model":"grok-3","choices":[{"index":0,"delta":{"content":" World"},"finish_reason":null}]}"""
                + "\n\n",
        };
        if (sendsDone)
        {
            chunks.Add("data: [DONE]\n\n");
        }

        var events = await Stream(Model(RawChunks(chunks.ToArray())), TestPrompt());

        AssertJson(Join(TextDelta("Hello"), TextDelta(" World")), OfType(events, "text-delta"));
        var errors = events.OfType<ErrorStreamPart>().ToList();
        Assert.True(errors.Count == 1, "Expected one error when " + scenario);
        var error = errors[0];
        var exception = Assert.IsType<InvalidResponseDataException>(error.Exception);
        Assert.Equal("Response stream ended without a finish reason.", exception.Message);
        var finish = Assert.Single(events.OfType<FinishStreamPart>());
        Assert.Equal(FinishReason.Error, finish.FinishReason);
        Assert.Null(finish.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle empty string role in delta chunks",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_empty_string_role_in_delta_chunks()
    {
        var handler = Chunks(
            """{"id":"chatcmpl-test","object":"chat.completion.chunk","created":1702657020,"model":"grok-3","choices":[{"index":0,"delta":{"role":"","content":"Hello"},"finish_reason":null}]}""",
            """{"id":"chatcmpl-test","object":"chat.completion.chunk","created":1702657020,"model":"grok-3","choices":[{"index":0,"delta":{"role":"","content":" World"},"finish_reason":null}]}""",
            """{"id":"chatcmpl-test","object":"chat.completion.chunk","created":1702657020,"model":"grok-3","choices":[{"index":0,"delta":{},"finish_reason":"stop"}]}"""
        );

        var events = await Stream(Model(handler), TestPrompt());

        AssertJson(Join(TextDelta("Hello"), TextDelta(" World")), OfType(events, "text-delta"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should respect the includeUsage option",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_respect_the_includeUsage_option()
    {
        var handler = StreamResponse(["Hello", ", ", "World!"], "stop");
        var model = Model(handler, "gpt-4o-2024-08-06", options => options.IncludeUsage = true);

        await using var result = await model.DoStreamAsync(TestPrompt(), CancellationToken.None);

        var body = Body(handler.Body).AsObject();
        Assert.True(body["stream"]!.GetValue<bool>());
        AssertJson("""{"include_usage":true}""", body["stream_options"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream reasoning content before text deltas",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_reasoning_content_before_text_deltas()
    {
        var handler = Chunks(
            Chunk("""{"role":"assistant","content":"","reasoning_content":"Let me think"}"""),
            Chunk("""{"content":"","reasoning_content":" about this"}"""),
            Chunk("""{"content":"Here's"}"""),
            Chunk("""{"content":" my response"}"""),
            Chunk(
                "{}",
                "\"stop\"",
                ",\"usage\":{\"prompt_tokens\":18,\"completion_tokens\":439}",
                "1729171479",
                fingerprint: "fp_10c08bf97d"
            )
        );

        var events = await Stream(Model(handler), TestPrompt());

        AssertJson(
            Join(
                StreamStart,
                ResponseMetadata(ChatId, "grok-3", Metadata),
                ReasoningStart(),
                ReasoningDelta("Let me think"),
                ReasoningDelta(" about this"),
                ReasoningEnd(),
                TextStart(),
                TextDelta("Here's"),
                TextDelta(" my response"),
                TextEnd(),
                Finish("stop", "stop", Usage18And439)
            ),
            PartsJson(events)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep reasoning active when deltas include empty tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_keep_reasoning_active_when_deltas_include_empty_tool_calls()
    {
        var handler = Chunks(
            """{"id":"chatcmpl-test","object":"chat.completion.chunk","model":"test-model","choices":[{"index":0,"delta":{"role":"assistant","content":"","reasoning_content":"Think ","tool_calls":[]},"finish_reason":null}]}""",
            """{"id":"chatcmpl-test","object":"chat.completion.chunk","model":"test-model","choices":[{"index":0,"delta":{"content":"","reasoning_content":"more...","tool_calls":[]},"finish_reason":null}]}""",
            """{"id":"chatcmpl-test","object":"chat.completion.chunk","model":"test-model","choices":[{"index":0,"delta":{"content":"Hello","reasoning_content":"","tool_calls":[]},"finish_reason":"stop"}]}"""
        );

        var events = await Stream(Model(handler), TestPrompt());

        AssertJson(
            Join(
                ReasoningStart(),
                ReasoningDelta("Think "),
                ReasoningDelta("more..."),
                ReasoningEnd()
            ),
            PartsJson(
                events.Where(part => part.Type.StartsWith("reasoning-", StringComparison.Ordinal))
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should stream reasoning from reasoning field when reasoning_content is not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_reasoning_from_reasoning_field_when_reasoning_content_is_not_provided()
    {
        var handler = Chunks(
            Chunk("""{"role":"assistant","content":"","reasoning":"Let me consider"}"""),
            Chunk("""{"content":"","reasoning":" this carefully"}"""),
            Chunk("""{"content":"My answer is"}"""),
            Chunk("""{"content":" correct"}"""),
            Chunk(
                "{}",
                "\"stop\"",
                ",\"usage\":{\"prompt_tokens\":18,\"completion_tokens\":439}",
                "1729171479",
                fingerprint: "fp_10c08bf97d"
            )
        );

        var events = await Stream(Model(handler), TestPrompt());

        AssertJson(
            Join(
                StreamStart,
                ResponseMetadata(ChatId, "grok-3", Metadata),
                ReasoningStart(),
                ReasoningDelta("Let me consider"),
                ReasoningDelta(" this carefully"),
                ReasoningEnd(),
                TextStart(),
                TextDelta("My answer is"),
                TextDelta(" correct"),
                TextEnd(),
                Finish("stop", "stop", Usage18And439)
            ),
            PartsJson(events)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should prefer reasoning_content over reasoning field in streaming when both are provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_prefer_reasoning_content_over_reasoning_field_in_streaming_when_both_are_provided()
    {
        var handler = Chunks(
            Chunk(
                """{"role":"assistant","content":"","reasoning_content":"From reasoning_content","reasoning":"From reasoning"}"""
            ),
            Chunk("""{"content":"Final response"}"""),
            Chunk(
                "{}",
                "\"stop\"",
                ",\"usage\":{\"prompt_tokens\":18,\"completion_tokens\":439}",
                "1729171479",
                fingerprint: "fp_10c08bf97d"
            )
        );

        var events = await Stream(Model(handler), TestPrompt());

        AssertJson(
            Join(
                StreamStart,
                ResponseMetadata(ChatId, "grok-3", Metadata),
                ReasoningStart(),
                ReasoningDelta("From reasoning_content"),
                ReasoningEnd(),
                TextStart(),
                TextDelta("Final response"),
                TextEnd(),
                Finish("stop", "stop", Usage18And439)
            ),
            PartsJson(events)
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should stream tool deltas", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_stream_tool_deltas()
    {
        const string CallId = "call_O17Uplv4lJvD6DVdIvFFeRMw";
        var handler = Chunks(
            Chunk(
                """{"role":"assistant","content":null,"tool_calls":[{"index":0,"id":"call_O17Uplv4lJvD6DVdIvFFeRMw","type":"function","function":{"name":"test-tool","arguments":""}}]}"""
            ),
            Args("{\""),
            Args("value"),
            Args("\":\""),
            Args("Spark"),
            Args("le"),
            Args(" Day"),
            Args("\"}"),
            TimingsFinish()
        );

        var events = await Stream(Model(handler), ToolPrompt("test-tool"));

        AssertJson(
            Join(
                StreamStart,
                ResponseMetadata(ChatId, "grok-3", Metadata),
                ToolInputStart(CallId, "test-tool"),
                ToolInputDelta(CallId, "{\""),
                ToolInputDelta(CallId, "value"),
                ToolInputDelta(CallId, "\":\""),
                ToolInputDelta(CallId, "Spark"),
                ToolInputDelta(CallId, "le"),
                ToolInputDelta(CallId, " Day"),
                ToolInputDelta(CallId, "\"}"),
                ToolInputEnd(CallId),
                ToolCall(CallId, "test-tool", "{\"value\":\"Sparkle Day\"}"),
                Finish("tool-calls", "tool_calls", UsageWithTimings)
            ),
            PartsJson(events)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream tool deltas when function.name arrives in a later chunk",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_tool_deltas_when_function_name_arrives_in_a_later_chunk()
    {
        const string Late = "chatcmpl-late-name";
        string LateChunk(string delta, string finishReason = "null", string? usage = null) =>
            Chunk(delta, finishReason, usage, id: Late);
        var handler = Chunks(
            LateChunk("""{"role":"assistant","content":null}"""),
            // First tool_calls delta carries id and (empty) arguments but no function.name
            LateChunk(
                """{"tool_calls":[{"index":0,"id":"call_late","type":"function","function":{"arguments":""}}]}"""
            ),
            // function.name arrives in the next chunk together with the start of the arguments
            LateChunk(
                """{"tool_calls":[{"index":0,"id":"call_late","type":"function","function":{"name":"test-tool","arguments":"{\""}}]}"""
            ),
            LateChunk("""{"tool_calls":[{"index":0,"function":{"arguments":"value"}}]}"""),
            LateChunk("""{"tool_calls":[{"index":0,"function":{"arguments":"\":\"hi\"}"}}]}"""),
            LateChunk(
                "{}",
                "\"tool_calls\"",
                ",\"usage\":{\"prompt_tokens\":18,\"completion_tokens\":10,\"total_tokens\":28}"
            )
        );

        var events = await Stream(Model(handler), ToolPrompt("test-tool"));

        AssertJson(
            Join(
                StreamStart,
                ResponseMetadata(Late, "grok-3", Metadata),
                ToolInputStart("call_late", "test-tool"),
                ToolInputDelta("call_late", "{\""),
                ToolInputDelta("call_late", "value"),
                ToolInputDelta("call_late", "\":\"hi\"}"),
                ToolInputEnd("call_late"),
                ToolCall("call_late", "test-tool", "{\"value\":\"hi\"}"),
                Finish(
                    "tool-calls",
                    "tool_calls",
                    """
                    {
                      "inputTokens": {"cacheRead": 0, "noCache": 18, "total": 18},
                      "outputTokens": {"reasoning": 0, "text": 10, "total": 10},
                      "raw": {"completion_tokens": 10, "prompt_tokens": 18, "total_tokens": 28}
                    }
                    """
                )
            ),
            PartsJson(events)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream a tool call whose index starts at one",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_a_tool_call_whose_index_starts_at_one()
    {
        var handler = SseFixture("anthropic-fallback-tool-call");
        var options = TestPrompt();
        options.Tools = new[]
        {
            Tool(
                "read_file",
                "{\"type\":\"object\",\"properties\":{\"path\":{\"type\":\"string\"}}}"
            ),
        };

        var parts = await Stream(Model(handler), options);

        Assert.Equal(
            "Reading it.",
            string.Concat(parts.OfType<TextDeltaStreamPart>().Select(part => part.Delta))
        );
        AssertJson(
            """
            [
              {
                "type": "tool-call",
                "toolCallId": "toolu_sanitized",
                "toolName": "read_file",
                "input": "{\"path\": \"a.txt\"}"
              }
            ]
            """,
            OfType(parts, "tool-call")
        );
        Assert.Equal("finish", parts[^1].Type);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep id-less tool calls distinct when the index is reused",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_keep_id_less_tool_calls_distinct_when_the_index_is_reused()
    {
        const string Reused = "chatcmpl-reused-index";
        string ReusedChunk(string delta, string finishReason = "null", string? usage = null) =>
            Chunk(delta, finishReason, usage, id: Reused);
        var handler = Chunks(
            ReusedChunk(
                """{"role":"assistant","tool_calls":[{"index":0,"type":"function","function":{"name":"read_file","arguments":"{\"path\":\"p0\"}"}}]}"""
            ),
            ReusedChunk(
                """{"tool_calls":[{"index":0,"type":"function","function":{"name":"write_file","arguments":"{\"path\":\"p1\"}"}}]}"""
            ),
            ReusedChunk(
                """{"tool_calls":[{"index":0,"type":"function","function":{"name":"read_file","arguments":"{\"path\":\"p2\"}"}}]}"""
            ),
            ReusedChunk(
                "{}",
                "\"tool_calls\"",
                ",\"usage\":{\"prompt_tokens\":18,\"completion_tokens\":10,\"total_tokens\":28}"
            )
        );

        var parts = await Stream(Model(handler), TestPrompt());

        var toolCalls = parts.OfType<ToolCallStreamPart>().ToList();
        Assert.Equal(
            new[]
            {
                ("read_file", "{\"path\":\"p0\"}"),
                ("write_file", "{\"path\":\"p1\"}"),
                ("read_file", "{\"path\":\"p2\"}"),
            },
            toolCalls.Select(call => (call.ToolName, call.ArgumentsJson)).ToArray()
        );
        Assert.All(toolCalls, call => Assert.True(call.ToolCallId.Trim().Length > 0));
        Assert.Equal(3, toolCalls.Select(call => call.ToolCallId).Distinct().Count());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should error when streamed tool call never receives a function.name",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_error_when_streamed_tool_call_never_receives_a_function_name()
    {
        const string NoName = "chatcmpl-no-name";
        var handler = Chunks(
            Chunk("""{"role":"assistant","content":null}""", id: NoName),
            Chunk(
                """{"tool_calls":[{"index":0,"id":"call_missing","type":"function","function":{"arguments":"{}"}}]}""",
                id: NoName
            ),
            Chunk(
                "{}",
                "\"tool_calls\"",
                ",\"usage\":{\"prompt_tokens\":18,\"completion_tokens\":10,\"total_tokens\":28}",
                "1729171479",
                NoName
            )
        );
        var options = TestPrompt();
        options.Tools = new[]
        {
            Tool(
                "test-tool",
                "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}"
            ),
        };

        await using var streamResult = await Model(handler)
            .DoStreamAsync(options, CancellationToken.None);
        var error = await Assert.ThrowsAsync<InvalidResponseDataException>(() =>
            ChatTestSupport.Read(streamResult.Stream)
        );

        Assert.Equal("Expected 'function.name' to be a string.", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream tool call with thought signature from extra_content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_tool_call_with_thought_signature_from_extra_content()
    {
        const string Gemini = "chatcmpl-gemini-thought";
        string GeminiChunk(string delta, string finishReason = "null", string? usage = null) =>
            Chunk(delta, finishReason, usage, id: Gemini)
                .Replace(",\"system_fingerprint\":\"fp_3bc1b5746c\"", "")
                .Replace("\"model\":\"grok-3\"", "\"model\":\"gemini-3-pro\"");
        var handler = Chunks(
            // First chunk with tool call start and thought signature in extra_content
            GeminiChunk(
                """{"role":"assistant","content":null,"tool_calls":[{"index":0,"id":"function-call-1","type":"function","function":{"name":"check_flight","arguments":""},"extra_content":{"google":{"thought_signature":"<Signature A>"}}}]}"""
            ),
            // Subsequent chunks with arguments
            GeminiChunk("""{"tool_calls":[{"index":0,"function":{"arguments":"{\"flight\":"}}]}"""),
            GeminiChunk("""{"tool_calls":[{"index":0,"function":{"arguments":"\"AA100\"}"}}]}"""),
            GeminiChunk(
                "{}",
                "\"tool_calls\"",
                ",\"usage\":{\"prompt_tokens\":10,\"completion_tokens\":20,\"total_tokens\":30}"
            )
        );
        var options = TestPrompt();
        options.Tools = new[]
        {
            Tool(
                "check_flight",
                "{\"type\":\"object\",\"properties\":{\"flight\":{\"type\":\"string\"}},\"required\":[\"flight\"],\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}"
            ),
        };

        var result = await Stream(Model(handler), options);

        // Find the tool-call event and verify it has the thought signature in providerMetadata
        var toolCall = PartJson(result.First(part => part.Type == "tool-call"));
        AssertMatchObject(
            """
            {
              "type": "tool-call",
              "toolCallId": "function-call-1",
              "toolName": "check_flight",
              "input": "{\"flight\":\"AA100\"}",
              "providerMetadata": {"test-provider": {"thoughtSignature": "<Signature A>"}}
            }
            """,
            toolCall
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream parallel tool calls with signature only on first call",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_parallel_tool_calls_with_signature_only_on_first_call()
    {
        const string Parallel = "chatcmpl-gemini-parallel";
        string ParallelChunk(string delta, string finishReason = "null", string? usage = null) =>
            Chunk(delta, finishReason, usage, id: Parallel)
                .Replace(",\"system_fingerprint\":\"fp_3bc1b5746c\"", "")
                .Replace("\"model\":\"grok-3\"", "\"model\":\"gemini-3-pro\"");
        var handler = Chunks(
            // First chunk with two tool calls - only first has thought signature
            ParallelChunk(
                """{"role":"assistant","content":null,"tool_calls":[{"index":0,"id":"call-paris","type":"function","function":{"name":"get_weather","arguments":""},"extra_content":{"google":{"thought_signature":"<Signature A>"}}},{"index":1,"id":"call-london","type":"function","function":{"name":"get_weather","arguments":""}}]}"""
            ),
            // Arguments for first call
            ParallelChunk(
                """{"tool_calls":[{"index":0,"function":{"arguments":"{\"location\":\"Paris\"}"}}]}"""
            ),
            // Arguments for second call
            ParallelChunk(
                """{"tool_calls":[{"index":1,"function":{"arguments":"{\"location\":\"London\"}"}}]}"""
            ),
            ParallelChunk(
                "{}",
                "\"tool_calls\"",
                ",\"usage\":{\"prompt_tokens\":10,\"completion_tokens\":20,\"total_tokens\":30}"
            )
        );
        var options = TestPrompt();
        options.Tools = new[]
        {
            Tool(
                "get_weather",
                "{\"type\":\"object\",\"properties\":{\"location\":{\"type\":\"string\"}},\"required\":[\"location\"],\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}"
            ),
        };

        var result = await Stream(Model(handler), options);

        var toolCallEvents = result.OfType<ToolCallStreamPart>().ToList();
        Assert.Equal(2, toolCallEvents.Count);

        // First tool call should have thought signature
        AssertMatchObject(
            """
            {
              "type": "tool-call",
              "toolCallId": "call-paris",
              "toolName": "get_weather",
              "providerMetadata": {"test-provider": {"thoughtSignature": "<Signature A>"}}
            }
            """,
            PartJson(toolCallEvents[0])
        );

        // Second tool call should NOT have thought signature
        AssertMatchObject(
            """{"type":"tool-call","toolCallId":"call-london","toolName":"get_weather"}""",
            PartJson(toolCallEvents[1])
        );
        Assert.Null(toolCallEvents[1].ProviderMetadata);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should stream tool call deltas when tool call arguments are passed in the first chunk",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_tool_call_deltas_when_tool_call_arguments_are_passed_in_the_first_chunk()
    {
        const string CallId = "call_O17Uplv4lJvD6DVdIvFFeRMw";
        var handler = Chunks(
            Chunk(
                """{"role":"assistant","content":null,"tool_calls":[{"index":0,"id":"call_O17Uplv4lJvD6DVdIvFFeRMw","type":"function","function":{"name":"test-tool","arguments":"{\""}}]}"""
            ),
            Args("va"),
            Args("lue"),
            Args("\":\""),
            Args("Spark"),
            Args("le"),
            Args(" Day"),
            Args("\"}"),
            TimingsFinish()
        );

        var events = await Stream(Model(handler), ToolPrompt("test-tool"));

        AssertJson(
            Join(
                StreamStart,
                ResponseMetadata(ChatId, "grok-3", Metadata),
                ToolInputStart(CallId, "test-tool"),
                ToolInputDelta(CallId, "{\""),
                ToolInputDelta(CallId, "va"),
                ToolInputDelta(CallId, "lue"),
                ToolInputDelta(CallId, "\":\""),
                ToolInputDelta(CallId, "Spark"),
                ToolInputDelta(CallId, "le"),
                ToolInputDelta(CallId, " Day"),
                ToolInputDelta(CallId, "\"}"),
                ToolInputEnd(CallId),
                ToolCall(CallId, "test-tool", "{\"value\":\"Sparkle Day\"}"),
                Finish("tool-calls", "tool_calls", UsageWithTimings)
            ),
            PartsJson(events)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should not duplicate tool calls when there is an additional empty chunk after the tool call has been completed",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_duplicate_tool_calls_when_there_is_an_additional_empty_chunk_after_the_tool_call_has_been_completed()
    {
        const string CallId = "chatcmpl-tool-b3b307239370432d9910d4b79b4dbbaa";
        const string Llama = "chat-2267f7e2910a4254bac0650ba74cfc1c";
        string LlamaChunk(string choices, string usage) =>
            "{\"id\":\""
            + Llama
            + "\",\"object\":\"chat.completion.chunk\",\"created\":1733162241,\"model\":\"meta/llama-3.1-8b-instruct:fp8\",\"choices\":"
            + choices
            + ",\"usage\":"
            + usage
            + "}";
        string Delta(string toolCalls, string usage, string finish = "null", string extra = "") =>
            LlamaChunk(
                "[{\"index\":0,\"delta\":{\"tool_calls\":"
                    + toolCalls
                    + "},\"logprobs\":null,\"finish_reason\":"
                    + finish
                    + extra
                    + "}]",
                usage
            );
        var handler = Chunks(
            LlamaChunk(
                """[{"index":0,"delta":{"role":"assistant","content":""},"logprobs":null,"finish_reason":null}]""",
                """{"prompt_tokens":226,"total_tokens":226,"completion_tokens":0}"""
            ),
            Delta(
                """[{"id":"chatcmpl-tool-b3b307239370432d9910d4b79b4dbbaa","type":"function","index":0,"function":{"name":"searchGoogle"}}]""",
                """{"prompt_tokens":226,"total_tokens":233,"completion_tokens":7}"""
            ),
            Delta(
                """[{"index":0,"function":{"arguments":"{\"query\": \""}}]""",
                """{"prompt_tokens":226,"total_tokens":241,"completion_tokens":15}"""
            ),
            Delta(
                """[{"index":0,"function":{"arguments":"latest"}}]""",
                """{"prompt_tokens":226,"total_tokens":242,"completion_tokens":16}"""
            ),
            Delta(
                """[{"index":0,"function":{"arguments":" news"}}]""",
                """{"prompt_tokens":226,"total_tokens":243,"completion_tokens":17}"""
            ),
            Delta(
                """[{"index":0,"function":{"arguments":" on"}}]""",
                """{"prompt_tokens":226,"total_tokens":244,"completion_tokens":18}"""
            ),
            Delta(
                """[{"index":0,"function":{"arguments":" ai\"}"}}]""",
                """{"prompt_tokens":226,"total_tokens":245,"completion_tokens":19}"""
            ),
            // empty arguments chunk after the tool call has already been finished:
            Delta(
                """[{"index":0,"function":{"arguments":""}}]""",
                """{"prompt_tokens":226,"total_tokens":246,"completion_tokens":20}""",
                "\"tool_calls\"",
                ",\"stop_reason\":128008"
            ),
            LlamaChunk("[]", """{"prompt_tokens":226,"total_tokens":246,"completion_tokens":20}""")
        );
        var options = TestPrompt();
        options.Tools = new[]
        {
            Tool(
                "searchGoogle",
                "{\"type\":\"object\",\"properties\":{\"query\":{\"type\":\"string\"}},\"required\":[\"query\"],\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}"
            ),
        };

        var events = await Stream(Model(handler), options);

        AssertJson(
            Join(
                StreamStart,
                ResponseMetadata(
                    Llama,
                    "meta/llama-3.1-8b-instruct:fp8",
                    "2024-12-02T17:57:21.000Z"
                ),
                ToolInputStart(CallId, "searchGoogle"),
                ToolInputDelta(CallId, "{\"query\": \""),
                ToolInputDelta(CallId, "latest"),
                ToolInputDelta(CallId, " news"),
                ToolInputDelta(CallId, " on"),
                ToolInputDelta(CallId, " ai\"}"),
                ToolInputDelta(CallId, ""),
                ToolInputEnd(CallId),
                ToolCall(CallId, "searchGoogle", "{\"query\": \"latest news on ai\"}"),
                Finish(
                    "tool-calls",
                    "tool_calls",
                    """
                    {
                      "inputTokens": {"cacheRead": 0, "noCache": 226, "total": 226},
                      "outputTokens": {"reasoning": 0, "text": 20, "total": 20},
                      "raw": {"completion_tokens": 20, "prompt_tokens": 226, "total_tokens": 246}
                    }
                    """
                )
            ),
            PartsJson(events)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream tool call that is sent in one chunk",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_tool_call_that_is_sent_in_one_chunk()
    {
        const string CallId = "call_O17Uplv4lJvD6DVdIvFFeRMw";
        var handler = Chunks(
            Chunk(
                """{"role":"assistant","content":null,"tool_calls":[{"index":0,"id":"call_O17Uplv4lJvD6DVdIvFFeRMw","type":"function","function":{"name":"test-tool","arguments":"{\"value\":\"Sparkle Day\"}"}}]}"""
            ),
            TimingsFinish()
        );

        var events = await Stream(Model(handler), ToolPrompt("test-tool"));

        AssertJson(
            Join(
                StreamStart,
                ResponseMetadata(ChatId, "grok-3", Metadata),
                ToolInputStart(CallId, "test-tool"),
                ToolInputDelta(CallId, "{\"value\":\"Sparkle Day\"}"),
                ToolInputEnd(CallId),
                ToolCall(CallId, "test-tool", "{\"value\":\"Sparkle Day\"}"),
                Finish("tool-calls", "tool_calls", UsageWithTimings)
            ),
            PartsJson(events)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream empty tool call that is sent in one chunk",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_empty_tool_call_that_is_sent_in_one_chunk()
    {
        const string CallId = "call_O17Uplv4lJvD6DVdIvFFeRMw";
        var handler = Chunks(
            Chunk(
                """{"role":"assistant","content":null,"tool_calls":[{"index":0,"id":"call_O17Uplv4lJvD6DVdIvFFeRMw","type":"function","function":{"name":"test-tool","arguments":""}}]}"""
            ),
            TimingsFinish()
        );
        var options = TestPrompt();
        options.Tools = new[]
        {
            Tool(
                "test-tool",
                "{\"type\":\"object\",\"properties\":{},\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}"
            ),
        };

        var events = await Stream(Model(handler), options);

        AssertJson(
            Join(
                StreamStart,
                ResponseMetadata(ChatId, "grok-3", Metadata),
                ToolInputStart(CallId, "test-tool"),
                ToolInputEnd(CallId),
                ToolCall(CallId, "test-tool", ""),
                Finish("tool-calls", "tool_calls", UsageWithTimings)
            ),
            PartsJson(events)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve structured error stream parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_structured_error_stream_parts()
    {
        var handler = Chunks(
            """{"error": {"message": "Context length exceeded", "code": "CONTEXT_LENGTH_EXCEEDED"}}"""
        );

        var events = await Stream(Model(handler), TestPrompt());

        AssertJson(
            Join(
                StreamStart,
                """{"type":"error","error":{"code":"CONTEXT_LENGTH_EXCEEDED","message":"Context length exceeded"}}""",
                Finish("error", null, NoUsage)
            ),
            PartsJson(events)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle unparsable stream parts",
        Coverage = UpstreamCoverage.Partial,
        Note = "Asserts a JsonParseException with the prefix. Upstream also asserts the V8 SyntaxError text; tracked in #1963."
    )]
    public async Task Should_handle_unparsable_stream_parts()
    {
        var handler = Chunks("{unparsable}");

        var events = await Stream(Model(handler), TestPrompt());

        Assert.Equal(3, events.Count);
        Assert.IsType<StreamStartStreamPart>(events[0]);
        // The engine message of the JSON syntax error differs between JavaScript and .NET.
        var error = Assert.IsType<ErrorStreamPart>(events[1]);
        var parseError = Assert.IsType<JsonParseException>(error.Exception);
        Assert.StartsWith(
            "JSON parsing failed: Text: {unparsable}.\nError message: ",
            parseError.Message
        );
        AssertJson(Finish("error", null, NoUsage), PartJson(events[2]));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass the messages and the model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_the_messages_and_the_model()
    {
        var handler = StreamResponse();

        await using var result = await Model(handler)
            .DoStreamAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
            """
            {"messages":[{"content":"Hello","role":"user"}],"model":"grok-3","stream":true}
            """,
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass video input as video_url in doStream",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_video_input_as_video_url_in_doStream()
    {
        var handler = StreamResponse();
        var options = TestPrompt();
        options.Prompt = new ModelMessage[]
        {
            new UserModelMessage(
                new UserContentPart[]
                {
                    new FileContentPart("video/mp4", "https://example.com/video.mp4", null, null),
                }
            ),
        };

        await using var result = await Model(handler)
            .DoStreamAsync(options, CancellationToken.None);

        AssertMatchObject(
            """
            {
              "messages": [
                {
                  "role": "user",
                  "content": [
                    {"type": "video_url", "video_url": {"url": "https://example.com/video.mp4"}}
                  ]
                }
              ],
              "stream": true
            }
            """,
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should pass headers", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_headers()
    {
        var handler = StreamResponse();
        var model = (Vercel.AI.OpenAICompatible.OpenAICompatibleLanguageModel)
            CreateProvider(
                    handler,
                    options => options.Headers["Custom-Provider-Header"] = "provider-header-value",
                    "https://my.api.com/v1"
                )
                .LanguageModel("grok-3");
        var options = TestPrompt();
        options.Headers = new Dictionary<string, string?>
        {
            ["Custom-Request-Header"] = "request-header-value",
        };

        await using var result = await model.DoStreamAsync(options, CancellationToken.None);

        AssertRequestHeaders(
            """
            {
              "authorization": "Bearer test-api-key",
              "content-type": "application/json",
              "custom-provider-header": "provider-header-value",
              "custom-request-header": "request-header-value"
            }
            """,
            handler.RequestHeaders
        );

        // Upstream's test server does not report the user-agent header, and the .NET HTTP client adds
        // content-length; check both instead of ignoring them (#2353).
        Assert.Contains(
            "ai-sdk-openai-compatible/" + AiSdkVersion.Version,
            handler.RequestHeaders["user-agent"]
        );
        Assert.Equal(
            (long)System.Text.Encoding.UTF8.GetByteCount(handler.Body),
            handler.RequestContentLength!.Value
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include provider-specific options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_provider_specific_options()
    {
        var handler = StreamResponse();
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions(
            "test-provider",
            "{\"someCustomOption\":\"test-value\"}"
        );

        await using var result = await Model(handler)
            .DoStreamAsync(options, CancellationToken.None);

        AssertJson(
            """
            {
              "messages": [{"content": "Hello", "role": "user"}],
              "model": "grok-3",
              "someCustomOption": "test-value",
              "stream": true
            }
            """,
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not include provider-specific options for different provider",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_include_provider_specific_options_for_different_provider()
    {
        var handler = StreamResponse();
        var options = TestPrompt();
        options.ProviderOptions = ProviderOptions(
            "notThisProviderName",
            "{\"someCustomOption\":\"test-value\"}"
        );

        await using var result = await Model(handler)
            .DoStreamAsync(options, CancellationToken.None);

        AssertJson(
            """{"messages":[{"content":"Hello","role":"user"}],"model":"grok-3","stream":true}""",
            Body(handler.Body)
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should send request body", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_request_body()
    {
        var handler = StreamResponse();

        await using var result = await Model(handler)
            .DoStreamAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
            """
            {"messages":[{"content":"Hello","role":"user"}],"model":"grok-3","stream":true}
            """,
            Node(result.Request!.Body)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should extract response metadata after an empty placeholder chunk",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_response_metadata_after_an_empty_placeholder_chunk()
    {
        var handler = ChunksFixture("placeholder-first-chunk");

        var events = await Stream(Model(handler), TestPrompt());

        AssertJson(
            """
            {
              "type": "response-metadata",
              "id": "chatcmpl-123",
              "modelId": "actual-model-name",
              "timestamp": "2023-11-14T22:13:20.000Z"
            }
            """,
            PartJson(events.First(part => part.Type == "response-metadata"))
        );
    }
}
