// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doStream &gt; client tool search tool</c>.</summary>
public sealed class DoStreamClientToolSearchToolTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream > client tool search tool::";

    private static Task<StreamRun> Run(string fixture) =>
        OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.FixtureSse(fixture),
            "gpt-5.4",
            OpenAIResponsesStreamSupport.Options(
                OpenAIResponsesStreamSupport.ClientToolSearchTools()
            )
        );

    [Fact]
    [UpstreamTest(
        Id + "should stream client tool search call as non-provider-executed tool parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_client_tool_search_call_as_non_provider_executed_tool_parts()
    {
        var run = await Run("openai-client-tool-search.1");

        Assert.Equal(
            FinishReason.ToolCalls,
            Assert.Single(run.Parts.OfType<FinishStreamPart>()).FinishReason
        );

        var clientToolSearchParts = run
            .Parts.Where(part =>
                part
                    is ToolInputStartStreamPart { ToolName: "toolSearch" }
                        or ToolInputEndStreamPart
                        or ToolCallStreamPart { ToolName: "toolSearch" }
            )
            .ToList();

        OpenAIResponsesSupport.AssertStreamSnapshot(
            clientToolSearchParts,
            "openai-responses-do-stream.client-tool-search",
            mapActual: OpenAIResponsesStreamSupport.ParseToolCallInput
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should not include providerExecuted flag for client tool search stream parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_include_providerExecuted_flag_for_client_tool_search_stream_parts()
    {
        var run = await Run("openai-client-tool-search.1");

        var toolInputStart = run
            .Parts.OfType<ToolInputStartStreamPart>()
            .First(part => part.ToolName == "toolSearch");
        var toolCall = run
            .Parts.OfType<ToolCallStreamPart>()
            .First(part => part.ToolName == "toolSearch");

        Assert.Null(toolInputStart.ProviderExecuted);
        Assert.False(toolCall.ProviderExecuted);
    }

    [Fact]
    [UpstreamTest(
        Id + "should use final call_id from done chunk (not provisional from added chunk)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_final_call_id_from_done_chunk_not_provisional_from_added_chunk()
    {
        var run = await Run("openai-client-tool-search.1");

        var toolCall = run
            .Parts.OfType<ToolCallStreamPart>()
            .First(part => part.ToolName == "toolSearch");
        var parsedInput = JsonNode.Parse(toolCall.ArgumentsJson)!;

        Assert.Equal("call_RWTIIVfxsJW9fecsg6fy23Dy", toolCall.ToolCallId);
        Assert.Equal("call_RWTIIVfxsJW9fecsg6fy23Dy", parsedInput["call_id"]!.GetValue<string>());
        Assert.Equal(parsedInput["call_id"]!.GetValue<string>(), toolCall.ToolCallId);
    }

    [Fact]
    [UpstreamTest(
        Id + "should stream step 2 function call after client tool search output",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_step_2_function_call_after_client_tool_search_output()
    {
        var run = await Run("openai-client-tool-search.2");

        var functionCallPart = run
            .Parts.OfType<ToolCallStreamPart>()
            .First(part => part.ToolName == "get_weather");

        Assert.Equal("call_Q7pq6EfVGRnauPLWSSYBGJ1l", functionCallPart.ToolCallId);
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse("""{"location":"San Francisco, CA","unit":"fahrenheit"}"""),
                JsonNode.Parse(functionCallPart.ArgumentsJson)
            )
        );
    }
}
