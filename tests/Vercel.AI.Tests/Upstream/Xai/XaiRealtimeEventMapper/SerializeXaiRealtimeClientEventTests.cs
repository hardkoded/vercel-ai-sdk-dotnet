// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Mapper = global::Vercel.AI.Xai.XaiRealtimeEventMapper;

namespace Vercel.AI.Tests.Upstream.Xai.XaiRealtimeEventMapper;

/// <summary>Port of <c>xai-realtime-event-mapper.test.ts</c> &gt; <c>serializeXaiRealtimeClientEvent</c>.</summary>
public sealed class SerializeXaiRealtimeClientEventTests
{
    private const string Id =
        "packages/xai/src/realtime/xai-realtime-event-mapper.test.ts::serializeXaiRealtimeClientEvent::";

    [Fact]
    [UpstreamTest(
        Id + "drops input-video-append",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Drops_input_video_append()
    {
        Assert.Null(
            Mapper.SerializeXaiRealtimeClientEvent(
                new RealtimeModelV4ClientEvent("input-video-append")
                {
                    Frame = "AA==",
                    MediaType = "image/jpeg",
                }
            )
        );
    }
}
