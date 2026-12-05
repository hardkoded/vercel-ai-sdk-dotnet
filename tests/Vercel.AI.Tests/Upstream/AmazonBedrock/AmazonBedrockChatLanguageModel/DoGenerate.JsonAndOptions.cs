// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel;

public sealed partial class DoGenerateTests
{
    private const string UpstreamFile =
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::doGenerate::";

    private const string JsonToolWithTextResponse =
        "{\"output\":{\"message\":{\"role\":\"assistant\",\"content\":[{\"type\":\"text\",\"text\":\"Let me generate that JSON for you.\"},{\"toolUse\":{\"toolUseId\":\"json-tool-id\",\"name\":\"json\",\"input\":{\"value\":\"test data\"}}}]}},\"usage\":{\"inputTokens\":12,\"outputTokens\":28,\"totalTokens\":40},\"stopReason\":\"tool_use\"}";

    private const string JsonToolWithAnswerResponse =
        "{\"output\":{\"message\":{\"role\":\"assistant\",\"content\":[{\"type\":\"text\",\"text\":\"2 + 2 equals 4.\"},{\"toolUse\":{\"toolUseId\":\"json-tool-id-123\",\"name\":\"json\",\"input\":{\"firstName\":\"John\",\"lastName\":\"Doe\"}}}]}},\"usage\":{\"inputTokens\":156,\"outputTokens\":35,\"totalTokens\":191},\"stopReason\":\"tool_use\"}";

    private const string JsonToolMultipleTextResponse =
        "{\"output\":{\"message\":{\"role\":\"assistant\",\"content\":[{\"type\":\"text\",\"text\":\"First text block.\"},{\"type\":\"text\",\"text\":\"Second text block.\"},{\"type\":\"text\",\"text\":\"Third text block before JSON.\"},{\"toolUse\":{\"toolUseId\":\"json-tool-id\",\"name\":\"json\",\"input\":{\"result\":42}}}]}},\"usage\":{\"inputTokens\":18,\"outputTokens\":35,\"totalTokens\":53},\"stopReason\":\"tool_use\"}";

    private const string JsonWithToolResponse =
        "{\"output\":{\"message\":{\"role\":\"assistant\",\"content\":[{\"type\":\"text\",\"text\":\"Let me call a tool first.\"},{\"toolUse\":{\"toolUseId\":\"tool-1\",\"name\":\"get-weather\",\"input\":{\"location\":\"SF\"}}},{\"type\":\"text\",\"text\":\"Now the JSON.\"},{\"toolUse\":{\"toolUseId\":\"json-tool-id\",\"name\":\"json\",\"input\":{\"result\":\"data\"}}}]}},\"usage\":{\"inputTokens\":22,\"outputTokens\":48,\"totalTokens\":70},\"stopReason\":\"tool_use\"}";

    private const string JsonWithToolsResponse =
        "{\"output\":{\"message\":{\"role\":\"assistant\",\"content\":[{\"type\":\"text\",\"text\":\"Calling multiple tools.\"},{\"toolUse\":{\"toolUseId\":\"tool-1\",\"name\":\"tool-a\",\"input\":{\"param\":\"a\"}}},{\"toolUse\":{\"toolUseId\":\"tool-2\",\"name\":\"tool-b\",\"input\":{\"param\":\"b\"}}},{\"type\":\"text\",\"text\":\"Finally the JSON response.\"},{\"toolUse\":{\"toolUseId\":\"json-tool-id\",\"name\":\"json\",\"input\":{\"final\":\"result\"}}}]}},\"usage\":{\"inputTokens\":28,\"outputTokens\":62,\"totalTokens\":90},\"stopReason\":\"tool_use\"}";

