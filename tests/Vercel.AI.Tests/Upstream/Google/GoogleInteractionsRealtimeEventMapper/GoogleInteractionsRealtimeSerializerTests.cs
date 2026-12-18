// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Google.GoogleInteractionsRealtimeTestSupport;

namespace Vercel.AI.Tests.Upstream.Google.GoogleInteractionsRealtimeEventMapper;

/// <summary>Port of <c>google-interactions-realtime-event-mapper.test.ts</c> &gt; <c>GoogleInteractionsRealtimeSerializer</c>.</summary>
public sealed class GoogleInteractionsRealtimeSerializerTests
{
    private const string Id =
        "packages/google/src/realtime/interactions/google-interactions-realtime-event-mapper.test.ts::GoogleInteractionsRealtimeSerializer::";

    public static TheoryData<string> Conversations => ["turn-based", "continuous"];

    public static TheoryData<string> RejectedEvents =>
        ["session-start", "input-audio-mute", "input-audio-unmute", "context-append"];

    private static RealtimeModelV4ClientEvent FunctionOutput(string? name, string output)
    {
        return new RealtimeModelV4ClientEvent("conversation-item-create")
        {
            Item = new RealtimeModelV4ConversationItem("function-call-output")
            {
                CallId = "call-1",
                Name = name,
                Output = output,
            },
        };
    }

    private static RealtimeModelV4ClientEvent TextMessage()
    {
        return new RealtimeModelV4ClientEvent("conversation-item-create")
        {
            Item = new RealtimeModelV4ConversationItem("text-message")
            {
                Role = "user",
                Text = "Hi",
            },
        };
    }

