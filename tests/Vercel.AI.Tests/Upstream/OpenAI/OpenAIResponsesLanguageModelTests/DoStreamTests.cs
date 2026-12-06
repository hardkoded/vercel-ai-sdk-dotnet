// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using Vercel.AI.Tests.Upstream.ProviderUtils;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doStream</c>.</summary>
public sealed class DoStreamTests
{
    [Fact]
    [UpstreamTest(
        StreamId
            + "should parse a response.completed event that is larger than the default maximum event size",
        Coverage = UpstreamCoverage.Covered,
        Commit = "80d778a6d509a1932dffb5063c9a8ba1a26caaba"
    )]
    public async Task Should_parse_a_response_completed_event_that_is_larger_than_the_default_maximum_event_size()
    {
        // `response.completed` repeats every output item, so several base64
        // images make it larger than 64 MiB. It arrives in several chunks.
        using var content = new RepeatingContent(
            "data: {\"type\":\"response.completed\",\"response\":{\"id\":\"resp_1\",\"created_at\":1741269019,\"model\":\"gpt-5.4\",\"service_tier\":\"default\",\"usage\":{\"input_tokens\":10,\"input_tokens_details\":{\"cached_tokens\":0},\"output_tokens\":20,\"output_tokens_details\":{\"reasoning_tokens\":0}},\"output\":[{\"type\":\"image_generation_call\",\"id\":\"ig_1\",\"status\":\"completed\",\"result\":\"",
            new string('A', 1024 * 1024),
            65,
            "\"}]}}\n\n"
        );
        var capture = new OpenAICapture { ResponseContent = content };

        var result = await OpenAIResponsesStreamSupport
            .Model(capture, "gpt-5.4")
            .DoStreamAsync(OpenAIResponsesStreamSupport.Options(), CancellationToken.None);
        var parts = await OpenAITestSupport.Read(result);

        // Usage and the finish reason are read only from `response.completed`,
        // so they show that the 65 MiB event parsed.
        Assert.DoesNotContain(parts, part => part is ErrorStreamPart);
        var finish = Assert.Single(parts.OfType<FinishStreamPart>());
        Assert.Equal(10, finish.Usage.InputTokens);
        Assert.Equal(20, finish.Usage.OutputTokens);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
    }

