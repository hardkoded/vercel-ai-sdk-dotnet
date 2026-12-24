// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceVideoModel.ByteDanceVideoModelFixture;

namespace Vercel.AI.Tests.Upstream.ByteDance.ByteDanceVideoModel;

/// <summary>Port of <c>bytedance-video-model.test.ts</c> &gt; <c>ByteDanceVideoModel</c> &gt; <c>providerMetadata</c> &gt; <c>resolvedInputs</c>.</summary>
public sealed class ResolvedInputsTests
{
    private const string Prefix =
        "packages/bytedance/src/bytedance-video-model.test.ts::ByteDanceVideoModel > providerMetadata > resolvedInputs::";

    private const string ReferenceVideo = "https://example.com/reference.mp4";

    private const string ReferenceVideoPart =
        "{\"type\":\"video_url\",\"video_url\":{\"url\":\""
        + ReferenceVideo
        + "\"},\"role\":\"reference_video\"}";

    public static TheoryData<string, VideoModelCall, int> Cases =>
        new()
        {
            { "a text-only request", Start(), 0 },
            {
                "a reference video",
                Start(options: "{\"referenceVideos\":[\"" + ReferenceVideo + "\"]}"),
                1
            },
            {
                "frameImages dropping the reference video",
                Start(
                    frames: Frames(("https://example.com/first.png", "first_frame")),
                    options: "{\"referenceVideos\":[\"" + ReferenceVideo + "\"]}"
                ),
                0
            },
            {
                "an inputReference with a bare video media type",
                Start(references: [VideoModelFile.FromUrl(ReferenceVideo, "video")]),
                1
            },
            {
                "a raw content override with a video_url entry",
                Start(options: "{\"content\":[" + TextPart + "," + ReferenceVideoPart + "]}"),
                1
            },
            {
                "a raw content override replacing the reference video",
                Start(
                    options: "{\"referenceVideos\":[\""
                        + ReferenceVideo
                        + "\"],\"content\":["
                        + TextPart
                        + "]}"
                ),
                0
            },
        };

    [Theory]
    [MemberData(nameof(Cases))]
    [UpstreamTest(
        Prefix + "should count the videos sent for $name",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5dbc429291dd537321cdbc562dbae7b6126890f4"
    )]
    public async Task Should_count_the_videos_sent_for_name(
        string name,
        VideoModelCall call,
        int videoCount
    )
    {
        var start = await VideoModel(VideoHandler())
            .DoStartAsync(call, CancellationToken.None)
            .ConfigureAwait(false);
        var operation = JsonSerializer.Serialize(Assert.IsType<JsonElement>(start.Operation));

        var result = await VideoModel(VideoHandler())
            .DoStatusAsync(Status(operation: operation), CancellationToken.None)
            .ConfigureAwait(false);

        Assert.True(result.Status == "completed", name);
        JsonAssert.Equal(
            result.ProviderMetadata!.Value.GetProperty("bytedance").GetProperty("resolvedInputs"),
            "{\"videoCount\":" + videoCount + "}"
        );
    }
}
