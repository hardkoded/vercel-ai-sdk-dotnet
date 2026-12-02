// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using Vercel.AI.TogetherAI;
using static Vercel.AI.Tests.TogetherAITestSupport;

namespace Vercel.AI.Tests.TogetherAIProviderTests;

/// <summary>Port of <c>togetherai-provider.test.ts</c> &gt; <c>TogetherAIProvider</c> &gt; <c>chatModel</c>.</summary>
public sealed class ChatModelTests
{
    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-provider.test.ts::TogetherAIProvider > chatModel::should set includeUsage so streaming responses report token usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Chat_streams_request_usage()
    {
        var capture = Stream();
        var model = (OpenAICompatibleLanguageModel)
            TogetherAIProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .LanguageModel("m");
        await ChatTestSupport.Read(
            (await model.DoStreamAsync(ChatTestSupport.Prompt(), CancellationToken.None))
        );
        Assert.True(
            ChatTestSupport.Body(capture)["stream_options"]!["include_usage"]!.GetValue<bool>()
        );
    }

    [Theory]
    [InlineData("deepseek-ai/DeepSeek-V4-Flash-0731", true)]
    [InlineData("deepseek-ai/DeepSeek-V4.1-Flash", true)]
    [InlineData("deepseek-ai/DeepSeek-V4.1-Flash-1017", true)]
    [InlineData("openai/gpt-oss-120b", true)]
    [InlineData("zai-org/GLM-5.2", true)]
    [InlineData("zai-org/GLM-5.3-Flash", true)]
    [InlineData("moonshotai/Kimi-K3", true)]
    [InlineData("MiniMaxAI/MiniMax-M3.1-Flash", true)]
    [InlineData("zai-org/GLM-5.3", false)]
    [InlineData("custom-model-id", false)]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-provider.test.ts::TogetherAIProvider > chatModel::should set supportsStructuredOutputs for %s to %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Structured_outputs_are_limited_to_the_flash_model(string modelId, bool expected)
    {
        var provider = TogetherAIProvider.Create(new OpenAICompatibleOptions { ApiKey = "secret" });
        Assert.Equal(expected, provider.CreateChatModel(modelId).SupportsStructuredOutputs);
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-provider.test.ts::TogetherAIProvider > chatModel::should construct a chat model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Chat_models_use_the_openai_compatible_chat_model()
    {
        var model = TogetherAIProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
            .CreateChatModel("together-chat-model");
        Assert.IsType<OpenAICompatibleLanguageModel>(model);
        Assert.Equal("together-chat-model", model.ModelId);
    }
}
