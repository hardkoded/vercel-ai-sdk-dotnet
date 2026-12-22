// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel.DoGenerateTests;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel;

public sealed class DoGenerateModelsThatRejectForcedToolUseTests
{
    private const string Prefix =
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::doGenerate > models that reject forced tool use::";
    private const string Opus5ModelId = "us.anthropic.claude-opus-5";
    private const string Opus55ModelId = "us.anthropic.claude-opus-5-5";
    private const string DoneResponse =
        "{\"output\":{\"message\":{\"role\":\"assistant\",\"content\":[{\"text\":\"Done\"}]}},\"stopReason\":\"end_turn\",\"usage\":{\"inputTokens\":1,\"outputTokens\":1,\"totalTokens\":2}}";

    private static LanguageModelTool WeatherTool() =>
        FunctionTool("getWeather", "Get weather", "{\"type\":\"object\"}");

    private static LanguageModelTool TimeTool() =>
        FunctionTool("getTime", "Get time", "{\"type\":\"object\"}");

    private static Task<(LanguageModelGenerateResult Result, JsonElement Body)> Request(
        string modelId,
        LanguageModelTool[] tools,
        ToolChoice toolChoice,
        string? providerOptions = null
    ) =>
        Run(
            modelId,
            DoneResponse,
            new LanguageModelCallOptions
            {
                Tools = tools,
                ToolChoice = toolChoice,
                Prompt = TestPrompt,
                ProviderOptions = providerOptions is null ? null : Options(providerOptions),
            }
        );

    [Theory]
    [InlineData("anthropic.claude-opus-5-6")]
    [InlineData("us.anthropic.claude-sonnet-5-6")]
    [InlineData("anthropic.claude-opus-5-5")]
    [InlineData("us.anthropic.claude-opus-5-5")]
    [InlineData("global.anthropic.claude-opus-5-5")]
    [InlineData("anthropic.claude-sonnet-5-5")]
    [InlineData("us.anthropic.claude-sonnet-5-5")]
    [UpstreamTest(
        Prefix + "should build an auto tool choice for required choice on %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_build_an_auto_tool_choice_for_required_choice_on_model(string modelId)
    {
        var (result, body) = await Request(modelId, [WeatherTool()], ToolChoice.Required);

        AssertEqual("{\"auto\":{}}", body.GetProperty("toolConfig").GetProperty("toolChoice"));
        AssertWarnings(
            result,
            (
                "unsupported",
                "toolChoice",
                "toolChoice 'required' is not supported by this model because it rejects forced tool use. "
                    + "Using 'auto' instead. Instruct the model to use a tool in the prompt and verify that a tool call was made."
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should build an auto choice containing only the named tool",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_build_an_auto_choice_containing_only_the_named_tool()
    {
        var (result, body) = await Request(
            Opus55ModelId,
            [WeatherTool(), TimeTool()],
            ToolChoice.Tool("getWeather")
        );

        var toolConfig = body.GetProperty("toolConfig");
        AssertEqual("{\"auto\":{}}", toolConfig.GetProperty("toolChoice"));
        Assert.Equal(
            new[] { "getWeather" },
            toolConfig
                .GetProperty("tools")
                .EnumerateArray()
                .Select(tool => tool.GetProperty("toolSpec").GetProperty("name").GetString())
        );
        AssertWarnings(
            result,
            (
                "unsupported",
                "toolChoice",
                "toolChoice 'tool' is not supported by this model because it rejects forced tool use. "
                    + "Only the 'getWeather' tool is sent with 'auto' tool choice. "
                    + "Instruct the model to use the tool in the prompt and verify that a tool call was made."
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should build an Anthropic auto choice when parallel tool use is disabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_build_an_Anthropic_auto_choice_when_parallel_tool_use_is_disabled()
    {
        var (_, body) = await Request(
            Opus55ModelId,
            [WeatherTool()],
            ToolChoice.Required,
            "{\"anthropic\":{\"disableParallelToolUse\":true}}"
        );

        AssertEqual(
            "{\"type\":\"auto\",\"disable_parallel_tool_use\":true}",
            body.GetProperty("additionalModelRequestFields").GetProperty("tool_choice")
        );
        Assert.False(body.GetProperty("toolConfig").TryGetProperty("toolChoice", out _));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep building forced tool choices for models that support them",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_keep_building_forced_tool_choices_for_models_that_support_them()
    {
        var (result, body) = await Request(Opus5ModelId, [WeatherTool()], ToolChoice.Required);

        AssertEqual("{\"any\":{}}", body.GetProperty("toolConfig").GetProperty("toolChoice"));
        Assert.Empty(result.Warnings);
    }

    [Theory]
    [InlineData("us.anthropic.claude-opus-5-6")]
    [InlineData("anthropic.claude-sonnet-5-6")]
    [UpstreamTest(
        Prefix + "uses adaptive thinking and prefix recovery on %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5d67eaacd453af1d726813e642761b46e748281b"
    )]
    public async Task Uses_adaptive_thinking_and_prefix_recovery_on_model(string modelId)
    {
        var (_, body) = await Run(
            modelId,
            DoneResponse,
            new LanguageModelCallOptions
            {
                Prompt = TestPrompt,
                ProviderOptions = Options(
                    "{\"amazonBedrock\":{\"reasoningConfig\":{\"type\":\"enabled\",\"budgetTokens\":2048},\"anthropicBeta\":[\"other-beta\"]}}"
                ),
            }
        );

        AssertEqual(
            "{\"thinking\":{\"type\":\"adaptive\",\"block_binding\":{\"prefix_mismatch_behavior\":\"drop_block\"}},"
                + "\"anthropic_beta\":[\"other-beta\",\"thinking-binding-controls-2026-08-01\"]}",
            body.GetProperty("additionalModelRequestFields")
        );
    }
}
