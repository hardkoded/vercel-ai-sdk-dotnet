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

/// <summary>Port of <c>baseten-provider.unit.test.ts</c> &gt; <c>BasetenProvider</c> &gt; <c>URL construction</c>.</summary>
public sealed class URLConstructionTests
{
    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "URL construction::should use default baseURL when no modelURL is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Chat_uses_the_default_base_url()
    {
        var provider = BasetenProvider.Create(new OpenAICompatibleOptions { ApiKey = "secret" });
        Assert.Equal(
            "https://inference.baseten.co/v1/chat/completions",
            provider.ChatUri("test-model").AbsoluteUri
        );
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider + "URL construction::should use custom baseURL when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Chat_uses_a_custom_base_url()
    {
        var provider = BasetenProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = "secret",
                BaseUrl = "https://custom.baseten.co/v1",
            }
        );
        Assert.Equal(
            "https://custom.baseten.co/v1/chat/completions",
            provider.ChatUri("test-model").AbsoluteUri
        );
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider + "URL construction::should use modelURL for custom endpoints",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Chat_uses_the_model_url()
    {
        var capture = new RequestCaptureHandler();
        var model = (OpenAICompatibleLanguageModel)
            BasetenProvider
                .Create(
                    new BasetenOptions { ApiKey = "secret", ModelUrl = SyncUrl + "/v1" },
                    capture
                )
                .LanguageModel(string.Empty);
        await model.DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None);
        Assert.Equal(SyncUrl + "/v1/chat/completions", capture.Requests[0].Uri!.AbsoluteUri);
    }
}
