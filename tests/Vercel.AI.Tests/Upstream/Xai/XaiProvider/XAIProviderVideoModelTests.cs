// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAICompatible;
using static Vercel.AI.Tests.Upstream.Xai.XaiProvider.XaiProviderTestSupport;
using XaiVideoType = Vercel.AI.Xai.XaiVideoModel;

namespace Vercel.AI.Tests.Upstream.Xai.XaiProvider;

/// <summary>Port of <c>xai-provider.test.ts</c> &gt; <c>xAIProvider &gt; videoModel</c>.</summary>
public sealed class XAIProviderVideoModelTests
{
    private const string Suite =
        "packages/xai/src/xai-provider.test.ts::xAIProvider > videoModel::";

    [Fact]
    [UpstreamTest(
        Suite + "should construct a video model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_construct_a_video_model_with_correct_configuration()
    {
        var provider = Create();

        var model = provider.VideoModel("grok-imagine-video");

        Assert.IsType<XaiVideoType>(model);
        Assert.Equal("grok-imagine-video", model.ModelId);
        Assert.Equal("xai.video", model.Provider);
        Assert.Equal(DefaultBaseUrl, provider.Options.BaseUrl);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should use custom baseURL for video model",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_custom_baseURL_for_video_model()
    {
        var provider = Create(CustomBaseUrl);

        provider.VideoModel("grok-imagine-video");

        Assert.Equal(CustomBaseUrl, provider.Options.BaseUrl);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should pass custom headers to video model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_custom_headers_to_video_model()
    {
        var provider = Create(
            headers: new Dictionary<string, string?> { ["Custom-Header"] = "test-value" }
        );

        provider.VideoModel("grok-imagine-video");

        AssertHeaders(await provider.CreateHeadersAsync(CancellationToken.None));
    }

    [Fact]
    [UpstreamTest(
        Suite + "should create a video model via .video() alias",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_a_video_model_via_video_alias()
    {
        var provider = Create();

        var model = provider.Video("grok-imagine-video");

        Assert.IsType<XaiVideoType>(model);
        Assert.Equal("grok-imagine-video", model.ModelId);
    }
}
