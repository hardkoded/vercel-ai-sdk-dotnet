// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using Vercel.AI.TogetherAI;
using static Vercel.AI.Tests.TogetherAITestSupport;

namespace Vercel.AI.Tests.TogetherAIRerankingModelTests;

/// <summary>Port of <c>togetherai-reranking-model.test.ts</c> &gt; <c>doRerank</c> &gt; <c>text documents</c>.</summary>
public sealed class DoRerankTextDocumentsTests
{
    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/reranking/togetherai-reranking-model.test.ts::doRerank > text documents::should send request with text documents",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rerank_sends_documents_query_and_top_n()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "{\"results\":[]}" };
        var model = (TogetherAIRerankingModel)
            TogetherAIProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .RerankingModel("rerank-model");
        await model.DoRerankAsync("query", new[] { "a", "b" }, 2, CancellationToken.None);
        var body = JsonNode.Parse(capture.Requests[0].Body)!;
        Assert.Equal("rerank-model", body["model"]!.GetValue<string>());
        Assert.Equal("query", body["query"]!.GetValue<string>());
        Assert.Equal("a", body["documents"]![0]!.GetValue<string>());
        Assert.Equal(2, body["top_n"]!.GetValue<int>());
        Assert.False(body["return_documents"]!.GetValue<bool>());
        Assert.Equal(
            "https://api.together.xyz/v1/rerank",
            capture.Requests[0].Uri!.GetLeftPart(UriPartial.Path)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/reranking/togetherai-reranking-model.test.ts::doRerank > text documents::should send request with the correct headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rerank_sends_headers()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "{\"results\":[]}" };
        var model = (TogetherAIRerankingModel)
            TogetherAIProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .RerankingModel("rerank-model");
        var requestHeaders = new Dictionary<string, string> { ["X-Custom"] = "yes" };
        await model.DoRerankAsync(
            new RerankModelCall(
                new RerankModelDocuments("text", new object?[] { "a" }),
                "query",
                1,
                null,
                requestHeaders,
                CancellationToken.None
            ),
            CancellationToken.None
        );
        Assert.Equal("Bearer secret", capture.Requests[0].Headers["Authorization"]);
        Assert.Equal("yes", capture.Requests[0].Headers["X-Custom"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/reranking/togetherai-reranking-model.test.ts::doRerank > text documents::should return result with the correct ranking",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rerank_reads_index_and_relevance_score()
    {
        var capture = new RequestCaptureHandler
        {
            ResponseBody =
                "{\"results\":[{\"index\":1,\"relevance_score\":0.9},{\"index\":0,\"relevance_score\":0.2}]}",
        };
        var model = (TogetherAIRerankingModel)
            TogetherAIProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .RerankingModel("rerank-model");
        var result = await model.DoRerankAsync(
            "query",
            new[] { "a", "b" },
            2,
            CancellationToken.None
        );
        Assert.Equal(1, result.Items[0].Index);
        Assert.Equal(0.9, result.Items[0].Score);
        Assert.Equal(0, result.Items[1].Index);
    }

    [Fact]
    [UpstreamTest(
        TogetherAITestSupport.RerankTests + "text documents::should return result without warnings",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rerank_returns_no_warnings_for_text_documents()
    {
        Assert.Empty((await Rerank(RerankCapture(), TextDocuments())).Warnings);
    }

    [Fact]
    [UpstreamTest(
        TogetherAITestSupport.RerankTests
            + "text documents::should not return provider metadata (use response body instead)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rerank_returns_no_provider_metadata_for_text_documents()
    {
        Assert.Null((await Rerank(RerankCapture(), TextDocuments())).ProviderMetadata);
    }

    [Fact]
    [UpstreamTest(
        TogetherAITestSupport.RerankTests
            + "text documents::should return result with the correct response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rerank_returns_the_response_for_text_documents()
    {
        await AssertRerankResponse(TextDocuments());
    }
}
