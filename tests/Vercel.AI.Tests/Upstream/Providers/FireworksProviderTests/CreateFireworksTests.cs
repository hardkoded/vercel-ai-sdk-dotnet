// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.Fireworks;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.FireworksTestSupport;

namespace Vercel.AI.Tests.FireworksProviderTests;

/// <summary>Port of <c>fireworks-provider.test.ts</c> &gt; <c>FireworksProvider</c> &gt; <c>createFireworks</c>.</summary>
public sealed class CreateFireworksTests
{
    [Fact]
    [UpstreamTest(
        ProviderTests
            + "createFireworks::should create a FireworksProvider instance with default options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Default_options_target_the_fireworks_api()
    {
        var capture = new RequestCaptureHandler();
        var provider = FireworksProvider.Create(
            new OpenAICompatibleOptions { ApiKey = "secret" },
            capture
        );
        await ((OpenAICompatibleLanguageModel)provider.LanguageModel("model-id")).DoGenerateAsync(
            ChatTestSupport.Prompt(),
            CancellationToken.None
        );
        Assert.Equal("FIREWORKS_API_KEY", provider.Options.ApiKeyEnvironmentVariable);
        Assert.Equal(
            "https://api.fireworks.ai/inference/v1/chat/completions",
            capture.Requests[0].Uri!.GetLeftPart(UriPartial.Path)
        );
        Assert.Equal("Bearer secret", capture.Requests[0].Headers["Authorization"]);
        Assert.Contains(
            "ai-sdk/fireworks/" + AiSdkVersion.Version,
            capture.Requests[0].Headers["User-Agent"],
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        ProviderTests
            + "createFireworks::should create a FireworksProvider instance with custom options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Custom_key_base_url_and_headers_are_used()
    {
        var capture = new RequestCaptureHandler();
        var provider = FireworksProvider.Create(
            new OpenAICompatibleOptions { ApiKey = "custom-key", BaseUrl = "https://custom.url" },
            capture
        );
        provider.Options.Headers["Custom-Header"] = "value";
        await ((OpenAICompatibleLanguageModel)provider.LanguageModel("model-id")).DoGenerateAsync(
            ChatTestSupport.Prompt(),
            CancellationToken.None
        );
        Assert.Equal(
            "https://custom.url/chat/completions",
            capture.Requests[0].Uri!.GetLeftPart(UriPartial.Path)
        );
        Assert.Equal("Bearer custom-key", capture.Requests[0].Headers["Authorization"]);
        Assert.Equal("value", capture.Requests[0].Headers["Custom-Header"]);
    }

    [Fact]
    [UpstreamTest(
        ProviderTests + "createFireworks::should return a chat model when called as a function",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Language_model_is_a_chat_model()
    {
        var model = Assert.IsType<OpenAICompatibleLanguageModel>(
            FireworksProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                .LanguageModel("foo-model-id")
        );
        Assert.Equal("foo-model-id", model.ModelId);
    }
}
