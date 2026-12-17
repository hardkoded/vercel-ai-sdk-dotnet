// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;

namespace Vercel.AI.Tests.Upstream.OpenAI.OpenAIImageModel;

/// <summary>Port of <c>openai-image-model.test.ts</c> &gt; <c>image output capabilities</c>.</summary>
public sealed class ImageOutputCapabilitiesTests
{
    private const string Id =
        "packages/openai/src/image/openai-image-model.test.ts::image output capabilities::";

    private static OpenAIImageCapabilities Capabilities(string modelId) =>
        Assert.IsType<OpenAIImageCapabilities>(
            OpenAIModelCapabilitiesLookup.Get(modelId)!.Endpoints["image"].Capabilities.Image
        );

    [Theory]
    [UpstreamTest(
        Id + "advertises SVG, GIF and complexity for %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "9d973196b3c4eb556407716a9b1695959edf9d5e"
    )]
    [InlineData("gpt-image-2.6-flare")]
    [InlineData("gpt-image-2.6-sunburst")]
    public void Advertises_SVG_GIF_and_complexity(string modelId)
    {
        var capabilities = Capabilities(modelId);

        Assert.Equal(new[] { "png", "jpeg", "webp", "gif", "svg" }, capabilities.OutputFormats);
        Assert.True(capabilities.Complexity);
    }

    [Theory]
    [UpstreamTest(
        Id + "advertises raster formats without complexity for %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "9d973196b3c4eb556407716a9b1695959edf9d5e"
    )]
    [InlineData("gpt-image-2.5-flare")]
    [InlineData("gpt-image-2.5-flare-2026-09-08")]
    [InlineData("gpt-image-1.5")]
    public void Advertises_raster_formats_without_complexity(string modelId)
    {
        var capabilities = Capabilities(modelId);

        Assert.Equal(new[] { "png", "jpeg", "webp" }, capabilities.OutputFormats);
        Assert.False(capabilities.Complexity);
    }
}
