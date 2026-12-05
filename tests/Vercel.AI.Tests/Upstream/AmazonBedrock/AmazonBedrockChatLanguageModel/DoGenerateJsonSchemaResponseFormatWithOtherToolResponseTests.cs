// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel;

public sealed class DoGenerateJsonSchemaResponseFormatWithOtherToolResponseTests
{
    [Fact]
    [UpstreamTest(
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::doGenerate > json schema response format with other tool response::should return the regular tool call",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_the_regular_tool_call()
    {
        var (result, _) = await DoGenerateTests.Run(
            DoGenerateTests.HaikuModelId,
            "{\"output\":{\"message\":{\"role\":\"assistant\",\"content\":[{\"toolUse\":{\"toolUseId\":\"toolu_01PQjhxo3eirCdKNvCJrKc8f\",\"name\":\"get-weather\",\"input\":{\"location\":\"San Francisco\"}}}]}},\"usage\":{\"inputTokens\":843,\"outputTokens\":28,\"totalTokens\":871},\"stopReason\":\"tool_use\"}",
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[] { new UserModelMessage("Test") },
                Tools = new[]
                {
                    new LanguageModelTool(
                        "get-weather",
                        "Get the weather in a location",
                        DoGenerateTests.Json(
                            "{\"type\":\"object\",\"properties\":{\"location\":{\"type\":\"string\"}},\"required\":[\"location\"],\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}"
                        )
                    ),
                },
                JsonSchema = DoGenerateTests.Json(
                    "{\"type\":\"object\",\"properties\":{\"weather\":{\"type\":\"string\"},\"temperature\":{\"type\":\"number\"}},\"required\":[\"weather\",\"temperature\"],\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}"
                ),
            }
        );

        var call = Assert.IsType<GeneratedToolCall>(Assert.Single(result.Content));
        Assert.Equal("toolu_01PQjhxo3eirCdKNvCJrKc8f", call.ToolCallId);
        Assert.Equal("get-weather", call.ToolName);
        Assert.Equal("{\"location\":\"San Francisco\"}", call.ArgumentsJson);
    }
}