    internal static JsonElement Json(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private static void AssertJsonFromTool(LanguageModelGenerateResult result)
    {
        Assert.True(
            result
                .ProviderMetadata!.Value.GetProperty("bedrock")
                .GetProperty("isJsonResponseFromTool")
                .GetBoolean()
        );
    }

    private static void AssertTexts(LanguageModelGenerateResult result, params string[] expected)
    {
        Assert.Equal(
            expected,
            result.Content.Select(content => Assert.IsType<GeneratedText>(content).Text).ToArray()
        );
    }

    [Fact]
    [UpstreamTest(
        UpstreamFile + "should include providerOptions in the request for generate calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_providerOptions_in_the_request_for_generate_calls()
    {
        var (_, body) = await Run(
            HaikuModelId,
            TextResponse,
            new LanguageModelCallOptions
            {
                Prompt = TestPrompt,
                ProviderOptions = Options("{\"bedrock\":{\"foo\":\"bar\"}}"),
            }
        );

        AssertMatches("{\"foo\":\"bar\"}", body);
    }

    [Fact]
    [UpstreamTest(
        UpstreamFile + "should pass requestMetadata in generate requests",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_requestMetadata_in_generate_requests()
    {
        var (_, body) = await Run(
            HaikuModelId,
            TextResponse,
            new LanguageModelCallOptions
            {
                Prompt = TestPrompt,
                ProviderOptions = Options(
                    "{\"amazonBedrock\":{\"requestMetadata\":{\"team\":\"search\",\"environment\":\"prod\"}}}"
                ),
            }
        );

        AssertMatches("{\"requestMetadata\":{\"team\":\"search\",\"environment\":\"prod\"}}", body);
        Assert.False(
            body.TryGetProperty("additionalModelRequestFields", out var fields)
                && fields.TryGetProperty("requestMetadata", out _)
        );
    }

    [Fact]
    [UpstreamTest(
        UpstreamFile + "should omit requestMetadata from generate requests when not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_omit_requestMetadata_from_generate_requests_when_not_provided()
    {
        var (_, body) = await Run(
            HaikuModelId,
            TextResponse,
            new LanguageModelCallOptions { Prompt = TestPrompt, ProviderOptions = Options("{}") }
        );

        Assert.False(body.TryGetProperty("requestMetadata", out _));
    }

    [Fact]
    [UpstreamTest(
        UpstreamFile + "should handle JSON response format with schema",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_JSON_response_format_with_schema()
    {
        var (result, body) = await Run(
            HaikuModelId,
            "{\"output\":{\"message\":{\"role\":\"assistant\",\"content\":[{\"toolUse\":{\"toolUseId\":\"json-tool-id\",\"name\":\"json\",\"input\":{\"recipe\":{\"name\":\"Lasagna\",\"ingredients\":[\"pasta\",\"cheese\"]}}}}]}},\"usage\":{\"inputTokens\":4,\"outputTokens\":34,\"totalTokens\":38},\"stopReason\":\"tool_use\"}",
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[] { new UserModelMessage("Generate a recipe") },
                JsonSchema = Json(
                    "{\"type\":\"object\",\"properties\":{\"recipe\":{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\"},\"ingredients\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}}},\"required\":[\"name\",\"ingredients\"]}},\"required\":[\"recipe\"]}"
                ),
            }
        );

        AssertTexts(
            result,
            "{\"recipe\":{\"name\":\"Lasagna\",\"ingredients\":[\"pasta\",\"cheese\"]}}"
        );
        AssertJsonFromTool(result);
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal("tool_use", result.RawFinishReason);

        var tools = body.GetProperty("toolConfig").GetProperty("tools");
        Assert.Equal(1, tools.GetArrayLength());
        Assert.Equal("json", tools[0].GetProperty("toolSpec").GetProperty("name").GetString());
        Assert.Equal(
            "Respond with a JSON object.",
            tools[0].GetProperty("toolSpec").GetProperty("description").GetString()
        );
        AssertEqual("{\"any\":{}}", body.GetProperty("toolConfig").GetProperty("toolChoice"));
    }

    [Fact]
    [UpstreamTest(
        UpstreamFile
            + "should omit toolConfig when conversation has tool calls but toolChoice is none",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_omit_toolConfig_when_conversation_has_tool_calls_but_toolChoice_is_none()
    {
        var (_, body) = await Run(
            HaikuModelId,
            TextResponse,
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[]
                {
                    new UserModelMessage("What is the weather in Toronto?"),
                    new AssistantModelMessage(
                        null,
                        new[]
                        {
                            new GeneratedToolCall(
                                "tool-call-1",
                                "weather",
                                "{\"city\":\"Toronto\"}"
                            ),
                        },
                        null
                    ),
                    new ToolModelMessage(
                        "tool-call-1",
                        "weather",
                        "The weather in Toronto is 20°C.",
                        false,
                        "text"
                    ),
                    new UserModelMessage("Now give me a summary."),
                },
                Tools = new[]
                {
                    new LanguageModelTool(
                        "weather",
                        null,
                        Json(
                            "{\"type\":\"object\",\"properties\":{\"city\":{\"type\":\"string\"}},\"required\":[\"city\"],\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}"
                        )
                    ),
                },
                ToolChoice = ToolChoice.None,
            }
        );

        Assert.False(body.TryGetProperty("toolConfig", out _));
    }

    [Fact]
    [UpstreamTest(
        UpstreamFile + "should include text content before JSON tool call in doGenerate",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_text_content_before_JSON_tool_call_in_doGenerate()
    {
        var (result, _) = await Run(
            HaikuModelId,
            JsonToolWithTextResponse,
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[] { new UserModelMessage("Generate JSON") },
                JsonSchema = Json(
                    "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"]}"
                ),
            }
        );

        AssertTexts(result, "Let me generate that JSON for you.", "{\"value\":\"test data\"}");
        AssertJsonFromTool(result);
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal("tool_use", result.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        UpstreamFile
            + "should preserve text response before JSON output (answering question then returning structured data)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_text_response_before_JSON_output_answering_question_then_returning_structured_data()
    {
        var (result, _) = await Run(
            HaikuModelId,
            JsonToolWithAnswerResponse,
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[]
                {
                    new UserModelMessage("What's 2+2? Also the name to use is John Doe"),
                },
                JsonSchema = Json(
                    "{\"type\":\"object\",\"properties\":{\"firstName\":{\"type\":\"string\"},\"lastName\":{\"type\":\"string\"}},\"required\":[\"firstName\",\"lastName\"],\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}"
                ),
            }
        );

        AssertTexts(result, "2 + 2 equals 4.", "{\"firstName\":\"John\",\"lastName\":\"Doe\"}");
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal("tool_use", result.RawFinishReason);
        AssertJsonFromTool(result);
    }

    [Fact]
    [UpstreamTest(
        UpstreamFile + "should include multiple text blocks before JSON tool call in doGenerate",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_multiple_text_blocks_before_JSON_tool_call_in_doGenerate()
    {
        var (result, _) = await Run(
            HaikuModelId,
            JsonToolMultipleTextResponse,
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[] { new UserModelMessage("Generate data") },
                JsonSchema = Json(
                    "{\"type\":\"object\",\"properties\":{\"result\":{\"type\":\"number\"}},\"required\":[\"result\"]}"
                ),
            }
        );

        AssertTexts(
            result,
            "First text block.",
            "Second text block.",
            "Third text block before JSON.",
            "{\"result\":42}"
        );
        AssertJsonFromTool(result);
    }

    [Fact]
    [UpstreamTest(
        UpstreamFile + "should handle regular tool call before JSON tool call in doGenerate",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_regular_tool_call_before_JSON_tool_call_in_doGenerate()
    {
        var (result, _) = await Run(
            HaikuModelId,
            JsonWithToolResponse,
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[] { new UserModelMessage("Test") },
                Tools = new[]
                {
                    new LanguageModelTool(
                        "get-weather",
                        null,
                        Json(
                            "{\"type\":\"object\",\"properties\":{\"location\":{\"type\":\"string\"}},\"required\":[\"location\"]}"
                        )
                    ),
                },
                JsonSchema = Json(
                    "{\"type\":\"object\",\"properties\":{\"result\":{\"type\":\"string\"}},\"required\":[\"result\"]}"
                ),
            }
        );

        Assert.Equal(4, result.Content.Count);
        Assert.Equal(
            "Let me call a tool first.",
            Assert.IsType<GeneratedText>(result.Content[0]).Text
        );
        var call = Assert.IsType<GeneratedToolCall>(result.Content[1]);
        Assert.Equal("tool-1", call.ToolCallId);
        Assert.Equal("get-weather", call.ToolName);
        Assert.Equal("{\"location\":\"SF\"}", call.ArgumentsJson);
        Assert.Equal("Now the JSON.", Assert.IsType<GeneratedText>(result.Content[2]).Text);
        Assert.Equal("{\"result\":\"data\"}", Assert.IsType<GeneratedText>(result.Content[3]).Text);
        AssertJsonFromTool(result);
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal("tool_use", result.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        UpstreamFile
            + "should handle multiple regular tool calls before JSON tool call in doGenerate",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_multiple_regular_tool_calls_before_JSON_tool_call_in_doGenerate()
    {
        var (result, _) = await Run(
            HaikuModelId,
            JsonWithToolsResponse,
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[] { new UserModelMessage("Test") },
                Tools = new[]
                {
                    new LanguageModelTool(
                        "tool-a",
                        null,
                        Json(
                            "{\"type\":\"object\",\"properties\":{\"param\":{\"type\":\"string\"}}}"
                        )
                    ),
                    new LanguageModelTool(
                        "tool-b",
                        null,
                        Json(
                            "{\"type\":\"object\",\"properties\":{\"param\":{\"type\":\"string\"}}}"
                        )
                    ),
                },
                JsonSchema = Json(
                    "{\"type\":\"object\",\"properties\":{\"final\":{\"type\":\"string\"}},\"required\":[\"final\"]}"
                ),
            }
        );

        Assert.Equal(5, result.Content.Count);
        Assert.Equal(
            "Calling multiple tools.",
            Assert.IsType<GeneratedText>(result.Content[0]).Text
        );
        var first = Assert.IsType<GeneratedToolCall>(result.Content[1]);
        Assert.Equal(
            ("tool-1", "tool-a", "{\"param\":\"a\"}"),
            (first.ToolCallId, first.ToolName, first.ArgumentsJson)
        );
        var second = Assert.IsType<GeneratedToolCall>(result.Content[2]);
        Assert.Equal(
            ("tool-2", "tool-b", "{\"param\":\"b\"}"),
            (second.ToolCallId, second.ToolName, second.ArgumentsJson)
        );
        Assert.Equal(
            "Finally the JSON response.",
            Assert.IsType<GeneratedText>(result.Content[3]).Text
        );
        Assert.Equal(
            "{\"final\":\"result\"}",
            Assert.IsType<GeneratedText>(result.Content[4]).Text
        );
        AssertJsonFromTool(result);
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal("tool_use", result.RawFinishReason);
    }
}
