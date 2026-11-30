// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.MoreProviders;
using static Vercel.AI.Tests.Upstream.Fal.FalImageModel.FalImageModelSupport;
using FalImageModelType = Vercel.AI.Fal.FalImageModel;
using FalProviderType = Vercel.AI.Fal.FalProvider;

namespace Vercel.AI.Tests.Upstream.Fal.FalImageModel;

/// <summary>Port of <c>fal-image-model.test.ts</c> &gt; <c>FalImageModel</c> &gt; <c>constructor</c>.</summary>
public sealed class ConstructorTests
{
    [Fact]
    [UpstreamTest(
        ImagePrefix + "constructor::should expose correct provider and model information",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_expose_correct_provider_and_model_information()
    {
        var model = new FalImageModelType(
            FalProviderType.Create(new OpenAICompatibleOptions { ApiKey = "test-key" }),
            "fal-ai/qwen-image"
        );
        Assert.Equal("fal.image", model.Provider);
        Assert.Equal("fal-ai/qwen-image", model.ModelId);
        Assert.Equal("v4", model.SpecificationVersion);
        Assert.Equal(1, model.MaxImagesPerCall);
    }
}
