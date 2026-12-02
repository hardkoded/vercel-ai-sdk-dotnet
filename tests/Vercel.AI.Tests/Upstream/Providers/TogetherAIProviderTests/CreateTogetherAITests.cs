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

/// <summary>Port of <c>togetherai-provider.test.ts</c> &gt; <c>TogetherAIProvider</c> &gt; <c>createTogetherAI</c>.</summary>
public sealed class CreateTogetherAITests
{
    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-provider.test.ts::TogetherAIProvider > createTogetherAI::should fall back to TOGETHER_AI_API_KEY with deprecation warning",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task The_legacy_environment_variable_warns()
    {
        await WithEnvironmentAsync("TOGETHER_API_KEY", null, async () =>
        {
            await WithEnvironmentAsync("TOGETHER_AI_API_KEY", "legacy-key", async () =>
            {
                var provider = TogetherAIProvider.Create();
                var headers = await provider.CreateHeadersAsync(CancellationToken.None);
                Assert.Equal("Bearer legacy-key", headers["Authorization"]);
                Assert.Equal(
                    "TOGETHER_AI_API_KEY is deprecated and will be removed in a future release. Please use TOGETHER_API_KEY instead.",
                    provider.ApiKeyDeprecationWarning
                );
            });
        });
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-provider.test.ts::TogetherAIProvider > createTogetherAI::should prefer TOGETHER_API_KEY over TOGETHER_AI_API_KEY",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task The_preferred_environment_variable_wins()
    {
        await WithEnvironmentAsync("TOGETHER_API_KEY", "preferred", async () =>
        {
            await WithEnvironmentAsync("TOGETHER_AI_API_KEY", "legacy-key", async () =>
            {
                var provider = TogetherAIProvider.Create();
                Assert.Equal(
                    "Bearer preferred",
                    (await provider.CreateHeadersAsync(CancellationToken.None))["Authorization"]
                );
                Assert.Null(provider.ApiKeyDeprecationWarning);
            });
        });
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-provider.test.ts::TogetherAIProvider > createTogetherAI::should prefer explicit apiKey over TOGETHER_AI_API_KEY",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task An_explicit_key_wins()
    {
        await WithEnvironmentAsync("TOGETHER_AI_API_KEY", "legacy-key", async () =>
        {
            var provider = TogetherAIProvider.Create(
                new OpenAICompatibleOptions { ApiKey = "explicit" }
            );
            Assert.Equal(
                "Bearer explicit",
                (await provider.CreateHeadersAsync(CancellationToken.None))["Authorization"]
            );
            Assert.Null(provider.ApiKeyDeprecationWarning);
        });
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-provider.test.ts::TogetherAIProvider > createTogetherAI::should create a TogetherAIProvider instance with default options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Default_options_read_the_together_api_key()
    {
        await WithEnvironmentAsync("TOGETHER_AI_API_KEY", null, async () =>
        {
            await WithEnvironmentAsync("TOGETHER_API_KEY", "env-key", async () =>
            {
                var provider = TogetherAIProvider.Create();
                Assert.Equal("TOGETHER_API_KEY", provider.Options.ApiKeyEnvironmentVariable);
                Assert.Equal(
                    "Bearer env-key",
                    (await provider.CreateHeadersAsync(CancellationToken.None))["Authorization"]
                );
            });
        });
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-provider.test.ts::TogetherAIProvider > createTogetherAI::should create a TogetherAIProvider instance with custom options",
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
        var provider = TogetherAIProvider.Create(options);
        var headers = await provider.CreateHeadersAsync(CancellationToken.None);
        Assert.Equal("Bearer custom-key", headers["Authorization"]);
        Assert.Equal("value", headers["Custom-Header"]);
        Assert.Equal("https://custom.url", provider.Options.BaseUrl);
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-provider.test.ts::TogetherAIProvider > createTogetherAI::should return a chat model when called as a function",
        Coverage = UpstreamCoverage.Covered
    )]
    public void The_default_language_model_is_a_chat_model()
    {
        Assert.IsType<OpenAICompatibleLanguageModel>(
            TogetherAIProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                .LanguageModel("foo-model-id")
        );
    }
}
