// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Cohere;
using static Vercel.AI.Tests.Upstream.Cohere.CohereTestSupport;

namespace Vercel.AI.Tests.Upstream.Cohere.CohereChatProviderMetadata;

/// <summary>Port of <c>cohere-chat-provider-metadata.test.ts</c> &gt; <c>getCohereChatProviderMetadata</c>.</summary>
public sealed class GetCohereChatProviderMetadataTests
{
    private const string UpstreamCommit = "05b402faca9ba7b1184a29b325c7783952f6ea61";
    private const string Suite =
        "packages/cohere/src/cohere-chat-provider-metadata.test.ts::getCohereChatProviderMetadata::";

    private static JsonElement? Metadata(IEnumerable<JsonElement>? logprobs, string? usage) =>
        Vercel.AI.Cohere.CohereChatProviderMetadata.GetCohereChatProviderMetadata(
            logprobs,
            usage is null ? null : Json(usage)
        );

    [Fact]
    [UpstreamTest(
        Suite + "returns the billed units next to the token usage",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public void Returns_the_billed_units_next_to_the_token_usage()
    {
        var result = Metadata(
            null,
            "{\"billed_units\":{\"input_tokens\":5,\"output_tokens\":1},\"cached_tokens\":464,\"tokens\":{\"input_tokens\":500,\"output_tokens\":4}}"
        );

        JsonAssert.Equal(
            result!.Value,
            "{\"cohere\":{\"billedUnits\":{\"inputTokens\":5,\"outputTokens\":1}}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "returns search units and classifications when Cohere bills them",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public void Returns_search_units_and_classifications_when_Cohere_bills_them()
    {
        var result = Metadata(
            null,
            "{\"billed_units\":{\"classifications\":2,\"input_tokens\":10,\"output_tokens\":null,\"search_units\":1}}"
        );

        JsonAssert.Equal(
            result!.Value,
            "{\"cohere\":{\"billedUnits\":{\"classifications\":2,\"inputTokens\":10,\"searchUnits\":1}}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "returns no metadata without billed units or log probabilities",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public void Returns_no_metadata_without_billed_units_or_log_probabilities()
    {
        Assert.Null(Metadata(null, "{\"billed_units\":{},\"tokens\":{\"input_tokens\":3}}"));
        Assert.Null(Metadata(null, null));
    }

    [Fact]
    [UpstreamTest(
        Suite + "returns the log probabilities without billed units",
        Coverage = UpstreamCoverage.Covered,
        Commit = UpstreamCommit
    )]
    public void Returns_the_log_probabilities_without_billed_units()
    {
        var logprobs = new[] { Json("{\"logprobs\":[-0.1],\"text\":\"Hi\",\"token_ids\":[1]}") };

        var result = Metadata(logprobs, "null");

        JsonAssert.Equal(
            result!.Value,
            "{\"cohere\":{\"logprobs\":[{\"logprobs\":[-0.1],\"text\":\"Hi\",\"token_ids\":[1]}]}}"
        );
        Assert.Single(CohereLanguageModelChatProviderMetadata.From(result)!.Logprobs!);
    }
}
