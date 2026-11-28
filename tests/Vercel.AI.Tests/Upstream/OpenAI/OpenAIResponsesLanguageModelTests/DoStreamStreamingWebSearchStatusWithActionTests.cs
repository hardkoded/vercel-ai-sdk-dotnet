// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doStream &gt; streaming web search status with action: %s</c>.</summary>
public sealed class DoStreamStreamingWebSearchStatusWithActionTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream > streaming web search status with action: %s::";

    [Theory]
    [InlineData(true, "failed")]
    [InlineData(true, "incomplete")]
    [InlineData(true, "searching")]
    [InlineData(false, "failed")]
    [InlineData(false, "incomplete")]
    [InlineData(false, "searching")]
    [UpstreamTest(
        Id + "should mark %s web searches as tool errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_mark_web_searches_as_tool_errors(bool withAction, string status)
    {
        var item = new JsonObject
        {
            ["type"] = "web_search_call",
            ["id"] = "ws_test",
            ["status"] = status,
        };
        if (withAction)
        {
            item["action"] = new JsonObject { ["type"] = "search", ["query"] = "AI SDK" };
        }

        JsonObject Response() =>
            new()
            {
                ["id"] = "resp_test",
                ["created_at"] = 1,
                ["model"] = "gpt-4.1",
                ["usage"] = new JsonObject { ["input_tokens"] = 1, ["output_tokens"] = 1 },
            };
        JsonNode InProgress()
        {
            var added = (JsonObject)item.DeepClone();
            added["status"] = "in_progress";
            return added;
        }

        var events = new JsonNode[]
        {
            new JsonObject { ["type"] = "response.created", ["response"] = Response() },
            new JsonObject
            {
                ["type"] = "response.output_item.added",
                ["output_index"] = 0,
                ["item"] = InProgress(),
            },
            new JsonObject
            {
                ["type"] = "response.output_item.done",
                ["output_index"] = 0,
                ["item"] = item.DeepClone(),
            },
            new JsonObject { ["type"] = "response.completed", ["response"] = Response() },
        };

        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.Sse(events),
            "gpt-4.1",
            OpenAIResponsesStreamSupport.Options(
                new[] { OpenAIResponsesStreamSupport.ProviderTool("openai.web_search", "search") }
            )
        );

        OpenAIResponsesSupport.AssertStreamJson(
            run.Parts.OfType<ToolCallStreamPart>().Cast<LanguageModelStreamPart>().ToList(),
            """[{"type":"tool-call","toolCallId":"ws_test","toolName":"search","input":"{}","providerExecuted":true}]"""
        );
        OpenAIResponsesSupport.AssertStreamJson(
            run.Parts.OfType<ToolResultStreamPart>().Cast<LanguageModelStreamPart>().ToList(),
            $$$"""[{"type":"tool-result","toolCallId":"ws_test","toolName":"search","isError":true,"result":{"status":"{{{status}}}"}}]"""
        );
        Assert.Empty(run.Parts.OfType<ErrorStreamPart>());
    }
}
