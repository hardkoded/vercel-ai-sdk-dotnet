// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.OpenAIResponsesLanguageModelTests.OpenAIResponsesGenerateSupport;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doGenerate &gt; web search status with action: %s</c>.</summary>
public sealed class DoGenerateWebSearchStatusWithActionTests
{
    [Theory]
    [InlineData(true, "failed")]
    [InlineData(true, "incomplete")]
    [InlineData(false, "failed")]
    [InlineData(false, "incomplete")]
    [UpstreamTest(
        DoGenerate
            + " > web search status with action: %s::should mark %s web searches as tool errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_mark_web_searches_as_tool_errors(bool withAction, string status)
    {
        var call = new JsonObject
        {
            ["type"] = "web_search_call",
            ["id"] = "ws_test",
            ["status"] = status,
        };
        if (withAction)
        {
            call["action"] = new JsonObject { ["type"] = "search", ["query"] = "AI SDK" };
        }

        var body = new JsonObject
        {
            ["id"] = "resp_test",
            ["created_at"] = 1,
            ["model"] = "gpt-4.1",
            ["output"] = new JsonArray(call),
            ["usage"] = new JsonObject { ["input_tokens"] = 1, ["output_tokens"] = 1 },
        };

        var (result, _) = await Run(
            "gpt-4.1",
            body.ToJsonString(),
            [ProviderTool("openai.web_search", "search", "{}")]
        );

        Assert.Equal(2, result.Content.Count);
        var toolCall = Assert.IsType<GeneratedToolCall>(result.Content[0]);
        Assert.Equal("ws_test", toolCall.ToolCallId);
        Assert.Equal("search", toolCall.ToolName);
        Assert.Equal("{}", toolCall.ArgumentsJson);
        Assert.True(toolCall.ProviderExecuted);
        Assert.Null(toolCall.ProviderMetadata);
        var toolResult = Assert.IsType<GeneratedToolResult>(result.Content[1]);
        Assert.Equal("ws_test", toolResult.ToolCallId);
        Assert.Equal("search", toolResult.ToolName);
        Assert.True(toolResult.IsError);
        Assert.Null(toolResult.ProviderMetadata);
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(toolResult.ResultJson),
                new JsonObject { ["status"] = status }
            ),
            toolResult.ResultJson
        );
    }
}
