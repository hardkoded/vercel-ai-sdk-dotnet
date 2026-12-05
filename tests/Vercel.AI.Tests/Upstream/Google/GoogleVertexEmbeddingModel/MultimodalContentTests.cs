// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Google;
using static Vercel.AI.Tests.Upstream.Google.GoogleVertexEmbeddingModel.GoogleVertexEmbeddingModelFixture;

namespace Vercel.AI.Tests.Upstream.Google.GoogleVertexEmbeddingModel;

/// <summary>Port of <c>google-vertex-embedding-model.test.ts</c> &gt; <c>GoogleVertexEmbeddingModel</c> &gt; <c>embedding</c> &gt; <c>multimodal content</c>.</summary>
public sealed class MultimodalContentTests
{
    private const string Prefix =
        "packages/google-vertex/src/google-vertex-embedding-model.test.ts::GoogleVertexEmbeddingModel > embedding > multimodal content::";

    private const string Commit = "ef468670feae102b5abaf1b8c44b2b7c81895fff";

    private const string ImagePart =
        "{\"inlineData\":{\"mimeType\":\"image/png\",\"data\":\"aW1hZ2U=\"}}";

    private const string UsageMetadata =
        "{\"promptTokenCount\":261,\"promptTokensDetails\":[{\"modality\":\"IMAGE\",\"tokenCount\":258},{\"modality\":\"TEXT\",\"tokenCount\":3}]}";

    private const string EmbedContentResponse =
        "{\"embedding\":{\"values\":[0.1,0.2,0.3]},\"usageMetadata\":" + UsageMetadata + "}";

    [Theory]
    [InlineData("a red ball", "[{\"text\":\"a red ball\"}," + ImagePart + "]")]
    [InlineData("", "[" + ImagePart + "]")]
    [UpstreamTest(
        Prefix + "should merge content parts with the value \"$value\"",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_merge_content_parts_with_the_value(string value, string expectedParts)
    {
        var handler = Server(EmbedContentResponse);

        await Model(handler, "gemini-embedding-2")
            .DoEmbedAsync(
                Call([value], Options("googleVertex", "{\"content\":[[" + ImagePart + "]]}")),
                CancellationToken.None
            );

        GoogleTestSupport.JsonEqual(
            Body(handler).GetProperty("content"),
            "{\"parts\":" + expectedParts + "}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose per-modality token counts as provider metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_expose_per_modality_token_counts_as_provider_metadata()
    {
        var result = await Model(Server(EmbedContentResponse), "gemini-embedding-2")
            .DoEmbedAsync(
                Call(["a red ball"], Options("vertex", "{\"content\":[[" + ImagePart + "]]}")),
                CancellationToken.None
            );

        Assert.Equal(261, result.Tokens);
        GoogleTestSupport.JsonEqual(
            result.ProviderMetadata!.Value,
            "{\"googleVertex\":{\"usageMetadata\":"
                + UsageMetadata
                + "},\"vertex\":{\"usageMetadata\":"
                + UsageMetadata
                + "}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should warn and send text only when the model uses the predict endpoint",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_warn_and_send_text_only_when_the_model_uses_the_predict_endpoint()
    {
        var handler = Server();

        var result = await Model(handler)
            .DoEmbedAsync(
                Call(
                    [TestValues[0]],
                    Options("googleVertex", "{\"content\":[[" + ImagePart + "]]}")
                ),
                CancellationToken.None
            );

        var warning = Assert.Single(result.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("content", warning.Feature);
        Assert.Equal(
            "Multimodal content is only supported by embedding models that use the embedContent endpoint, such as gemini-embedding-2.",
            warning.Details
        );
        GoogleTestSupport.JsonEqual(
            Body(handler).GetProperty("instances"),
            "[{\"content\":\"test text one\"}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should slice per-value content for automatic batches",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_slice_per_value_content_for_automatic_batches()
    {
        var model = (Vercel.AI.Google.GoogleVertexEmbeddingModel)
            GoogleVertexEmbeddingModelFixture
                .Provider(Server(EmbedContentResponse))
                .EmbeddingModel("gemini-embedding-2");

        var options = await model.TransformProviderOptionsAsync(
            JsonDocument
                .Parse(
                    Options(
                        "googleVertex",
                        "{\"outputDimensionality\":128,\"content\":[[{\"text\":\"context 0\"}],null,["
                            + ImagePart
                            + "]]}"
                    )
                )
                .RootElement,
            ["value 0", "value 1", "value 2"],
            2,
            3,
            CancellationToken.None
        );

        GoogleTestSupport.JsonEqual(
            options!.Value,
            Options(
                "googleVertex",
                "{\"outputDimensionality\":128,\"content\":[[" + ImagePart + "]]}"
            )
        );
    }
}
