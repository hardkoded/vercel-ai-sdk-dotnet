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
using ImageModelFile = Vercel.AI.Operations.ImageModelFile;

namespace Vercel.AI.Tests.DeepInfraProviderTests;

/// <summary>Port of <c>deepinfra-provider.test.ts</c> &gt; <c>DeepInfraProvider</c> &gt; <c>createDeepInfra</c>.</summary>
public sealed class CreateDeepInfraTests
{
    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-provider.test.ts::DeepInfraProvider > createDeepInfra::should create a DeepInfraProvider instance with default options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Default_options_read_the_deepinfra_api_key()
    {
        var previous = Environment.GetEnvironmentVariable("DEEPINFRA_API_KEY");
        Environment.SetEnvironmentVariable("DEEPINFRA_API_KEY", "env-key");
        try
        {
            var provider = DeepInfraProvider.Create();
            Assert.Equal("DEEPINFRA_API_KEY", provider.Options.ApiKeyEnvironmentVariable);
            Assert.Equal(
                "Bearer env-key",
                (await provider.CreateHeadersAsync(CancellationToken.None))["Authorization"]
            );
        }
        finally
        {
            Environment.SetEnvironmentVariable("DEEPINFRA_API_KEY", previous);
        }
    }

    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-provider.test.ts::DeepInfraProvider > createDeepInfra::should create a DeepInfraProvider instance with custom options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Custom_options_set_the_key_base_url_and_headers()
    {
        var options = new OpenAICompatibleOptions
        {
            ApiKey = "custom-key",
            BaseUrl = "https://custom.url",
        };
        options.Headers["Custom-Header"] = "value";
        var provider = DeepInfraProvider.Create(options);
        var headers = await provider.CreateHeadersAsync(CancellationToken.None);
        Assert.Equal("Bearer custom-key", headers["Authorization"]);
        Assert.Equal("value", headers["Custom-Header"]);
        Assert.Equal("https://custom.url", provider.Options.BaseUrl);
    }

    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-provider.test.ts::DeepInfraProvider > createDeepInfra::should return a chat model when called as a function",
        Coverage = UpstreamCoverage.Covered
    )]
    public void The_default_language_model_is_a_chat_model()
    {
        var model = Assert.IsType<OpenAICompatibleLanguageModel>(
            DeepInfraProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                .LanguageModel("foo-model-id")
        );
        Assert.Equal("deepinfra.chat", model.Provider);
    }
}
