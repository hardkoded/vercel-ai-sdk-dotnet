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

namespace Vercel.AI.Tests.DeepInfraProviderTests;

/// <summary>Port of <c>deepinfra-provider.test.ts</c> &gt; <c>DeepInfraProvider</c> &gt; <c>image</c>.</summary>
public sealed class ImageTests
{
    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-provider.test.ts::DeepInfraProvider > image::should respect custom baseURL",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_custom_base_url_appends_inference()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "{\"images\":[]}" };
        var provider = DeepInfraProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = "secret",
                BaseUrl = "https://custom.api.deepinfra.com",
            },
            capture
        );
        await ((DeepInfraImageModel)provider.ImageModel("deepinfra-image-model")).DoGenerateAsync(
            new ImageCallOptions("draw"),
            CancellationToken.None
        );
        Assert.Equal(
            "https://custom.api.deepinfra.com/inference/deepinfra-image-model",
            capture.Requests[0].Uri!.AbsoluteUri
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-provider.test.ts::DeepInfraProvider > image::should construct an image model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_models_use_the_deepinfra_image_model_and_inference_url()
    {
        var capture = new RequestCaptureHandler { ResponseBody = ImageResponse };
        var model = Assert.IsType<DeepInfraImageModel>(
            DeepInfraProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .ImageModel("deepinfra-image-model")
        );
        Assert.Equal("deepinfra.image", model.Provider);
        await model.DoGenerateAsync(
            new ImageCallOptions(DeepInfraTestSupport.Prompt),
            CancellationToken.None
        );
        Assert.Equal(
            "https://api.deepinfra.com/v1/inference/deepinfra-image-model",
            capture.Requests[0].Uri!.AbsoluteUri
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-provider.test.ts::DeepInfraProvider > image::should use default settings when none provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Image_models_need_no_settings()
    {
        var model = Assert.IsType<DeepInfraImageModel>(
            DeepInfraProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
                .ImageModel("deepinfra-image-model")
        );
        Assert.Equal("deepinfra-image-model", model.ModelId);
    }
}
