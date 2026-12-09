// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Cohere;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.Cohere.CohereTestSupport;

namespace Vercel.AI.Tests.Upstream.Cohere.CohereEmbeddingModel;

/// <summary>Port of <c>cohere-embedding-model.test.ts</c> &gt; <c>image content</c>.</summary>
public sealed class ImageContentTests
{
    private const string Suite =
        "packages/cohere/src/cohere-embedding-model.test.ts::image content::";

    private const string ImagePart =
        "{\"type\":\"image_url\",\"image_url\":{\"url\":\"data:image/png;base64,aW1hZ2U=\"}}";

    private static readonly string[] Values = { "sunny day at the beach", "rainy day in the city" };

    private static CohereProvider Provider(ParityHandler handler) =>
        CohereProvider.Create(new CohereOptions { ApiKey = "test-api-key" }, handler);

    private static ParityHandler Fixture(string name) =>
        new(_ => ParityHandler.Json(CohereTestSupport.Fixture(name)));

    private static Dictionary<string, JsonElement> Options(string optionsJson) =>
        new() { ["cohere"] = Json(optionsJson) };

    [Fact]
    [UpstreamTest(
        Suite + "should send the text of a value followed by its content parts",
        Coverage = UpstreamCoverage.Covered,
        Commit = "69f02a3fa821a2830ad4e3f58ae55c46b0325507"
    )]
    public async Task Should_send_the_text_of_a_value_followed_by_its_content_parts()
    {
        var handler = Fixture("cohere-embedding-image.json");

        await Provider(handler)
            .EmbeddingModel("embed-v4.0")
            .DoEmbedAsync(
                new[] { "sunny day at the beach" },
                Options("{\"inputType\":\"search_document\",\"content\":[[" + ImagePart + "]]}"),
                CancellationToken.None
            );

        JsonAssert.Equal(
            Json(handler.Calls[0].Text),
            "{\"embedding_types\":[\"float\"],\"input_type\":\"search_document\",\"inputs\":[{\"content\":[{\"text\":\"sunny day at the beach\",\"type\":\"text\"},"
                + ImagePart
                + "]}],\"model\":\"embed-v4.0\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should send only the content parts for an empty value",
        Coverage = UpstreamCoverage.Covered,
        Commit = "69f02a3fa821a2830ad4e3f58ae55c46b0325507"
    )]
    public async Task Should_send_only_the_content_parts_for_an_empty_value()
    {
        var handler = Fixture("cohere-embedding-image-v3.json");

        await Provider(handler)
            .EmbeddingModel("embed-english-v3.0")
            .DoEmbedAsync(
                new[] { "" },
                Options("{\"inputType\":\"image\",\"content\":[[" + ImagePart + "]]}"),
                CancellationToken.None
            );

        var body = Json(handler.Calls[0].Text);
        Assert.Equal("image", body.GetProperty("input_type").GetString());
        JsonAssert.Equal(body.GetProperty("inputs"), "[{\"content\":[" + ImagePart + "]}]");
    }

    [Fact]
    [UpstreamTest(
        Suite + "should send text-only inputs for null entries",
        Coverage = UpstreamCoverage.Covered,
        Commit = "69f02a3fa821a2830ad4e3f58ae55c46b0325507"
    )]
    public async Task Should_send_text_only_inputs_for_null_entries()
    {
        var handler = Fixture("cohere-embedding-image.json");

        var result = await Provider(handler)
            .EmbeddingModel("embed-v4.0")
            .DoEmbedAsync(
                Values,
                Options("{\"content\":[[" + ImagePart + "],null]}"),
                CancellationToken.None
            );

        JsonAssert.Equal(
            Json(handler.Calls[0].Text).GetProperty("inputs"),
            "[{\"content\":[{\"type\":\"text\",\"text\":\"sunny day at the beach\"},"
                + ImagePart
                + "]},{\"content\":[{\"type\":\"text\",\"text\":\"rainy day in the city\"}]}]"
        );
        Assert.Equal(2, result.Embeddings.Count);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should include image tokens in the usage",
        Coverage = UpstreamCoverage.Covered,
        Commit = "69f02a3fa821a2830ad4e3f58ae55c46b0325507"
    )]
    public async Task Should_include_image_tokens_in_the_usage()
    {
        var result = await Provider(Fixture("cohere-embedding-image.json"))
            .EmbeddingModel("embed-v4.0")
            .DoEmbedAsync(
                Values,
                Options("{\"content\":[[" + ImagePart + "],null]}"),
                CancellationToken.None
            );

        Assert.Equal(338, result.Tokens);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should extract the embedding when no tokens are reported",
        Coverage = UpstreamCoverage.Covered,
        Commit = "69f02a3fa821a2830ad4e3f58ae55c46b0325507"
    )]
    public async Task Should_extract_the_embedding_when_no_tokens_are_reported()
    {
        var result = await Provider(Fixture("cohere-embedding-image-v3.json"))
            .EmbeddingModel("embed-english-v3.0")
            .DoEmbedAsync(
                new[] { "" },
                Options("{\"inputType\":\"image\",\"content\":[[" + ImagePart + "]]}"),
                CancellationToken.None
            );

        Assert.Equal(
            new[]
            {
                new[] { 0.017044067f, -0.026504517f, 0.017959595f, -0.04385376f, -0.028686523f },
            },
            result.Embeddings
        );
        Assert.Equal(0, result.Tokens);
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "should throw when the number of content entries does not match the number of values",
        Coverage = UpstreamCoverage.Covered,
        Commit = "69f02a3fa821a2830ad4e3f58ae55c46b0325507"
    )]
    public async Task Should_throw_when_the_number_of_content_entries_does_not_match_the_number_of_values()
    {
        var handler = Fixture("cohere-embedding-image.json");

        var error = await Assert.ThrowsAsync<InvalidArgumentError>(() =>
            Provider(handler)
                .EmbeddingModel("embed-v4.0")
                .DoEmbedAsync(
                    Values,
                    Options("{\"content\":[[" + ImagePart + "]]}"),
                    CancellationToken.None
                )
        );

        Assert.Contains(
            "The number of providerOptions.cohere.content entries (1) must match the number of values (2).",
            error.Message
        );
        Assert.Empty(handler.Calls);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should slice per-value content for automatic batches",
        Coverage = UpstreamCoverage.Covered,
        Commit = "69f02a3fa821a2830ad4e3f58ae55c46b0325507"
    )]
    public async Task Should_slice_per_value_content_for_automatic_batches()
    {
        var model = (Vercel.AI.Cohere.CohereEmbeddingModel)
            Provider(Fixture("cohere-embedding-image.json")).EmbeddingModel("embed-v4.0");

        var sliced = await model.TransformProviderOptionsAsync(
            Json(
                "{\"cohere\":{\"inputType\":\"search_document\",\"content\":[["
                    + ImagePart
                    + "],null,["
                    + ImagePart
                    + "]]}}"
            ),
            new[] { "value 0", "value 1", "value 2" },
            1,
            3,
            CancellationToken.None
        );

        JsonAssert.Equal(
            sliced!.Value,
            "{\"cohere\":{\"inputType\":\"search_document\",\"content\":[null,["
                + ImagePart
                + "]]}}"
        );
    }
}
