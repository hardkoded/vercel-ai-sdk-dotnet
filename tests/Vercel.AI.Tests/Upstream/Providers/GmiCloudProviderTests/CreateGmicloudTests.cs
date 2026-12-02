// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.GmiCloud;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.GmiCloudTestSupport;

namespace Vercel.AI.Tests.GmiCloudProviderTests;

/// <summary>Port of <c>gmicloud-provider.test.ts</c> &gt; <c>createGmicloud</c>.</summary>
public sealed class CreateGmicloudTests
{
    [Fact]
    [UpstreamTest(
        "packages/gmicloud/src/gmicloud-provider.test.ts::createGmicloud::defaults to the GMI Cloud endpoint and GMI_CLOUD_APIKEY",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task The_default_endpoint_reads_GMI_CLOUD_APIKEY()
    {
        var previous = Environment.GetEnvironmentVariable("GMI_CLOUD_APIKEY");
        Environment.SetEnvironmentVariable("GMI_CLOUD_APIKEY", "mock-api-key");
        try
        {
            var capture = new RequestCaptureHandler();
            var provider = GmiCloudProvider.Create(handler: capture);
            var model = (OpenAICompatibleLanguageModel)
                provider.LanguageModel("deepseek-ai/DeepSeek-V4-Flash-0731");
            await model.DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None);
            Assert.Equal("gmicloud.chat", model.Provider);
            Assert.Equal("GMI_CLOUD_APIKEY", provider.Options.ApiKeyEnvironmentVariable);
            Assert.Equal(
                "https://api.gmi-serving.com/v1/chat/completions",
                capture.Requests[0].Uri!.GetLeftPart(UriPartial.Path)
            );
            Assert.Equal("Bearer mock-api-key", capture.Requests[0].Headers["Authorization"]);
            Assert.Contains(
                "ai-sdk/gmicloud/" + AiSdkVersion.Version,
                capture.Requests[0].Headers["User-Agent"]
            );
        }
        finally
        {
            Environment.SetEnvironmentVariable("GMI_CLOUD_APIKEY", previous);
        }
    }

    [Fact]
    [UpstreamTest(
        "packages/gmicloud/src/gmicloud-provider.test.ts::createGmicloud::attaches the gmicloud error structure and includeUsage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Include_usage_is_on_and_errors_use_the_gmi_structure()
    {
        var capture = new RequestCaptureHandler
        {
            MediaType = "text/event-stream",
            ResponseBody = ChatTestSupport.Sse(
                "{\"choices\":[{\"delta\":{\"content\":\"Hi\"},\"finish_reason\":\"stop\"}]}"
            ),
        };
        var provider = GmiCloudProvider.Create(
            new OpenAICompatibleOptions { ApiKey = "test-key" },
            capture
        );
        Assert.True(provider.Options.IncludeUsage);
        Assert.Equal(
            "The request is invalid: Invalid max_tokens value, the valid range of max_tokens is [1, 393216]. Please check the request body, required fields, and request format.",
            provider.Options.SelectErrorMessage!(MaxTokensBody)
        );
        var model = (OpenAICompatibleLanguageModel)
            provider.LanguageModel("deepseek-ai/DeepSeek-V4-Flash-0731");
        await ChatTestSupport.Read(
            (await model.DoStreamAsync(ChatTestSupport.Prompt(), CancellationToken.None))
        );
        Assert.True(
            ChatTestSupport.Body(capture)["stream_options"]!["include_usage"]!.GetValue<bool>()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/gmicloud/src/gmicloud-provider.test.ts::createGmicloud::respects a custom baseURL",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_custom_base_url_is_used()
    {
        var capture = new RequestCaptureHandler();
        var model = (OpenAICompatibleLanguageModel)
            GmiCloudProvider
                .Create(
                    new OpenAICompatibleOptions
                    {
                        ApiKey = "test-key",
                        BaseUrl = "https://example.com/gmi",
                    },
                    capture
                )
                .LanguageModel("model");
        await model.DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None);
        Assert.Equal(
            "https://example.com/gmi/chat/completions",
            capture.Requests[0].Uri!.GetLeftPart(UriPartial.Path)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/gmicloud/src/gmicloud-provider.test.ts::createGmicloud::throws NoSuchModelError for embedding and image models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Embeddings_and_images_are_rejected()
    {
        var provider = GmiCloudProvider.Create(new OpenAICompatibleOptions { ApiKey = "test-key" });
        var embedding = Assert.Throws<AiSdkException>(() => provider.EmbeddingModel("model"));
        var image = Assert.Throws<AiSdkException>(() => provider.ImageModel("model"));
        Assert.Equal(
            "Provider 'gmicloud' does not support embedding model 'model'.",
            embedding.Message
        );
        Assert.Equal("Provider 'gmicloud' does not support image model 'model'.", image.Message);
    }
}
