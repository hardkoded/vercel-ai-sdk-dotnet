// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAICompatible;
using XaiProviderType = Vercel.AI.Xai.XaiProvider;
using XaiResponsesLanguageModelType = Vercel.AI.Xai.XaiResponsesLanguageModel;

namespace Vercel.AI.Tests.Upstream.Xai.XaiProvider;

/// <summary>Port of <c>xai-provider.test.ts</c> &gt; <c>xAIProvider &gt; createXAI</c>.</summary>
public sealed class XAIProviderCreateXAITests
{
    private const string Prefix =
        "packages/xai/src/xai-provider.test.ts::xAIProvider > createXAI::";

    [Fact]
    [UpstreamTest(
        Prefix + "should create an XAIProvider instance with default options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_an_XAIProvider_instance_with_default_options()
    {
        var provider = XaiProviderType.Create();

        provider.LanguageModel("model-id");

        Assert.Equal("XAI_API_KEY", provider.Options.ApiKeyEnvironmentVariable);
        Assert.Null(provider.Options.ApiKey);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should create an XAIProvider instance with custom options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_create_an_XAIProvider_instance_with_custom_options()
    {
        var options = new OpenAICompatibleOptions
        {
            ApiKey = "custom-key",
            BaseUrl = "https://custom.url",
        };
        options.Headers["Custom-Header"] = "value";
        var provider = XaiProviderType.Create(options);

        provider.LanguageModel("model-id");

        var headers = await provider.CreateHeadersAsync(CancellationToken.None);
        Assert.Equal("Bearer custom-key", headers["Authorization"]);
        Assert.Equal("value", headers["Custom-Header"]);
        Assert.Equal("https://custom.url", provider.Options.BaseUrl);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return a responses model when called as a function",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_return_a_responses_model_when_called_as_a_function()
    {
        var provider = XaiProviderType.Create(new OpenAICompatibleOptions { ApiKey = "test-key" });

        var model = provider.LanguageModel("foo-model-id");

        Assert.IsType<XaiResponsesLanguageModelType>(model);
    }
}
