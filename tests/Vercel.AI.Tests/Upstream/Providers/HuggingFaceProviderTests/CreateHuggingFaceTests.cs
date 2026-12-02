// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.HuggingFace;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.HuggingFaceProviderTests;

/// <summary>Port of <c>huggingface-provider.test.ts</c> &gt; <c>HuggingFaceProvider</c> &gt; <c>createHuggingFace</c>.</summary>
public sealed class CreateHuggingFaceTests
{
    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/huggingface-provider.test.ts::HuggingFaceProvider > createHuggingFace::should create provider with default configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public void The_default_provider_exposes_responses_and_chat()
    {
        var provider = HuggingFaceProvider.Create(
            new OpenAICompatibleOptions { ApiKey = "secret" }
        );
        Assert.Equal("huggingface.responses", provider.ResponsesModel("model").Provider);
        Assert.Equal("huggingface.chat", provider.LanguageModel("model").Provider);
    }

    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/huggingface-provider.test.ts::HuggingFaceProvider > createHuggingFace::should create provider with custom settings",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Custom_settings_are_kept()
    {
        var capture = new RequestCaptureHandler();
        var provider = HuggingFaceProvider.Create(
            new OpenAICompatibleOptions { ApiKey = "custom-key", BaseUrl = "https://custom.url" },
            capture
        );
        provider.Options.Headers["Custom-Header"] = "test";
        await ((OpenAICompatibleLanguageModel)provider.LanguageModel("model")).DoGenerateAsync(
            ChatTestSupport.Prompt(),
            CancellationToken.None
        );
        Assert.Equal(
            "https://custom.url/chat/completions",
            capture.Requests[0].Uri!.GetLeftPart(UriPartial.Path)
        );
        Assert.Equal("Bearer custom-key", capture.Requests[0].Headers["Authorization"]);
        Assert.Equal("test", capture.Requests[0].Headers["Custom-Header"]);
        Assert.Equal("huggingface.responses", provider.ResponsesModel("model").Provider);
    }
}
