// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;

namespace Vercel.AI.Tests.GoogleLanguageModelTests;

/// <summary>Port of <c>google-language-model.test.ts</c> &gt; <c>urlContextMetadata</c>.</summary>
public sealed class UrlContextMetadataTests
{
    private const string Prefix =
        "packages/google/src/google-language-model.test.ts::urlContextMetadata::";

    private static readonly GoogleSchema Schema = GoogleLanguageModel.GetUrlContextMetadataSchema();

    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement.Clone();

    [Fact]
    [UpstreamTest(
        Prefix + "validates complete url context output",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validates_complete_url_context_output()
    {
        Assert.True(
            Schema
                .SafeParse(
                    Parse(
                        """{"urlMetadata":[{"retrievedUrl":"https://example.com/weather","urlRetrievalStatus":"URL_RETRIEVAL_STATUS_SUCCESS"}]}"""
                    )
                )
                .Success
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates empty url context output",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validates_empty_url_context_output()
    {
        Assert.True(Schema.SafeParse(Parse("""{"urlMetadata":[]}""")).Success);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates empty object without urlMetadata key",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validates_empty_object_without_urlMetadata_key()
    {
        Assert.True(Schema.SafeParse(Parse("""{}""")).Success);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates url context output without urlRetrievalStatus",
        Coverage = UpstreamCoverage.Covered,
        Commit = "36df944722a5b86cdc866b724e9560d63fa736c3"
    )]
    public void Should_validates_url_context_output_without_urlRetrievalStatus() =>
        AssertParsesToItself(
            """{"urlMetadata":[{"retrievedUrl":"https://example.com/weather"}]}"""
        );

    [Fact]
    [UpstreamTest(
        Prefix + "validates url context output with null urlRetrievalStatus",
        Coverage = UpstreamCoverage.Covered,
        Commit = "36df944722a5b86cdc866b724e9560d63fa736c3"
    )]
    public void Should_validates_url_context_output_with_null_urlRetrievalStatus() =>
        AssertParsesToItself(
            """{"urlMetadata":[{"retrievedUrl":"https://example.com/weather","urlRetrievalStatus":null}]}"""
        );

    private static void AssertParsesToItself(string json)
    {
        var result = Schema.SafeParse(Parse(json));

        Assert.True(result.Success);
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(json), result.Data));
    }
}
