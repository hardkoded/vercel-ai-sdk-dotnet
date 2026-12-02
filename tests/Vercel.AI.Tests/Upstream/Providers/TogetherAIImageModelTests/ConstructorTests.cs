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
using static Vercel.AI.Tests.TogetherAITestSupport;

namespace Vercel.AI.Tests.TogetherAIImageModelTests;

/// <summary>Port of <c>togetherai-image-model.test.ts</c> &gt; <c>constructor</c>.</summary>
public sealed class ConstructorTests
{
    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::constructor::should expose correct provider and model information",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Image_model_exposes_provider_model_and_limit()
    {
        var model = Image(new RequestCaptureHandler(), DiffusionModel);
        Assert.Equal("togetherai.image", model.Provider);
        Assert.Equal(DiffusionModel, model.ModelId);
        Assert.Equal(1, model.MaxImagesPerCall);
    }
}
