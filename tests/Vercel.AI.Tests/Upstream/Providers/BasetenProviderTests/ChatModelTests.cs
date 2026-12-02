// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using Vercel.AI.Baseten;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.BasetenTestSupport;

namespace Vercel.AI.Tests.BasetenProviderTests;

/// <summary>Port of <c>baseten-provider.unit.test.ts</c> &gt; <c>BasetenProvider</c> &gt; <c>chatModel</c>.</summary>
public sealed class ChatModelTests
{
    [Fact]
    [UpstreamTest(
        "packages/baseten/src/baseten-provider.unit.test.ts::BasetenProvider > chatModel::should throw error for /predict endpoints with chat models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Predict_urls_are_rejected_for_chat()
    {
        var provider = BasetenProvider.Create(
            new BasetenOptions { ApiKey = "secret", ModelUrl = "https://model.example/predict" }
        );
        var error = Assert.Throws<AiSdkException>(() => provider.LanguageModel("chat"));
        Assert.Equal(
            "Not supported. You must use a /sync/v1 endpoint for chat models.",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/baseten/src/baseten-provider.unit.test.ts::BasetenProvider > chatModel::should handle /sync/v1 endpoints correctly",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sync_v1_chat_uses_the_deployment_chat_completions_url()
    {
        var capture = new RequestCaptureHandler();
        var provider = BasetenProvider.Create(
            new BasetenOptions { ApiKey = "secret", ModelUrl = "https://model.example/sync/v1" },
            capture
        );
        var model = (OpenAICompatibleLanguageModel)provider.LanguageModel("llama");
        await model.DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None);
        Assert.Equal(
            "https://model.example/sync/v1/chat/completions",
            capture.Requests[0].Uri!.AbsoluteUri
        );
        Assert.Equal("llama", model.ModelId);
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "chatModel::should construct a chat model with correct configuration for default Model APIs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void The_default_chat_model_uses_the_baseten_error_reader()
    {
        var provider = BasetenProvider.Create(new OpenAICompatibleOptions { ApiKey = "secret" });
        var model = (OpenAICompatibleLanguageModel)
            provider.LanguageModel("deepseek-ai/DeepSeek-V3-0324");
        Assert.Equal("deepseek-ai/DeepSeek-V3-0324", model.ModelId);
        Assert.Equal("baseten.chat", model.Provider);
        Assert.Equal(
            "bad model",
            provider.Options.SelectErrorMessage!("{\"error\":\"bad model\"}")
        );
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "chatModel::should construct a chat model with optional modelId",
        Coverage = UpstreamCoverage.Covered
    )]
    public void The_chat_model_id_defaults_to_chat()
    {
        var provider = BasetenProvider.Create(new OpenAICompatibleOptions { ApiKey = "secret" });
        Assert.Equal("chat", provider.CreateChatModel(string.Empty).ModelId);
        Assert.Equal(
            "deepseek-ai/DeepSeek-V3-0324",
            provider.CreateChatModel("deepseek-ai/DeepSeek-V3-0324").ModelId
        );
    }
}
