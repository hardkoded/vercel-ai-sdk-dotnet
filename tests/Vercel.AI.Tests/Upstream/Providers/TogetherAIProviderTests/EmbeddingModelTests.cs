// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using Vercel.AI.TogetherAI;

namespace Vercel.AI.Tests.TogetherAIProviderTests;

/// <summary>Port of <c>togetherai-provider.test.ts</c> &gt; <c>TogetherAIProvider</c> &gt; <c>embeddingModel</c>.</summary>
public sealed class EmbeddingModelTests
{
    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-provider.test.ts::TogetherAIProvider > embeddingModel::should construct a text embedding model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Embedding_models_use_the_openai_compatible_embedding_model()
    {
        var model = TogetherAIProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
            .EmbeddingModel("together-embedding-model");
        Assert.IsType<OpenAICompatibleEmbeddingModel>(model);
        Assert.Equal("together-embedding-model", model.ModelId);
    }

    [Theory]
    [InlineData("BAAI/bge-large-en-v1.5", 512)]
    [InlineData("Alibaba-NLP/gte-modernbert-base", 8192)]
    [InlineData("intfloat/multilingual-e5-large-instruct", 514)]
    public void Documented_embedding_models_expose_max_tokens_via_the_capabilities_lookup(
        string modelId,
        int expectedMaxTokens
    )
    {
        var result = TogetherAIModelCapabilitiesLookup.Get(modelId);

        Assert.NotNull(result);
        var embedding = Assert.IsType<TogetherAIEmbeddingCapabilities>(
            result.Endpoints["embedding"].Capabilities.Embedding
        );
        Assert.Equal(expectedMaxTokens, embedding.MaxTokens);
    }

    [Fact]
    public void Undocumented_embedding_models_declare_no_embedding_capabilities()
    {
        var result = TogetherAIModelCapabilitiesLookup.Get("BAAI/bge-base-en-v1.5");

        Assert.NotNull(result);
        Assert.Null(result.Endpoints["embedding"].Capabilities.Embedding);
    }
}
