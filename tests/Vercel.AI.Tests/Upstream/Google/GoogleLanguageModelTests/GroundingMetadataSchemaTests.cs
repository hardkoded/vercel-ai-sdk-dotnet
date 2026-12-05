// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;

namespace Vercel.AI.Tests.GoogleLanguageModelTests;

/// <summary>Port of <c>google-language-model.test.ts</c> &gt; <c>groundingMetadataSchema</c>.</summary>
public sealed class GroundingMetadataSchemaTests
{
    private const string Prefix =
        "packages/google/src/google-language-model.test.ts::groundingMetadataSchema::";

    private const string FileSearchGroundingMetadata =
        """{"groundingChunks":[{"retrievedContext":{"title":"I, Claudius","text":"A historical novel about the Roman emperor Claudius.","fileSearchStore":"fileSearchStores/test-store","customMetadata":[{"key":"author","stringValue":"Robert Graves"},{"key":"year","numericValue":1934},{"key":"genres","stringListValue":{"values":["historical fiction","novel"]}},{"key":"page","numericValue":0},{"key":"description","stringValue":""},{"key":"tags","stringListValue":{"values":[]}}]}}]}""";

    private static readonly GoogleSchema Schema = GoogleLanguageModel.GetGroundingMetadataSchema();

    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement.Clone();

