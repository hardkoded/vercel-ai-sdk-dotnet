// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using static Vercel.AI.Tests.Upstream.Alibaba.AlibabaChatLanguageModelTests.AlibabaChatTestSupport;

namespace Vercel.AI.Tests.Upstream.Alibaba.AlibabaChatLanguageModelTests;

/// <summary>Port of <c>alibaba-chat-language-model.test.ts</c> &gt; <c>supportedUrls</c>.</summary>
public sealed class SupportedUrlsTests
{
    [Fact]
    [UpstreamTest(
        "packages/alibaba/src/alibaba-chat-language-model.test.ts::supportedUrls::should pass http(s) URLs for audio, image, and video parts to Alibaba",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_pass_http_s_URLs_for_audio_image_and_video_parts_to_Alibaba()
    {
        var model = Model(new RequestCaptureHandler());

        Assert.Equal(3, model.SupportedUrls.Count);
        Assert.Equal("^https?://.*\\z", model.SupportedUrls["audio/*"]);
        Assert.Equal("^https?://.*\\z", model.SupportedUrls["image/*"]);
        Assert.Equal("^https?://.*\\z", model.SupportedUrls["video/*"]);
    }
}