    [Theory]
    [InlineData(null, null, FinishReason.Interrupted)]
    [InlineData("response.completed", null, FinishReason.Stop)]
    [InlineData("response.incomplete", "max_output_tokens", FinishReason.Length)]
    [InlineData("response.incomplete", "unknown_reason", FinishReason.Other)]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream::maps a stream ending with %s (%s) to %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Maps_a_stream_ending_with_to(
        string? type,
        string? reason,
        FinishReason unified
    )
    {
        var events = new List<JsonNode>
        {
            new JsonObject
            {
                ["type"] = "response.created",
                ["response"] = new JsonObject
                {
                    ["id"] = "r1",
                    ["created_at"] = 1,
                    ["model"] = "gpt-4o",
                    ["status"] = "in_progress",
                },
            },
            new JsonObject
            {
                ["type"] = "response.output_item.added",
                ["output_index"] = 0,
                ["item"] = new JsonObject
                {
                    ["type"] = "message",
                    ["id"] = "msg1",
                    ["role"] = "assistant",
                    ["status"] = "in_progress",
                    ["content"] = new JsonArray(),
                },
            },
            new JsonObject
            {
                ["type"] = "response.output_text.delta",
                ["item_id"] = "msg1",
                ["output_index"] = 0,
                ["content_index"] = 0,
                ["delta"] = "Partial answer",
            },
        };
        if (type != null)
        {
            events.Add(
                new JsonObject
                {
                    ["type"] = type,
                    ["response"] = new JsonObject
                    {
                        ["incomplete_details"] =
                            reason == null ? null : new JsonObject { ["reason"] = reason },
                    },
                }
            );
        }

        var parts = await OpenAIResponsesSupport.Stream(OpenAIResponsesSupport.Sse(events));

        Assert.Contains(parts, part => part is TextDeltaStreamPart { Delta: "Partial answer" });
        Assert.Empty(parts.OfType<ErrorStreamPart>());
        var finish = Assert.Single(parts.OfType<FinishStreamPart>());
        Assert.Equal(unified, finish.FinishReason);
        Assert.Equal(reason, finish.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream::preserves repeated citation ranges and versioned fragment URLs with Unicode text in generation and streaming",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_repeated_citation_ranges_and_versioned_fragment_URLs_with_Unicode_text_in_generation_and_streaming()
    {
        const string text = "🧪 café — 東京 café";
        const string url = "https://example.com/article?oldid=42#:~:text=caf%C3%A9";
        JsonArray Annotations() =>
            new()
            {
                new JsonObject
                {
                    ["type"] = "url_citation",
                    ["url"] = url,
                    ["title"] = "Café",
                    ["start_index"] = 2,
                    ["end_index"] = 6,
                },
                new JsonObject
                {
                    ["type"] = "url_citation",
                    ["url"] = url,
                    ["title"] = "Café",
                    ["start_index"] = 12,
                    ["end_index"] = 16,
                },
            };

        var generated = OpenAIResponsesSupport.Generate(
            new JsonObject
            {
                ["id"] = "response",
                ["model"] = "gpt-5-nano",
                ["output"] = new JsonArray
                {
                    new JsonObject
                    {
                        ["id"] = "message",
                        ["type"] = "message",
                        ["role"] = "assistant",
                        ["content"] = new JsonArray
                        {
                            new JsonObject
                            {
                                ["type"] = "output_text",
                                ["text"] = text,
                                ["annotations"] = Annotations(),
                            },
                        },
                    },
                },
                ["usage"] = new JsonObject { ["input_tokens"] = 1, ["output_tokens"] = 1 },
            }
        );
        var generatedText = Assert.IsType<OpenAIText>(
            Assert.Single(generated.Content.OfType<GeneratedText>())
        );
        var expectedCitations = $$"""
            [
              { "source": { "type": "source", "sourceType": "url", "id": "{{url}}", "url": "{{url}}", "title": "Café" }, "startIndex": 2, "endIndex": 6 },
              { "source": { "type": "source", "sourceType": "url", "id": "{{url}}", "url": "{{url}}", "title": "Café" }, "startIndex": 12, "endIndex": 16 }
            ]
            """;
        Assert.Equal(text, generatedText.Text);
        JsonAssert.Equal(
            OpenAIResponsesSupport.CitationsJson(generatedText.Citations),
            expectedCitations
        );

        var events = new List<JsonNode>
        {
            new JsonObject
            {
                ["type"] = "response.output_item.added",
                ["output_index"] = 0,
                ["item"] = new JsonObject
                {
                    ["type"] = "message",
                    ["id"] = "message",
                    ["role"] = "assistant",
                },
            },
            new JsonObject
            {
                ["type"] = "response.output_text.delta",
                ["item_id"] = "message",
                ["delta"] = text,
            },
        };
        foreach (var annotation in Annotations())
        {
            events.Add(
                new JsonObject
                {
                    ["type"] = "response.output_text.annotation.added",
                    ["annotation"] = annotation!.DeepClone(),
                }
            );
        }

        events.Add(
            new JsonObject
            {
                ["type"] = "response.output_item.done",
                ["output_index"] = 0,
                ["item"] = new JsonObject { ["type"] = "message", ["id"] = "message" },
            }
        );

        var parts = await OpenAIResponsesSupport.Stream(OpenAIResponsesSupport.Sse(events));

        Assert.Empty(parts.OfType<ErrorStreamPart>());
        Assert.Equal(text, parts.OfType<TextDeltaStreamPart>().First().Delta);
        var end = parts.OfType<TextEndStreamPart>().First();
        JsonAssert.Equal(OpenAIResponsesSupport.CitationsJson(end.Citations), expectedCitations);
        var annotations = end.ProviderMetadata!.Value.GetProperty("openai")
            .GetProperty("annotations");
        JsonAssert.Equal(annotations, Annotations().ToJsonString());
    }

    private static string FunctionCallStream(
        string model,
        string itemId,
        string callId,
        string? @namespace
    )
    {
        var response = new JsonObject
        {
            ["id"] = "resp_ns",
            ["created_at"] = 1741362087,
            ["model"] = model,
        };
        var done = new JsonObject
        {
            ["type"] = "function_call",
            ["id"] = itemId,
            ["call_id"] = callId,
            ["name"] = "get_weather",
            ["arguments"] = "{\"location\":\"NYC\"}",
            ["status"] = "completed",
        };
        if (@namespace != null)
        {
            done["namespace"] = @namespace;
        }

        return OpenAIResponsesSupport.Sse(
            new JsonNode[]
            {
                new JsonObject
                {
                    ["type"] = "response.created",
                    ["response"] = response.DeepClone(),
                },
                new JsonObject
                {
                    ["type"] = "response.output_item.added",
                    ["output_index"] = 0,
                    ["item"] = new JsonObject
                    {
                        ["type"] = "function_call",
                        ["id"] = itemId,
                        ["call_id"] = callId,
                        ["name"] = "get_weather",
                        ["arguments"] = "",
                        ["status"] = "in_progress",
                    },
                },
                new JsonObject
                {
                    ["type"] = "response.function_call_arguments.delta",
                    ["item_id"] = itemId,
                    ["output_index"] = 0,
                    ["delta"] = "{\"location\":\"NYC\"}",
                },
                new JsonObject
                {
                    ["type"] = "response.function_call_arguments.done",
                    ["item_id"] = itemId,
                    ["output_index"] = 0,
                    ["arguments"] = "{\"location\":\"NYC\"}",
                },
                new JsonObject
                {
                    ["type"] = "response.output_item.done",
                    ["output_index"] = 0,
                    ["item"] = done,
                },
                new JsonObject
                {
                    ["type"] = "response.completed",
                    ["response"] = new JsonObject
                    {
                        ["id"] = "resp_ns",
                        ["status"] = "completed",
                        ["usage"] = new JsonObject { ["input_tokens"] = 0, ["output_tokens"] = 0 },
                    },
                },
            }
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream::should finish a prewarm stream with no content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_finish_a_prewarm_stream_with_no_content()
    {
        var capture = new OpenAICapture
        {
            ServerSentEvents = OpenAIResponsesSupport.Sse(
                new JsonNode[]
                {
                    JsonNode.Parse(
                        """{"type":"response.created","response":{"id":"resp_prewarm","created_at":1,"model":"gpt-6.1-sol"}}"""
                    )!,
                    JsonNode.Parse(
                        """
                        {
                          "type": "response.completed",
                          "response": {
                            "incomplete_details": null,
                            "output": [],
                            "usage": {
                              "input_tokens": 2048,
                              "input_tokens_details": {
                                "cached_tokens": 0,
                                "cache_write_tokens": 2048,
                                "cache_write_tokens_details": { "ttl_30m_tokens": 0, "ttl_12h_tokens": 2048 }
                              },
                              "output_tokens": 0
                            }
                          }
                        }
                        """
                    )!,
                }
            ),
        };

        var events = await OpenAITestSupport.Read(
            await OpenAITestSupport
                .Provider(capture)
                .ResponsesModel("gpt-6.1-sol")
                .DoStreamAsync(
                    new LanguageModelCallOptions
                    {
                        Prompt = OpenAITestSupport.Hello().Prompt,
                        ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(
                            """{"promptCacheOptions":{"ttl":"12h","prewarm":true}}"""
                        ),
                    },
                    CancellationToken.None
                )
        );

        Assert.DoesNotContain(events, @event =>
            @event is TextStartStreamPart or TextDeltaStreamPart or ErrorStreamPart
        );
        var finish = Assert.IsType<FinishStreamPart>(events[^1]);
        Assert.Equal(2048, finish.Usage.InputTokens);
        Assert.Equal(0, finish.Usage.NoCacheInputTokens);
        Assert.Equal(2048, finish.Usage.CacheWriteTokens);
        Assert.Equal(0, finish.Usage.OutputTokens);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream::should preserve namespace on streaming function_call output",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_namespace_on_streaming_function_call_output()
    {
        var events = await OpenAIResponsesSupport.Stream(
            FunctionCallStream("gpt-5.4", "fc_ns_1", "call_ns_1", "weather_ns"),
            OpenAIResponsesSupport.TestTools
        );

        var toolCall = Assert.Single(events.OfType<ToolCallStreamPart>());
        var openai = toolCall.ProviderMetadata!.Value.GetProperty("openai");
        Assert.Equal("fc_ns_1", openai.GetProperty("itemId").GetString());
        Assert.Equal("weather_ns", openai.GetProperty("namespace").GetString());

        var toolInputEnd = Assert.Single(events.OfType<ToolInputEndStreamPart>());
        Assert.Equal(
            "weather_ns",
            toolInputEnd
                .ProviderMetadata!.Value.GetProperty("openai")
                .GetProperty("namespace")
                .GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream::should not set namespace on streaming function_call when absent",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_set_namespace_on_streaming_function_call_when_absent()
    {
        var events = await OpenAIResponsesSupport.Stream(
            FunctionCallStream("gpt-4o", "fc_plain", "call_plain", null),
            OpenAIResponsesSupport.TestTools
        );

        var toolCall = Assert.Single(events.OfType<ToolCallStreamPart>());
        Assert.False(
            toolCall
                .ProviderMetadata!.Value.GetProperty("openai")
                .TryGetProperty("namespace", out _)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream::should preserve async mode on streamed function calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_async_mode_on_streamed_function_calls()
    {
        JsonObject FunctionCall(string arguments, string status) =>
            new()
            {
                ["id"] = "fc_async",
                ["type"] = "function_call",
                ["name"] = "weather",
                ["call_id"] = "call_async",
                ["arguments"] = arguments,
                ["status"] = status,
                ["async"] = true,
            };

        var events = await OpenAIResponsesSupport.Stream(
            OpenAIResponsesSupport.Sse(
                new JsonNode[]
                {
                    new JsonObject
                    {
                        ["type"] = "response.created",
                        ["response"] = new JsonObject
                        {
                            ["id"] = "response_async",
                            ["created_at"] = 1,
                            ["model"] = "gpt-6-astra",
                        },
                    },
                    new JsonObject
                    {
                        ["type"] = "response.output_item.added",
                        ["output_index"] = 0,
                        ["item"] = FunctionCall("", "in_progress"),
                    },
                    new JsonObject
                    {
                        ["type"] = "response.output_item.done",
                        ["output_index"] = 0,
                        ["item"] = FunctionCall("""{"location":"Berlin"}""", "completed"),
                    },
                    new JsonObject
                    {
                        ["type"] = "response.completed",
                        ["response"] = new JsonObject
                        {
                            ["incomplete_details"] = null,
                            ["output"] = new JsonArray(
                                FunctionCall("""{"location":"Berlin"}""", "completed")
                            ),
                            ["usage"] = new JsonObject
                            {
                                ["input_tokens"] = 1,
                                ["output_tokens"] = 2,
                            },
                        },
                    },
                }
            ),
            OpenAIResponsesSupport.TestTools
        );

        var toolCall = events.OfType<ToolCallStreamPart>().First();
        Assert.Equal("call_async", toolCall.ToolCallId);
        Assert.Equal("weather", toolCall.ToolName);
        Assert.Equal("""{"location":"Berlin"}""", toolCall.ArgumentsJson);
        JsonAssert.Equal(
            toolCall.ProviderMetadata!.Value,
            """{"openai":{"itemId":"fc_async","async":true}}"""
        );
    }

    private const string RefusalStream =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream::";

    [Fact]
    [UpstreamTest(
        RefusalStream
            + "should stream refusal content parts as text and map the finish reason to content-filter",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6b97088662a270e9bb556c78d43b955869e7d9fc"
    )]
    public async Task Should_stream_refusal_content_parts_as_text_and_map_the_finish_reason_to_content_filter()
    {
        var events = OpenAIResponsesSupport
            .Fixture("openai-refusal.1.chunks.txt")
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => JsonNode.Parse(line)!);

        var parts = await OpenAIResponsesSupport.Stream(OpenAIResponsesSupport.Sse(events));

        OpenAIResponsesSupport.AssertStreamSnapshot(parts, "openai-refusal.1");
    }

    [Fact]
    [UpstreamTest(
        RefusalStream
            + "should prefer tool-calls over content-filter when a refusal is streamed with a function call",
        Coverage = UpstreamCoverage.Covered,
        Commit = "6b97088662a270e9bb556c78d43b955869e7d9fc"
    )]
    public async Task Should_prefer_tool_calls_over_content_filter_when_a_refusal_is_streamed_with_a_function_call()
    {
        var messageItem = JsonNode.Parse(
            """{"id":"msg_refusal_function_call","type":"message","status":"completed","role":"assistant","content":[{"type":"refusal","refusal":"I can't do that, but I can check the weather."}]}"""
        )!;
        var inProgressMessage = JsonNode.Parse(
            """{"id":"msg_refusal_function_call","type":"message","status":"in_progress","role":"assistant","content":[]}"""
        )!;
        var functionCallItem = JsonNode.Parse(
            """{"id":"fc_1","type":"function_call","name":"weather","call_id":"call_1","arguments":"{\"location\":\"Paris\"}","status":"completed"}"""
        )!;
        var inProgressCall = JsonNode.Parse(
            """{"id":"fc_1","type":"function_call","name":"weather","call_id":"call_1","arguments":"","status":"in_progress"}"""
        )!;
        const string refusal = "I can't do that, but I can check the weather.";

        var events = new List<JsonNode>
        {
            new JsonObject
            {
                ["type"] = "response.created",
                ["response"] = new JsonObject
                {
                    ["id"] = "r1",
                    ["created_at"] = 1,
                    ["model"] = "gpt-4o",
                },
            },
            new JsonObject
            {
                ["type"] = "response.output_item.added",
                ["output_index"] = 0,
                ["item"] = inProgressMessage,
            },
            new JsonObject
            {
                ["type"] = "response.refusal.delta",
                ["item_id"] = "msg_refusal_function_call",
                ["output_index"] = 0,
                ["content_index"] = 0,
                ["delta"] = refusal,
            },
            new JsonObject
            {
                ["type"] = "response.refusal.done",
                ["item_id"] = "msg_refusal_function_call",
                ["output_index"] = 0,
                ["content_index"] = 0,
                ["refusal"] = refusal,
            },
            new JsonObject
            {
                ["type"] = "response.output_item.done",
                ["output_index"] = 0,
                ["item"] = messageItem.DeepClone(),
            },
            new JsonObject
            {
                ["type"] = "response.output_item.added",
                ["output_index"] = 1,
                ["item"] = inProgressCall,
            },
            new JsonObject
            {
                ["type"] = "response.function_call_arguments.delta",
                ["item_id"] = "fc_1",
                ["output_index"] = 1,
                ["delta"] = "{\"location\":\"Paris\"}",
            },
            new JsonObject
            {
                ["type"] = "response.function_call_arguments.done",
                ["item_id"] = "fc_1",
                ["output_index"] = 1,
                ["arguments"] = "{\"location\":\"Paris\"}",
            },
            new JsonObject
            {
                ["type"] = "response.output_item.done",
                ["output_index"] = 1,
                ["item"] = functionCallItem.DeepClone(),
            },
            new JsonObject
            {
                ["type"] = "response.completed",
                ["response"] = new JsonObject
                {
                    ["incomplete_details"] = null,
                    ["output"] = new JsonArray(
                        messageItem.DeepClone(),
                        functionCallItem.DeepClone()
                    ),
                    ["usage"] = new JsonObject { ["input_tokens"] = 1, ["output_tokens"] = 2 },
                },
            },
        };

        var parts = await OpenAIResponsesSupport.Stream(
            OpenAIResponsesSupport.Sse(events),
            OpenAIResponsesSupport.TestTools
        );

        Assert.Equal(
            new[]
            {
                "stream-start",
                "response-metadata",
                "text-start",
                "text-delta",
                "text-end",
                "tool-input-start",
                "tool-input-delta",
                "tool-input-end",
                "tool-call",
                "finish",
            },
            parts.Select(part => part.Type)
        );
        var finish = Assert.IsType<FinishStreamPart>(parts[^1]);
        Assert.Equal(FinishReason.ToolCalls, finish.FinishReason);
        Assert.Null(finish.RawFinishReason);
        Assert.Equal(
            refusal,
            string.Concat(parts.OfType<TextDeltaStreamPart>().Select(part => part.Delta))
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream::should return helpful error when Chat Completions stream is received",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_helpful_error_when_Chat_Completions_stream_is_received()
    {
        const string chunk =
            """{"choices":[],"created":0,"id":"","model":"","object":"","prompt_filter_results":[{"prompt_index":0,"content_filter_results":{}}]}""";
        var parts = await OpenAIResponsesSupport.Stream("data:" + chunk + "\n\ndata: [DONE]\n\n");

        var error = parts.OfType<ErrorStreamPart>().Single();
        Assert.Equal(
            "Received a Chat Completions stream while using the OpenAI Responses API. "
                + "The default OpenAI provider model uses the Responses API. If your custom baseURL targets a Chat Completions-compatible endpoint, use openai.chat('model-id') or createOpenAI(...).chat('model-id') instead. "
                + "You can also use @ai-sdk/openai-compatible for OpenAI-compatible providers.",
            error.Message
        );
        var apiCallError = Assert.IsType<Vercel.AI.Provider.ApiException>(error.Exception);
        Assert.True(Vercel.AI.Provider.ApiException.IsInstance(apiCallError));
        Assert.Equal(chunk, apiCallError.ResponseBody);
        Assert.False(apiCallError.IsRetryable);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream::should continue ignoring unknown event types",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_continue_ignoring_unknown_event_types()
    {
        var parts = await OpenAIResponsesSupport.Stream(
            OpenAIResponsesSupport.Sse(
                new JsonNode[]
                {
                    JsonNode.Parse(
                        """{"type":"response.created","response":{"id":"response_1","created_at":1,"model":"gpt-5.1"}}"""
                    )!,
                    JsonNode.Parse("""{"type":"response.future_event","value":"ignored"}""")!,
                    JsonNode.Parse(
                        """{"type":"response.completed","response":{"incomplete_details":null,"output":[],"usage":{"input_tokens":1,"output_tokens":2}}}"""
                    )!,
                }
            )
        );

        Assert.DoesNotContain(parts, part => part is ErrorStreamPart);
        var finish = Assert.IsType<FinishStreamPart>(parts[^1]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
    }

    private const string StreamId =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream::";

    private const string ParallelToolCallInput =
        """{"tool_uses":[{"recipient_name":"functions.weather","parameters":{"location":"San Francisco"}},{"recipient_name":"functions.cityAttractions","parameters":{"city":"Rome"}}]}""";

    // parallelToolCallProviderMetadata of the upstream test file.
    private static string ParallelToolCallProviderMetadata(int index) =>
        "{\"openai\":{\"parallelToolCall\":{\"itemId\":\"fc_parallel\",\"toolCallId\":\"call_parallel\",\"toolName\":\"parallel\""
        + (
            index == 0
                ? ",\"input\":" + System.Text.Json.JsonSerializer.Serialize(ParallelToolCallInput)
                : string.Empty
        )
        + ",\"index\":"
        + index
        + ",\"count\":2}}}";

    private static List<LanguageModelStreamPart> ToolParts(
        IEnumerable<LanguageModelStreamPart> parts
    ) => parts.Where(part => part.Type.StartsWith("tool-", StringComparison.Ordinal)).ToList();

    [Fact]
    [UpstreamTest(
        StreamId + "should signal schema-invalid known events and finish with error",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_signal_schema_invalid_known_events_and_finish_with_error()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("schema-invalid"),
            "gpt-5.1"
        );

        Assert.Equal(4, run.Parts.OfType<ErrorStreamPart>().Count());
        Assert.DoesNotContain(run.Parts, part => part is ToolCallStreamPart);
        var finish = Assert.IsType<FinishStreamPart>(run.Parts[^1]);
        Assert.Equal(FinishReason.Error, finish.FinishReason);
    }

    [Fact]
    [UpstreamTest(StreamId + "should stream text deltas", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_stream_text_deltas()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("text-deltas"),
            "gpt-4o"
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.text-deltas"
        );
    }

    [Fact]
    [UpstreamTest(
        StreamId + "should send finish reason for incomplete response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_finish_reason_for_incomplete_response()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("incomplete"),
            "gpt-4o"
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.incomplete"
        );
    }

    [Fact]
    [UpstreamTest(
        StreamId + "should send streaming tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_streaming_tool_calls()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("tool-calls"),
            "gpt-4o",
            OpenAIResponsesStreamSupport.Options(OpenAIResponsesSupport.TestTools)
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.tool-calls"
        );
    }

    [Fact]
    [UpstreamTest(
        StreamId + "should expand a streamed internal parallel tool call wrapper",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expand_a_streamed_internal_parallel_tool_call_wrapper()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.FixtureSse("parallel-tool-call-wrapper.1"),
            "gpt-5.4",
            OpenAIResponsesStreamSupport.Options(OpenAIResponsesSupport.TestTools)
        );

        OpenAIResponsesSupport.AssertStreamJson(
            ToolParts(run.Parts),
            """
            [
              {"type":"tool-input-start","id":"call_parallel_0","toolName":"weather"},
              {"type":"tool-input-delta","id":"call_parallel_0","delta":"{\"location\":\"San Francisco\"}"},
              {"type":"tool-input-end","id":"call_parallel_0"},
              {"type":"tool-call","toolCallId":"call_parallel_0","toolName":"weather","input":"{\"location\":\"San Francisco\"}","providerMetadata":@@META0@@},
              {"type":"tool-input-start","id":"call_parallel_1","toolName":"cityAttractions"},
              {"type":"tool-input-delta","id":"call_parallel_1","delta":"{\"city\":\"Rome\"}"},
              {"type":"tool-input-end","id":"call_parallel_1"},
              {"type":"tool-call","toolCallId":"call_parallel_1","toolName":"cityAttractions","input":"{\"city\":\"Rome\"}","providerMetadata":@@META1@@}
            ]
            """.Replace("@@META0@@", ParallelToolCallProviderMetadata(0)).Replace(
                "@@META1@@",
                ParallelToolCallProviderMetadata(1)
            )
        );
    }

    [Fact]
    [UpstreamTest(
        StreamId + "should replay streamed wrapper input when expansion fails",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_replay_streamed_wrapper_input_when_expansion_fails()
    {
        string[] inputDeltas =
        [
            "{\"tool_uses\":[",
            "{\"recipient_name\":\"functions.weather\",\"parameters\":{}}]",
        ];
        var input = string.Concat(inputDeltas);

        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("wrapper-replay"),
            "gpt-5.4",
            OpenAIResponsesStreamSupport.Options(OpenAIResponsesSupport.TestTools)
        );

        var expected = new JsonArray
        {
            new JsonObject
            {
                ["type"] = "tool-input-start",
                ["id"] = "call_parallel_malformed",
                ["toolName"] = "parallel",
            },
        };
        foreach (var delta in inputDeltas)
        {
            expected.Add(
                new JsonObject
                {
                    ["type"] = "tool-input-delta",
                    ["id"] = "call_parallel_malformed",
                    ["delta"] = delta,
                }
            );
        }

        expected.Add(
            new JsonObject { ["type"] = "tool-input-end", ["id"] = "call_parallel_malformed" }
        );
        expected.Add(
            new JsonObject
            {
                ["type"] = "tool-call",
                ["toolCallId"] = "call_parallel_malformed",
                ["toolName"] = "parallel",
                ["input"] = input,
                ["providerMetadata"] = JsonNode.Parse(
                    """{"openai":{"itemId":"fc_parallel_malformed"}}"""
                ),
            }
        );
        OpenAIResponsesSupport.AssertStreamJson(ToolParts(run.Parts), expected.ToJsonString());
    }

    [Fact]
    [UpstreamTest(
        StreamId + "should flush streamed wrapper input when the stream ends early",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_flush_streamed_wrapper_input_when_the_stream_ends_early()
    {
        string[] inputDeltas = ["{\"tool_uses\":[", "{\"recipient_name\":"];

        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("wrapper-flush"),
            "gpt-5.4",
            OpenAIResponsesStreamSupport.Options(OpenAIResponsesSupport.TestTools)
        );

        var expected = new JsonArray
        {
            new JsonObject
            {
                ["type"] = "tool-input-start",
                ["id"] = "call_parallel_truncated",
                ["toolName"] = "parallel",
            },
        };
        foreach (var delta in inputDeltas)
        {
            expected.Add(
                new JsonObject
                {
                    ["type"] = "tool-input-delta",
                    ["id"] = "call_parallel_truncated",
                    ["delta"] = delta,
                }
            );
        }

        OpenAIResponsesSupport.AssertStreamJson(ToolParts(run.Parts), expected.ToJsonString());
    }

    [Fact]
    [UpstreamTest(
        StreamId + "should expose reasoning context and cache writes when streaming",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_reasoning_context_and_cache_writes_when_streaming()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("reasoning-context"),
            "gpt-5.6"
        );

        var finish = Assert.IsType<FinishStreamPart>(run.Parts[^1]);
        var openai = finish.ProviderMetadata!.Value.GetProperty("openai");
        Assert.Equal("resp_gpt56", openai.GetProperty("responseId").GetString());
        Assert.Equal("all_turns", openai.GetProperty("reasoningContext").GetString());
        Assert.Equal(100, finish.Usage.InputTokens);
        Assert.Equal(35, finish.Usage.NoCacheInputTokens);
        Assert.Equal(40, finish.Usage.CacheReadTokens);
        Assert.Equal(25, finish.Usage.CacheWriteTokens);
    }

    [Fact]
    [UpstreamTest(StreamId + "Should handle service tier", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_handle_service_tier()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("service-tier"),
            "gpt-5-nano",
            OpenAIResponsesStreamSupport.Options(openai: """{"serviceTier":"flex"}""")
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.service-tier"
        );
    }

    [Fact]
    [UpstreamTest(StreamId + "should handle logprobs", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_handle_logprobs()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("logprobs"),
            "gpt-4o",
            OpenAIResponsesStreamSupport.Options(openai: """{"logprobs":1}""")
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.logprobs"
        );
    }
}
