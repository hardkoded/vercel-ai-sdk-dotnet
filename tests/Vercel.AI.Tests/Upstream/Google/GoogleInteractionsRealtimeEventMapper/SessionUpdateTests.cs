// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.Google.GoogleInteractionsRealtimeTestSupport;
using Mapper = global::Vercel.AI.Google.GoogleInteractionsRealtimeEventMapper;

namespace Vercel.AI.Tests.Upstream.Google.GoogleInteractionsRealtimeEventMapper;

/// <summary>Port of <c>google-interactions-realtime-event-mapper.test.ts</c> &gt; <c>GoogleInteractionsRealtimeSerializer &gt; session-update</c>.</summary>
public sealed class SessionUpdateTests
{
    private const string Id =
        "packages/google/src/realtime/interactions/google-interactions-realtime-event-mapper.test.ts::GoogleInteractionsRealtimeSerializer > session-update::";

    private const GoogleInteractionsRealtimeConversation TurnBased =
        GoogleInteractionsRealtimeConversation.TurnBased;

    private const GoogleInteractionsRealtimeConversation Continuous =
        GoogleInteractionsRealtimeConversation.Continuous;

    public static TheoryData<RealtimeModelV4SessionConfig, string> UnsupportedAudioFormats =>
        new()
        {
            {
                new RealtimeModelV4SessionConfig { InputAudioFormatType = "audio/pcmu" },
                "input audio format"
            },
            {
                new RealtimeModelV4SessionConfig
                {
                    OutputAudioFormatType = "audio/pcm",
                    OutputAudioFormatRate = 16000,
                },
                "output audio format"
            },
        };

    public static TheoryData<RealtimeModelV4SessionConfig, string> OtherMidSessionChanges =>
        new()
        {
            {
                new RealtimeModelV4SessionConfig { Voice = "Puck" },
                "voice"
            },
            { DisabledTurnDetection(), "turnDetection" },
            {
                new RealtimeModelV4SessionConfig
                {
                    ProviderOptions = OperationJson.ToDictionary(
                        GoogleOptions("""{"language":"en-GB"}""")
                    ),
                },
                @"providerOptions\.google\.language"
            },
        };

    public static TheoryData<RealtimeModelV4SessionConfig, string> OtherContinuousChanges =>
        new()
        {
            {
                new RealtimeModelV4SessionConfig { Instructions = "B" },
                "instructions; only custom function tools"
            },
            {
                new RealtimeModelV4SessionConfig
                {
                    ProviderOptions = OperationJson.ToDictionary(
                        GoogleOptions("""{"googleSearch":true}""")
                    ),
                },
                @"providerOptions\.google\.googleSearch; only custom function tools"
            },
        };

