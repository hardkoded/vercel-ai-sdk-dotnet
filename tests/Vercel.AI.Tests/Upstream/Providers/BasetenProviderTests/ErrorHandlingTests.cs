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

/// <summary>Port of <c>baseten-provider.unit.test.ts</c> &gt; <c>BasetenProvider</c> &gt; <c>Error handling</c>.</summary>
public sealed class ErrorHandlingTests
{
    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider
            + "Error handling::should handle missing modelURL for embeddings gracefully",
        Coverage = UpstreamCoverage.Covered
    )]
    public void A_missing_model_url_explains_the_embedding_requirement()
    {
        var error = Assert.Throws<AiSdkException>(() =>
            BasetenProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                .EmbeddingModel(string.Empty)
        );
        Assert.Equal(
            "No model URL provided for embeddings. Please set modelURL option for embeddings.",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        BasetenTestSupport.Provider + "Error handling::should handle unsupported image models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Unsupported_image_models_are_rejected()
    {
        var error = Assert.Throws<AiSdkException>(() =>
            BasetenProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                .ImageModel("unsupported-model")
        );
        Assert.Equal(
            "Provider 'baseten' does not support image model 'unsupported-model'.",
            error.Message
        );
    }
}
