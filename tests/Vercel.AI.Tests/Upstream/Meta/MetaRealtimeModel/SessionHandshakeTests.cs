// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.Upstream.Meta.MetaRealtimeModel.MetaRealtimeTestSupport;

namespace Vercel.AI.Tests.Upstream.Meta.MetaRealtimeModel;

/// <summary>Port of <c>meta-realtime-model.test.ts</c> &gt; <c>MetaRealtimeModel &gt; session handshake</c>.</summary>
public sealed class SessionHandshakeTests
{
    private const string Id = Prefix + "session handshake::";

    [Fact]
    [UpstreamTest(
        Id + "sends the key, the model and the session settings",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_the_key_the_model_and_the_session_settings()
    {
        var result = await CreateModel()
            .SerializeClientEventAsync(
                new RealtimeModelV4ClientEvent("session-update")
                {
                    Config = new RealtimeModelV4SessionConfig
                    {
                        Instructions = "Keep answers short.",
                        Voice = "rain",
                        InputAudioFormatType = "audio/pcm",
                        InputAudioFormatRate = 24000,
                        TurnDetection = new RealtimeModelV4TurnDetection
                        {
                            Type = "server-vad",
                            SilenceDurationMs = 400,
                        },
                        ProviderOptions = OperationJson.ToDictionary(
                            Providers(
                                """
                                {"meta":{"createResponse":false,"maxOutputTokens":512,
                                "delegationInstructions":"The backend can look up orders.",
                                "preseededHistory":[{"role":"user","text":"Hi."}],
                                "safetyIdentifier":"user-1"}}
                                """
                            )
                        ),
                    },
                }
            );

        AssertJson(
            """
            {"model":"muse-realtime-voice-1.0","authorization":{"access_token":"test-key"},
            "session":{"instructions":"Keep answers short.","audio":{
            "input":{"format":{"type":"audio/pcm","rate":24000},
            "turn_detection":{"create_response":false,
            "vad_settings":{"type":"native_vad","endpointing_delay_ms":400}}},
            "output":{"format":{"type":"audio/pcm","rate":24000},"voice":"rain"}},
            "max_output_tokens":512,"delegation_instructions":"The backend can look up orders.",
            "preseeded_history":[{"role":"user","text":"Hi."}],"safety_identifier":"user-1"}}
            """,
            result
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        Id + "maps %j turn detection to push-to-talk",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Maps_turn_detection_to_push_to_talk(bool nullTurnDetection)
    {
        // `{ type: 'disabled' }` and `null` are the two upstream inputs.
        var config = nullTurnDetection
            ? new RealtimeModelV4SessionConfig { TurnDetectionDisabled = true }
            : new RealtimeModelV4SessionConfig
            {
                TurnDetection = new RealtimeModelV4TurnDetection { Type = "disabled" },
            };

        var session = CreateModel().BuildSessionConfig(config);

        AssertJson(
            """{"create_response":true,"vad_settings":{"type":"manual_endpointing"}}""",
            session["audio"]!["input"]!["turn_detection"]
        );
    }

    [Theory]
    [InlineData("client")]
    [InlineData("responses")]
    [UpstreamTest(
        Id + "maps $delegation.type delegation",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Maps_delegation(string type)
    {
        var (delegation, expected) =
            type == "client"
                ? ("""{"type":"client"}""", """{"type":"CLIENT"}""")
                : (
                    """
                    {"type":"responses","model":"muse-ember-1.1","instructions":"Answer briefly.",
                    "reasoningEffort":"low","tools":[{"type":"web_search"}]}
                    """,
                    """
                    {"type":"RESPONSES","responses":{"model":"muse-ember-1.1",
                    "instructions":"Answer briefly.","reasoning":{"effort":"low"},
                    "tools":[{"type":"web_search"}]}}
                    """
                );

        var session = CreateModel()
            .BuildSessionConfig(
                new RealtimeModelV4SessionConfig
                {
                    ProviderOptions = OperationJson.ToDictionary(
                        Providers("{\"meta\":{\"delegation\":" + delegation + "}}")
                    ),
                }
            );

        AssertJson(expected, session["delegation"]);
    }

    [Theory]
    [InlineData("session tools")]
    [InlineData("text output")]
    [InlineData("another audio format")]
    [InlineData("semantic turn detection")]
    [InlineData("an unsupported silence duration")]
    [InlineData("a custom transcription model")]
    [InlineData("function tools in server-side delegation")]
    [UpstreamTest(Id + "rejects $name", Coverage = UpstreamCoverage.Covered, Commit = Commit)]
    public void Rejects(string name)
    {
        var (config, unsupported) = name switch
        {
            "session tools" => (
                new RealtimeModelV4SessionConfig
                {
                    Tools =
                    [
                        new RealtimeModelV4ToolDefinition(
                            "f",
                            null,
                            System.Text.Json.JsonDocument.Parse("{}").RootElement
                        ),
                    ],
                },
                true
            ),
            "text output" => (
                new RealtimeModelV4SessionConfig { OutputModalities = ["text"] },
                true
            ),
            "another audio format" => (
                new RealtimeModelV4SessionConfig
                {
                    InputAudioFormatType = "audio/pcm",
                    InputAudioFormatRate = 16000,
                },
                false
            ),
            "semantic turn detection" => (
                new RealtimeModelV4SessionConfig
                {
                    TurnDetection = new RealtimeModelV4TurnDetection { Type = "semantic-vad" },
                },
                true
            ),
            "an unsupported silence duration" => (
                new RealtimeModelV4SessionConfig
                {
                    TurnDetection = new RealtimeModelV4TurnDetection
                    {
                        Type = "server-vad",
                        SilenceDurationMs = 500,
                    },
                },
                false
            ),
            "a custom transcription model" => (
                new RealtimeModelV4SessionConfig
                {
                    InputAudioTranscription = new RealtimeModelV4AudioTranscription { Model = "x" },
                },
                true
            ),
            _ => (
                new RealtimeModelV4SessionConfig
                {
                    ProviderOptions = OperationJson.ToDictionary(
                        Providers(
                            """{"meta":{"delegation":{"type":"responses","tools":[{"type":"function"}]}}}"""
                        )
                    ),
                },
                false
            ),
        };

        var model = CreateModel();
        if (unsupported)
        {
            Assert.Throws<UnsupportedFunctionalityException>(() =>
                model.BuildSessionConfig(config)
            );
        }
        else
        {
            Assert.Throws<InvalidArgumentException>(() => model.BuildSessionConfig(config));
        }
    }

    [Fact]
    [UpstreamTest(
        Id + "ignores undefined settings and default transcription",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Ignores_undefined_settings_and_default_transcription()
    {
        var session = CreateModel()
            .BuildSessionConfig(
                new RealtimeModelV4SessionConfig
                {
                    Instructions = "Hi.",
                    Tools = null,
                    InputAudioTranscription = new RealtimeModelV4AudioTranscription(),
                    OutputAudioTranscription = null,
                }
            );

        Assert.Equal("Hi.", session["instructions"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Id + "holds replies with createResponse and no turn detection",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Holds_replies_with_createResponse_and_no_turn_detection()
    {
        var session = CreateModel()
            .BuildSessionConfig(
                new RealtimeModelV4SessionConfig
                {
                    ProviderOptions = OperationJson.ToDictionary(
                        Providers("""{"meta":{"createResponse":false}}""")
                    ),
                }
            );

        AssertJson(
            """{"create_response":false,"vad_settings":{"type":"native_vad"}}""",
            session["audio"]!["input"]!["turn_detection"]
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "refuses to build the handshake in a browser",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit,
        Note = "The window and document globals are the RuntimeProbe of the model config."
    )]
    public async Task Refuses_to_build_the_handshake_in_a_browser()
    {
        var model = CreateModel(new ProviderValues.RuntimeProbe { Window = true });

        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            model.SerializeClientEventAsync(
                new RealtimeModelV4ClientEvent("session-update")
                {
                    Config = new RealtimeModelV4SessionConfig(),
                }
            )
        );

        Assert.Contains("must start on a server", error.Message);
    }
}
