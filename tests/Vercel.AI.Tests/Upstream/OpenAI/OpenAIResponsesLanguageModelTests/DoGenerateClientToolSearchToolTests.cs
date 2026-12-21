// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.OpenAIResponsesLanguageModelTests.OpenAIResponsesGenerateSupport;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doGenerate &gt; client tool search tool</c>.</summary>
public sealed class DoGenerateClientToolSearchToolTests
{
    private const string Id = DoGenerate + " > client tool search tool::";

    // CLIENT_TOOL_SEARCH_TOOLS of the upstream test file.
    private static readonly IReadOnlyList<LanguageModelTool> ClientToolSearchTools =
    [
        ProviderTool(
            "openai.tool_search",
            "toolSearch",
            """
            {
              "execution": "client",
              "description": "Search for available tools based on what the user needs.",
              "parameters": {
                "type": "object",
                "properties": { "goal": { "type": "string", "description": "What the user is trying to accomplish" } },
                "required": ["goal"],
                "additionalProperties": false
              }
            }
            """
        ),
        GetWeatherTool,
        SearchFilesTool,
    ];

    private static async Task<GeneratedToolCall> ToolSearchCall()
    {
        var (result, _) = await RunFixture(
            "gpt-5.4",
            "openai-client-tool-search.1",
            ClientToolSearchTools,
            """{"store":false}"""
        );
        return Assert.IsType<GeneratedToolCall>(
            Assert.Single(result.Content, part =>
                part is GeneratedToolCall { ToolName: "toolSearch" }
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should map client tool search call to non-provider-executed tool parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_client_tool_search_call_to_non_provider_executed_tool_parts()
    {
        var (result, _) = await RunFixture(
            "gpt-5.4",
            "openai-client-tool-search.1",
            ClientToolSearchTools,
            """{"store":false}"""
        );
        Assert.Equal(FinishReason.ToolCalls, result.FinishReason);
        var call = Assert.IsType<GeneratedToolCall>(
            Assert.Single(result.Content, part =>
                part is GeneratedToolCall { ToolName: "toolSearch" }
            )
        );

        JsonAssert.Equal(
            JsonNode.Parse(call.ArgumentsJson),
            """{"arguments":{"goal":"Find a tool to get current weather for San Francisco"},"call_id":"call_AEvXZ1rvYpxHh8QZb7wGlTGH"}"""
        );
        JsonAssert.Equal(
            call.ProviderMetadata!.Value,
            """{"openai":{"itemId":"tsc_01166e06cf473fc80169ab66ea404881968795bb327c429d35"}}"""
        );
        Assert.Equal("call_AEvXZ1rvYpxHh8QZb7wGlTGH", call.ToolCallId);
        Assert.Equal("toolSearch", call.ToolName);
        Assert.False(call.ProviderExecuted);
    }

    [Fact]
    [UpstreamTest(
        Id + "should not include providerExecuted flag for client tool search call",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_include_providerExecuted_flag_for_client_tool_search_call()
    {
        var call = await ToolSearchCall();

        Assert.False(call.ProviderExecuted);
    }

    [Fact]
    [UpstreamTest(
        Id + "should use call_id as toolCallId for client tool search (not item id)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_call_id_as_toolCallId_for_client_tool_search_not_item_id()
    {
        var call = await ToolSearchCall();

        Assert.Equal("call_AEvXZ1rvYpxHh8QZb7wGlTGH", call.ToolCallId);
        Assert.Equal(
            "call_AEvXZ1rvYpxHh8QZb7wGlTGH",
            JsonNode.Parse(call.ArgumentsJson)!["call_id"]!.GetValue<string>()
        );
    }
}
