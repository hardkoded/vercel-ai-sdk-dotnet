// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Google.GoogleInteractionsRealtimeTestSupport;

namespace Vercel.AI.Tests.Upstream.Google.GoogleInteractionsRealtimeEventMapper;

/// <summary>Port of <c>google-interactions-realtime-event-mapper.test.ts</c> &gt; <c>GoogleInteractionsRealtimeParser &gt; usage</c>.</summary>
public sealed class UsageTests
{
    private const string Id =
        "packages/google/src/realtime/interactions/google-interactions-realtime-event-mapper.test.ts::GoogleInteractionsRealtimeParser > usage::";

    private const string UsageJson = """
        {
          "total_input_tokens":100,
          "total_output_tokens":40,
          "total_thought_tokens":5,
          "total_tool_use_tokens":3,
          "total_cached_tokens":20,
          "input_tokens_by_modality":[
            {"modality":"AUDIO","tokens":70},
            {"modality":"TEXT","tokens":25},
            {"modality":"IMAGE","tokens":5}
          ],
          "output_tokens_by_modality":[{"modality":"audio","tokens":40}],
          "cached_tokens_by_modality":[{"modality":"TEXT","tokens":20}]
        }
        """;

    private const string UsageFields = """
        "total_input_tokens":100,
        "total_output_tokens":40,
        "total_thought_tokens":5,
        "total_tool_use_tokens":3,
        "total_cached_tokens":20,
        "input_tokens_by_modality":[
          {"modality":"AUDIO","tokens":70},
          {"modality":"TEXT","tokens":25},
          {"modality":"IMAGE","tokens":5}
        ],
        "output_tokens_by_modality":[{"modality":"audio","tokens":40}],
        "cached_tokens_by_modality":[{"modality":"TEXT","tokens":20}]
        """;

    private const string InProgress =
        """{"event_type":"interaction.status_update","status":"in_progress"}""";

    private const string Idle = """{"event_type":"interaction.status_update","status":"idle"}""";

    [Fact]
    [UpstreamTest(
        Id + "sums usage_update deltas onto the response-done of the open response",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Sums_usage_update_deltas_onto_the_response_done_of_the_open_response()
    {
        var parser = Parser();
        parser.Parse(InProgress);

        AssertMatch(
            parser.ParseOne("{\"event_type\":\"usage_update\",\"usage\":" + UsageJson + "}"),
            "custom",
            rawType: "usage_update"
        );
        parser.Parse(
            """{"event_type":"usage_update","usage":{"total_input_tokens":10,"total_output_tokens":2}}"""
        );
        var done = parser.ParseOne(Idle);
        AssertMatch(done, "response-done");
        AssertUsage(
            done.Usage,
            inputTokens: 113,
            outputTokens: 47,
            cachedInputTokens: 20,
            inputTextTokens: 25,
            inputAudioTokens: 70,
            outputAudioTokens: 40,
            cachedInputTextTokens: 20
        );
        parser.Parse(InProgress);
        Assert.Null(parser.ParseOne(Idle).Usage);
    }

    [Fact]
    [UpstreamTest(
        Id + "accepts usage_update token fields at the top level",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Accepts_usage_update_token_fields_at_the_top_level()
    {
        var parser = Parser();
        parser.Parse(InProgress);
        parser.Parse("{\"event_type\":\"usage_update\"," + UsageFields + "}");

        var done = parser.ParseOne(Idle);

        AssertMatch(done, "response-done");
        AssertUsage(
            done.Usage,
            inputTokens: 103,
            outputTokens: 45,
            cachedInputTokens: 20,
            inputTextTokens: 25,
            inputAudioTokens: 70,
            outputAudioTokens: 40,
            cachedInputTextTokens: 20
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "emits a usage_update outside a response as a custom usage event",
        Coverage = UpstreamCoverage.Covered,
        Note = "A parse always returns a list; upstream returns the bare event for a single result.",
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Emits_a_usage_update_outside_a_response_as_a_custom_usage_event()
    {
        var raw = El("{\"event_type\":\"usage_update\",\"usage\":" + UsageJson + "}");

        AssertEvents(
            Parser().Parse(raw),
            new RealtimeModelV4ServerEvent("custom")
            {
                RawType = "usage_update",
                Usage = MappedUsage(),
                Raw = raw,
            }
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "keeps cumulative token usage on status updates in raw",
        Coverage = UpstreamCoverage.Covered,
        Note = "A parse always returns a list; upstream returns the bare event for a single result.",
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Keeps_cumulative_token_usage_on_status_updates_in_raw()
    {
        var parser = Parser();
        parser.Parse(InProgress);
        var raw = El(
            "{\"event_type\":\"interaction.status_update\",\"status\":\"idle\",\"usage\":"
                + UsageJson
                + "}"
        );

        AssertEvents(
            parser.Parse(raw),
            new RealtimeModelV4ServerEvent("response-done")
            {
                ResponseId = "google-resp-1",
                Status = "completed",
                Raw = raw,
            }
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "reports cumulative session time as session-usage",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Reports_cumulative_session_time_as_session_usage()
    {
        var raw = El(
            """{"event_type":"interaction.status_update","status":"in_progress","usage":{"total_audio_seconds":30,"total_audio_video_seconds":12.5,"total_thought_tokens":100}}"""
        );

        AssertEvents(
            Parser("continuous").Parse(raw),
            new RealtimeModelV4ServerEvent("response-created")
            {
                ResponseId = "google-resp-1",
                Raw = raw,
            },
            new RealtimeModelV4ServerEvent("session-usage") { Usage = Seconds(42.5), Raw = raw }
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "reports final session time on session-closed",
        Coverage = UpstreamCoverage.Covered,
        Note = "A parse always returns a list; upstream returns the bare event for a single result.",
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Reports_final_session_time_on_session_closed()
    {
        var raw = El(
            """{"event_type":"interaction.completed","interaction":{"id":"int-1","status":"completed","usage":{"total_audio_seconds":60}}}"""
        );

        AssertEvents(
            Parser("continuous").Parse(raw),
            new RealtimeModelV4ServerEvent("session-closed")
            {
                SessionId = "int-1",
                Usage = Seconds(60),
                Reason = "completed",
                Raw = raw,
            }
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "leaves unrecognized usage shapes in raw",
        Coverage = UpstreamCoverage.Covered,
        Note = "A parse always returns a list; upstream returns the bare event for a single result.",
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Leaves_unrecognized_usage_shapes_in_raw()
    {
        var raw = El(
            """{"event_type":"usage_update","usage_metadata":{"promptTokenCount":1},"usage":{"tokens":3}}"""
        );

        AssertEvents(
            Parser().Parse(raw),
            new RealtimeModelV4ServerEvent("custom") { RawType = "usage_update", Raw = raw }
        );
    }
}
