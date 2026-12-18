// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Google.GoogleInteractionsRealtimeTestSupport;

namespace Vercel.AI.Tests.Upstream.Google.GoogleInteractionsRealtimeEventMapper;

/// <summary>Port of <c>google-interactions-realtime-event-mapper.test.ts</c> &gt; <c>GoogleInteractionsRealtimeParser &gt; continuous</c>.</summary>
public sealed class ContinuousTests
{
    private const string Id =
        "packages/google/src/realtime/interactions/google-interactions-realtime-event-mapper.test.ts::GoogleInteractionsRealtimeParser > continuous::";

    [Fact]
    [UpstreamTest(
        Id + "emits audio chunks and transcripts without turn-based audio events",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Emits_audio_chunks_and_transcripts_without_turn_based_audio_events()
    {
        var parser = Parser("continuous");
        string[] frames =
        [
            """{"event_type":"output.audio.start"}""",
            """{"event_type":"output.audio.append","data":"AAAA"}""",
            """{"event_type":"output.transcript.start","transcript_id":"t1","source":"model"}""",
            """{"event_type":"output.transcript.delta","transcript_id":"t1","text":"Hi"}""",
            """{"event_type":"output.transcript.stop","transcript_id":"t1"}""",
            """{"event_type":"output.transcript.delta","transcript_id":"t2","source":"user","text":"Yo"}""",
            """{"event_type":"output.audio.stop"}""",
            """{"event_type":"function_call","call_id":"c1","name":"f","arguments":{}}""",
        ];

        AssertEvents(
            parser.ParseAll(frames),
            true,
            new RealtimeModelV4ServerEvent("custom") { RawType = "output.audio.start" },
            new RealtimeModelV4ServerEvent("audio-chunk") { Delta = "AAAA" },
            new RealtimeModelV4ServerEvent("custom") { RawType = "output.transcript.start" },
            new RealtimeModelV4ServerEvent("audio-transcript-delta")
            {
                ResponseId = "google-resp-0",
                ItemId = "google-transcript-t1",
                Delta = "Hi",
            },
            new RealtimeModelV4ServerEvent("audio-transcript-done")
            {
                ResponseId = "google-resp-0",
                ItemId = "google-transcript-t1",
                Transcript = "Hi",
            },
            new RealtimeModelV4ServerEvent("input-transcription-completed")
            {
                ItemId = "google-input-t2",
                Transcript = "Yo",
            },
            new RealtimeModelV4ServerEvent("custom") { RawType = "output.audio.stop" },
            new RealtimeModelV4ServerEvent("function-call-arguments-delta")
            {
                ResponseId = "google-resp-0",
                ItemId = "google-item-0",
                CallId = "c1",
                Delta = "{}",
            },
            new RealtimeModelV4ServerEvent("function-call-arguments-done")
            {
                ResponseId = "google-resp-0",
                ItemId = "google-item-0",
                CallId = "c1",
                Name = "f",
                Arguments = "{}",
            }
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "maps status updates to synthetic responses",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Maps_status_updates_to_synthetic_responses()
    {
        var parser = Parser("continuous");

        AssertMatch(
            parser.ParseOne(
                """{"event_type":"interaction.status_update","status":"in_progress"}"""
            ),
            "response-created",
            responseId: "google-resp-1"
        );
        AssertMatch(
            parser.ParseOne("""{"event_type":"interaction.status_update","status":"idle"}"""),
            "response-done",
            responseId: "google-resp-1"
        );
    }
}
