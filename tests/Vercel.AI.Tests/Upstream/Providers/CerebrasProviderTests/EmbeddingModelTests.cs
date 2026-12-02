// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Cerebras;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.CerebrasProviderTests;

/// <summary>Port of <c>cerebras-provider.test.ts</c> &gt; <c>CerebrasProvider</c> &gt; <c>embeddingModel</c>.</summary>
public sealed class EmbeddingModelTests
{
    [Fact]
    [UpstreamTest(
        "packages/cerebras/src/cerebras-provider.test.ts::CerebrasProvider > embeddingModel::should throw NoSuchModelError when attempting to create embedding model",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Embeddings_are_rejected()
    {
        var error = Assert.Throws<AiSdkException>(() =>
            CerebrasProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                .EmbeddingModel("embed")
        );
        Assert.Equal(
            "Provider 'cerebras' does not support embedding model 'embed'.",
            error.Message
        );
    }
}
