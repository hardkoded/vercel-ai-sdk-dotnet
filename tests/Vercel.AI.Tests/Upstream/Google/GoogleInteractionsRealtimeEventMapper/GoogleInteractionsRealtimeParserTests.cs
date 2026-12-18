// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Google.GoogleInteractionsRealtimeTestSupport;

namespace Vercel.AI.Tests.Upstream.Google.GoogleInteractionsRealtimeEventMapper;

/// <summary>Port of <c>google-interactions-realtime-event-mapper.test.ts</c> &gt; <c>GoogleInteractionsRealtimeParser</c>.</summary>
public sealed class GoogleInteractionsRealtimeParserTests
{
    private const string Id =
        "packages/google/src/realtime/interactions/google-interactions-realtime-event-mapper.test.ts::GoogleInteractionsRealtimeParser::";

    [Theory]
    [InlineData("""{"event_type":"interaction.created","interaction_id":"int-1"}""")]
    [InlineData(
        """{"event_type":"interaction.created","interaction":{"id":"int-1","status":"in_progress"}}"""
    )]
    [InlineData("""{"event_type":"interaction.connected","interaction_id":"int-1"}""")]
    [UpstreamTest(
        Id + "maps $event_type to session-created and session-started",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Maps_event_type_to_session_created_and_session_started(string json)
    {
        var raw = El(json);

        AssertEvents(
            Parser().Parse(raw),
            new RealtimeModelV4ServerEvent("session-created") { SessionId = "int-1", Raw = raw },
            new RealtimeModelV4ServerEvent("session-started") { SessionId = "int-1", Raw = raw }
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "maps interaction.connected without an ID to session-created",
        Coverage = UpstreamCoverage.Covered,
        Note = "A parse always returns a list; upstream returns the bare event for a single result.",
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Maps_interaction_connected_without_an_ID_to_session_created()
    {
        var raw = El("""{"event_type":"interaction.connected"}""");

        AssertEvents(
            Parser("continuous").Parse(raw),
            new RealtimeModelV4ServerEvent("session-created") { Raw = raw }
        );
    }

    [Theory]
    [InlineData("requires_action", "requires_action")]
    [InlineData("completed", "completed")]
    [InlineData("failed", "failed")]
    [InlineData("cancelled", "cancelled")]
    [InlineData("incomplete", "incomplete")]
    [UpstreamTest(
        Id + "closes the open response on status %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Closes_the_open_response_on_status(string status, string expected)
    {
        var parser = Parser();
        parser.Parse("""{"event_type":"interaction.status_update","status":"in_progress"}""");

        AssertMatch(
            parser.ParseOne(
                "{\"event_type\":\"interaction.status_update\",\"status\":\"" + status + "\"}"
            ),
            "response-done",
            responseId: "google-resp-1",
            status: expected
        );
    }

    [Theory]
    [InlineData("queued")]
    [InlineData("requires_continuation")]
    [UpstreamTest(
        Id + "keeps the response open on status %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Keeps_the_response_open_on_status(string status)
    {
        var parser = Parser();
        parser.Parse("""{"event_type":"interaction.status_update","status":"in_progress"}""");

        AssertMatch(
            parser.ParseOne(
                "{\"event_type\":\"interaction.status_update\",\"status\":\"" + status + "\"}"
            ),
            "custom",
            rawType: "interaction.status_update"
        );
        AssertMatch(
            parser.ParseOne("""{"event_type":"interaction.status_update","status":"idle"}"""),
            "response-done",
            responseId: "google-resp-1"
        );
    }

    [Theory]
    [InlineData("interaction.completed", "completed")]
    [InlineData("interaction.cancelled", "cancelled")]
    [InlineData("interaction.canceled", "cancelled")]
    [UpstreamTest(
        Id + "maps %s to session-closed and closes the open response",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Maps_event_type_to_session_closed_and_closes_the_open_response(
        string eventType,
        string reason
    )
    {
        var parser = Parser();
        parser.Parse("""{"event_type":"output.audio.append","data":"AA"}""");
        var raw = El(
            "{\"event_type\":\""
                + eventType
                + "\",\"interaction\":{\"id\":\"int-1\",\"status\":\""
                + reason
                + "\"}}"
        );

        AssertEvents(
            parser.Parse(raw),
            new RealtimeModelV4ServerEvent("audio-done")
            {
                ResponseId = "google-resp-1",
                ItemId = "google-item-1",
                Raw = raw,
            },
            new RealtimeModelV4ServerEvent("response-done")
            {
                ResponseId = "google-resp-1",
                Status = reason,
                Raw = raw,
            },
            new RealtimeModelV4ServerEvent("session-closed")
            {
                SessionId = "int-1",
                Usage = Seconds(0),
                Reason = reason,
                Raw = raw,
            }
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "ignores an intermediate completion that requires continuation",
        Coverage = UpstreamCoverage.Covered,
        Note = "A parse always returns a list; upstream returns the bare event for a single result.",
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Ignores_an_intermediate_completion_that_requires_continuation()
    {
        var raw = El(
            """{"event_type":"interaction.completed","interaction":{"id":"int-1","status":"requires_continuation"}}"""
        );

        AssertEvents(
            Parser().Parse(raw),
            new RealtimeModelV4ServerEvent("custom")
            {
                RawType = "interaction.completed",
                Raw = raw,
            }
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "keeps reconnection notices as custom events",
        Coverage = UpstreamCoverage.Covered,
        Note = "A parse always returns a list; upstream returns the bare event for a single result.",
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Keeps_reconnection_notices_as_custom_events()
    {
        var raw = El("""{"event_type":"interaction.requires_reconnection"}""");

        AssertEvents(
            Parser().Parse(raw),
            new RealtimeModelV4ServerEvent("custom")
            {
                RawType = "interaction.requires_reconnection",
                Raw = raw,
            }
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "records function names for the matching function result",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Records_function_names_for_the_matching_function_result()
    {
        var callNames = CallNames();

        new GoogleInteractionsRealtimeParser(
            GoogleInteractionsRealtimeConversation.Continuous,
            callNames
        ).Parse(
            """{"event_type":"function_call","call_id":"call-1","name":"get_weather","arguments":{}}"""
        );

        Assert.Equal("get_weather", callNames["call-1"]);
    }

    [Theory]
    [InlineData(
        """{"event_type":"error","error":{"code":400,"message":"Bad request"}}""",
        "Bad request",
        "400"
    )]
    [InlineData(
        """{"event_type":"error","message":"Oops","code":"invalid_request"}""",
        "Oops",
        "invalid_request"
    )]
    [InlineData("""{"event_type":"error"}""", "Gemini Live Interactions error", null)]
    [UpstreamTest(
        Id + "maps error frames %#",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Maps_error_frames(string json, string message, string? code)
    {
        var raw = El(json);

        AssertEvents(
            Parser().Parse(raw),
            new RealtimeModelV4ServerEvent("error")
            {
                Message = message,
                Code = code,
                Raw = raw,
            }
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "maps interruptions to speech-started",
        Coverage = UpstreamCoverage.Covered,
        Note = "A parse always returns a list; upstream returns the bare event for a single result.",
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Maps_interruptions_to_speech_started()
    {
        var raw = El("""{"event_type":"output.interrupted"}""");

        AssertEvents(
            Parser().Parse(raw),
            new RealtimeModelV4ServerEvent("speech-started") { Raw = raw }
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "keeps unknown frames as custom events",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Keeps_unknown_frames_as_custom_events()
    {
        var raw = El("""{"event_type":"output.something","value":1}""");

        AssertEvents(
            Parser().Parse(raw),
            new RealtimeModelV4ServerEvent("custom") { RawType = "output.something", Raw = raw }
        );
        AssertMatch(Parser().ParseOne("{}"), "custom", rawType: "unknown");
    }
}
