// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel;

/// <summary>The upstream <c>it.each</c> sits outside any <c>describe</c>.</summary>
public sealed class JsonInstructionsForFutureClaudeModelsTests
{
    [Theory]
    [InlineData("us.anthropic.claude-opus-6-v1:0", false)]
    [InlineData("us.anthropic.claude-opus-6-v1:0", true)]
    [InlineData("us.anthropic.claude-opus-4-9-v1:0", false)]
    [InlineData("us.anthropic.claude-opus-4-9-v1:0", true)]
    [UpstreamTest(
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::should use JSON instructions for future Claude model %s at %s (with tools: %s)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_JSON_instructions_for_future_Claude_model(
        string modelId,
        bool withTools
    )
    {
        var (result, body) = await DoGenerateTests.Run(
            modelId,
            "{\"output\":{\"message\":{\"role\":\"assistant\",\"content\":[{\"text\":\"{\\\"name\\\":\\\"Test\\\"}\"}]}},\"usage\":{\"inputTokens\":4,\"outputTokens\":10,\"totalTokens\":14},\"stopReason\":\"end_turn\"}",
            new LanguageModelCallOptions
            {
                Prompt = DoGenerateTests.TestPrompt,
                JsonSchema = DoGenerateTests.Json(
                    "{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\"}}}"
                ),
                Tools = withTools
                    ?
                    [
                        new LanguageModelTool(
                            "lookup",
                            null,
                            DoGenerateTests.Json(
                                "{\"type\":\"object\",\"properties\":{},\"additionalProperties\":false}"
                            ),
                            strict: true
                        ),
                    ]
                    : null,
            }
        );

        Assert.False(
            body.TryGetProperty("additionalModelRequestFields", out var fields)
                && fields.TryGetProperty("output_config", out var config)
                && config.TryGetProperty("format", out _)
        );
        Assert.Contains(body.GetProperty("system").EnumerateArray(), entry =>
            entry.TryGetProperty("text", out var text)
            && text.GetString()!.Contains("You MUST answer with only a JSON object")
        );
        if (withTools)
        {
            var tools = body.GetProperty("toolConfig").GetProperty("tools");
            Assert.Equal(1, tools.GetArrayLength());
            Assert.Equal(
                "lookup",
                tools[0].GetProperty("toolSpec").GetProperty("name").GetString()
            );
            Assert.False(tools[0].GetProperty("toolSpec").TryGetProperty("strict", out _));
        }
        else
        {
            Assert.False(body.TryGetProperty("toolConfig", out _));
        }

        var text = Assert.IsType<GeneratedText>(Assert.Single(result.Content));
        Assert.Equal("{\"name\":\"Test\"}", text.Text);
    }
}
