// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doStream &gt; tool search tool</c>.</summary>
public sealed class DoStreamToolSearchToolTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream > tool search tool::";

    [Fact]
    [UpstreamTest(
        Id + "should stream hosted tool search call and output as provider-executed tool parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_hosted_tool_search_call_and_output_as_provider_executed_tool_parts()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.FixtureSse("openai-tool-search.1"),
            "gpt-5-nano",
            OpenAIResponsesStreamSupport.Options(
                OpenAIResponsesStreamSupport.HostedToolSearchTools()
            )
        );

        var hostedToolSearchParts = run
            .Parts.Where(part =>
                part
                    is ToolCallStreamPart { ToolName: "toolSearch" }
                        or ToolResultStreamPart { ToolName: "toolSearch" }
            )
            .ToList();

        OpenAIResponsesSupport.AssertStreamSnapshot(
            hostedToolSearchParts,
            "openai-responses-do-stream.tool-search-hosted",
            mapActual: OpenAIResponsesStreamSupport.ParseToolCallInput
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should use the final tool search call_id when the streamed provisional id changes",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_the_final_tool_search_call_id_when_the_streamed_provisional_id_changes()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("tool-search-id"),
            "gpt-5.4",
            OpenAIResponsesStreamSupport.Options(
                new[]
                {
                    OpenAIResponsesStreamSupport.ProviderTool(
                        "openai.tool_search",
                        "toolSearch",
                        """{"execution":"client","description":"Search for tools","parameters":{"type":"object","properties":{"goal":{"type":"string"}},"required":["goal"],"additionalProperties":false}}"""
                    ),
                    OpenAIResponsesStreamSupport.DeferredFunction(
                        "get_weather",
                        "Get the current weather at a specific location",
                        """{"type":"object","properties":{"location":{"type":"string"}},"required":["location"],"additionalProperties":false}"""
                    ),
                }
            )
        );

        var toolSearchParts = run
            .Parts.Where(part =>
                part
                    is ToolInputStartStreamPart { ToolName: "toolSearch" }
                        or ToolInputEndStreamPart { Id: "call_final" }
                        or ToolCallStreamPart { ToolName: "toolSearch" }
                        or ToolResultStreamPart { ToolName: "toolSearch" }
            )
            .ToList();

        OpenAIResponsesSupport.AssertStreamSnapshot(
            toolSearchParts,
            "openai-responses-do-stream.tool-search-id",
            mapActual: OpenAIResponsesStreamSupport.ParseToolCallInput
        );
    }
}
