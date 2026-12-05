// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.RegularExpressions;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel;

/// <summary>Port of <c>amazon-bedrock-chat-language-model.test.ts</c> &gt; <c>supportedUrls</c>.</summary>
public sealed class SupportedUrlsTests
{
    [Fact]
    [UpstreamTest(
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::supportedUrls::should support S3 URLs for image and video parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_support_S3_URLs_for_image_and_video_parts()
    {
        var model = BedrockStreamSupport.CreateModel(new BedrockRecordingHandler("{}"));

        Assert.Equal(2, model.SupportedUrls.Count);
        Assert.Equal("^s3://", model.SupportedUrls["image/*"]);
        Assert.Equal("^s3://", model.SupportedUrls["video/*"]);
        Assert.Matches(new Regex(model.SupportedUrls["image/*"]), "s3://bucket/key.png");
    }
}
