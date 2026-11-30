// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.OpenAIResponsesLanguageModelTests.OpenAIResponsesGenerateSupport;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doGenerate &gt; tool search tool</c>.</summary>
public sealed class DoGenerateToolSearchToolTests
{
    // HOSTED_TOOL_SEARCH_TOOLS of the upstream test file.
    private static readonly IReadOnlyList<LanguageModelTool> HostedToolSearchTools =
    [
        ProviderTool("openai.tool_search", "toolSearch", "{}"),
        GetWeatherTool,
        SearchFilesTool,
        DeferredFunctionTool(
            "send_email",
            "Send an email to a recipient",
            """{"type":"object","properties":{"to":{"type":"string"},"subject":{"type":"string"},"body":{"type":"string"}},"required":["to","subject","body"],"additionalProperties":false}"""
        ),
    ];

    [Fact]
    [UpstreamTest(
        DoGenerate
            + " > tool search tool::should map hosted tool search call and output to provider-executed tool parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_hosted_tool_search_call_and_output_to_provider_executed_tool_parts()
    {
        var (result, _) = await RunFixture(
            "gpt-5-nano",
            "openai-tool-search.1",
            HostedToolSearchTools
        );

        var parts = result
            .Content.Where(part =>
                part is GeneratedToolCall { ToolName: "toolSearch" }
                || part is GeneratedToolResult { ToolName: "toolSearch" }
            )
            .ToList();

        Assert.Equal(2, parts.Count);
        var call = Assert.IsType<GeneratedToolCall>(parts[0]);
        JsonAssert.Equal(
            JsonNode.Parse(call.ArgumentsJson),
            """{"arguments":{"paths":["get_weather"]},"call_id":null}"""
        );
        Assert.True(call.ProviderExecuted);
        JsonAssert.Equal(
            call.ProviderMetadata!.Value,
            """{"openai":{"itemId":"tsc_04bd69550b37ba260069aa689605cc8190bd2d9bf1199fa630"}}"""
        );
        Assert.Equal("tsc_04bd69550b37ba260069aa689605cc8190bd2d9bf1199fa630", call.ToolCallId);

        var output = Assert.IsType<GeneratedToolResult>(parts[1]);
        JsonAssert.Equal(
            output.ProviderMetadata!.Value,
            """{"openai":{"itemId":"tso_04bd69550b37ba260069aa68965b508190949d19c05f1b6df9"}}"""
        );
        JsonAssert.Equal(
            JsonNode.Parse(output.ResultJson),
            """
            {
              "tools": [
                {
                  "defer_loading": true,
                  "description": "Get the current weather at a specific location",
                  "name": "get_weather",
                  "parameters": {
                    "additionalProperties": false,
                    "properties": {
                      "location": { "description": "The city and state, e.g. San Francisco, CA", "type": "string" },
                      "unit": { "description": "Temperature unit", "enum": ["celsius", "fahrenheit"], "type": "string" }
                    },
                    "required": ["location", "unit"],
                    "type": "object"
                  },
                  "strict": true,
                  "type": "function"
                }
              ]
            }
            """
        );
        Assert.Equal("tsc_04bd69550b37ba260069aa689605cc8190bd2d9bf1199fa630", output.ToolCallId);
    }
}
