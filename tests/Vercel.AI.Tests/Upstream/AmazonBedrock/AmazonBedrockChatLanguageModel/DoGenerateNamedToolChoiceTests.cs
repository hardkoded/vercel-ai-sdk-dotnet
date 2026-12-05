// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel.DoGenerateTests;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel;

public sealed class DoGenerateNamedToolChoiceTests
{
    private const string Prefix =
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::doGenerate > named tool choice::";
    private const string OpenAiModelId = "openai.gpt-oss-120b-1:0";

    private static LanguageModelTool[] ForcedToolChoiceTools() =>
        [
            FunctionTool(
                "getWeatherByCity",
                "Get weather by city",
                "{\"type\":\"object\",\"properties\":{\"city\":{\"type\":\"string\"}},\"required\":[\"city\"],\"additionalProperties\":false}"
            ),
            FunctionTool(
                "getCurrentWeather",
                "Get current weather",
                "{\"type\":\"object\",\"properties\":{\"location\":{\"type\":\"string\"}},\"required\":[\"location\"],\"additionalProperties\":false}"
            ),
            FunctionTool(
                "getWeatherForecast",
                "Get forecast",
                "{\"type\":\"object\",\"properties\":{\"location\":{\"type\":\"string\"},\"days\":{\"type\":\"number\"}},\"required\":[\"location\",\"days\"],\"additionalProperties\":false}"
            ),
        ];

    private static async Task<JsonElement> Request(
        string modelId,
        string response,
        string? providerOptions = null
    )
    {
        var (_, body) = await Run(
            modelId,
            response,
            new LanguageModelCallOptions
            {
                Tools = ForcedToolChoiceTools(),
                ToolChoice = ToolChoice.Tool("getWeatherByCity"),
                Prompt = TestPrompt,
                ProviderOptions = providerOptions is null ? null : Options(providerOptions),
            }
        );
        return body;
    }

    private static void AssertAllToolsSent(JsonElement body)
    {
        Assert.Equal(
            new[] { "getWeatherByCity", "getCurrentWeather", "getWeatherForecast" },
            body.GetProperty("toolConfig")
                .GetProperty("tools")
                .EnumerateArray()
                .Select(tool => tool.GetProperty("toolSpec").GetProperty("name").GetString())
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should only send the forced tool for models that do not enforce a named tool choice",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_only_send_the_forced_tool_for_models_that_do_not_enforce_a_named_tool_choice()
    {
        var body = await Request(
            OpenAiModelId,
            "{\"output\":{\"message\":{\"content\":[{\"text\":\"Hello\"}],\"role\":\"assistant\"}},\"stopReason\":\"stop_sequence\",\"usage\":{\"inputTokens\":1,\"outputTokens\":1,\"totalTokens\":2}}"
        );

        var toolConfig = body.GetProperty("toolConfig");
        var tools = toolConfig.GetProperty("tools");
        Assert.Equal(1, tools.GetArrayLength());
        Assert.Equal(
            "getWeatherByCity",
            tools[0].GetProperty("toolSpec").GetProperty("name").GetString()
        );
        AssertEqual(
            "{\"tool\":{\"name\":\"getWeatherByCity\"}}",
            toolConfig.GetProperty("toolChoice")
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should send every tool and disable parallel tool use by default on Anthropic models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_every_tool_and_disable_parallel_tool_use_by_default_on_Anthropic_models()
    {
        var body = await Request(HaikuModelId, TextResponse);

        AssertAllToolsSent(body);
        AssertEqual(
            "{\"type\":\"tool\",\"name\":\"getWeatherByCity\",\"disable_parallel_tool_use\":true}",
            body.GetProperty("additionalModelRequestFields").GetProperty("tool_choice")
        );
        Assert.False(body.GetProperty("toolConfig").TryGetProperty("toolChoice", out _));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should send every tool with the forced tool choice when parallel tool use is enabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_every_tool_with_the_forced_tool_choice_when_parallel_tool_use_is_enabled()
    {
        var body = await Request(
            HaikuModelId,
            TextResponse,
            "{\"anthropic\":{\"disableParallelToolUse\":false}}"
        );

        AssertAllToolsSent(body);
        AssertEqual(
            "{\"tool\":{\"name\":\"getWeatherByCity\"}}",
            body.GetProperty("toolConfig").GetProperty("toolChoice")
        );
        Assert.False(
            body.TryGetProperty("additionalModelRequestFields", out var fields)
                && fields.TryGetProperty("tool_choice", out _)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should send every tool with the Anthropic tool choice when parallel tool use is disabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_every_tool_with_the_Anthropic_tool_choice_when_parallel_tool_use_is_disabled()
    {
        var body = await Request(
            HaikuModelId,
            TextResponse,
            "{\"anthropic\":{\"disableParallelToolUse\":true}}"
        );

        AssertAllToolsSent(body);
        AssertEqual(
            "{\"type\":\"tool\",\"name\":\"getWeatherByCity\",\"disable_parallel_tool_use\":true}",
            body.GetProperty("additionalModelRequestFields").GetProperty("tool_choice")
        );
        Assert.False(body.GetProperty("toolConfig").TryGetProperty("toolChoice", out _));
    }
}
