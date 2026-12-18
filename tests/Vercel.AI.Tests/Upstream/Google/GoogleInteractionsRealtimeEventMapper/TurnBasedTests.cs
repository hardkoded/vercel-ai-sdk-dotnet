// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Google.GoogleInteractionsRealtimeTestSupport;

namespace Vercel.AI.Tests.Upstream.Google.GoogleInteractionsRealtimeEventMapper;

/// <summary>Port of <c>google-interactions-realtime-event-mapper.test.ts</c> &gt; <c>GoogleInteractionsRealtimeParser &gt; turn-based</c>.</summary>
public sealed class TurnBasedTests
{
    private const string Id =
        "packages/google/src/realtime/interactions/google-interactions-realtime-event-mapper.test.ts::GoogleInteractionsRealtimeParser > turn-based::";

    [Fact]
    [UpstreamTest(
        Id + "maps a spoken turn to response, audio and transcript events",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Maps_a_spoken_turn_to_response_audio_and_transcript_events()
    {
        var parser = Parser();
        string[] frames =
        [
            """{"event_type":"interaction.status_update","status":"in_progress"}""",
            """{"event_type":"output.transcript.start","transcript_id":"u1","source":"user"}""",
            """{"event_type":"output.transcript.delta","transcript_id":"u1","source":"user","text":"Hi ","transcription_type":"interim"}""",
            """{"event_type":"output.transcript.delta","transcript_id":"u1","source":"user","text":"Hi"}""",
            """{"event_type":"output.transcript.delta","transcript_id":"u1","source":"user","text":" there"}""",
            """{"event_type":"output.transcript.stop","transcript_id":"u1"}""",
            """{"event_type":"output.audio.start","mime_type":"audio/pcm;rate=24000"}""",
            """{"event_type":"output.audio.append","mime_type":"audio/pcm;rate=24000","data":"AAAA"}""",
            """{"event_type":"output.transcript.start","transcript_id":"m1","source":"model"}""",
            """{"event_type":"output.transcript.delta","transcript_id":"m1","text":"Hello"}""",
            """{"event_type":"output.transcript.stop","transcript_id":"m1"}""",
            """{"event_type":"output.audio.stop"}""",
            """{"event_type":"interaction.status_update","status":"idle"}""",
        ];

        var events = parser.ParseAll(frames);

        AssertEvents(
            events,
            true,
            new RealtimeModelV4ServerEvent("response-created") { ResponseId = "google-resp-1" },
            new RealtimeModelV4ServerEvent("custom") { RawType = "output.transcript.start" },
            new RealtimeModelV4ServerEvent("custom") { RawType = "output.transcript.delta" },
            new RealtimeModelV4ServerEvent("input-transcription-completed")
            {
                ItemId = "google-input-u1",
                Transcript = "Hi",
            },
            new RealtimeModelV4ServerEvent("input-transcription-completed")
            {
                ItemId = "google-input-u1",
                Transcript = "Hi there",
            },
            new RealtimeModelV4ServerEvent("input-transcription-completed")
            {
                ItemId = "google-input-u1",
                Transcript = "Hi there",
            },
            new RealtimeModelV4ServerEvent("custom") { RawType = "output.audio.start" },
            new RealtimeModelV4ServerEvent("audio-delta")
            {
                ResponseId = "google-resp-1",
                ItemId = "google-item-1",
                Delta = "AAAA",
            },
            new RealtimeModelV4ServerEvent("custom") { RawType = "output.transcript.start" },
            new RealtimeModelV4ServerEvent("audio-transcript-delta")
            {
                ResponseId = "google-resp-1",
                ItemId = "google-item-1",
                Delta = "Hello",
            },
            new RealtimeModelV4ServerEvent("audio-transcript-done")
            {
                ResponseId = "google-resp-1",
                ItemId = "google-item-1",
                Transcript = "Hello",
            },
            new RealtimeModelV4ServerEvent("audio-done")
            {
                ResponseId = "google-resp-1",
                ItemId = "google-item-1",
            },
            new RealtimeModelV4ServerEvent("response-done")
            {
                ResponseId = "google-resp-1",
                Status = "completed",
            }
        );
        Assert.All(events, e => Assert.NotNull(e.Raw));
    }

    [Fact]
    [UpstreamTest(
        Id + "opens a response lazily for audio and closes open audio on idle",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Opens_a_response_lazily_for_audio_and_closes_open_audio_on_idle()
    {
        var parser = Parser();

        var opened = parser.Parse("""{"event_type":"output.audio.append","data":"AA"}""");
        Assert.Equal(2, opened.Count);
        AssertMatch(opened[0], "response-created", responseId: "google-resp-1");
        AssertMatch(opened[1], "audio-delta", responseId: "google-resp-1");

        var closed = parser.Parse("""{"event_type":"interaction.status_update","status":"idle"}""");
        Assert.Equal(2, closed.Count);
        AssertMatch(closed[0], "audio-done", responseId: "google-resp-1");
        AssertMatch(closed[1], "response-done", responseId: "google-resp-1");

        AssertMatch(
            parser.ParseOne(
                """{"event_type":"interaction.status_update","status":"in_progress"}"""
            ),
            "response-created",
            responseId: "google-resp-2"
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "keeps idle without an open response and unknown statuses as custom events",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Keeps_idle_without_an_open_response_and_unknown_statuses_as_custom_events()
    {
        var parser = Parser();

        AssertMatch(
            parser.ParseOne("""{"event_type":"interaction.status_update","status":"idle"}"""),
            "custom",
            rawType: "interaction.status_update"
        );
        AssertMatch(
            parser.ParseOne("""{"event_type":"interaction.status_update","status":"waiting"}"""),
            "custom",
            rawType: "interaction.status_update"
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "maps function calls with stringified arguments",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Maps_function_calls_with_stringified_arguments()
    {
        var raw = El(
            """{"event_type":"function_call","call_id":"call-1","name":"get_weather","arguments":{"location":"Paris"}}"""
        );

        AssertEvents(
            Parser().Parse(raw),
            new RealtimeModelV4ServerEvent("response-created")
            {
                ResponseId = "google-resp-1",
                Raw = raw,
            },
            new RealtimeModelV4ServerEvent("function-call-arguments-delta")
            {
                ResponseId = "google-resp-1",
                ItemId = "google-item-1",
                CallId = "call-1",
                Delta = """{"location":"Paris"}""",
                Raw = raw,
            },
            new RealtimeModelV4ServerEvent("function-call-arguments-done")
            {
                ResponseId = "google-resp-1",
                ItemId = "google-item-1",
                CallId = "call-1",
                Name = "get_weather",
                Arguments = """{"location":"Paris"}""",
                Raw = raw,
            }
        );
    }
}
