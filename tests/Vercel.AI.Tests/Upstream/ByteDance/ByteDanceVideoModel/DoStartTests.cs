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

/// <summary>Port of <c>bytedance-video-model.test.ts</c> &gt; <c>ByteDanceVideoModel</c> &gt; <c>doStart</c>.</summary>
public sealed class DoStartTests
{
    private const string Prefix =
        "packages/bytedance/src/bytedance-video-model.test.ts::ByteDanceVideoModel > doStart::";

    [Fact]
    [UpstreamTest(
        Prefix + "should pass the correct parameters including prompt",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_the_correct_parameters_including_prompt()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(Start(), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(""));
    }

    [Fact]
    [UpstreamTest(Prefix + "should pass seed when provided", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_seed_when_provided()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(Start(seed: 42), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"seed\":42"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass seed when it is 0",
        Coverage = UpstreamCoverage.Covered,
        Commit = "ef2dfb5e9fb7b72287b226eba8b743f809414172"
    )]
    public async Task Should_pass_seed_when_it_is_0()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(Start(seed: 0), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"seed\":0"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass aspect ratio when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_aspect_ratio_when_provided()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(Start(aspectRatio: "16:9"), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"ratio\":\"16:9\""));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass an adaptive aspect ratio through unchanged",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_an_adaptive_aspect_ratio_through_unchanged()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(Start(aspectRatio: "adaptive"), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"ratio\":\"adaptive\""));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass duration when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_duration_when_provided()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(Start(duration: 5.0), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"duration\":5"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map WxH resolution to API format",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_WxH_resolution_to_API_format()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(Start(resolution: "1920x1080"), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"resolution\":\"1080p\""));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map 720p resolution correctly",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_720p_resolution_correctly()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(Start(resolution: "1280x720"), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"resolution\":\"720p\""));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map 480p resolution correctly",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_480p_resolution_correctly()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(Start(resolution: "864x480"), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"resolution\":\"480p\""));
    }

    [Theory]
    [InlineData("3840x2160", "4k")]
    [InlineData("2160x3840", "4k")]
    [InlineData("3326x2494", "4k")]
    [InlineData("2494x3326", "4k")]
    [InlineData("2880x2880", "4k")]
    [InlineData("4398x1886", "4k")]
    [InlineData("854x480", "480p")]
    [InlineData("480x854", "480p")]
    [UpstreamTest(Prefix + "should map %s resolution to %s", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_map_resolution_to_level(string resolution, string level)
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(Start(resolution: resolution), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"resolution\":\"" + level + "\""));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass through unmapped resolution values",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_through_unmapped_resolution_values()
    {
        var handler = VideoHandler();
        await VideoModel(handler)
            .DoStartAsync(Start(resolution: "640x480"), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(Body(handler), StartBody(",\"resolution\":\"640x480\""));
    }

    [Fact]
    [UpstreamTest(Prefix + "should pass headers", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_headers()
    {
        var handler = VideoHandler();
        var model = VideoModel(handler, configure: options =>
            options.Headers["Custom-Provider-Header"] = "provider-header-value"
        );
        await model
            .DoStartAsync(
                Start(
                    headers: new Dictionary<string, string>
                    {
                        ["Custom-Request-Header"] = "request-header-value",
                    }
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        Assert.Equal("application/json", handler.Calls[0].Header("Content-Type"));
        Assert.Equal("provider-header-value", handler.Calls[0].Header("Custom-Provider-Header"));
        Assert.Equal("request-header-value", handler.Calls[0].Header("Custom-Request-Header"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return operation with taskId",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_operation_with_taskId()
    {
        var result = await VideoModel(VideoHandler())
            .DoStartAsync(Start(), CancellationToken.None)
            .ConfigureAwait(false);
        JsonAssert.Equal(
            Assert.IsType<JsonElement>(result.Operation),
            "{\"taskId\":\"test-task-id-123\",\"resolvedInputs\":{\"videoCount\":0}}"
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should return warnings array", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_return_warnings_array()
    {
        Assert.Empty(
            (
                await VideoModel(VideoHandler())
                    .DoStartAsync(Start(), CancellationToken.None)
                    .ConfigureAwait(false)
            ).Warnings
        );
    }
}
