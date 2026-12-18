// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Google.GoogleInteractionsRealtimeTestSupport;

namespace Vercel.AI.Tests.Upstream.Google.GoogleInteractionsRealtimeEventMapper;

/// <summary>Port of <c>google-interactions-realtime-event-mapper.test.ts</c> &gt; <c>GoogleInteractionsRealtimeParser &gt; batched frames</c>.</summary>
public sealed class BatchedFramesTests
{
    private const string Id =
        "packages/google/src/realtime/interactions/google-interactions-realtime-event-mapper.test.ts::GoogleInteractionsRealtimeParser > batched frames::";

    [Fact]
    [UpstreamTest(
        Id + "parses each event of a turn-based batch in order with its own raw payload",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Parses_each_event_of_a_turn_based_batch_in_order_with_its_own_raw_payload()
    {
        const string created = """{"event_type":"interaction.created","interaction_id":"int-1"}""";
        const string audio = """{"event_type":"output.audio.append","data":"AAAA"}""";
        const string transcript =
            """{"event_type":"output.transcript.delta","transcript_id":"m1","source":"model","text":"Hi"}""";
        const string call =
            """{"event_type":"function_call","call_id":"call-1","name":"get_weather","arguments":{"location":"Paris"}}""";
        const string idle = """{"event_type":"interaction.status_update","status":"idle"}""";
        const string completed =
            """{"event_type":"interaction.completed","interaction":{"id":"int-1","status":"completed"}}""";
        var parser = Parser();

        var events = parser.Parse(
            "{\"ack_input_seq_num\":3,\"events\":["
                + string.Join(",", created, audio, transcript, call, idle, completed)
                + "]}"
        );

        AssertEvents(
            events,
            new RealtimeModelV4ServerEvent("session-created")
            {
                SessionId = "int-1",
                Raw = El(created),
            },
            new RealtimeModelV4ServerEvent("session-started")
            {
                SessionId = "int-1",
                Raw = El(created),
            },
            new RealtimeModelV4ServerEvent("response-created")
            {
                ResponseId = "google-resp-1",
                Raw = El(audio),
            },
            new RealtimeModelV4ServerEvent("audio-delta")
            {
                ResponseId = "google-resp-1",
                ItemId = "google-item-1",
                Delta = "AAAA",
                Raw = El(audio),
            },
            new RealtimeModelV4ServerEvent("audio-transcript-delta")
            {
                ResponseId = "google-resp-1",
                ItemId = "google-item-1",
                Delta = "Hi",
                Raw = El(transcript),
            },
            new RealtimeModelV4ServerEvent("function-call-arguments-delta")
            {
                ResponseId = "google-resp-1",
                ItemId = "google-item-1",
                CallId = "call-1",
                Delta = """{"location":"Paris"}""",
                Raw = El(call),
            },
            new RealtimeModelV4ServerEvent("function-call-arguments-done")
            {
                ResponseId = "google-resp-1",
                ItemId = "google-item-1",
                CallId = "call-1",
                Name = "get_weather",
                Arguments = """{"location":"Paris"}""",
                Raw = El(call),
            },
            new RealtimeModelV4ServerEvent("audio-done")
            {
                ResponseId = "google-resp-1",
                ItemId = "google-item-1",
                Raw = El(idle),
            },
            new RealtimeModelV4ServerEvent("response-done")
            {
                ResponseId = "google-resp-1",
                Status = "completed",
                Raw = El(idle),
            },
            new RealtimeModelV4ServerEvent("session-closed")
            {
                SessionId = "int-1",
                Usage = Seconds(0),
                Reason = "completed",
                Raw = El(completed),
            }
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "parses a continuous batch and keeps state across frames",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Parses_a_continuous_batch_and_keeps_state_across_frames()
    {
        var parser = Parser("continuous");
        parser.Parse(
            """{"events":[{"event_type":"output.transcript.start","transcript_id":"u1","source":"user"},{"event_type":"output.transcript.delta","transcript_id":"u1","text":"Hel"}]}"""
        );

        var events = parser.Parse(
            """{"events":[{"event_type":"output.audio.append","data":"BBBB"},{"event_type":"output.transcript.delta","transcript_id":"u1","text":"lo"},{"event_type":"output.transcript.stop","transcript_id":"u1"}]}"""
        );

        AssertEvents(
            events,
            true,
            new RealtimeModelV4ServerEvent("audio-chunk") { Delta = "BBBB" },
            new RealtimeModelV4ServerEvent("input-transcription-completed")
            {
                ItemId = "google-input-u1",
                Transcript = "Hello",
            },
            new RealtimeModelV4ServerEvent("input-transcription-completed")
            {
                ItemId = "google-input-u1",
                Transcript = "Hello",
            }
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "returns a single event for a one-event batch and nothing for an empty batch",
        Coverage = UpstreamCoverage.Covered,
        Note = "A parse always returns a list; upstream returns the bare event for a one-event batch.",
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Returns_a_single_event_for_a_one_event_batch_and_nothing_for_an_empty_batch()
    {
        var raw = El("""{"event_type":"interaction.requires_reconnection"}""");
        var parser = Parser();

        AssertEvents(
            parser.Parse("""{"events":[{"event_type":"interaction.requires_reconnection"}]}"""),
            new RealtimeModelV4ServerEvent("custom")
            {
                RawType = "interaction.requires_reconnection",
                Raw = raw,
            }
        );
        Assert.Empty(parser.Parse("""{"events":[]}"""));
    }

    [Fact]
    [UpstreamTest(
        Id + "sums usage_update deltas delivered inside a batch",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Sums_usage_update_deltas_delivered_inside_a_batch()
    {
        var events = Parser()
            .Parse(
                """{"events":[{"event_type":"interaction.status_update","status":"in_progress"},{"event_type":"usage_update","usage":{"total_input_tokens":7,"total_output_tokens":3}},{"event_type":"interaction.status_update","status":"idle"}]}"""
            );

        Assert.Equal(3, events.Count);
        AssertMatch(events[0], "response-created");
        AssertMatch(events[1], "custom", rawType: "usage_update");
        AssertMatch(events[2], "response-done");
        AssertUsage(events[2].Usage, inputTokens: 7, outputTokens: 3);
    }
}
