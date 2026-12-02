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

/// <summary>Port of <c>togetherai-image-model.test.ts</c> &gt; <c>capabilities</c>.</summary>
public sealed class CapabilitiesTests
{
    [Theory]
    [InlineData("black-forest-labs/FLUX.1-kontext-pro", true, false)]
    [InlineData("black-forest-labs/FLUX.1-kontext-max", true, false)]
    [InlineData("black-forest-labs/FLUX.1-kontext-dev", true, false)]
    [InlineData("black-forest-labs/FLUX.1-canny", true, false)]
    [InlineData("black-forest-labs/FLUX.1-depth", true, false)]
    [InlineData("black-forest-labs/FLUX.1-redux", true, false)]
    [InlineData("black-forest-labs/FLUX.2-pro", true, false)]
    [InlineData("black-forest-labs/FLUX.2-flex", true, false)]
    [InlineData("black-forest-labs/FLUX.1-schnell", false, false)]
    [InlineData("black-forest-labs/FLUX.2-dev", false, false)]
    [InlineData("google/gemini-3-pro-image", false, false)]
    [InlineData("black-forest-labs/custom-model", null, null)]
    [InlineData("stabilityai/custom-model", null, null)]
    [InlineData("black-forest-labs/FLUX.1-kontext-custom", null, null)]
    [InlineData("custom/FLUX.1-kontext-pro", null, null)]
    [InlineData("black-forest-labs/FLUX.2-custom", null, null)]
    [InlineData("google/gemini-custom", null, null)]
    [InlineData("stabilityai/stable-diffusion-xl-base-1.0", false, false)]
    [InlineData("custom/image-model", null, null)]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::capabilities::advertises file=$supportsFileInputs and mask=$supportsMaskInputs for $modelId",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Capabilities_advertise_file_and_mask_support(
        string modelId,
        bool? supportsFileInputs,
        bool? supportsMaskInputs
    )
    {
        var model = Image(new RequestCaptureHandler(), modelId);
        Assert.Equal(supportsFileInputs, model.SupportsFileInputs);
        Assert.Equal(supportsMaskInputs, model.SupportsMaskInputs);
    }
}
