// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using static Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests.OpenAICompatibleChatTestSupport;

namespace Vercel.AI.Tests.OpenAICompatibleChatLanguageModelTests;

/// <summary>Port of <c>openai-compatible-chat-language-model.test.ts</c> &gt; <c>doGenerate &gt; usage details</c>.</summary>
public sealed class DoGenerateUsageDetailsTests
{
    private const string Prefix =
        "packages/openai-compatible/src/chat/openai-compatible-chat-language-model.test.ts::doGenerate > usage details::";

    [Fact]
    [UpstreamTest(
        Prefix + "should extract detailed token usage when available",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_detailed_token_usage_when_available()
    {
        var handler = JsonResponse(
            usage: """
            {
              "prompt_tokens": 20,
              "completion_tokens": 30,
              "total_tokens": 50,
              "prompt_tokens_details": {"cached_tokens": 5},
              "completion_tokens_details": {
                "reasoning_tokens": 10,
                "accepted_prediction_tokens": 15,
                "rejected_prediction_tokens": 5
              }
            }
            """
        );

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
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
                "prompt_tokens_details": {"cached_tokens": 5},
                "total_tokens": 50
              }
            }
            """,
            UsageJson(result.Usage)
        );
        AssertJson(
            """
            {"test-provider": {"acceptedPredictionTokens": 15, "rejectedPredictionTokens": 5}}
            """,
            Node(result.ProviderMetadata)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle missing token details",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_missing_token_details()
    {
        var handler = JsonResponse(usage: """{"prompt_tokens":20,"completion_tokens":30}""");

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson("{}", Node(result.ProviderMetadata)!["test-provider"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle partial token details",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_partial_token_details()
    {
        var handler = JsonResponse(
            usage: """
            {
              "prompt_tokens": 20,
              "completion_tokens": 30,
              "total_tokens": 50,
              "prompt_tokens_details": {"cached_tokens": 5},
              "completion_tokens_details": {"reasoning_tokens": 10}
            }
            """
        );

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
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
            """,
            UsageJson(result.Usage)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should extract cache_write_tokens from prompt_tokens_details",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4296b459cb2d41ad8b3b1fb29c1b0c76e3721171"
    )]
    public async Task Should_extract_cache_write_tokens_from_prompt_tokens_details()
    {
        var handler = JsonResponse(
            usage: """
            {
              "prompt_tokens": 2000,
              "completion_tokens": 20,
              "total_tokens": 2020,
              "prompt_tokens_details": {"cached_tokens": 1152, "cache_write_tokens": 256}
            }
            """
        );

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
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
            UsageJson(result.Usage)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve extra usage fields from provider-specific responses",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_extra_usage_fields_from_provider_specific_responses()
    {
        // Provider-specific extra fields (e.g., from Groq):
        var handler = JsonBody(
            """
            {
              "id": "chatcmpl-test",
              "object": "chat.completion",
              "created": 1711115037,
              "model": "grok-3",
              "choices": [
                {"index": 0, "message": {"role": "assistant", "content": "Hello!"}, "finish_reason": "stop"}
              ],
              "usage": {
                "prompt_tokens": 18,
                "completion_tokens": 439,
                "total_tokens": 457,
                "queue_time": 0.061348671,
                "prompt_time": 0.000211569,
                "completion_time": 0.798181818,
                "total_time": 0.798393387
              }
            }
            """
        );

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
            """
            {
              "completion_time": 0.798181818,
              "completion_tokens": 439,
              "prompt_time": 0.000211569,
              "prompt_tokens": 18,
              "queue_time": 0.061348671,
              "total_time": 0.798393387,
              "total_tokens": 457
            }
            """,
            Node(result.Usage.Raw)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve extra usage fields nested inside token details",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_extra_usage_fields_nested_inside_token_details()
    {
        // Provider-specific detail, e.g. Alibaba's caching-mode discriminator, which decides the rate a cache read bills at.
        var handler = JsonBody(
            """
            {
              "id": "chatcmpl-test",
              "object": "chat.completion",
              "created": 1711115037,
              "model": "grok-3",
              "choices": [
                {"index": 0, "message": {"role": "assistant", "content": "Hello!"}, "finish_reason": "stop"}
              ],
              "usage": {
                "prompt_tokens": 100,
                "completion_tokens": 50,
                "total_tokens": 150,
                "prompt_tokens_details": {"cached_tokens": 80, "cache_type": "ephemeral"},
                "completion_tokens_details": {"reasoning_tokens": 10, "provider_specific_detail": 7}
              }
            }
            """
        );

        var result = await Model(handler).DoGenerateAsync(TestPrompt(), CancellationToken.None);

        AssertJson(
            """
            {
              "completion_tokens": 50,
              "completion_tokens_details": {"provider_specific_detail": 7, "reasoning_tokens": 10},
              "prompt_tokens": 100,
              "prompt_tokens_details": {"cache_type": "ephemeral", "cached_tokens": 80},
              "total_tokens": 150
            }
            """,
            Node(result.Usage.Raw)
        );
    }
}
