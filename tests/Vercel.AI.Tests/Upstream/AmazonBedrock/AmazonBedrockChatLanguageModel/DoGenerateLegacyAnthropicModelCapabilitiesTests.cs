// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel;

public sealed class DoGenerateLegacyAnthropicModelCapabilitiesTests
{
    private const string Prefix =
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::doGenerate > legacy Anthropic model capabilities::";

    [Fact]
    [UpstreamTest(
        Prefix + "should use budget-based reasoning for a platform-prefixed Claude 3.5 model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_budget_based_reasoning_for_a_platform_prefixed_Claude_3_5_model()
    {
        var (_, body) = await DoGenerateTests.Run(
            DoGenerateTests.AnthropicModelId,
            DoGenerateTests.TextResponse,
            new LanguageModelCallOptions { Prompt = DoGenerateTests.TestPrompt, Reasoning = "high" }
        );

        var fields = body.GetProperty("additionalModelRequestFields");
        DoGenerateTests.AssertEqual(
            "{\"type\":\"enabled\",\"budget_tokens\":" + (int)Math.Round(4096 * 0.6) + "}",
            fields.GetProperty("thinking")
        );
        Assert.False(fields.TryGetProperty("output_config", out _));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use the JSON tool fallback for a platform-prefixed Claude 3.7 model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_the_JSON_tool_fallback_for_a_platform_prefixed_Claude_3_7_model()
    {
        var (_, body) = await DoGenerateTests.Run(
            "us.anthropic.claude-3-7-sonnet-20250219-v1:0",
            DoGenerateTests.TextResponse,
            new LanguageModelCallOptions
            {
                Prompt = DoGenerateTests.TestPrompt,
                JsonSchema = DoGenerateTests.Json(
                    "{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\"}},\"required\":[\"name\"],\"additionalProperties\":false}"
                ),
            }
        );

        var tools = body.GetProperty("toolConfig").GetProperty("tools");
        Assert.Equal(1, tools.GetArrayLength());
        Assert.Equal("json", tools[0].GetProperty("toolSpec").GetProperty("name").GetString());
        Assert.False(
            body.TryGetProperty("additionalModelRequestFields", out var fields)
                && fields.TryGetProperty("output_config", out _)
        );
    }
}
