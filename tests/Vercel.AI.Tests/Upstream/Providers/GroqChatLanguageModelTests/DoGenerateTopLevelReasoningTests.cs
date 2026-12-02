// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Groq;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.GroqChatLanguageModelTests.GroqChatTestSupport;
using static Vercel.AI.Tests.GroqTestSupport;

namespace Vercel.AI.Tests.GroqChatLanguageModelTests;

/// <summary>Port of <c>groq-chat-language-model.test.ts</c> &gt; <c>doGenerate &gt; top-level reasoning</c>.</summary>
public sealed class DoGenerateTopLevelReasoningTests
{
    private const string Prefix = TestFile + "::doGenerate > top-level reasoning::";

    [Fact]
    [UpstreamTest(
        Prefix + "should map top-level reasoning to reasoning_effort",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_top_level_reasoning_to_reasoning_effort()
    {
        var capture = JsonFixture("groq-text");
        var options = TestPrompt();
        options.Reasoning = "high";

        await Model(capture).DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("high", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
    }

    [Fact]
    public async Task Should_omit_unsupported_top_level_reasoning_none_and_warn()
    {
        var capture = JsonFixture("groq-text");
        var options = TestPrompt();
        options.Reasoning = "none";

        var result = await Model(capture, "llama-3.3-70b-versatile")
            .DoGenerateAsync(options, CancellationToken.None);

        Assert.False(ChatTestSupport.Body(capture).ContainsKey("reasoning_effort"));
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "unsupported"
            && warning.Feature == "reasoning"
            && warning.Message == "reasoning \"none\" is not supported by this model."
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should prefer providerOptions reasoningEffort over top-level reasoning",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_prefer_providerOptions_reasoningEffort_over_top_level_reasoning()
    {
        var capture = JsonFixture("groq-text");
        var options = TestPrompt();
        options.Reasoning = "medium";
        options.ProviderOptions = ChatTestSupport.Bag("groq", """{"reasoningEffort":"high"}""");

        var result = await Model(capture, "openai/gpt-oss-120b")
            .DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("high", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        "packages/groq/src/groq-chat-language-model.test.ts::doGenerate > top-level reasoning::should coerce top-level reasoning max to high with a warning",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_coerce_top_level_reasoning_max_to_high_with_a_warning()
    {
        var capture = new RequestCaptureHandler();
        var model = GroqProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
            .LanguageModel("llama-3.3-70b-versatile");
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "max";

        var result = await model.DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("high", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "compatibility"
            && warning.Feature == "reasoning"
            && warning.Message
                == "reasoning \"max\" is not directly supported by this model. mapped to effort \"high\"."
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/groq/src/groq-chat-language-model.test.ts::doGenerate > top-level reasoning::should coerce top-level reasoning minimal to low",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Minimal_reasoning_is_sent_as_low()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "minimal";
        var result = await Chat(capture, "llama-3.3-70b-versatile")
            .DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal("low", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "compatibility"
            && warning.Message.Contains("minimal")
            && warning.Message.Contains("low")
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/groq/src/groq-chat-language-model.test.ts::doGenerate > top-level reasoning::should coerce top-level reasoning xhigh to high",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Xhigh_reasoning_is_sent_as_high()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "xhigh";
        var result = await Chat(capture, "llama-3.3-70b-versatile")
            .DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal("high", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "compatibility"
            && warning.Message.Contains("xhigh")
            && warning.Message.Contains("high")
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/groq/src/groq-chat-language-model.test.ts::doGenerate > top-level reasoning::should map top-level reasoning none to reasoning_effort for Qwen 3.6",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Qwen_keeps_reasoning_none()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "none";
        var result = await Chat(capture, "qwen/qwen3.6-27b")
            .DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal("none", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
        Assert.DoesNotContain(result.Warnings, warning => warning.Message.Contains("none"));
    }

    [Fact]
    [UpstreamTest(
        "packages/groq/src/groq-chat-language-model.test.ts::doGenerate > top-level reasoning::should map top-level reasoning none to the lowest effort for GPT-OSS models",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public async Task Gpt_oss_maps_reasoning_none_to_the_lowest_effort()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "none";
        var result = await Chat(capture, "openai/gpt-oss-120b")
            .DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal("low", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "compatibility"
            && warning.Feature == "reasoning"
            && warning.Message
                == "reasoning \"none\" is not directly supported by this model. mapped to effort \"low\"."
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/groq/src/groq-chat-language-model.test.ts::doGenerate > top-level reasoning::should omit top-level reasoning none for models without reasoning and warn",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public async Task Other_models_drop_reasoning_none()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "none";
        var result = await Chat(capture, "llama-3.3-70b-versatile")
            .DoGenerateAsync(options, CancellationToken.None);
        Assert.Null(ChatTestSupport.Body(capture)["reasoning_effort"]);
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "unsupported"
            && warning.Feature == "reasoning"
            && warning.Message == "reasoning \"none\" is not supported by this model."
        );
    }
}
