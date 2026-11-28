// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.OpenAICompatibleChatTestSupport;
using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.StreamExpectations;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Port of <c>openai-compatible-chat-language-model.test.ts</c> &gt; <c>doStream &gt; refusal</c>.</summary>
public sealed class DoStreamRefusalTests
{
    private const string UpstreamCommit = "71aa4dd03a840c9a98bc7426402a96fb9fe147c2";
    private const string Prefix =
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doStream > refusal::";

    private static string Chunk(string id, string delta, string finishReason = "null") =>
        $$"""{"id":"{{id}}","object":"chat.completion.chunk","created":1,"model":"grok-3","choices":[{"index":0,"delta":{{delta}},"finish_reason":{{finishReason}}}]}""";

    [Fact]
    [UpstreamTest(
        Prefix + "should stream a refusal as text deltas",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_stream_a_refusal_as_text_deltas()
    {
        const string Id = "chatcmpl-refusal";
        var handler = Chunks(
            Chunk(Id, """{"role":"assistant","content":null,"refusal":""}"""),
            Chunk(Id, """{"content":"Here is the first part. "}"""),
            Chunk(Id, """{"refusal":"I"}"""),
            Chunk(Id, """{"refusal":" cannot continue."}"""),
            Chunk(Id, "{}", "\"stop\"")
        );

        var events = await Stream(Model(handler), TestPrompt());

        AssertJson(
            Join(
                StreamStart,
                ResponseMetadata(Id, "grok-3", "1970-01-01T00:00:01.000Z"),
                TextStart(),
                TextDelta("Here is the first part. "),
                TextDelta("I"),
                TextDelta(" cannot continue."),
                TextEnd(),
                Finish("content-filter", "stop", NoUsage)
            ),
            PartsJson(events)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream a refusal from a real response",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_stream_a_refusal_from_a_real_response()
    {
        var handler = ChunksFixture("openai-compatible-refusal");

        var events = await Stream(Model(handler), TestPrompt());

        AssertJson(
            Join(
                StreamStart,
                ResponseMetadata(
                    "chatcmpl-Egy8JJMAXIgJFShRu005fXq2s5nXY",
                    "gpt-4o-2024-08-06",
                    "2026-11-05T20:13:55.000Z"
                ),
                TextStart(),
                TextDelta("I'm"),
                TextDelta(" sorry"),
                TextDelta(","),
                TextDelta(" but"),
                TextDelta(" I"),
                TextDelta(" can't"),
                TextDelta(" assist"),
                TextDelta(" with"),
                TextDelta(" that"),
                TextDelta(" request"),
                TextDelta("."),
                TextEnd(),
                Finish(
                    "content-filter",
                    "stop",
                    """
                    {
                      "inputTokens": {"cacheRead": 0, "noCache": 74, "total": 74},
                      "outputTokens": {"reasoning": 0, "text": 12, "total": 12},
                      "raw": {
                        "completion_tokens": 12,
                        "completion_tokens_details": {
                          "accepted_prediction_tokens": 0,
                          "audio_tokens": 0,
                          "reasoning_tokens": 0,
                          "rejected_prediction_tokens": 0
                        },
                        "prompt_tokens": 74,
                        "prompt_tokens_details": {"audio_tokens": 0, "cached_tokens": 0},
                        "total_tokens": 86
                      }
                    }
                    """,
                    """{"test-provider":{"acceptedPredictionTokens":0,"rejectedPredictionTokens":0}}"""
                )
            ),
            PartsJson(events)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream a refusal and the finish reason from the same chunk",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_stream_a_refusal_and_the_finish_reason_from_the_same_chunk()
    {
        const string Id = "chatcmpl-refusal";
        var handler = Chunks(
            Chunk(Id, """{"role":"assistant","content":null}"""),
            // many OpenAI-compatible servers send the last (refusal) delta and
            // the finish reason in the same chunk:
            Chunk(Id, """{"refusal":"I cannot continue."}""", "\"stop\"")
        );

        var parts = await Stream(Model(handler), TestPrompt());

        AssertJson(Join(TextDelta("I cannot continue.")), OfType(parts, "text-delta"));
        AssertMatchObject(
            """{"finishReason":{"unified":"content-filter","raw":"stop"}}""",
            PartJson(parts.First(part => part.Type == "finish"))
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream a refusal combined with tool calls",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_stream_a_refusal_combined_with_tool_calls()
    {
        const string Id = "chatcmpl-refusal-tool-calls";
        var handler = Chunks(
            Chunk(Id, """{"role":"assistant","content":null,"refusal":"Let me look that up."}"""),
            Chunk(
                Id,
                """{"tool_calls":[{"index":0,"id":"call-1","type":"function","function":{"name":"test-tool","arguments":"{\"value\":"}}]}"""
            ),
            Chunk(Id, """{"tool_calls":[{"index":0,"function":{"arguments":"\"Spark\"}"}}]}"""),
            Chunk(Id, "{}", "\"tool_calls\"")
        );
        var options = TestPrompt();
        options.Tools = new[] { Tool("test-tool", ValueSchema) };

        var parts = await Stream(Model(handler), options);

        AssertJson(Join(TextDelta("Let me look that up.")), OfType(parts, "text-delta"));
        AssertMatchObject(
            """
            {
              "type": "tool-call",
              "toolCallId": "call-1",
              "toolName": "test-tool",
              "input": "{\"value\":\"Spark\"}"
            }
            """,
            PartJson(parts.First(part => part.Type == "tool-call"))
        );
        // a tool call wins over the refusal:
        AssertMatchObject(
            """{"finishReason":{"unified":"tool-calls","raw":"tool_calls"}}""",
            PartJson(parts.First(part => part.Type == "finish"))
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should ignore a non-string refusal instead of failing the stream",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_ignore_a_non_string_refusal_instead_of_failing_the_stream()
    {
        const string Id = "chatcmpl-non-string-refusal";
        var handler = Chunks(
            Chunk(Id, """{"role":"assistant","content":"Hello","refusal":false}"""),
            Chunk(Id, "{}", "\"stop\"")
        );

        var parts = await Stream(Model(handler), TestPrompt());

        AssertJson("[]", OfType(parts, "error"));
        AssertJson(Join(TextDelta("Hello")), OfType(parts, "text-delta"));
        AssertMatchObject(
            """{"finishReason":{"unified":"stop","raw":"stop"}}""",
            PartJson(parts.First(part => part.Type == "finish"))
        );
    }
}
