// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.Fireworks;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.FireworksTestSupport;

namespace Vercel.AI.Tests.FireworksProviderTests;

/// <summary>Port of <c>fireworks-provider.test.ts</c> &gt; <c>FireworksProvider</c> &gt; <c>embeddingModel</c>.</summary>
public sealed class EmbeddingModelTests
{
    [Fact]
    [UpstreamTest(
        ProviderTests
            + "embeddingModel::should construct a text embedding model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Embedding_model_uses_the_fireworks_embedding_provider()
    {
        var model = Assert.IsType<OpenAICompatibleEmbeddingModel>(
            FireworksProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                .EmbeddingModel("fireworks-embedding-model")
        );
        Assert.Equal("fireworks.embedding", model.Provider);
        Assert.Equal("fireworks-embedding-model", model.ModelId);
    }
}
