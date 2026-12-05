// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel;

public sealed partial class DoGenerateTests
{
    internal static LanguageModelTool FunctionTool(
        string name,
        string? description,
        string inputSchemaJson
    )
    {
        using var schema = JsonDocument.Parse(inputSchemaJson);
        return new LanguageModelTool(name, description, schema.RootElement.Clone());
    }

    [Fact]
    [UpstreamTest(
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::doGenerate::should pass tools and tool choice correctly",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_tools_and_tool_choice_correctly()
    {
        var (_, body) = await Run(
            HaikuModelId,
            TextResponse,
            new LanguageModelCallOptions
            {
                Tools =
                [
                    FunctionTool(
                        "test-tool-1",
                        "A test tool",
                        "{\"type\":\"object\",\"properties\":{\"param1\":{\"type\":\"string\"},\"param2\":{\"type\":\"number\"}},\"required\":[\"param1\"],\"additionalProperties\":false}"
                    ),
                ],
                ToolChoice = ToolChoice.Auto,
                Prompt = TestPrompt,
            }
        );

        AssertMatches(
            "{\"toolConfig\":{\"tools\":[{\"toolSpec\":{\"name\":\"test-tool-1\",\"description\":\"A test tool\",\"inputSchema\":{\"json\":{\"type\":\"object\",\"properties\":{\"param1\":{\"type\":\"string\"},\"param2\":{\"type\":\"number\"}},\"required\":[\"param1\"],\"additionalProperties\":false}}}}]}}",
            body
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::doGenerate::should disable parallel tool use without sending conflicting tool choices",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_disable_parallel_tool_use_without_sending_conflicting_tool_choices()
    {
        var (_, body) = await Run(
            HaikuModelId,
            TextResponse,
            new LanguageModelCallOptions
            {
                Tools =
                [
                    FunctionTool(
                        "test-tool",
                        "A test tool",
                        "{\"type\":\"object\",\"properties\":{},\"additionalProperties\":false}"
                    ),
                ],
                ToolChoice = ToolChoice.Auto,
                Prompt = TestPrompt,
                ProviderOptions = Options("{\"anthropic\":{\"disableParallelToolUse\":true}}"),
            }
        );

        AssertMatches(
            "{\"tool_choice\":{\"type\":\"auto\",\"disable_parallel_tool_use\":true}}",
            body.GetProperty("additionalModelRequestFields")
        );
        Assert.False(body.GetProperty("toolConfig").TryGetProperty("toolChoice", out _));
    }

    [Fact]
    [UpstreamTest(
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::doGenerate::should send all tools when toolChoice is auto",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_all_tools_when_toolChoice_is_auto()
    {
        var (_, body) = await Run(
            HaikuModelId,
            TextResponse,
            new LanguageModelCallOptions
            {
                Tools =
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
                ],
                ToolChoice = ToolChoice.Auto,
                Prompt = TestPrompt,
            }
        );

        var tools = body.GetProperty("toolConfig").GetProperty("tools");
        Assert.Equal(2, tools.GetArrayLength());
        Assert.Equal(
            "getWeatherByCity",
            tools[0].GetProperty("toolSpec").GetProperty("name").GetString()
        );
        Assert.Equal(
            "getCurrentWeather",
            tools[1].GetProperty("toolSpec").GetProperty("name").GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::doGenerate::should omit empty tool descriptions to avoid Bedrock validation errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_omit_empty_tool_descriptions_to_avoid_Bedrock_validation_errors()
    {
        var (_, body) = await Run(
            HaikuModelId,
            TextResponse,
            new LanguageModelCallOptions
            {
                Tools =
                [
                    FunctionTool(
                        "tool-with-empty-desc",
                        "",
                        "{\"type\":\"object\",\"properties\":{\"param1\":{\"type\":\"string\"}},\"required\":[\"param1\"],\"additionalProperties\":false}"
                    ),
                    FunctionTool(
                        "tool-with-whitespace-desc",
                        "   ",
                        "{\"type\":\"object\",\"properties\":{\"param2\":{\"type\":\"number\"}},\"required\":[\"param2\"],\"additionalProperties\":false}"
                    ),
                    FunctionTool(
                        "tool-with-valid-desc",
                        "Valid description",
                        "{\"type\":\"object\",\"properties\":{\"param3\":{\"type\":\"boolean\"}},\"required\":[\"param3\"],\"additionalProperties\":false}"
                    ),
                ],
                ToolChoice = ToolChoice.Auto,
                Prompt = TestPrompt,
            }
        );

        var tools = body.GetProperty("toolConfig").GetProperty("tools");
        var first = tools[0].GetProperty("toolSpec");
        Assert.False(first.TryGetProperty("description", out _));
        Assert.Equal("tool-with-empty-desc", first.GetProperty("name").GetString());

        var second = tools[1].GetProperty("toolSpec");
        Assert.False(second.TryGetProperty("description", out _));
        Assert.Equal("tool-with-whitespace-desc", second.GetProperty("name").GetString());

        var third = tools[2].GetProperty("toolSpec");
        Assert.Equal("Valid description", third.GetProperty("description").GetString());
        Assert.Equal("tool-with-valid-desc", third.GetProperty("name").GetString());
    }

    [Fact]
    [UpstreamTest(
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::doGenerate::should handle Anthropic provider-defined tools",
        Coverage = UpstreamCoverage.Partial,
        Note = "Upstream's Zod-generated schema carries a draft-07 $schema key. The port's provider-tool schemas never include it, so that key is not asserted."
    )]
    public async Task Should_handle_Anthropic_provider_defined_tools()
    {
        var (result, body) = await Run(
            AnthropicModelId,
            "{\"output\":{\"message\":{\"role\":\"assistant\",\"content\":[{\"toolUse\":{\"toolUseId\":\"tool-use-id\",\"name\":\"bash\",\"input\":{\"command\":\"ls -l\"}}}]}},\"usage\":{\"inputTokens\":10,\"outputTokens\":20,\"totalTokens\":30},\"stopReason\":\"tool_use\"}",
            new LanguageModelCallOptions
            {
                Prompt = TestPrompt,
                Tools = [BashTool()],
                ToolChoice = ToolChoice.Auto,
            }
        );

        AssertEqual(
            "{\"tool_choice\":{\"type\":\"auto\"},\"anthropic_beta\":[\"computer-use-2024-10-22\"]}",
            body.GetProperty("additionalModelRequestFields")
        );
        var tools = body.GetProperty("toolConfig").GetProperty("tools");
        Assert.Equal(1, tools.GetArrayLength());
        var spec = tools[0].GetProperty("toolSpec");
        Assert.Equal("bash", spec.GetProperty("name").GetString());
        AssertEqual(
            "{\"type\":\"object\",\"properties\":{\"command\":{\"type\":\"string\"},\"restart\":{\"type\":\"boolean\"}},\"required\":[\"command\"],\"additionalProperties\":false}",
            spec.GetProperty("inputSchema").GetProperty("json")
        );

        Assert.Empty(result.Warnings);
        var call = Assert.IsType<GeneratedToolCall>(Assert.Single(result.Content));
        Assert.Equal("tool-use-id", call.ToolCallId);
        Assert.Equal("bash", call.ToolName);
        Assert.Equal("{\"command\":\"ls -l\"}", call.ArgumentsJson);
    }
}
