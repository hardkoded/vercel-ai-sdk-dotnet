// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.DeepInfra;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.DeepInfraTestSupport;
using ImageModelFile = Vercel.AI.Operations.ImageModelFile;

namespace Vercel.AI.Tests.Upstream.DeepInfra.DeepInfraImageModelTests;

/// <summary>Port of <c>deepinfra-image-model.test.ts</c> &gt; <c>DeepInfraImageModel</c> &gt; <c>constructor</c>.</summary>
public sealed class ConstructorTests
{
    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-image-model.test.ts::DeepInfraImageModel > constructor::should expose correct provider and model information",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Image_model_exposes_provider_model_and_limit()
    {
        var model = Image(new RequestCaptureHandler(), ImageModelId);
        Assert.Equal("deepinfra.image", model.Provider);
        Assert.Equal(ImageModelId, model.ModelId);
        Assert.Equal(1, model.MaxImagesPerCall);
    }
}
