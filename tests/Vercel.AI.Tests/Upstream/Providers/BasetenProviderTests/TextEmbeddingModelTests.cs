// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using Vercel.AI.Baseten;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.BasetenTestSupport;

namespace Vercel.AI.Tests.BasetenProviderTests;

/// <summary>Port of <c>baseten-provider.unit.test.ts</c> &gt; <c>BasetenProvider</c> &gt; <c>textEmbeddingModel</c>.</summary>
public sealed class TextEmbeddingModelTests
{
    [Fact]
    [UpstreamTest(
        "packages/baseten/src/baseten-provider.unit.test.ts::BasetenProvider > textEmbeddingModel::should throw error when no modelURL is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Embeddings_require_a_sync_url()
    {
        var error = Assert.Throws<AiSdkException>(() =>
            BasetenProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                .EmbeddingModel("embed")
        );
        Assert.Equal(
            "No model URL provided for embeddings. Please set modelURL option for embeddings.",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "textEmbeddingModel::should construct embedding model for /sync endpoints",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_sync_url_builds_the_embedding_model()
    {
        var capture = EmbeddingCapture();
        var model = Embed(capture, SyncUrl, null);
        await model.DoEmbedAsync(TestValues, null, CancellationToken.None);
        Assert.Equal("embeddings", model.ModelId);
        Assert.Equal("baseten.embedding", model.Provider);
        Assert.Equal(SyncUrl + "/v1/embeddings", capture.Requests[0].Uri!.AbsoluteUri);
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "textEmbeddingModel::should throw error for /predict endpoints (not supported with Performance Client)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void A_predict_url_is_rejected_for_embeddings()
    {
        var provider = BasetenProvider.Create(
            new BasetenOptions
            {
                ApiKey = "secret",
                ModelUrl = "https://model-123.api.baseten.co/environments/production/predict",
            }
        );
        var error = Assert.Throws<AiSdkException>(() => provider.EmbeddingModel(string.Empty));
        Assert.Equal(
            "Not supported. You must use a /sync or /sync/v1 endpoint for embeddings.",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "textEmbeddingModel::should support /sync/v1 endpoints (strips /v1 before passing to Performance Client)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void A_sync_v1_url_builds_the_embedding_model()
    {
        Assert.Equal(
            "embeddings",
            Embed(new RequestCaptureHandler(), SyncUrl + "/v1", null).ModelId
        );
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "textEmbeddingModel::should support custom modelId for embeddings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void The_embedding_model_id_defaults_to_embeddings()
    {
        Assert.Equal("embeddings", Embed(new RequestCaptureHandler(), SyncUrl, null).ModelId);
    }
}
