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

/// <summary>Port of <c>fireworks-image-model.test.ts</c> &gt; <c>FireworksImageModel</c> &gt; <c>doGenerate</c> &gt; <c>warnings</c>.</summary>
public sealed class DoGenerateWarningsTests
{
    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-image-model.test.ts::FireworksImageModel > doGenerate > warnings::should return size warning on workflow model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Workflow_models_warn_about_size()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "PNG" };
        var model = Image(capture, Flux);
        var result = await model.DoGenerateAsync(
            new ImageCallOptions("draw") { Size = "512x512" },
            CancellationToken.None
        );
        Assert.Contains(result.CallWarnings, warning =>
            warning.Feature == "size"
            && warning.Message
                == "This model does not support the `size` option. Use `aspectRatio` instead."
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-image-model.test.ts::FireworksImageModel > doGenerate > warnings::should return aspectRatio warning on size-supporting model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Size_models_warn_about_aspect_ratio()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "PNG" };
        var model = Image(capture, Sized);
        var result = await model.DoGenerateAsync(
            new ImageCallOptions("draw") { AspectRatio = "1:1" },
            CancellationToken.None
        );
        Assert.Contains(result.CallWarnings, warning =>
            warning.Feature == "aspectRatio"
            && warning.Message == "This model does not support the `aspectRatio` option."
        );
    }
}
