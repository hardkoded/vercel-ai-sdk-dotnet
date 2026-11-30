// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.OpenAIResponsesLanguageModelTests.OpenAIResponsesGenerateSupport;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doGenerate &gt; file search tool &gt; without results include</c>.</summary>
public sealed class DoGenerateFileSearchToolWithoutResultsIncludeTests
{
    private const string Id = DoGenerate + " > file search tool > without results include::";

    private static Task<(LanguageModelGenerateResult Result, OpenAICapture Capture)> Run() =>
        RunFixture(
            "gpt-5-nano",
            "openai-file-search-tool.1",
            [
                ProviderTool(
                    "openai.file_search",
                    "fileSearch",
                    """{"vectorStoreIds":["vs_68caad8bd5d88191ab766cf043d89a18"],"maxNumResults":5,"filters":{"key":"author","type":"eq","value":"Jane Smith"},"ranking":{"ranker":"auto","scoreThreshold":0.5}}"""
                ),
            ]
        );

    [Fact]
    [UpstreamTest(Id + "should send request body with tool", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_request_body_with_tool()
    {
        var (_, capture) = await Run();

        AssertRequestBody(
            capture,
            "{\"input\":"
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
            "openai-file-search-tool.1",
            includeCitations: true
        );
    }
}
