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

/// <summary>Port of <c>baseten-provider.unit.test.ts</c> &gt; <c>BasetenProvider</c> &gt; <c>createBaseten</c>.</summary>
public sealed class CreateBasetenTests
{
    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "createBaseten::should create a BasetenProvider instance with default options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task The_default_provider_reads_the_api_key_from_the_environment()
    {
        var previous = Environment.GetEnvironmentVariable("BASETEN_API_KEY");
        Environment.SetEnvironmentVariable("BASETEN_API_KEY", "environment-key");
        try
        {
            var provider = BasetenProvider.Create();
            var model = (OpenAICompatibleLanguageModel)
                provider.LanguageModel("deepseek-ai/DeepSeek-V3-0324");
            Assert.Equal(
                "Bearer environment-key",
                (await provider.CreateHeadersAsync(CancellationToken.None))["Authorization"]
            );
            Assert.Equal("baseten.chat", model.Provider);
        }
        finally
        {
            Environment.SetEnvironmentVariable("BASETEN_API_KEY", previous);
        }
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "createBaseten::should create a BasetenProvider instance with custom options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Custom_options_set_the_key_and_headers()
    {
        var options = new OpenAICompatibleOptions
        {
            ApiKey = "custom-key",
            BaseUrl = "https://custom.url",
        };
        options.Headers["Custom-Header"] = "value";
        var headers = await BasetenProvider
            .Create(options)
            .CreateHeadersAsync(CancellationToken.None);
        Assert.Equal("Bearer custom-key", headers["Authorization"]);
        Assert.Equal("value", headers["custom-header"]);
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider + "createBaseten::should support optional modelId parameter",
        Coverage = UpstreamCoverage.Covered
    )]
    public void The_provider_creates_a_chat_model_with_or_without_an_id()
    {
        var provider = BasetenProvider.Create(new OpenAICompatibleOptions { ApiKey = "secret" });
        Assert.IsType<OpenAICompatibleLanguageModel>(provider.LanguageModel(string.Empty));
        Assert.IsType<OpenAICompatibleLanguageModel>(
            provider.LanguageModel("deepseek-ai/DeepSeek-V3-0324")
        );
    }
}
