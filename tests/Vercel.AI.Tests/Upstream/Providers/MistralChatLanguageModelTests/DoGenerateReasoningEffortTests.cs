// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Mistral;
using Vercel.AI.OpenAICompatible;

namespace Vercel.AI.Tests.MistralChatLanguageModelTests;

/// <summary>Port of <c>mistral-chat-language-model.test.ts</c> &gt; <c>doGenerate &gt; reasoning_effort</c>.</summary>
public sealed class DoGenerateReasoningEffortTests
{
    private const string Prefix =
        "packages/mistral/src/mistral-chat-language-model.test.ts::doGenerate > reasoning_effort::";

    private const string LowMediumHighPrefix =
        "packages/mistral/src/mistral-chat-language-model.test.ts::doGenerate > reasoning_effort > low, medium and high reasoning effort model %s::";

    private const string LowHighMaxPrefix =
        "packages/mistral/src/mistral-chat-language-model.test.ts::doGenerate > reasoning_effort > low, high, and max reasoning effort model %s::";

    [Fact]
    [UpstreamTest(
        Prefix + "should send reasoning_effort high for reasoning high",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_reasoning_effort_high_for_reasoning_high()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "high";

        await Model(capture).DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("high", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send reasoning_effort high for reasoning medium",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_reasoning_effort_high_for_reasoning_medium()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "medium";

        await Model(capture).DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("high", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send reasoning_effort high for reasoning minimal",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_reasoning_effort_high_for_reasoning_minimal()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "minimal";

        await Model(capture).DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("high", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send reasoning_effort high with a warning for reasoning max",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_reasoning_effort_high_with_a_warning_for_reasoning_max()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "max";

        var result = await Model(capture).DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("high", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("compatibility", warning.Type);
        Assert.Equal("reasoning", warning.Feature);
        Assert.Equal(
            "reasoning \"max\" is not directly supported by this model. mapped to effort \"high\".",
            warning.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send reasoning_effort none for reasoning none",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_reasoning_effort_none_for_reasoning_none()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "none";

        await Model(capture).DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("none", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should allow provider option to override reasoning",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_allow_provider_option_to_override_reasoning()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "high";
        options.ProviderOptions = ChatTestSupport.Bag("mistral", "{\"reasoningEffort\":\"none\"}");

        await Model(capture).DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("none", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
    }

    [Theory]
    [InlineData("magistral-large-latest")]
    [InlineData("mistral-large-5")]
    [InlineData("future-reasoning-model")]
    [UpstreamTest(
        Prefix + "forwards reasoning and provider overrides for future model %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Forwards_reasoning_and_provider_overrides_for_future_model(string modelId)
    {
        var capture = new RequestCaptureHandler();
        var model = Model(capture, modelId);
        var first = ChatTestSupport.Prompt();
        first.Reasoning = "high";

        var result = await model.DoGenerateAsync(first, CancellationToken.None);

        Assert.Equal("high", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
        Assert.Empty(result.Warnings);

        var second = ChatTestSupport.Prompt();
        second.Reasoning = "high";
        second.ProviderOptions = ChatTestSupport.Bag("mistral", "{\"reasoningEffort\":\"none\"}");
        await model.DoGenerateAsync(second, CancellationToken.None);

        Assert.Equal(
            "none",
            System.Text.Json.Nodes.JsonNode.Parse(capture.Requests[1].Body)![
                "reasoning_effort"
            ]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not send reasoning_effort for non-supporting models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_send_reasoning_effort_for_non_supporting_models()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "high";

        await Model(capture, "mistral-large-latest")
            .DoGenerateAsync(options, CancellationToken.None);

        Assert.False(ChatTestSupport.Body(capture).ContainsKey("reasoning_effort"));
    }

    [Theory]
    [InlineData("mistral-large-4")]
    [InlineData("mistral-large-4-0")]
    [InlineData("mistral-medium-3-5")]
    [InlineData("mistral-medium-latest")]
    [InlineData("mistral-vibe-cli-fast")]
    [InlineData("zai-glm-5-2")]
    [InlineData("glm-5-2")]
    [InlineData("labs-leanstral-1-5")]
    [UpstreamTest(
        Prefix + "should send reasoning_effort for %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_reasoning_effort_for_model(string modelId)
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "high";

        await Model(capture, modelId).DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("high", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
    }

    [Theory]
    [InlineData("mistral-large-4")]
    [InlineData("mistral-large-4-0")]
    [UpstreamTest(
        Prefix + "should send provider reasoning_effort for %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_provider_reasoning_effort_for_model(string modelId)
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.ProviderOptions = ChatTestSupport.Bag("mistral", "{\"reasoningEffort\":\"high\"}");

        await Model(capture, modelId).DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("high", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
    }

    [Theory]
    [InlineData("mistral-large-4", "minimal", "low")]
    [InlineData("mistral-large-4", "low", "low")]
    [InlineData("mistral-large-4", "medium", "medium")]
    [InlineData("mistral-large-4", "high", "high")]
    [InlineData("mistral-large-4", "xhigh", "high")]
    [InlineData("mistral-large-4", "max", "high")]
    [InlineData("mistral-large-4-0", "minimal", "low")]
    [InlineData("mistral-large-4-0", "low", "low")]
    [InlineData("mistral-large-4-0", "medium", "medium")]
    [InlineData("mistral-large-4-0", "high", "high")]
    [InlineData("mistral-large-4-0", "xhigh", "high")]
    [InlineData("mistral-large-4-0", "max", "high")]
    [UpstreamTest(
        LowMediumHighPrefix + "should map reasoning %s to reasoning_effort %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d55f3cfc456d1b7bc7db3a4b70fbf602ddc8647d"
    )]
    public async Task Should_map_reasoning_to_reasoning_effort(
        string modelId,
        string reasoning,
        string effort
    )
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = reasoning;

        await Model(capture, modelId).DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal(effort, ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
    }

    [Theory]
    [InlineData("mistral-5-flash", "minimal", "low")]
    [InlineData("mistral-5-flash", "low", "low")]
    [InlineData("mistral-5-flash", "medium", "low")]
    [InlineData("mistral-5-flash", "high", "high")]
    [InlineData("mistral-5-flash", "xhigh", "high")]
    [InlineData("mistral-5-flash", "max", "max")]
    [InlineData("mistral-5-nano", "minimal", "low")]
    [InlineData("mistral-5-nano", "low", "low")]
    [InlineData("mistral-5-nano", "medium", "low")]
    [InlineData("mistral-5-nano", "high", "high")]
    [InlineData("mistral-5-nano", "xhigh", "high")]
    [InlineData("mistral-5-nano", "max", "max")]
    [InlineData("zai-glm-5-3", "minimal", "low")]
    [InlineData("zai-glm-5-3", "low", "low")]
    [InlineData("zai-glm-5-3", "medium", "low")]
    [InlineData("zai-glm-5-3", "high", "high")]
    [InlineData("zai-glm-5-3", "xhigh", "high")]
    [InlineData("zai-glm-5-3", "max", "max")]
    [InlineData("zai-glm-5", "minimal", "low")]
    [InlineData("zai-glm-5", "low", "low")]
    [InlineData("zai-glm-5", "medium", "low")]
    [InlineData("zai-glm-5", "high", "high")]
    [InlineData("zai-glm-5", "xhigh", "high")]
    [InlineData("zai-glm-5", "max", "max")]
    [InlineData("zai-glm-latest", "minimal", "low")]
    [InlineData("zai-glm-latest", "low", "low")]
    [InlineData("zai-glm-latest", "medium", "low")]
    [InlineData("zai-glm-latest", "high", "high")]
    [InlineData("zai-glm-latest", "xhigh", "high")]
    [InlineData("zai-glm-latest", "max", "max")]
    [InlineData("zai-glm-5-3-flash", "minimal", "low")]
    [InlineData("zai-glm-5-3-flash", "low", "low")]
    [InlineData("zai-glm-5-3-flash", "medium", "low")]
    [InlineData("zai-glm-5-3-flash", "high", "high")]
    [InlineData("zai-glm-5-3-flash", "xhigh", "high")]
    [InlineData("zai-glm-5-3-flash", "max", "max")]
    [UpstreamTest(
        LowHighMaxPrefix + "should map reasoning %s to reasoning_effort %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_reasoning_to_reasoning_effort_for_low_high_max_model(
        string modelId,
        string reasoning,
        string effort
    )
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = reasoning;

        await Model(capture, modelId).DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal(effort, ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
    }

    [Theory]
    [InlineData("mistral-5-flash")]
    [InlineData("mistral-5-nano")]
    [InlineData("zai-glm-5-3")]
    [InlineData("zai-glm-5")]
    [InlineData("zai-glm-latest")]
    [InlineData("zai-glm-5-3-flash")]
    [UpstreamTest(
        LowHighMaxPrefix + "should map reasoning none to reasoning_effort low with a warning",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_reasoning_none_to_reasoning_effort_low_with_a_warning_for_low_high_max_model(
        string modelId
    )
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "none";

        var result = await Model(capture, modelId).DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("low", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("compatibility", warning.Type);
        Assert.Equal("reasoning", warning.Feature);
        Assert.Equal(
            "reasoning \"none\" is not directly supported by this model. mapped to effort \"low\".",
            warning.Message
        );
    }

    [Theory]
    [InlineData("mistral-large-4")]
    [InlineData("mistral-large-4-0")]
    [UpstreamTest(
        LowMediumHighPrefix + "preserves native medium reasoning effort without warnings",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d55f3cfc456d1b7bc7db3a4b70fbf602ddc8647d"
    )]
    public async Task Preserves_native_medium_reasoning_effort_without_warnings(string modelId)
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.ProviderOptions = ChatTestSupport.Bag(
            "mistral",
            "{\"reasoningEffort\":\"medium\"}"
        );

        var result = await Model(capture, modelId).DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal(
            "medium",
            ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>()
        );
        Assert.Empty(result.Warnings);
    }

    [Theory]
    [InlineData("mistral-large-4")]
    [InlineData("mistral-large-4-0")]
    [UpstreamTest(
        LowMediumHighPrefix + "should map reasoning none to reasoning_effort low with a warning",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d55f3cfc456d1b7bc7db3a4b70fbf602ddc8647d"
    )]
    public async Task Should_map_reasoning_none_to_reasoning_effort_low_with_a_warning(
        string modelId
    )
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "none";

        var result = await Model(capture, modelId).DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal("low", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("compatibility", warning.Type);
        Assert.Equal("reasoning", warning.Feature);
        Assert.Equal(
            "reasoning \"none\" is not directly supported by this model. mapped to effort \"low\".",
            warning.Message
        );
    }

    private static MistralChatLanguageModel Model(
        RequestCaptureHandler capture,
        string modelId = "mistral-small-latest"
    )
    {
        return (MistralChatLanguageModel)
            MistralProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "test-api-key" }, capture)
                .LanguageModel(modelId);
    }
}
