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

namespace Vercel.AI.Tests.FireworksProviderTests;

/// <summary>Port of <c>fireworks-provider.test.ts</c> &gt; <c>FireworksProvider</c> &gt; <c>image</c>.</summary>
public sealed class ImageTests
{
    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-provider.test.ts::FireworksProvider > image::should respect custom baseURL",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_custom_base_url_is_used_for_images()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "PNG" };
        var provider = FireworksProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = "secret",
                BaseUrl = "https://custom.fireworks.test/v1",
            },
            capture
        );
        await ((FireworksImageModel)provider.ImageModel(Flux)).DoGenerateAsync(
            new ImageCallOptions("draw"),
            CancellationToken.None
        );
        Assert.Equal(
            "https://custom.fireworks.test/v1/workflows/" + Flux + "/text_to_image",
            capture.Requests[0].Uri!.AbsoluteUri
        );
    }

    [Fact]
    [UpstreamTest(
        ProviderTests + "image::should construct an image model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_model_uses_the_fireworks_image_provider_and_base_url()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "PNG" };
        var model = Assert.IsType<FireworksImageModel>(
            FireworksProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .ImageModel(Flux)
        );
        Assert.Equal("fireworks.image", model.Provider);
        await model.DoGenerateAsync(new ImageCallOptions("draw"), CancellationToken.None);
        Assert.StartsWith(
            "https://api.fireworks.ai/inference/v1/",
            capture.Requests[0].Uri!.AbsoluteUri,
            StringComparison.Ordinal
        );
    }

    [Fact]
    [UpstreamTest(
        ProviderTests + "image::should use default settings when none provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Image_model_has_default_settings()
    {
        var model = Assert.IsType<FireworksImageModel>(
            FireworksProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                .ImageModel(Flux)
        );
        Assert.Equal(Flux, model.ModelId);
        Assert.Equal(TimeSpan.FromMilliseconds(500), model.PollInterval);
        Assert.Equal(TimeSpan.FromMilliseconds(120000), model.PollTimeout);
    }
}
