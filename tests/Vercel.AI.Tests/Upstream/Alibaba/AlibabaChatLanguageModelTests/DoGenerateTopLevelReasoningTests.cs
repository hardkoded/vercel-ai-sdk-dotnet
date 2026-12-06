// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using static Vercel.AI.Tests.Upstream.Alibaba.AlibabaChatLanguageModelTests.AlibabaChatTestSupport;

namespace Vercel.AI.Tests.Upstream.Alibaba.AlibabaChatLanguageModelTests;

/// <summary>Port of <c>alibaba-chat-language-model.test.ts</c> &gt; <c>doGenerate &gt; top-level reasoning</c>.</summary>
public sealed class DoGenerateTopLevelReasoningTests
{
    private const string Upstream =
        "packages/alibaba/src/alibaba-chat-language-model.test.ts::doGenerate > top-level reasoning::";

    [Fact]
    [UpstreamTest(
        Upstream + "should map top-level reasoning to enable_thinking true with budget",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_top_level_reasoning_to_enable_thinking_true_with_budget()
    {
        var capture = CaptureFixture("alibaba-text");
        var model = Model(capture);
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "high";

        await model.DoGenerateAsync(options, CancellationToken.None);

        var body = Body(capture);
        Assert.True(body["enable_thinking"]!.GetValue<bool>());
        Assert.True(body["thinking_budget"]!.GetValue<int>() > 0);
    }

    [Fact]
    [UpstreamTest(
        Upstream + "should map top-level reasoning none to enable_thinking false",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_top_level_reasoning_none_to_enable_thinking_false()
    {
        var capture = CaptureFixture("alibaba-text");
        var model = Model(capture);
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "none";

        await model.DoGenerateAsync(options, CancellationToken.None);

        var body = Body(capture);
        Assert.False(body["enable_thinking"]!.GetValue<bool>());
        Assert.Null(body["thinking_budget"]);
    }

    [Fact]
    [UpstreamTest(
        Upstream + "should prefer providerOptions over top-level reasoning",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_prefer_providerOptions_over_top_level_reasoning()
    {
        var capture = CaptureFixture("alibaba-text");
        var model = Model(capture);
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "none";
        options.ProviderOptions = AlibabaOptions("{\"enableThinking\":true}");

        await model.DoGenerateAsync(options, CancellationToken.None);

        Assert.True(Body(capture)["enable_thinking"]!.GetValue<bool>());
    }

    [Fact]
    [UpstreamTest(
        Upstream + "should not set thinking when reasoning is not specified",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_set_thinking_when_reasoning_is_not_specified()
    {
        var capture = CaptureFixture("alibaba-text");
        var model = Model(capture);

        await model.DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None);

        var body = Body(capture);
        Assert.Null(body["enable_thinking"]);
        Assert.Null(body["thinking_budget"]);
    }

    [Theory]
    [InlineData("qwen4-max", "high")]
    [InlineData("deepseek-v4-pro-0813", "max")]
    [InlineData("kimi-k3.1-pro", "none")]
    [InlineData("qwen3.7-max", "none")]
    [UpstreamTest(
        Upstream + "should send top-level reasoning as reasoning_effort for %s (%s)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_top_level_reasoning_as_reasoning_effort_for_modelId(
        string modelId,
        string reasoning
    )
    {
        var capture = CaptureFixture("alibaba-text");
        var model = Model(capture, modelId);
        var options = ChatTestSupport.Prompt();
        options.Reasoning = reasoning;

        var result = await model.DoGenerateAsync(options, CancellationToken.None);

        var body = Body(capture);
        Assert.Equal(reasoning, body["reasoning_effort"]!.GetValue<string>());
        Assert.Null(body["enable_thinking"]);
        Assert.Null(body["thinking_budget"]);
        Assert.Empty(result.Warnings);
    }

    [Theory]
    [InlineData("glm-5.3", "none", "low")]
    [InlineData("glm-5.3", "xhigh", "high")]
    [InlineData("qwen3.7-max", "max", "xhigh")]
    [InlineData("qwen3.7-max-2026-09-01", "max", "xhigh")]
    [UpstreamTest(
        Upstream + "should map top-level reasoning to an effort %s accepts (%s -> %s)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_top_level_reasoning_to_an_effort_modelId_accepts(
        string modelId,
        string reasoning,
        string expected
    )
    {
        var capture = CaptureFixture("alibaba-text");
        var model = Model(capture, modelId);
        var options = ChatTestSupport.Prompt();
        options.Reasoning = reasoning;

        var result = await model.DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal(expected, Body(capture)["reasoning_effort"]!.GetValue<string>());
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("compatibility", warning.Type);
        Assert.Equal("reasoning", warning.Feature);
        Assert.Equal(
            "reasoning \""
                + reasoning
                + "\" is not directly supported by this model. mapped to effort \""
                + expected
                + "\".",
            warning.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Upstream + "should send a thinking budget for unlisted older Qwen models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_a_thinking_budget_for_unlisted_older_Qwen_models()
    {
        var capture = CaptureFixture("alibaba-text");
        var model = Model(capture, "qwen3-max-2026-01-23");
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "high";

        await model.DoGenerateAsync(options, CancellationToken.None);

        var body = Body(capture);
        Assert.True(body["enable_thinking"]!.GetValue<bool>());
        Assert.True(body["thinking_budget"]!.GetValue<int>() > 0);
        Assert.Null(body["reasoning_effort"]);
    }

    [Fact]
    [UpstreamTest(
        Upstream + "should send reasoningEffort and thinkingBudget together when both are set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_reasoningEffort_and_thinkingBudget_together_when_both_are_set()
    {
        var capture = CaptureFixture("alibaba-text");
        var model = Model(capture, "qwen4-max");
        var options = ChatTestSupport.Prompt();
        options.ProviderOptions = AlibabaOptions(
            "{\"reasoningEffort\":\"low\",\"thinkingBudget\":2048}"
        );

        await model.DoGenerateAsync(options, CancellationToken.None);

        var body = Body(capture);
        Assert.Equal("low", body["reasoning_effort"]!.GetValue<string>());
        Assert.Equal(2048, body["thinking_budget"]!.GetValue<int>());
    }

    [Fact]
    [UpstreamTest(
        Upstream
            + "should prefer thinking providerOptions over top-level reasoning for reasoning_effort models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_prefer_thinking_providerOptions_over_top_level_reasoning_for_reasoning_effort_models()
    {
        var capture = CaptureFixture("alibaba-text");
        var model = Model(capture, "qwen4-max");
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "high";
        options.ProviderOptions = AlibabaOptions(
            "{\"enableThinking\":true,\"thinkingBudget\":2048}"
        );

        await model.DoGenerateAsync(options, CancellationToken.None);

        var body = Body(capture);
        Assert.True(body["enable_thinking"]!.GetValue<bool>());
        Assert.Equal(2048, body["thinking_budget"]!.GetValue<int>());
        Assert.Null(body["reasoning_effort"]);
    }

    [Fact]
    [UpstreamTest(
        Upstream + "should send reasoningEffort as reasoning_effort instead of a budget",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_reasoningEffort_as_reasoning_effort_instead_of_a_budget()
    {
        var capture = CaptureFixture("alibaba-text");
        var model = Model(capture);
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "low";
        options.ProviderOptions = AlibabaOptions("{\"reasoningEffort\":\"xhigh\"}");

        await model.DoGenerateAsync(options, CancellationToken.None);

        var body = Body(capture);
        Assert.Equal("xhigh", body["reasoning_effort"]!.GetValue<string>());
        Assert.Null(body["enable_thinking"]);
        Assert.Null(body["thinking_budget"]);
    }
}
