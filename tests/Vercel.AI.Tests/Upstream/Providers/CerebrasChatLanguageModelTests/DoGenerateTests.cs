// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Cerebras;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.CerebrasTestSupport;

namespace Vercel.AI.Tests.CerebrasChatLanguageModelTests;

/// <summary>Port of <c>cerebras-chat-language-model.test.ts</c> &gt; <c>doGenerate</c>.</summary>
public sealed class DoGenerateTests
{
    [Fact]
    [UpstreamTest(
        "packages/cerebras/src/cerebras-chat-language-model.test.ts::doGenerate::maps maxOutputTokens to max_completion_tokens",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Max_output_tokens_are_sent_as_max_completion_tokens()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.MaxOutputTokens = 64;
        await Chat(capture).DoGenerateAsync(options, CancellationToken.None);
        var body = ChatTestSupport.Body(capture);
        Assert.Equal(64, body["max_completion_tokens"]!.GetValue<int>());
        Assert.Null(body["max_tokens"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/cerebras/src/cerebras-chat-language-model.test.ts::doGenerate::maps Cerebras provider options to request fields",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Provider_options_are_renamed()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.ProviderOptions = ChatTestSupport.Bag(
            "cerebras",
            "{\"user\":\"user-123\",\"strictJsonSchema\":false,\"parallelToolCalls\":false,\"logprobs\":true,\"topLogprobs\":2,\"logitBias\":{\"42\":1},\"serviceTier\":\"priority\",\"reasoningEffort\":\"none\",\"reasoningFormat\":\"parsed\",\"prediction\":{\"type\":\"content\",\"content\":\"expected\"},\"promptCacheKey\":\"cache-key\"}"
        );
        await Chat(capture).DoGenerateAsync(options, CancellationToken.None);
        var body = ChatTestSupport.Body(capture);
        Assert.Equal("user-123", body["user"]!.GetValue<string>());
        Assert.False(body["parallel_tool_calls"]!.GetValue<bool>());
        Assert.True(body["logprobs"]!.GetValue<bool>());
        Assert.Equal(2, body["top_logprobs"]!.GetValue<int>());
        Assert.Equal(1, body["logit_bias"]!["42"]!.GetValue<int>());
        Assert.Equal("priority", body["service_tier"]!.GetValue<string>());
        Assert.Equal("none", body["reasoning_effort"]!.GetValue<string>());
        Assert.Equal("parsed", body["reasoning_format"]!.GetValue<string>());
        Assert.Equal("expected", body["prediction"]!["content"]!.GetValue<string>());
        Assert.Equal("cache-key", body["prompt_cache_key"]!.GetValue<string>());
        Assert.Null(body["parallelToolCalls"]);
        Assert.Null(body["reasoningFormat"]);
        Assert.Null(body["promptCacheKey"]);
        Assert.Null(body["strictJsonSchema"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/cerebras/src/cerebras-chat-language-model.test.ts::doGenerate::exports the constrained Cerebras provider options type",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Exports_the_constrained_Cerebras_provider_options_type()
    {
        static string[] Wire<T>(Func<T, CerebrasLanguageModelChatOptions> make)
            where T : struct, Enum =>
            [
                .. Enum.GetValues<T>()
                    .Select(value =>
                    {
                        var options = make(value).ToProviderOptions()["cerebras"];
                        return options.EnumerateObject().Single().Value.GetString()!;
                    }),
            ];

        Assert.Equal(
            ["auto", "default", "flex", "priority"],
            Wire<CerebrasServiceTier>(v => new CerebrasLanguageModelChatOptions { ServiceTier = v })
        );
        Assert.Equal(
            ["none", "low", "medium", "high"],
            Wire<CerebrasReasoningEffort>(v => new CerebrasLanguageModelChatOptions
            {
                ReasoningEffort = v,
            })
        );
        Assert.Equal(
            ["none", "parsed", "text_parsed", "raw", "hidden"],
            Wire<CerebrasReasoningFormat>(v => new CerebrasLanguageModelChatOptions
            {
                ReasoningFormat = v,
            })
        );
    }
}
