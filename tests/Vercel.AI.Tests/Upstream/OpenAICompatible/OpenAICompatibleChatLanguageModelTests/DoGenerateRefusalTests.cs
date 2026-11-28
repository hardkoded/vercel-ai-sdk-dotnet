// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.OpenAICompatibleChatTestSupport;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Port of <c>openai-compatible-chat-language-model.test.ts</c> &gt; <c>doGenerate &gt; refusal</c>.</summary>
public sealed class DoGenerateRefusalTests
{
    private const string UpstreamCommit = "71aa4dd03a840c9a98bc7426402a96fb9fe147c2";
    private const string Prefix =
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doGenerate > refusal::";

    [Fact]
    [UpstreamTest(
        Prefix + "should extract a refusal as text content",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_extract_a_refusal_as_text_content()
    {
        var handler = JsonResponse(
            content: "\"\"",
            refusal: "I'm sorry, but I can't assist with that request."
        );

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
            """[{"type":"text","text":"I'm sorry, but I can't assist with that request."}]""",
            ContentJson(result.Content)
        );
        AssertJson(
            """{"unified":"content-filter","raw":"stop"}""",
            FinishReasonJson(result.FinishReason, result.RawFinishReason)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should extract content and refusal as text content",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_extract_content_and_refusal_as_text_content()
    {
        var handler = JsonResponse(
            content: "\"Here is the first part. \"",
            refusal: "I cannot continue with the rest."
        );

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
            """
            [
              {"type":"text","text":"Here is the first part. "},
              {"type":"text","text":"I cannot continue with the rest."}
            ]
            """,
            ContentJson(result.Content)
        );
        AssertJson(
            """{"unified":"content-filter","raw":"stop"}""",
            FinishReasonJson(result.FinishReason, result.RawFinishReason)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep the tool call finish reason when a refusal is present",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_keep_the_tool_call_finish_reason_when_a_refusal_is_present()
    {
        var handler = JsonResponse(
            content: "\"\"",
            refusal: "Let me look that up.",
            toolCalls: """
            [{"id":"call-1","type":"function","function":{"name":"test-tool","arguments":"{\"value\":\"Spark\"}"}}]
            """,
            finishReason: "tool_calls"
        );

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
            """
            [
              {"type":"text","text":"Let me look that up."},
              {"type":"tool-call","toolCallId":"call-1","toolName":"test-tool","input":"{\"value\":\"Spark\"}"}
            ]
            """,
            ContentJson(result.Content)
        );
        AssertJson(
            """{"unified":"tool-calls","raw":"tool_calls"}""",
            FinishReasonJson(result.FinishReason, result.RawFinishReason)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should extract a refusal from a real response",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_extract_a_refusal_from_a_real_response()
    {
        var handler = JsonFixture("openai-compatible-refusal");

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
            """[{"type":"text","text":"I'm very sorry, but I can't assist with that."}]""",
            ContentJson(result.Content)
        );
        AssertJson(
            """{"unified":"content-filter","raw":"stop"}""",
            FinishReasonJson(result.FinishReason, result.RawFinishReason)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should ignore a non-string refusal instead of failing the response",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public async Task Should_ignore_a_non_string_refusal_instead_of_failing_the_response()
    {
        // some OpenAI-compatible servers send `false` instead of null:
        var handler = JsonBody(
            """
            {
              "id": "chatcmpl-non-string-refusal",
              "object": "chat.completion",
              "created": 1711115037,
              "model": "grok-3",
              "choices": [
                {
                  "index": 0,
                  "message": {"role": "assistant", "content": "Hello there.", "refusal": false},
                  "finish_reason": "stop"
                }
              ]
            }
            """
        );

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson("""[{"type":"text","text":"Hello there."}]""", ContentJson(result.Content));
        AssertJson(
            """{"unified":"stop","raw":"stop"}""",
            FinishReasonJson(result.FinishReason, result.RawFinishReason)
        );
    }
}
