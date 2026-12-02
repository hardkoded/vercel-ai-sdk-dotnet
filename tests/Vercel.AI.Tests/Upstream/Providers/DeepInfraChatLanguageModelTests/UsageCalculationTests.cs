// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.DeepInfra;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.DeepInfraTestSupport;
using ImageModelFile = Vercel.AI.Operations.ImageModelFile;

namespace Vercel.AI.Tests.DeepInfraChatLanguageModelTests;

/// <summary>Port of <c>deepinfra-chat-language-model.test.ts</c> &gt; <c>DeepInfraChatLanguageModel</c> &gt; <c>usage calculation</c>.</summary>
public sealed class UsageCalculationTests
{
    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-chat-language-model.test.ts::DeepInfraChatLanguageModel > usage calculation::should fix incorrect completion_tokens for gemini/gemma models when reasoning_tokens > completion_tokens",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reasoning_tokens_are_added_when_they_exceed_completion_tokens()
    {
        var capture = new RequestCaptureHandler
        {
            ResponseBody = ChatResponse(
                "google/gemma-2-9b-it",
                "{\"prompt_tokens\":19,\"completion_tokens\":84,\"total_tokens\":1184,\"prompt_tokens_details\":null,\"completion_tokens_details\":{\"reasoning_tokens\":1081}}"
            ),
        };
        var result = await DeepInfraProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
            .LanguageModel("google/gemma-2-9b-it")
            .DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None);
        Assert.Equal(1165, result.Usage.OutputTokens);
        Assert.Equal(84, result.Usage.TextTokens);
        Assert.Equal(1081, result.Usage.ReasoningTokens);
        Assert.Equal(2265, result.Usage.TotalTokens);
    }

    [Fact]
    public async Task Streamed_reasoning_tokens_are_added_when_they_exceed_completion_tokens()
    {
        var capture = new RequestCaptureHandler
        {
            MediaType = "text/event-stream",
            ResponseBody = ChatTestSupport.Sse(
                "{\"choices\":[{\"delta\":{\"content\":\"Hi\"},\"finish_reason\":\"stop\"}]}",
                "{\"choices\":[],\"usage\":{\"prompt_tokens\":19,\"completion_tokens\":84,\"total_tokens\":1184,\"completion_tokens_details\":{\"reasoning_tokens\":1081}}}"
            ),
        };
        var model = DeepInfraProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
            .LanguageModel("google/gemma-2-9b-it");
        var parts = await ChatTestSupport.Read(
            (await model.DoStreamAsync(ChatTestSupport.Prompt(), CancellationToken.None))
        );
        var finish = Assert.Single(parts.OfType<FinishStreamPart>());
        Assert.Equal(1165, finish.Usage.OutputTokens);
        Assert.Equal(84, finish.Usage.TextTokens);
        Assert.Equal(1081, finish.Usage.ReasoningTokens);
    }

    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-chat-language-model.test.ts::DeepInfraChatLanguageModel > usage calculation::should not modify usage for non-gemini models with correct data",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Correct_usage_is_left_alone()
    {
        var capture = new RequestCaptureHandler
        {
            ResponseBody = ChatResponse(
                "mistralai/Mixtral-8x7B-Instruct-v0.1",
                "{\"prompt_tokens\":18,\"completion_tokens\":475,\"total_tokens\":493,\"prompt_tokens_details\":null}"
            ),
        };
        var result = await DeepInfraProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
            .LanguageModel("mistralai/Mixtral-8x7B-Instruct-v0.1")
            .DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None);
        Assert.Equal(475, result.Usage.OutputTokens);
        Assert.Equal(475, result.Usage.TextTokens);
        Assert.Equal(0, result.Usage.ReasoningTokens);
    }
}
