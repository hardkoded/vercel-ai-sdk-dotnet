// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceFixture;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceVideoModel.ByteDanceVideoModelFixture;

namespace Vercel.AI.Tests.Upstream.ByteDance.ByteDanceVideoModel;

/// <summary>Port of <c>bytedance-video-model.test.ts</c> &gt; <c>ByteDanceVideoModel</c> &gt; <c>Image-to-Video</c>.</summary>
public sealed class ImageToVideoTests
{
    private const string Prefix =
        "packages/bytedance/src/bytedance-video-model.test.ts::ByteDanceVideoModel > Image-to-Video::";

    [Fact]
    [UpstreamTest(
        Prefix + "should send image_url with file data",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_image_url_with_file_data()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(
                Start(image: VideoModelFile.FromFile(PngBytes, "image/png")),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            Body(handler),
            "{\"model\":\""
                + VideoModelId
                + "\",\"content\":["
                + TextPart
                + ",{\"type\":\"image_url\",\"image_url\":{\"url\":\""
                + PngDataUri
                + "\"}}]}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send image_url with URL-based image",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_image_url_with_URL_based_image()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(
                Start(image: VideoModelFile.FromUrl("https://example.com/input-image.png")),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            Body(handler),
            "{\"model\":\""
                + VideoModelId
                + "\",\"content\":["
                + TextPart
                + ",{\"type\":\"image_url\",\"image_url\":{\"url\":\"https://example.com/input-image.png\"}}]}"
        );
    }
}
