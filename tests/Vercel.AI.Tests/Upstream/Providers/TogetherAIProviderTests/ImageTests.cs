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

namespace Vercel.AI.Tests.TogetherAIProviderTests;

/// <summary>Port of <c>togetherai-provider.test.ts</c> &gt; <c>TogetherAIProvider</c> &gt; <c>image</c>.</summary>
public sealed class ImageTests
{
    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-provider.test.ts::TogetherAIProvider > image::should construct an image model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_models_use_the_together_image_model_and_base_url()
    {
        var capture = new RequestCaptureHandler { ResponseBody = ImageResponse };
        var model = Assert.IsType<TogetherAIImageModel>(
            TogetherAIProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .ImageModel(DiffusionModel)
        );
        Assert.Equal("togetherai.image", model.Provider);
        Assert.Equal(DiffusionModel, model.ModelId);
        await model.DoGenerateAsync(
            new ImageCallOptions(TogetherAITestSupport.Prompt),
            CancellationToken.None
        );
        Assert.Equal(
            "https://api.together.xyz/v1/images/generations",
            capture.Requests[0].Uri!.AbsoluteUri
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-provider.test.ts::TogetherAIProvider > image::should pass custom baseURL to image model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_models_use_a_custom_base_url()
    {
        var capture = new RequestCaptureHandler { ResponseBody = ImageResponse };
        var provider = TogetherAIProvider.Create(
            new OpenAICompatibleOptions { ApiKey = "secret", BaseUrl = "https://custom.url/" },
            capture
        );
        await provider
            .ImageModel(DiffusionModel)
            .DoGenerateAsync(
                new ImageCallOptions(TogetherAITestSupport.Prompt),
                CancellationToken.None
            );
        Assert.Equal("https://custom.url/images/generations", capture.Requests[0].Uri!.AbsoluteUri);
    }
}
