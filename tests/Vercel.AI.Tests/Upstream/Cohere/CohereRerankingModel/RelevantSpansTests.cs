// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Cohere;
using Vercel.AI.Tests.MoreProviders;

namespace Vercel.AI.Tests.Upstream.Cohere.CohereRerankingModel;

/// <summary>Port of <c>cohere-reranking-model.test.ts</c> &gt; <c>doRerank</c> &gt; <c>relevant spans</c>.</summary>
public sealed class RelevantSpansTests
{
    private const string Suite =
        "packages/cohere/src/reranking/cohere-reranking-model.test.ts::doRerank > relevant spans::";

    private const string Query = "What is the capital of the United States?";

    private const string DefaultFixture =
        "{\"id\":\"b44fe75b-e3d3-489a-b61e-1a1aede3ef72\",\"results\":[{\"index\":1,\"relevance_score\":0.10183054},{\"index\":0,\"relevance_score\":0.03762639}],\"meta\":{\"api_version\":{\"version\":\"2\"},\"billed_units\":{\"search_units\":1}}}";

    private static readonly string[] s_documents =
    [
        "Carson City is the capital city of the American state of Nevada.",
        "The Commonwealth of the Northern Mariana Islands is a group of islands in the Pacific Ocean. Its capital is Saipan.",
        "Capitalization or capitalisation in English grammar is the use of a capital letter at the start of a word. English usage varies from capitalization in other languages.",
        "Washington, D.C. (also known as simply Washington or D.C., and officially as the District of Columbia) is the capital of the United States. It is a federal district.",
        "Capital gains are profits from the sale of an asset such as stocks or real estate. In the United States, long-term capital gains are taxed at lower rates than ordinary income.",
    ];

    [Fact]
    [UpstreamTest(
        Suite + "should send the relevant spans settings",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e97aa54b89d8aabc3de2d6e182b3d95fc8d3956b"
    )]
    public async Task Should_send_the_relevant_spans_settings()
    {
        var (model, handler) = Model(SpansFixture());

        await model
            .DoRerankAsync(
                Query,
                s_documents,
                3,
                CancellationToken.None,
                providerOptions: Options(
                    new { relevantSpans = new { threshold = 0.1, maxSpans = 3 } }
                )
            )
            .ConfigureAwait(false);

        using var body = JsonDocument.Parse(handler.Calls[0].Text);
        var spans = body.RootElement.GetProperty("relevant_spans");
        Assert.Equal(3, spans.GetProperty("max_spans").GetInt32());
        Assert.Equal("enabled", spans.GetProperty("mode").GetString());
        Assert.Equal(0.1, spans.GetProperty("threshold").GetDouble());
        Assert.Equal(3, spans.EnumerateObject().Count());
    }

    [Fact]
    [UpstreamTest(
        Suite + "should enable relevant spans with the default settings for an empty object",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e97aa54b89d8aabc3de2d6e182b3d95fc8d3956b"
    )]
    public async Task Should_enable_relevant_spans_with_the_default_settings_for_an_empty_object()
    {
        var (model, handler) = Model(SpansFixture());

        await model
            .DoRerankAsync(
                Query,
                s_documents,
                3,
                CancellationToken.None,
                providerOptions: Options(new { relevantSpans = new { } })
            )
            .ConfigureAwait(false);

        using var body = JsonDocument.Parse(handler.Calls[0].Text);
        var spans = body.RootElement.GetProperty("relevant_spans");
        Assert.Equal("enabled", spans.GetProperty("mode").GetString());
        Assert.Single(spans.EnumerateObject());
    }