    [Theory]
    [MemberData(nameof(Conversations))]
    [UpstreamTest(
        Id + "maps audio and video input (%s)",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Maps_audio_and_video_input(string conversation)
    {
        var serializer = Started(Conversation(conversation));

        GoogleTestSupport.JsonEqual(
            serializer.Serialize(
                new RealtimeModelV4ClientEvent("input-audio-append") { Audio = "AA==" }
            ),
            """{"event_type":"input.audio.append","data":"AA=="}"""
        );
        GoogleTestSupport.JsonEqual(
            serializer.Serialize(
                new RealtimeModelV4ClientEvent("input-video-append")
                {
                    Frame = "jpeg",
                    MediaType = "image/jpeg",
                    EventId = "frame-1",
                }
            ),
            """{"event_type":"input.video.append","mime_type":"image/jpeg","data":"jpeg"}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "brackets manual turns with activity start and end",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Brackets_manual_turns_with_activity_start_and_end()
    {
        var serializer = Started(
            GoogleInteractionsRealtimeConversation.TurnBased,
            DisabledTurnDetection()
        );

        GoogleTestSupport.JsonEqual(
            serializer.Serialize(new RealtimeModelV4ClientEvent("input-audio-clear")),
            """{"event_type":"input.audio.activity_start"}"""
        );
        GoogleTestSupport.JsonEqual(
            serializer.Serialize(
                new RealtimeModelV4ClientEvent("input-audio-append") { Audio = "AA==" }
            ),
            """{"event_type":"input.audio.append","data":"AA=="}"""
        );
        GoogleTestSupport.JsonEqual(
            serializer.Serialize(new RealtimeModelV4ClientEvent("input-audio-commit")),
            """{"event_type":"input.audio.activity_end"}"""
        );
    }

    [Theory]
    [MemberData(nameof(Conversations))]
    [UpstreamTest(
        Id + "drops turn commands under automatic turn detection (%s)",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Drops_turn_commands_under_automatic_turn_detection(string conversation)
    {
        var serializer = Started(Conversation(conversation));

        foreach (
            var type in new[]
            {
                "input-audio-commit",
                "input-audio-clear",
                "response-create",
                "response-cancel",
            }
        )
        {
            Assert.Null(serializer.Serialize(new RealtimeModelV4ClientEvent(type)));
        }

        Assert.Null(
            serializer.Serialize(
                new RealtimeModelV4ClientEvent("conversation-item-truncate")
                {
                    ItemId = "i",
                    ContentIndex = 0,
                    AudioEndMs = 10,
                }
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "sends text turns in turn-based conversations",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Sends_text_turns_in_turn_based_conversations()
    {
        GoogleTestSupport.JsonEqual(
            Started().Serialize(TextMessage()),
            """{"event_type":"input","content":[{"type":"text","text":"Hi"}]}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "rejects text turns in continuous conversations",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Rejects_text_turns_in_continuous_conversations()
    {
        var error = Assert.Throws<UnsupportedFunctionalityException>(() =>
            Started(GoogleInteractionsRealtimeConversation.Continuous).Serialize(TextMessage())
        );

        Assert.Matches("text input", error.Message);
    }

    [Theory]
    [MemberData(nameof(Conversations))]
    [UpstreamTest(
        Id + "rejects audio message items (%s)",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Rejects_audio_message_items(string conversation)
    {
        var error = Assert.Throws<UnsupportedFunctionalityException>(() =>
            Started(Conversation(conversation))
                .Serialize(
                    new RealtimeModelV4ClientEvent("conversation-item-create")
                    {
                        Item = new RealtimeModelV4ConversationItem("audio-message")
                        {
                            Role = "user",
                            Audio = "AA==",
                        },
                    }
                )
        );

        Assert.Matches("audio message", error.Message);
    }

    [Theory]
    [InlineData("""{"temperature":"66F"}""", """{"temperature":"66F"}""")]
    [InlineData("sunny", """{"output":"sunny"}""")]
    [InlineData("[1,2]", """{"output":[1,2]}""")]
    [InlineData("42", """{"output":42}""")]
    [UpstreamTest(
        Id + "serializes function output %s as a function result",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Serializes_function_output_as_a_function_result(string output, string result)
    {
        GoogleTestSupport.JsonEqual(
            Started().Serialize(FunctionOutput("get_weather", output)),
            """{"event_type":"function_result","call_id":"call-1","name":"get_weather","is_error":false,"result":"""
                + result
                + "}"
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "omits the function name when the output has none",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Omits_the_function_name_when_the_output_has_none()
    {
        GoogleTestSupport.JsonEqual(
            Started(GoogleInteractionsRealtimeConversation.Continuous)
                .Serialize(FunctionOutput(null, "{}")),
            """{"event_type":"function_result","call_id":"call-1","is_error":false,"result":{}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "uses the function name from the matching call when the output has none",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Uses_the_function_name_from_the_matching_call_when_the_output_has_none()
    {
        var callNames = CallNames();
        callNames["call-1"] = "get_weather";
        var serializer = new GoogleInteractionsRealtimeSerializer(
            "test-model",
            GoogleInteractionsRealtimeConversation.TurnBased,
            callNames
        );

        JsonMatches(
            serializer.Serialize(FunctionOutput(null, "{}")),
            """{"call_id":"call-1","name":"get_weather"}"""
        );
    }

    [Theory]
    [MemberData(nameof(Conversations))]
    [UpstreamTest(
        Id + "completes the interaction on session-close (%s)",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Completes_the_interaction_on_session_close(string conversation)
    {
        GoogleTestSupport.JsonEqual(
            Started(Conversation(conversation))
                .Serialize(new RealtimeModelV4ClientEvent("session-close")),
            """{"event_type":"interaction.complete"}"""
        );
    }

    [Theory]
    [MemberData(nameof(RejectedEvents))]
    [UpstreamTest(
        Id + "rejects $type",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Rejects_type(string type)
    {
        var clientEvent = new RealtimeModelV4ClientEvent(type)
        {
            Config = type == "session-start" ? new RealtimeModelV4SessionConfig() : null,
            Content = type == "context-append" ? "x" : null,
        };

        var error = Assert.Throws<UnsupportedFunctionalityException>(() =>
            Started().Serialize(clientEvent)
        );

        Assert.Contains(
            "Gemini Live Interactions API client event: " + type,
            error.Message,
            StringComparison.Ordinal
        );
    }
}
