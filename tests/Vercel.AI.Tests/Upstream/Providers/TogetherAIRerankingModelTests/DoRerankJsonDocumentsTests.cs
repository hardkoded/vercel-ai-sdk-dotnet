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

/// <summary>Port of <c>togetherai-reranking-model.test.ts</c> &gt; <c>doRerank</c> &gt; <c>json documents</c>.</summary>
public sealed class DoRerankJsonDocumentsTests
{
    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/reranking/togetherai-reranking-model.test.ts::doRerank > json documents::should return result with the correct ranking",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Stringified_documents_keep_their_ranking()
    {
        var capture = new RequestCaptureHandler
        {
            ResponseBody = "{\"results\":[{\"index\":0,\"relevance_score\":0.5}]}",
        };
        var model = (TogetherAIRerankingModel)
            TogetherAIProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .RerankingModel("rerank-model");
        var result = await model.DoRerankAsync(
            "query",
            new[] { "{\"title\":\"a\"}" },
            1,
            CancellationToken.None
        );
        Assert.Equal(
            "{\"title\":\"a\"}",
            JsonNode.Parse(capture.Requests[0].Body)!["documents"]![0]!.GetValue<string>()
        );
        Assert.Equal(0.5, result.Items[0].Score);
    }

    [Fact]
    [UpstreamTest(
        TogetherAITestSupport.RerankTests
            + "json documents::should send request with stringified json documents",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rerank_sends_object_documents_and_rank_fields()
    {
        var capture = RerankCapture();
        await Rerank(capture, ObjectDocuments());
        JsonAssert.Equal(
            JsonNode.Parse(capture.Requests[0].Body),
            "{\"documents\":[{\"example\":\"sunny day at the beach\"},{\"example\":\"rainy day in the city\"}],\"model\":\"Salesforce/Llama-Rank-v1\",\"query\":\"rainy day\",\"rank_fields\":[\"example\"],\"return_documents\":false,\"top_n\":2}"
        );
    }

    [Fact]
    [UpstreamTest(
        TogetherAITestSupport.RerankTests
            + "json documents::should send request with the correct headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rerank_sends_bearer_and_json_headers_for_object_documents()
    {
        var capture = RerankCapture();
        await Rerank(capture, ObjectDocuments());
        Assert.Equal("Bearer test-api-key", capture.Requests[0].Headers["Authorization"]);
        Assert.StartsWith("application/json", capture.Requests[0].Headers["Content-Type"]);
    }

    [Fact]
    [UpstreamTest(
        TogetherAITestSupport.RerankTests + "json documents::should return result with warnings",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rerank_returns_no_warnings_for_object_documents()
    {
        Assert.Empty((await Rerank(RerankCapture(), ObjectDocuments())).Warnings);
    }

    [Fact]
    [UpstreamTest(
        TogetherAITestSupport.RerankTests
            + "json documents::should not return provider metadata (use response body instead)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rerank_returns_no_provider_metadata_for_object_documents()
    {
        Assert.Null((await Rerank(RerankCapture(), ObjectDocuments())).ProviderMetadata);
    }

    [Fact]
    [UpstreamTest(
        TogetherAITestSupport.RerankTests
            + "json documents::should return result with the correct response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rerank_returns_the_response_for_object_documents()
    {
        await AssertRerankResponse(ObjectDocuments());
    }
}
