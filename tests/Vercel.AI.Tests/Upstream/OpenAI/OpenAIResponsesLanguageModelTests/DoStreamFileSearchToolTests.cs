// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doStream &gt; file search tool</c>.</summary>
public sealed class DoStreamFileSearchToolTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream > file search tool::";

    [Fact]
    [UpstreamTest(
        Id + "should stream file search results without results include",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_file_search_results_without_results_include()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.FixtureSse("openai-file-search-tool.1"),
            "gpt-5-nano",
            OpenAIResponsesStreamSupport.Options(
                tools: new[]
                {
                    OpenAIResponsesStreamSupport.ProviderTool(
                        "openai.file_search",
                        "fileSearch",
                        """{"vectorStoreIds":["vs_68caad8bd5d88191ab766cf043d89a18"]}"""
                    ),
                }
            )
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.file-search-1",
            OpenAIResponsesStreamSupport.SequentialIds(),
            includeCitations: true
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should stream file search results with results include",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_file_search_results_with_results_include()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.FixtureSse("openai-file-search-tool.2"),
            "gpt-5-nano",
            OpenAIResponsesStreamSupport.Options(
                tools: new[]
                {
                    OpenAIResponsesStreamSupport.ProviderTool(
                        "openai.file_search",
                        "fileSearch",
                        """{"vectorStoreIds":["vs_68caad8bd5d88191ab766cf043d89a18"]}"""
                    ),
                },
                openai: """{"include":["file_search_call.results"]}"""
            )
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.file-search-2",
            OpenAIResponsesStreamSupport.SequentialIds(),
            includeCitations: true
        );
    }
}
