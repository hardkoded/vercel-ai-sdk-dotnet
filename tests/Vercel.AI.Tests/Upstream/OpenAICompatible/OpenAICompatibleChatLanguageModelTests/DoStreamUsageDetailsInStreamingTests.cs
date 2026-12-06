// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.OpenAICompatibleChatTestSupport;
using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.StreamExpectations;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Port of <c>openai-compatible-chat-language-model.test.ts</c> &gt; <c>doStream &gt; usage details in streaming</c>.</summary>
public sealed class DoStreamUsageDetailsInStreamingTests
{
    private const string Prefix =
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doStream > usage details in streaming::";

    [Fact]
    [UpstreamTest(
        Prefix + "should extract detailed token usage from stream finish",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_detailed_token_usage_from_stream_finish()
    {
        var handler = Chunks(
            """{"id":"chat-id","choices":[{"delta":{"content":"Hello"}}]}""",
            """{"choices":[{"delta":{},"finish_reason":"stop"}],"usage":{"prompt_tokens":20,"completion_tokens":30,"prompt_tokens_details":{"cached_tokens":5},"completion_tokens_details":{"reasoning_tokens":10,"accepted_prediction_tokens":15,"rejected_prediction_tokens":5}}}"""
        );

        var parts = await Stream(Model(handler), TestPrompt());

        AssertJson(
            Finish(
                "stop",
                "stop",
                """
                {
                  "inputTokens": {"cacheRead": 5, "noCache": 15, "total": 20},
                  "outputTokens": {"reasoning": 10, "text": 20, "total": 30},
                  "raw": {
                    "completion_tokens": 30,
                    "completion_tokens_details": {
                      "accepted_prediction_tokens": 15,
                      "reasoning_tokens": 10,
                      "rejected_prediction_tokens": 5
                    },
                    "prompt_tokens": 20,
                    "prompt_tokens_details": {"cached_tokens": 5}
                  }
                }
                """,
                """{"test-provider":{"acceptedPredictionTokens":15,"rejectedPredictionTokens":5}}"""
            ),
            PartJson(parts.First(part => part.Type == "finish"))
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle missing token details in stream",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_missing_token_details_in_stream()
    {
        var handler = Chunks(
            """{"id":"chat-id","choices":[{"delta":{"content":"Hello"}}]}""",
            """{"choices":[{"delta":{},"finish_reason":"stop"}],"usage":{"prompt_tokens":20,"completion_tokens":30}}"""
        );

        var parts = await Stream(Model(handler), TestPrompt());

        var finish = parts.OfType<FinishStreamPart>().First();
        AssertJson("{}", Node(finish.ProviderMetadata)!["test-provider"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle partial token details in stream",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_partial_token_details_in_stream()
    {
        var handler = Chunks(
            """{"id":"chat-id","choices":[{"delta":{"content":"Hello"}}]}""",
            """{"choices":[{"delta":{},"finish_reason":"stop"}],"usage":{"prompt_tokens":20,"completion_tokens":30,"total_tokens":50,"prompt_tokens_details":{"cached_tokens":5},"completion_tokens_details":{"reasoning_tokens":10}}}"""
        );

        var parts = await Stream(Model(handler), TestPrompt());

        AssertJson(
            Finish(
                "stop",
                "stop",
                """
                {
                  "inputTokens": {"cacheRead": 5, "noCache": 15, "total": 20},
                  "outputTokens": {"reasoning": 10, "text": 20, "total": 30},
                  "raw": {
                    "completion_tokens": 30,
                    "completion_tokens_details": {"reasoning_tokens": 10},
                    "prompt_tokens": 20,
                    "prompt_tokens_details": {"cached_tokens": 5},
                    "total_tokens": 50
                  }
                }
                """
            ),
            PartJson(parts.First(part => part.Type == "finish"))
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should extract cache_write_tokens from stream finish",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4296b459cb2d41ad8b3b1fb29c1b0c76e3721171"
    )]
    public async Task Should_extract_cache_write_tokens_from_stream_finish()
    {
        var handler = Chunks(
            """{"id":"chat-id","choices":[{"delta":{"content":"Hello"}}]}""",
            """{"choices":[{"delta":{},"finish_reason":"stop"}],"usage":{"prompt_tokens":2000,"completion_tokens":20,"total_tokens":2020,"prompt_tokens_details":{"cached_tokens":1152,"cache_write_tokens":256}}}"""
        );

        var parts = await Stream(Model(handler), TestPrompt());

        AssertJson(
            Finish(
                "stop",
                "stop",
                """
                {
                  "inputTokens": {"cacheRead": 1152, "cacheWrite": 256, "noCache": 592, "total": 2000},
                  "outputTokens": {"reasoning": 0, "text": 20, "total": 20},
                  "raw": {
                    "completion_tokens": 20,
                    "prompt_tokens": 2000,
                    "prompt_tokens_details": {"cache_write_tokens": 256, "cached_tokens": 1152},
                    "total_tokens": 2020
                  }
                }
                """,
                """{"test-provider":{}}"""
            ),
            PartJson(parts.First(part => part.Type == "finish"))
        );
    }
}
