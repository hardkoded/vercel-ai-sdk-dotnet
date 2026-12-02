// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Cerebras;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.CerebrasTestSupport;

namespace Vercel.AI.Tests.CerebrasProviderTests;

/// <summary>Port of <c>cerebras-provider.test.ts</c> &gt; <c>CerebrasProvider</c> &gt; <c>createCerebras</c>.</summary>
public sealed class CreateCerebrasTests
{
    [Fact]
    [UpstreamTest(
        "packages/cerebras/src/cerebras-provider.test.ts::CerebrasProvider > createCerebras::should create a CerebrasProvider instance with default options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Default_options_target_the_cerebras_api()
    {
        var capture = new RequestCaptureHandler();
        await Chat(capture).DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None);
        Assert.Equal(
            "https://api.cerebras.ai/v1/chat/completions",
            capture.Requests[0].Uri!.GetLeftPart(UriPartial.Path)
        );
        Assert.Equal("Bearer secret", capture.Requests[0].Headers["Authorization"]);
        Assert.Contains(
            "ai-sdk/cerebras/" + AiSdkVersion.Version,
            capture.Requests[0].Headers["User-Agent"]
        );
        Assert.Equal(
            "CEREBRAS_API_KEY",
            CerebrasProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                .Options.ApiKeyEnvironmentVariable
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/cerebras/src/cerebras-provider.test.ts::CerebrasProvider > createCerebras::should create a CerebrasProvider instance with custom options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Custom_base_url_and_headers_are_kept()
    {
        var capture = new RequestCaptureHandler();
        var provider = CerebrasProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = "custom-key",
                BaseUrl = "https://custom.cerebras.test/v1",
            },
            capture
        );
        provider.Options.Headers["Custom-Header"] = "value";
        await (
            (OpenAICompatibleLanguageModel)provider.LanguageModel("gpt-oss-120b")
        ).DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None);
        Assert.Equal(
            "https://custom.cerebras.test/v1/chat/completions",
            capture.Requests[0].Uri!.GetLeftPart(UriPartial.Path)
        );
        Assert.Equal("Bearer custom-key", capture.Requests[0].Headers["Authorization"]);
        Assert.Equal("value", capture.Requests[0].Headers["Custom-Header"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/cerebras/src/cerebras-provider.test.ts::CerebrasProvider > createCerebras::should pass header",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Call_headers_are_sent()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Headers = new Dictionary<string, string?> { ["X-Custom"] = "yes" };
        await Chat(capture).DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal("yes", capture.Requests[0].Headers["X-Custom"]);
        Assert.Contains(
            "ai-sdk/cerebras/" + AiSdkVersion.Version,
            capture.Requests[0].Headers["User-Agent"],
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/cerebras/src/cerebras-provider.test.ts::CerebrasProvider > createCerebras::should return a chat model when called as a function",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Language_model_is_a_chat_model()
    {
        var model = (OpenAICompatibleLanguageModel)
            CerebrasProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                .LanguageModel("gpt-oss-120b");
        Assert.Equal("cerebras.chat", model.Provider);
        Assert.Equal("gpt-oss-120b", model.ModelId);
    }

    [Fact]
    [UpstreamTest(
        "packages/cerebras/src/cerebras-provider.test.ts::CerebrasProvider > createCerebras::should convert assistant reasoning_content to reasoning",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Assistant_reasoning_content_is_renamed_to_reasoning()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Prompt = new ModelMessage[] { new AssistantModelMessage("hi", null, "because") };
        await Chat(capture).DoGenerateAsync(options, CancellationToken.None);
        var message = ChatTestSupport.Body(capture)["messages"]![0]!;
        Assert.Equal("because", message["reasoning"]!.GetValue<string>());
        Assert.False(message.AsObject().ContainsKey("reasoning_content"));
    }
}