    [Fact]
    [UpstreamTest(
        Suite + "should not send relevant spans settings by default",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e97aa54b89d8aabc3de2d6e182b3d95fc8d3956b"
    )]
    public async Task Should_not_send_relevant_spans_settings_by_default()
    {
        var (model, handler) = Model(DefaultFixture);

        var result = await model
            .DoRerankAsync(Query, s_documents, 3, CancellationToken.None)
            .ConfigureAwait(false);

        using var body = JsonDocument.Parse(handler.Calls[0].Text);
        Assert.False(body.RootElement.TryGetProperty("relevant_spans", out _));
        Assert.Null(result.ProviderMetadata);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should return the relevant spans in the order of the ranking",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e97aa54b89d8aabc3de2d6e182b3d95fc8d3956b"
    )]
    public async Task Should_return_the_relevant_spans_in_the_order_of_the_ranking()
    {
        var (model, _) = Model(SpansFixture());

        var result = await model
            .DoRerankAsync(
                Query,
                s_documents,
                3,
                CancellationToken.None,
                providerOptions: Options(
                    new { relevantSpans = new { threshold = 0.1, maxSpans = 3 } }
                )
            )
            .ConfigureAwait(false);

        Assert.Collection(
            result.Items,
            item =>
            {
                Assert.Equal(3, item.Index);
                Assert.Equal(0.85431355, item.Score, 8);
            },
            item =>
            {
                Assert.Equal(0, item.Index);
                Assert.Equal(0.08602107, item.Score, 8);
            },
            item =>
            {
                Assert.Equal(4, item.Index);
                Assert.Equal(0.04298833, item.Score, 8);
            }
        );

        Assert.NotNull(result.ProviderMetadata);
        var relevantSpans = result
            .ProviderMetadata!.Value.GetProperty("cohere")
            .GetProperty("relevantSpans");
        Assert.Equal(3, relevantSpans.GetArrayLength());

        Assert.Equal(3, relevantSpans[0].GetProperty("index").GetInt32());
        AssertSpan(relevantSpans[0].GetProperty("spans")[0], 0, 139, 0.9983893);
        AssertSpan(relevantSpans[0].GetProperty("spans")[1], 139, 165, 0.35565758);
        Assert.Equal(2, relevantSpans[0].GetProperty("spans").GetArrayLength());

        Assert.Equal(0, relevantSpans[1].GetProperty("index").GetInt32());
        AssertSpan(relevantSpans[1].GetProperty("spans")[0], 0, 64, 0.29988983);
        Assert.Equal(1, relevantSpans[1].GetProperty("spans").GetArrayLength());

        Assert.Equal(4, relevantSpans[2].GetProperty("index").GetInt32());
        Assert.Equal(0, relevantSpans[2].GetProperty("spans").GetArrayLength());

        var typed = CohereRerankingProviderMetadata.From(result.ProviderMetadata);
        Assert.NotNull(typed);
        Assert.Equal([3, 0, 4], typed!.RelevantSpans.Select(entry => entry.Index));
        Assert.Equal(new CohereRelevantSpan(0, 139, 0.9983893), typed.RelevantSpans[0].Spans[0]);
    }

    private static void AssertSpan(JsonElement span, int start, int end, double score)
    {
        Assert.Equal(start, span.GetProperty("start").GetInt32());
        Assert.Equal(end, span.GetProperty("end").GetInt32());
        Assert.Equal(score, span.GetProperty("score").GetDouble(), 8);
    }

    private static Dictionary<string, JsonElement> Options(object cohere) =>
        new() { ["cohere"] = JsonSerializer.SerializeToElement(cohere) };

    private static string SpansFixture() =>
        File.ReadAllText(
            Path.Combine(
                AppContext.BaseDirectory,
                "Fixtures",
                "cohere-reranking-relevant-spans.1.json"
            )
        );

    private static (
        global::Vercel.AI.Cohere.CohereRerankingModel Model,
        ParityHandler Handler
    ) Model(string fixture)
    {
        var handler = new ParityHandler(_ => ParityHandler.Json(fixture));
        var provider = CohereProvider.Create(
            new CohereOptions { ApiKey = "test-api-key" },
            handler
        );
        return (
            (global::Vercel.AI.Cohere.CohereRerankingModel)
                provider.RerankingModel("rerank-v5.0-pro"),
            handler
        );
    }
}
