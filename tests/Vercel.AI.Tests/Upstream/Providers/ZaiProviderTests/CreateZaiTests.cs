// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Zai;
using static Vercel.AI.Tests.ZaiTestSupport;

namespace Vercel.AI.Tests.ZaiProviderTests;

/// <summary>Port of <c>zai-provider.test.ts</c> &gt; <c>createZai</c>.</summary>
public sealed class CreateZaiTests
{
    [Fact]
    [UpstreamTest(
        "packages/zai/src/zai-provider.test.ts::createZai::creates callable, languageModel, and chat models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Language_model_is_the_chat_model()
    {
        var model = (OpenAICompatibleLanguageModel)
            ZaiProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "test-key" })
                .LanguageModel("glm-5.3");
        Assert.Equal("V4", model.SpecificationVersion);
        Assert.Equal("zai.chat", model.Provider);
        Assert.Equal("glm-5.3", model.ModelId);
    }

    [Fact]
    [UpstreamTest(
        "packages/zai/src/zai-provider.test.ts::createZai::uses the default endpoint, bearer authentication, and user agent",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Default_endpoint_uses_bearer_auth_and_the_zai_user_agent()
    {
        var capture = new RequestCaptureHandler();
        await Chat(capture).DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None);
        Assert.Equal(
            "https://api.z.ai/api/paas/v4/chat/completions",
            capture.Requests[0].Uri!.GetLeftPart(UriPartial.Path)
        );
        Assert.Equal("Bearer test-key", capture.Requests[0].Headers["Authorization"]);
        Assert.Contains(
            "ai-sdk/zai/" + AiSdkVersion.Version,
            capture.Requests[0].Headers["User-Agent"]
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/zai/src/zai-provider.test.ts::createZai::reads the API key from ZAI_API_KEY by default",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task The_api_key_is_read_from_the_environment()
    {
        var previous = Environment.GetEnvironmentVariable("ZAI_API_KEY");
        Environment.SetEnvironmentVariable("ZAI_API_KEY", "environment-key");
        try
        {
            var capture = new RequestCaptureHandler();
            var model = (OpenAICompatibleLanguageModel)
                ZaiProvider.Create(handler: capture).LanguageModel("glm-5.3");
            await model.DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None);
            Assert.Equal("Bearer environment-key", capture.Requests[0].Headers["Authorization"]);
        }
        finally
        {
            Environment.SetEnvironmentVariable("ZAI_API_KEY", previous);
        }
    }

    [Fact]
    [UpstreamTest(
        "packages/zai/src/zai-provider.test.ts::createZai::uses custom settings and removes a trailing slash from baseURL",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_custom_base_url_drops_the_trailing_slash()
    {
        var capture = new RequestCaptureHandler();
        var provider = ZaiProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = "custom-key",
                BaseUrl = "https://example.com/zai/",
            },
            capture
        );
        provider.Options.Headers["x-custom"] = "value";
        await ((OpenAICompatibleLanguageModel)provider.LanguageModel("glm-5.3")).DoGenerateAsync(
            ChatTestSupport.Prompt(),
            CancellationToken.None
        );
        Assert.Equal(
            "https://example.com/zai/chat/completions",
            capture.Requests[0].Uri!.GetLeftPart(UriPartial.Path)
        );
        Assert.Equal("Bearer custom-key", capture.Requests[0].Headers["Authorization"]);
        Assert.Equal("value", capture.Requests[0].Headers["x-custom"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/zai/src/zai-provider.test.ts::createZai::throws NoSuchModelError for unsupported model types",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Embeddings_and_images_are_rejected()
    {
        var provider = ZaiProvider.Create(new OpenAICompatibleOptions { ApiKey = "test-key" });
        var embedding = Assert.Throws<AiSdkException>(() => provider.EmbeddingModel("model"));
        var image = Assert.Throws<AiSdkException>(() => provider.ImageModel("model"));
        Assert.Equal("Provider 'zai' does not support embedding model 'model'.", embedding.Message);
        Assert.Equal("Provider 'zai' does not support image model 'model'.", image.Message);
    }
}
