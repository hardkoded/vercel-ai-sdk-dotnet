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

namespace Vercel.AI.Tests.Upstream.Fireworks.FireworksImageModelTests;

/// <summary>Port of <c>fireworks-image-model.test.ts</c> &gt; <c>FireworksImageModel</c> &gt; <c>constructor</c>.</summary>
public sealed class ConstructorTests
{
    [Fact]
    [UpstreamTest(
        ImageTests + "constructor::should expose correct provider and model information",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Image_model_exposes_provider_model_and_limit()
    {
        var model = Image(new RequestCaptureHandler(), Flux);
        Assert.Equal("fireworks.image", model.Provider);
        Assert.Equal(Flux, model.ModelId);
        Assert.Equal(1, model.MaxImagesPerCall);
    }
}
