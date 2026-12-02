// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.HuggingFace;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.HuggingFaceTestSupport;

namespace Vercel.AI.Tests.HuggingFaceProviderTests;

/// <summary>Port of <c>huggingface-provider.test.ts</c> &gt; <c>HuggingFaceProvider</c> &gt; <c>unsupported functionality</c>.</summary>
public sealed class UnsupportedFunctionalityTests
{
    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/huggingface-provider.test.ts::HuggingFaceProvider > unsupported functionality::should throw for text embedding models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Embeddings_use_the_responses_api_message()
    {
        var error = Assert.Throws<AiSdkException>(() =>
            HuggingFaceProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                .EmbeddingModel("any-model")
        );
        Assert.Equal(
            "Hugging Face Responses API does not support text embeddings. Use the Hugging Face Inference API directly for embeddings.",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/huggingface-provider.test.ts::HuggingFaceProvider > unsupported functionality::should throw for image models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Images_use_the_responses_api_message()
    {
        var error = Assert.Throws<AiSdkException>(() =>
            HuggingFaceProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                .ImageModel("any-model")
        );
        Assert.Equal(
            "Hugging Face Responses API does not support image generation. Use the Hugging Face Inference API directly for image models.",
            error.Message
        );
    }
}
