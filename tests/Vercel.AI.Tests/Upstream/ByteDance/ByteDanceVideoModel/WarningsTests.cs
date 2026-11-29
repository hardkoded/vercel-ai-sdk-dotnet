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

/// <summary>Port of <c>bytedance-video-model.test.ts</c> &gt; <c>ByteDanceVideoModel</c> &gt; <c>warnings</c>.</summary>
public sealed class WarningsTests
{
    private const string Prefix =
        "packages/bytedance/src/bytedance-video-model.test.ts::ByteDanceVideoModel > warnings::";

    [Fact]
    [UpstreamTest(Prefix + "should warn when fps is provided", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_warn_when_fps_is_provided()
    {
        var result = await VideoModel(VideoHandler())
            .DoStartAsync(Start(fps: 30), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "unsupported"
            && warning.Feature == "fps"
            && warning.Details
                == "ByteDance video models do not support custom FPS. Frame rate is fixed at 24 fps."
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should warn when n > 1", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_warn_when_n__1()
    {
        var result = await VideoModel(VideoHandler())
            .DoStartAsync(Start(n: 3), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "unsupported"
            && warning.Feature == "n"
            && warning.Details
                == "ByteDance video models do not support generating multiple videos per call. Only 1 video will be generated."
        );
    }
}
