// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.OpenAIResponsesLanguageModelTests.OpenAIResponsesGenerateSupport;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doGenerate &gt; file search tool &gt; with results include</c>.</summary>
public sealed class DoGenerateFileSearchToolWithResultsIncludeTests
{
    private const string Id = DoGenerate + " > file search tool > with results include::";

    private static Task<(LanguageModelGenerateResult Result, OpenAICapture Capture)> Run() =>
        RunFixture(
            "gpt-5-nano",
            "openai-file-search-tool.2",
            [
                ProviderTool(
                    "openai.file_search",
                    "fileSearch",
                    """{"vectorStoreIds":["vs_68caad8bd5d88191ab766cf043d89a18"],"maxNumResults":5,"filters":{"key":"author","type":"eq","value":"Jane Smith"},"ranking":{"ranker":"auto","scoreThreshold":0.5}}"""
                ),
            ],
            """{"include":["file_search_call.results"]}"""
        );

    [Fact]
    [UpstreamTest(Id + "should send request body with tool", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_request_body_with_tool()
    {
        var (_, capture) = await Run();

        AssertRequestBody(
            capture,
            "{\"include\":[\"file_search_call.results\"],\"input\":"
                + HelloInput
                + ",\"model\":\"gpt-5-nano\",\"tools\":[{\"filters\":{\"key\":\"author\",\"type\":\"eq\",\"value\":\"Jane Smith\"},\"max_num_results\":5,\"ranking_options\":{\"ranker\":\"auto\",\"score_threshold\":0.5},\"type\":\"file_search\",\"vector_store_ids\":[\"vs_68caad8bd5d88191ab766cf043d89a18\"]}]}"
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should include file search tool call and result in content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_file_search_tool_call_and_result_in_content()
    {
        var (result, _) = await Run();

        OpenAIResponsesSupport.AssertContentSnapshot(
            result.Content,
            "openai-file-search-tool.2",
            includeCitations: true
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should keep retrieved results separate from inline file citations",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_keep_retrieved_results_separate_from_inline_file_citations()
    {
        var (result, _) = await Run();

        var toolResult = Assert.Single(result.Content.OfType<GeneratedToolResult>(), part =>
            part.ToolName == "fileSearch"
        );
        var textPart = Assert.IsType<OpenAIText>(
            Assert.Single(result.Content.OfType<GeneratedText>())
        );
        var annotations = textPart
            .ProviderMetadata.GetProperty("openai")
            .GetProperty("annotations");

        var searchResults = JsonNode.Parse(toolResult.ResultJson)!["results"]!.AsArray();
        var searchResult = Assert.Single(searchResults)!;
        Assert.Equal("file-Ebzhf8H4DPGPr9pUhr7n7v", searchResult["fileId"]!.GetValue<string>());
        Assert.Equal("ai.pdf", searchResult["filename"]!.GetValue<string>());
        Assert.Equal(0.9311, searchResult["score"]!.GetValue<double>());

        var citation = Assert.Single(textPart.Citations!);
        Assert.Equal("ai.pdf", Assert.IsType<GeneratedDocumentSource>(citation.Source).Filename);

        var source = Assert.IsType<GeneratedDocumentSource>(
            Assert.Single(result.Content, part =>
                part is GeneratedSource || part is GeneratedDocumentSource
            )
        );
        Assert.Equal("ai.pdf", source.Filename);
        JsonAssert.Equal(
            source.ProviderMetadata!.Value,
            "{\"openai\":{\"type\":\"file_search\",\"fileId\":\"file-Ebzhf8H4DPGPr9pUhr7n7v\"}}"
        );

        var annotation = Assert.Single(annotations.EnumerateArray());
        Assert.Equal("file_citation", annotation.GetProperty("type").GetString());
        Assert.Equal("file-Ebzhf8H4DPGPr9pUhr7n7v", annotation.GetProperty("file_id").GetString());
        Assert.Equal("ai.pdf", annotation.GetProperty("filename").GetString());
    }
}