    [Fact]
    [UpstreamTest(
        Id + "creates the interaction with store false and the model path",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Creates_the_interaction_with_store_false_and_the_model_path()
    {
        var serializer = new GoogleInteractionsRealtimeSerializer("test-model", TurnBased);

        GoogleTestSupport.JsonEqual(
            serializer.Serialize(Update()),
            """{"event_type":"interaction.create","model":"test-model","store":false}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "maps instructions, voice, language, tools, search, thinking and audio settings",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Maps_instructions_voice_language_tools_search_thinking_and_audio_settings()
    {
        var serializer = new GoogleInteractionsRealtimeSerializer("test-model", TurnBased);

        var result = serializer.Serialize(
            Update(
                new RealtimeModelV4SessionConfig
                {
                    Instructions = "Be brief.",
                    Voice = "Kore",
                    Tools = [WeatherTool],
                    TurnDetection = new RealtimeModelV4TurnDetection { Type = "disabled" },
                    InputAudioFormatType = "audio/pcm",
                    InputAudioFormatRate = 24000,
                    OutputAudioFormatType = "audio/pcm",
                    OutputAudioFormatRate = 24000,
                    ProviderOptions = OperationJson.ToDictionary(
                        GoogleOptions(
                            """{"language":"en-US","googleSearch":true,"thinkingConfig":{"thinkingLevel":"minimal"}}"""
                        )
                    ),
                }
            )
        );

        GoogleTestSupport.JsonEqual(
            result,
            """
            {
              "event_type":"interaction.create",
              "model":"test-model",
              "store":false,
              "system_instruction":"Be brief.",
              "tools":[
            """
                + ToolJson
                + """
                ,{"type":"google_search"}],
                  "generation_config":{
                    "speech_config":[{"voice":"Kore","language":"en-US"}],
                    "thinking_level":"minimal",
                    "audio_config":{"vad_mode":"manual","input_stream":"audio/pcm;rate=24000"}
                  }
                }
                """
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "treats null turn detection as manual and omits automatic detection",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Treats_null_turn_detection_as_manual_and_omits_automatic_detection()
    {
        JsonMatches(
            Mapper.BuildGoogleInteractionsRealtimeCreate(
                new RealtimeModelV4SessionConfig { TurnDetectionDisabled = true },
                "m",
                TurnBased
            ),
            """{"generation_config":{"audio_config":{"vad_mode":"manual"}}}"""
        );
        AssertNoProperty(
            Mapper.BuildGoogleInteractionsRealtimeCreate(
                new RealtimeModelV4SessionConfig
                {
                    TurnDetection = new RealtimeModelV4TurnDetection { Type = "server-vad" },
                },
                "m",
                TurnBased
            ),
            "generation_config"
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "passes the model ID through unchanged",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Passes_the_model_ID_through_unchanged()
    {
        JsonMatches(
            Mapper.BuildGoogleInteractionsRealtimeCreate(
                new RealtimeModelV4SessionConfig(),
                "models/m",
                TurnBased
            ),
            """{"model":"models/m"}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "maps automatic turn detection tuning in turn-based conversations",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Maps_automatic_turn_detection_tuning_in_turn_based_conversations()
    {
        JsonMatches(
            Mapper.BuildGoogleInteractionsRealtimeCreate(
                new RealtimeModelV4SessionConfig
                {
                    TurnDetection = new RealtimeModelV4TurnDetection
                    {
                        Type = "server-vad",
                        SilenceDurationMs = 500,
                        PrefixPaddingMs = 300,
                    },
                },
                "m",
                TurnBased
            ),
            """{"generation_config":{"audio_config":{"silence_duration_ms":500,"prefix_padding_ms":300}}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "rejects turn detection tuning in continuous conversations",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Rejects_turn_detection_tuning_in_continuous_conversations()
    {
        var error = Assert.Throws<UnsupportedFunctionalityException>(() =>
            Mapper.BuildGoogleInteractionsRealtimeCreate(
                new RealtimeModelV4SessionConfig
                {
                    TurnDetection = new RealtimeModelV4TurnDetection
                    {
                        Type = "server-vad",
                        SilenceDurationMs = 500,
                    },
                },
                "m",
                Continuous
            )
        );

        Assert.Matches("turn detection tuning", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Id + "omits the input stream when no rate is set",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Omits_the_input_stream_when_no_rate_is_set()
    {
        AssertNoProperty(
            Mapper.BuildGoogleInteractionsRealtimeCreate(
                new RealtimeModelV4SessionConfig { InputAudioFormatType = "audio/pcm" },
                "m",
                TurnBased
            ),
            "generation_config"
        );
    }

    [Theory]
    [MemberData(nameof(UnsupportedAudioFormats))]
    [UpstreamTest(
        Id + "rejects unsupported audio formats %#",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Rejects_unsupported_audio_formats(
        RealtimeModelV4SessionConfig config,
        string message
    )
    {
        var error = Assert.Throws<UnsupportedFunctionalityException>(() =>
            Mapper.BuildGoogleInteractionsRealtimeCreate(config, "m", TurnBased)
        );

        Assert.Matches(message, error.Message);
    }

    [Fact]
    [UpstreamTest(
        Id + "rejects unknown thinking levels",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Rejects_unknown_thinking_levels()
    {
        var error = Assert.Throws<InvalidArgumentException>(() =>
            Mapper.BuildGoogleInteractionsRealtimeCreate(
                new RealtimeModelV4SessionConfig
                {
                    ProviderOptions = OperationJson.ToDictionary(
                        GoogleOptions("""{"thinkingConfig":{"thinkingLevel":"max"}}""")
                    ),
                },
                "m",
                TurnBased
            )
        );

        Assert.Matches("thinking level", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Id + "rejects manual turn detection in continuous conversations",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Rejects_manual_turn_detection_in_continuous_conversations()
    {
        var error = Assert.Throws<UnsupportedFunctionalityException>(() =>
            Mapper.BuildGoogleInteractionsRealtimeCreate(DisabledTurnDetection(), "m", Continuous)
        );

        Assert.Matches("manual turn detection", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Id + "updates instructions and tools mid-session",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Updates_instructions_and_tools_mid_session()
    {
        var serializer = Started(
            TurnBased,
            new RealtimeModelV4SessionConfig
            {
                Instructions = "A",
                Voice = "Kore",
                Tools = [WeatherTool],
            }
        );

        GoogleTestSupport.JsonEqual(
            serializer.Serialize(
                Update(new RealtimeModelV4SessionConfig { Instructions = "B", Voice = "Kore" })
            ),
            """{"event_type":"interaction.update","system_instruction":"B"}"""
        );
        GoogleTestSupport.JsonEqual(
            serializer.Serialize(
                Update(
                    new RealtimeModelV4SessionConfig
                    {
                        Tools = [],
                        ProviderOptions = OperationJson.ToDictionary(
                            GoogleOptions("""{"googleSearch":true}""")
                        ),
                    }
                )
            ),
            """{"event_type":"interaction.update","tools":[{"type":"google_search"}]}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "sends the current tools when only Google Search changes",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Sends_the_current_tools_when_only_Google_Search_changes()
    {
        var serializer = Started(
            TurnBased,
            new RealtimeModelV4SessionConfig { Tools = [WeatherTool] }
        );

        JsonMatches(
            serializer.Serialize(
                Update(
                    new RealtimeModelV4SessionConfig
                    {
                        ProviderOptions = OperationJson.ToDictionary(
                            GoogleOptions("""{"googleSearch":true}""")
                        ),
                    }
                )
            ),
            """{"event_type":"interaction.update","tools":[{"name":"get_weather"},{"type":"google_search"}]}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "returns null for an update without changes",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Returns_null_for_an_update_without_changes()
    {
        Assert.Null(Started().Serialize(Update()));
    }

    [Theory]
    [MemberData(nameof(OtherMidSessionChanges))]
    [UpstreamTest(
        Id + "rejects other mid-session changes %#",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Rejects_other_mid_session_changes(
        RealtimeModelV4SessionConfig config,
        string message
    )
    {
        var error = Assert.Throws<UnsupportedFunctionalityException>(() =>
            Started().Serialize(Update(config))
        );

        Assert.Matches(message, error.Message);
    }

    [Fact]
    [UpstreamTest(
        Id + "updates only custom function tools in continuous conversations",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Updates_only_custom_function_tools_in_continuous_conversations()
    {
        var serializer = Started(
            Continuous,
            new RealtimeModelV4SessionConfig
            {
                Instructions = "A",
                ProviderOptions = OperationJson.ToDictionary(
                    GoogleOptions("""{"googleSearch":true}""")
                ),
            }
        );

        GoogleTestSupport.JsonEqual(
            serializer.Serialize(
                Update(
                    new RealtimeModelV4SessionConfig { Instructions = "A", Tools = [WeatherTool] }
                )
            ),
            """{"event_type":"interaction.update","tools":[""" + ToolJson + "]}"
        );
    }

    [Theory]
    [MemberData(nameof(OtherContinuousChanges))]
    [UpstreamTest(
        Id + "rejects other mid-session changes in continuous conversations %#",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public void Rejects_other_mid_session_changes_in_continuous_conversations(
        RealtimeModelV4SessionConfig config,
        string message
    )
    {
        var error = Assert.Throws<UnsupportedFunctionalityException>(() =>
            Started(Continuous).Serialize(Update(config))
        );

        Assert.Matches(message, error.Message);
    }
}
