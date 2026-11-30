// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAICompatible;
using static Vercel.AI.Tests.Upstream.Xai.XaiProvider.XaiProviderTestSupport;
using XaiImageType = Vercel.AI.Xai.XaiImageModel;

namespace Vercel.AI.Tests.Upstream.Xai.XaiProvider;

/// <summary>Port of <c>xai-provider.test.ts</c> &gt; <c>xAIProvider &gt; imageModel</c>.</summary>
public sealed class XAIProviderImageModelTests
{
    private const string Suite =
        "packages/xai/src/xai-provider.test.ts::xAIProvider > imageModel::";

    [Fact]
    [UpstreamTest(
        Suite + "should construct an image model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_construct_an_image_model_with_correct_configuration()
    {
        var provider = Create();

        var model = provider.ImageModel("grok-imagine-image");

        Assert.IsType<XaiImageType>(model);
        Assert.Equal("grok-imagine-image", model.ModelId);
        Assert.Equal("xai.image", model.Provider);
        Assert.Equal(DefaultBaseUrl, provider.Options.BaseUrl);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should use custom baseURL for image model",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_custom_baseURL_for_image_model()
    {
        var provider = Create(CustomBaseUrl);

        provider.ImageModel("grok-imagine-image");

        Assert.Equal(CustomBaseUrl, provider.Options.BaseUrl);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should pass custom headers to image model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_custom_headers_to_image_model()
    {
        var provider = Create(
            headers: new Dictionary<string, string?> { ["Custom-Header"] = "test-value" }
        );

        provider.ImageModel("grok-imagine-image");

        AssertHeaders(await provider.CreateHeadersAsync(CancellationToken.None));
    }
}
