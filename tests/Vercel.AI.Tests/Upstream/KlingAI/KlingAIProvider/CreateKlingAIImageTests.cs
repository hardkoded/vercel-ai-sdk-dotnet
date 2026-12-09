// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.KlingAI;
using KlingAIProviderType = Vercel.AI.KlingAI.KlingAIProvider;

namespace Vercel.AI.Tests.Upstream.KlingAI.KlingAIProvider;

/// <summary>Port of <c>klingai-provider.test.ts</c> &gt; <c>createKlingAI &gt; image</c>.</summary>
public sealed class CreateKlingAIImageTests
{
    private const string Prefix =
        "packages/klingai/src/klingai-provider.test.ts::createKlingAI > image::";

    [Fact]
    [UpstreamTest(
        Prefix + "should construct an image model with default configuration",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public void Should_construct_an_image_model_with_default_configuration()
    {
        var provider = KlingAIProviderType.Create(new KlingAIOptions { ApiKey = "test-api-key" });
        const string modelId = "kling-image-4.0";

        var model = provider.Image(modelId);

        // Upstream asserts the constructor call. The default base URL is asserted through the provider.
        Assert.IsType<Vercel.AI.KlingAI.KlingAIImageModel>(model);
        Assert.Equal(modelId, model.ModelId);
        Assert.Equal("klingai.image", model.Provider);
        Assert.Equal("https://api-singapore.klingai.com", provider.Options.BaseUrl);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose imageModel as an alias for image",
        Coverage = UpstreamCoverage.Covered,
        Commit = "e6ef8394ea41191ab80ded7a759c53de90e3220b"
    )]
    public void Should_expose_imageModel_as_an_alias_for_image()
    {
        var provider = KlingAIProviderType.Create(new KlingAIOptions { ApiKey = "test-api-key" });
        const string modelId = "kling-image-4.0";

        var model = provider.ImageModel(modelId);

        Assert.IsType<Vercel.AI.KlingAI.KlingAIImageModel>(model);
        Assert.Equal(modelId, model.ModelId);
        Assert.Equal("klingai.image", model.Provider);
    }
}