    private static void AssertParsesToItself(string json) =>
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(json), Schema.Parse(Parse(json))));

    [Fact]
    [UpstreamTest(
        Prefix + "preserves custom metadata on retrieved context chunks",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_preserve_custom_metadata_on_retrieved_context_chunks() =>
        AssertParsesToItself(FileSearchGroundingMetadata);

    [Theory]
    [UpstreamTest(Prefix + "accepts $name custom metadata", Coverage = UpstreamCoverage.Covered)]
    [InlineData("missing", "{\"groundingChunks\":[{\"retrievedContext\":{}}]}")]
    [InlineData("null", "{\"groundingChunks\":[{\"retrievedContext\":{\"customMetadata\":null}}]}")]
    [InlineData("empty", "{\"groundingChunks\":[{\"retrievedContext\":{\"customMetadata\":[]}}]}")]
    public void Should_accept_name_custom_metadata(string name, string metadata)
    {
        Assert.NotEmpty(name);
        AssertParsesToItself(metadata);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts nullish custom metadata values",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_accept_nullish_custom_metadata_values() =>
        AssertParsesToItself(
            """{"groundingChunks":[{"retrievedContext":{"customMetadata":[{"key":"missing"},{"key":"null","stringValue":null,"numericValue":null,"stringListValue":null},{"key":"missing-list","stringListValue":{}},{"key":"null-list","stringListValue":{"values":null}}]}}]}"""
        );

    [Fact]
    [UpstreamTest(
        Prefix + "validates complete grounding metadata with web search results",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validates_complete_grounding_metadata_with_web_search_results()
    {
        Assert.True(
            Schema
                .SafeParse(
                    Parse(
                        """{"webSearchQueries":["What's the weather in Chicago this weekend?"],"searchEntryPoint":{"renderedContent":"Sample rendered content for search results"},"groundingChunks":[{"web":{"uri":"https://example.com/weather","title":"Chicago Weather Forecast"}}],"groundingSupports":[{"segment":{"startIndex":0,"endIndex":65,"text":"Chicago weather changes rapidly, so layers let you adjust easily."},"groundingChunkIndices":[0],"confidenceScores":[0.99]}],"retrievalMetadata":{"webDynamicRetrievalScore":0.96879}}"""
                    )
                )
                .Success
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates groundingChunks[].web with missing title",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validates_groundingChunks_web_with_missing_title()
    {
        Assert.True(
            Schema
                .SafeParse(
                    Parse("""{"groundingChunks":[{"web":{"uri":"https://example.com/weather"}}]}""")
                )
                .Success
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates complete grounding metadata with Vertex AI Search results",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validates_complete_grounding_metadata_with_Vertex_AI_Search_results()
    {
        Assert.True(
            Schema
                .SafeParse(
                    Parse(
                        """{"retrievalQueries":["How to make appointment to renew driving license?"],"groundingChunks":[{"retrievedContext":{"uri":"https://vertexaisearch.cloud.google.com/grounding-api-redirect/AXiHM.....QTN92V5ePQ==","title":"dmv"}}],"groundingSupports":[{"segment":{"startIndex":25,"endIndex":147},"segment_text":"ipsum lorem ...","supportChunkIndices":[1,2],"confidenceScore":[0.9541752,0.97726375]}]}"""
                    )
                )
                .Success
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates groundingChunks[].retrievedContext with missing title",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validates_groundingChunks_retrievedContext_with_missing_title()
    {
        Assert.True(
            Schema
                .SafeParse(
                    Parse(
                        """{"groundingChunks":[{"retrievedContext":{"uri":"https://vertexaisearch.cloud.google.com/grounding-api-redirect/AXiHM.....QTN92V5ePQ=="}}]}"""
                    )
                )
                .Success
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates groundingChunks[].retrievedContext with fileSearchStore (new format)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validates_groundingChunks_retrievedContext_with_fileSearchStore_new_format()
    {
        Assert.True(
            Schema
                .SafeParse(
                    Parse(
                        """{"groundingChunks":[{"retrievedContext":{"text":"Sample content for testing...","fileSearchStore":"fileSearchStores/test-store-xyz","title":"Test Document"}}]}"""
                    )
                )
                .Success
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "validates groundingChunks[].retrievedContext with fileSearchStore and missing uri",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validates_groundingChunks_retrievedContext_with_fileSearchStore_and_missing_uri()
    {
        Assert.True(
            Schema
                .SafeParse(
                    Parse(
                        """{"groundingChunks":[{"retrievedContext":{"text":"Content without uri field","fileSearchStore":"fileSearchStores/store-abc"}}]}"""
                    )
                )
                .Success
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates groundingChunks[].image",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validates_groundingChunks_image()
    {
        Assert.True(
            Schema
                .SafeParse(
                    Parse(
                        """{"imageSearchQueries":["Super Bowl halftime show in space"],"groundingChunks":[{"image":{"sourceUri":"https://example.com/article","imageUri":"https://example.com/image.jpg","title":"Image Title","domain":"example.com"}}]}"""
                    )
                )
                .Success
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates groundingChunks[].image with missing optional fields",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validates_groundingChunks_image_with_missing_optional_fields()
    {
        Assert.True(
            Schema
                .SafeParse(
                    Parse(
                        """{"groundingChunks":[{"image":{"sourceUri":"https://example.com/article","imageUri":"https://example.com/image.jpg"}}]}"""
                    )
                )
                .Success
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates partial grounding metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validates_partial_grounding_metadata()
    {
        Assert.True(Schema.SafeParse(Parse("""{"webSearchQueries":["sample query"]}""")).Success);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates empty grounding metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validates_empty_grounding_metadata()
    {
        Assert.True(Schema.SafeParse(Parse("""{}""")).Success);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates grounding metadata with maps chunks",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validates_grounding_metadata_with_maps_chunks()
    {
        Assert.True(
            Schema
                .SafeParse(
                    Parse(
                        """{"groundingChunks":[{"maps":{"uri":"https://maps.google.com/maps?cid=12345","title":"Best Italian Restaurant","text":"A great Italian restaurant","placeId":"ChIJ12345"}}]}"""
                    )
                )
                .Success
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates groundingChunks[].maps with missing optional fields",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validates_groundingChunks_maps_with_missing_optional_fields()
    {
        Assert.True(
            Schema
                .SafeParse(
                    Parse(
                        """{"groundingChunks":[{"maps":{"uri":"https://maps.google.com/maps?cid=12345"}}]}"""
                    )
                )
                .Success
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates metadata with empty retrievalMetadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validates_metadata_with_empty_retrievalMetadata()
    {
        Assert.True(
            Schema
                .SafeParse(
                    Parse("""{"webSearchQueries":["sample query"],"retrievalMetadata":{}}""")
                )
                .Success
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "validates groundingSupports with missing segment",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_validates_groundingSupports_with_missing_segment()
    {
        Assert.True(
            Schema
                .SafeParse(Parse("""{"groundingSupports":[{"groundingChunkIndices":[0]}]}"""))
                .Success
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "rejects invalid data types", Coverage = UpstreamCoverage.Covered)]
    public void Should_reject_invalid_data_types()
    {
        var metadata =
            """{"webSearchQueries":"not an array","groundingSupports":[{"confidenceScores":"not an array"}]}""";

        Assert.False(Schema.SafeParse(Parse(metadata)).Success);
    }
}
