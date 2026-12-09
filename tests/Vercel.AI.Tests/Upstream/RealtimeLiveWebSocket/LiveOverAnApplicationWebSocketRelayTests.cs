// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.RealtimeFixtures;
using Vercel.AI.Ui;
using Transport = Vercel.AI.BrowserRealtimeTransport;

namespace Vercel.AI.Tests.Upstream.RealtimeLiveWebSocket;

/// <summary>Port of <c>realtime-live-websocket.test.ts</c> &gt; <c>Live over an application WebSocket relay</c>.</summary>
public sealed class LiveOverAnApplicationWebSocketRelayTests : IDisposable
{
    private const string Prefix =
        "packages/ai/src/realtime/realtime-live-websocket.test.ts::Live over an application WebSocket relay::";

    private readonly LiveBrowser _browser = new();
    private readonly List<Session> _sessions = [];

    public void Dispose()
    {
        foreach (var session in _sessions)
        {
            session.Dispose();
        }
    }

    [Theory]
    [InlineData("inputAudioFormat")]
    [InlineData("outputAudioFormat")]
    [UpstreamTest(
        Prefix + "uses a single-sided %s PCM rate for both directions without mutating config",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Uses_a_single_sided_PCM_rate_for_both_directions_without_mutating_config(
        string side
    )
    {
        var config = new RealtimeModelV4SessionConfig();
        if (side == "inputAudioFormat")
        {
            config.InputAudioFormatType = "audio/pcm";
            config.InputAudioFormatRate = 16000;
        }
        else
        {
            config.OutputAudioFormatType = "audio/pcm";
            config.OutputAudioFormatRate = 16000;
        }

        var session = Create(sessionConfig: config);
        await Ready(session);

        var start = _browser.Socket.Sent[0]!;
        Assert.Equal("session-start", start["type"]!.GetValue<string>());
        Assert.Equal(
            """{"type":"audio/pcm","rate":16000}""",
            start["config"]!["inputAudioFormat"]!.ToJsonString()
        );
        Assert.Equal(
            """{"type":"audio/pcm","rate":16000}""",
            start["config"]!["outputAudioFormat"]!.ToJsonString()
        );
        Assert.Equal([16000, 16000], _browser.Contexts.Select(context => context.SampleRate));
        Assert.Equal(side == "inputAudioFormat" ? "audio/pcm" : null, config.InputAudioFormatType);
        Assert.Equal(side == "inputAudioFormat" ? 16000 : null, config.InputAudioFormatRate);
        Assert.Equal(
            side == "outputAudioFormat" ? "audio/pcm" : null,
            config.OutputAudioFormatType
        );
        Assert.Equal(side == "outputAudioFormat" ? 16000 : null, config.OutputAudioFormatRate);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "leaves explicitly conflicting input/output rates for provider validation",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Leaves_explicitly_conflicting_input_output_rates_for_provider_validation()
    {
        var model = LiveModel();
        var config = new RealtimeModelV4SessionConfig
        {
            InputAudioFormatType = "audio/pcm",
            InputAudioFormatRate = 16000,
            OutputAudioFormatType = "audio/pcm",
            OutputAudioFormatRate = 24000,
        };
        model.SerializeClientEventHandler = async clientEvent =>
        {
            await Task.Yield();
            if (clientEvent.Type == "session-start")
            {
                Assert.Equal(16000, clientEvent.Config!.InputAudioFormatRate);
                Assert.Equal(24000, clientEvent.Config.OutputAudioFormatRate);
                throw new InvalidOperationException("Provider requires matching formats");
            }

            return FakeLiveSerializer.Serialize(clientEvent);
        };
        var errors = new List<Exception>();
        var session = Create(model, sessionConfig: config, errors: errors);
        await session.Connect();
        _browser.Socket.Open();
        await Flush();

        Assert.Contains(errors, error => error.Message == "Provider requires matching formats");
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Equal(24000, config.OutputAudioFormatRate);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "permits more than 4096 acknowledged commands while retaining recent duplicate protection",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Permits_more_than_4096_acknowledged_commands_while_retaining_recent_duplicate_protection()
    {
        var session = Create();
        await Ready(session);
        for (var i = 0; i < 4100; i++)
        {
            await session.SendEvent(
                new RealtimeModelV4ClientEvent("context-append")
                {
                    Content = string.Empty,
                    EventId = $"id-{i}",
                }
            );
            _browser.Socket.Emit(
                new
                {
                    type = "command-acknowledged",
                    command = "context.append",
                    clientEventId = $"id-{i}",
                    raw = new { },
                }
            );
            await Task.Delay(1);
        }

        await Flush();
        var error = Assert.Throws<InvalidOperationException>(() =>
        {
            _ = session.SendEvent(
                new RealtimeModelV4ClientEvent("context-append")
                {
                    Content = string.Empty,
                    EventId = "id-4099",
                }
            );
        });
        Assert.Contains("fresh eventId", error.Message);
        session.Disconnect();
        _browser.GetUserMedia = () => Task.FromResult<IRealtimeMediaStream>(new FakeStream());
        await Ready(session);
        await session.SendEvent(
            new RealtimeModelV4ClientEvent("context-append")
            {
                Content = "context",
                EventId = "id-0",
            }
        );
        Assert.Equal("context-append", _browser.Socket.SentType(^1));
        Assert.Equal("id-0", _browser.Socket.Sent[^1]!["eventId"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "preserves legacy provider no-op response commands without changing a connected session to error",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_legacy_provider_no_op_response_commands_without_changing_a_connected_session_to_error()
    {
        var model = LiveModel();
        model.Capabilities = new RealtimeModelV4Capabilities
        {
            Conversation = "turn-based",
            Transports = ["websocket"],
        };
        model.GetWebSocketConfigHandler = (_, url) => new RealtimeModelV4WebSocketConfig(url);
        model.SerializeClientEventHandler = clientEvent =>
            Task.FromResult(
                clientEvent.Type
                    is "response-create"
                        or "response-cancel"
                        or "conversation-item-truncate"
                    ? null
                    : FakeLiveSerializer.Serialize(clientEvent)
            );
        _browser.Fetch = _ =>
            Task.FromResult(
                new HttpResponseMessage(System.Net.HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        """{"token":"test-token","url":"wss://provider.example/live"}""",
                        System.Text.Encoding.UTF8,
                        "application/json"
                    ),
                }
            );
        var errors = new List<Exception>();
        var session = Create(
            model,
            new RealtimeSessionApi { Token = "/api/token" },
            errors: errors
        );
        await session.Connect();
        _browser.Socket.Open();
        await Emit(
            new
            {
                type = "session-created",
                sessionId = "legacy",
                raw = new { },
            }
        );
        session.SendTextMessage("hello");
        session.CancelResponse();
        await session.SendEvent(
            new RealtimeModelV4ClientEvent("conversation-item-truncate")
            {
                ItemId = "item-1",
                ContentIndex = 0,
                AudioEndMs = 10,
            }
        );
        await Flush();

        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.Empty(errors);
        Assert.Equal(
            ["session-update", "conversation-item-create"],
            _browser.Socket.Sent.Select(sent => sent!["type"]!.GetValue<string>())
        );
        var part = Assert.IsType<TextUIPart>(Assert.Single(session.Snapshot.Messages[0].Parts));
        Assert.Equal("hello", part.Text);
        Assert.Equal("done", part.State);
    }

    [Theory]
    [InlineData("before-capture")]
    [InlineData("during-send")]
    [UpstreamTest(
        Prefix + "preserves a delayed terminal Blob when the microphone ticks after closure %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_a_delayed_terminal_Blob_when_the_microphone_ticks_after_closure(
        string timing
    )
    {
        var errors = new List<Exception>();
        SpyTransport? spy = null;
        var session = Create(errors: errors, transportFactory: options =>
            spy = new SpyTransport(options)
        );
        await Ready(session);
        var text = FakeRealtime.Deferred<string>();
        _browser.Socket.Receive(new DelayedLiveBlob(text.Task));
        await Flush();
        if (timing == "before-capture")
        {
            _browser.Socket.Close();
        }
        else
        {
            var socket = _browser.Socket;
            spy!.BeforeNextSend = () => socket.Close();
        }

        _browser.Contexts[1].Processors[0].OnAudioProcess?.Invoke(new float[1024]);
        await Flush();

        Assert.Equal(RealtimeFinalization.Pending, session.Snapshot.Session!.Finalization);
        Assert.Empty(errors);
        text.SetResult(
            """{"type":"session-closed","usage":{"seconds":12},"reason":"requested","raw":{}}"""
        );
        await Flush();
        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session!.Finalization);
        Assert.Equal(12, session.Snapshot.Session.Usage!.Seconds);
        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
        Assert.Equal(1, _browser.Track.StopCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "opens an explicit relay without provider browser authentication and sends session-start first",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Opens_an_explicit_relay_without_provider_browser_authentication_and_sends_session_start_first()
    {
        var model = LiveModel();
        var webSocketConfigCalls = 0;
        model.GetWebSocketConfigHandler = (_, _) =>
        {
            Interlocked.Increment(ref webSocketConfigCalls);
            throw new InvalidOperationException("Direct browser authentication is unsupported");
        };
        var session = Create(model);
        await session.Connect();
        Assert.Equal(0, webSocketConfigCalls);
        Assert.Equal("wss://app.example/live", _browser.Socket.Url);
        Assert.Equal(["app-protocol"], _browser.Socket.Protocols);
        Assert.Empty(_browser.Socket.Sent);
        Assert.Equal(1, _browser.Contexts[0].ResumeCount);
        Assert.Equal(0, _browser.GetUserMediaCount);
        var early = Assert.Throws<UnsupportedFunctionalityException>(() =>
            session.SendTextMessage("early")
        );
        Assert.Contains("application-owned", early.Message);
        _browser.Socket.Open();
        await Flush();
        var sent = Assert.Single(_browser.Socket.Sent)!;
        Assert.Equal(
            """{"type":"session-start","config":{"inputAudioFormat":{"type":"audio/pcm","rate":24000},"outputAudioFormat":{"type":"audio/pcm","rate":24000}}}""",
            sent.ToJsonString()
        );
        Assert.Equal(0, _browser.GetUserMediaCount);
        await Emit(
            new
            {
                type = "session-started",
                sessionId = "live-1",
                delegationMode = "client",
                raw = new { },
            }
        );
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.Equal(1, _browser.GetUserMediaCount);
        var started = Assert.Throws<InvalidOperationException>(() =>
        {
            _ = session.SendEvent(
                new RealtimeModelV4ClientEvent("session-start")
                {
                    Config = new RealtimeModelV4SessionConfig(),
                }
            );
        });
        Assert.Contains("already started", started.Message);
        Assert.True(session.Snapshot.IsCapturing);
        await Emit(
            new
            {
                type = "session-started",
                sessionId = "live-1",
                delegationMode = "client",
                raw = new { },
            }
        );
        Assert.Equal(1, _browser.GetUserMediaCount);
        Assert.Single(_browser.Socket.Sent, sentEvent =>
            sentEvent!["type"]!.GetValue<string>() == "session-start"
        );
    }

    [Theory]
    [InlineData("audio/pcmu")]
    [InlineData("audio/pcma")]
    [InlineData("audio/opus")]
    [UpstreamTest(
        Prefix + "rejects unsupported %s codecs before socket or microphone effects",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_unsupported_codecs_before_socket_or_microphone_effects(string type)
    {
        var errors = new List<Exception>();
        var session = Create(
            sessionConfig: new RealtimeModelV4SessionConfig { OutputAudioFormatType = type },
            errors: errors
        );
        await session.Connect();

        Assert.Empty(_browser.Sockets);
        Assert.Empty(_browser.Contexts);
        Assert.Equal(0, _browser.GetUserMediaCount);
        Assert.NotEmpty(errors);
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "encodes microphone frames as PCM16 and plays continuous audio without speech cutoffs",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Encodes_microphone_frames_as_PCM16_and_plays_continuous_audio_without_speech_cutoffs()
    {
        var session = Create();
        await Ready(session);
        var capture = _browser.Contexts[1];
        capture.Processors[0].OnAudioProcess?.Invoke([-1, 0, 1]);
        await Flush();
        var audio = _browser.Socket.Sent[^1]!;
        Assert.Equal("input-audio-append", audio["type"]!.GetValue<string>());
        Assert.Equal(
            [-1f, 0f, 32767f / 32768f],
            AudioUtils.DecodeRealtimeAudio(audio["audio"]!.GetValue<string>())
        );
        await Emit(
            new
            {
                type = "audio-chunk",
                delta = AudioUtils.EncodeRealtimeAudio(new float[240]),
                raw = new { },
            }
        );
        Assert.True(session.Snapshot.IsPlaying);
        var playback = _browser.Contexts[0];
        Assert.Single(playback.Sources);
        await Emit(new { type = "speech-started", raw = new { } });
        Assert.Equal(0, playback.Sources[0].StopCount);
        session.Disconnect();
        Assert.Equal(1, capture.CloseCount);
        Assert.Equal(1, capture.Processors[0].DisconnectCount);
        Assert.Equal(1, capture.MediaSources[0].DisconnectCount);
        Assert.Null(capture.Processors[0].OnAudioProcess);
        Assert.Equal(1, playback.CloseCount);
        Assert.Equal(1, _browser.Track.StopCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "cancels late microphone acquisition after readiness and leaves caller-owned tracks alone",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Cancels_late_microphone_acquisition_after_readiness_and_leaves_caller_owned_tracks_alone()
    {
        var media = FakeRealtime.Deferred<IRealtimeMediaStream>();
        var first = true;
        var fallback = _browser.GetUserMedia!;
        _browser.GetUserMedia = () =>
        {
            if (!first)
            {
                return fallback();
            }

            first = false;
            return media.Task;
        };
        var session = Create();
        await Ready(session);
        session.Disconnect();
        media.SetResult(_browser.Stream);
        await Flush();
        Assert.Equal(1, _browser.Track.StopCount);
        var supplied = new FakeStream();
        await session.Connect(new RealtimeConnectOptions { Stream = supplied });
        _browser.Socket.Open();
        await Flush();
        await Emit(
            new
            {
                type = "session-started",
                sessionId = "second",
                raw = new { },
            }
        );
        Assert.True(session.Snapshot.IsCapturing);
        session.Disconnect();
        Assert.Equal(0, supplied.Track.StopCount);
        Assert.Equal(1, _browser.GetUserMediaCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "cancels a connecting socket and ignores its callbacks after reconnect",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Cancels_a_connecting_socket_and_ignores_its_callbacks_after_reconnect()
    {
        var session = Create();
        await session.Connect();
        var stale = _browser.Socket;
        session.Disconnect();
        await session.Connect();
        stale.Open();
        stale.Emit(
            new
            {
                type = "session-started",
                sessionId = "stale",
                raw = new { },
            }
        );
        await Flush();

        Assert.Empty(stale.Sent);
        Assert.Equal(RealtimeStatus.Connecting, session.Snapshot.Status);
        Assert.Null(session.Snapshot.Session?.SessionId);
        Assert.Equal(0, _browser.GetUserMediaCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "bounds startup while waiting for the provider and releases playback",
        Coverage = UpstreamCoverage.Covered,
        Note = "Waits on the real clock; the startup timeout is 50 ms."
    )]
    public async Task Bounds_startup_while_waiting_for_the_provider_and_releases_playback()
    {
        var session = Create(startupTimeoutMs: 50);
        await session.Connect();
        _browser.Socket.Open();
        await Task.Delay(300);

        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Equal(1, _browser.Contexts[0].CloseCount);
        Assert.Equal(1, _browser.Socket.CloseCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "reports microphone permission failure recoverably and permits another capture attempt",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reports_microphone_permission_failure_recoverably_and_permits_another_capture_attempt()
    {
        var errors = new List<Exception>();
        var first = true;
        var fallback = _browser.GetUserMedia!;
        _browser.GetUserMedia = () =>
        {
            if (!first)
            {
                return fallback();
            }

            first = false;
            return Task.FromException<IRealtimeMediaStream>(
                new InvalidOperationException("permission denied")
            );
        };
        var session = Create(errors: errors);
        await Ready(session);

        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.Equal(0, _browser.Socket.CloseCount);
        Assert.Contains(errors, error => error.Message == "permission denied");
        await session.ResumeAudioCapture();
        Assert.True(session.Snapshot.IsCapturing);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects codec changes and pauses overflowing playback until explicit recovery",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_codec_changes_and_pauses_overflowing_playback_until_explicit_recovery()
    {
        var errors = new List<Exception>();
        var session = Create(errors: errors);
        await Ready(session);
        var change = Assert.Throws<InvalidOperationException>(() =>
        {
            _ = session.SendEvent(
                new RealtimeModelV4ClientEvent("session-update")
                {
                    Config = new RealtimeModelV4SessionConfig
                    {
                        InputAudioFormatType = "audio/pcmu",
                    },
                }
            );
        });
        Assert.Contains("requires reconnecting", change.Message);
        await Emit(
            new
            {
                type = "audio-chunk",
                delta = AudioUtils.EncodeRealtimeAudio(new float[24000 * 3]),
                raw = new { },
            }
        );
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.Contains(errors, error =>
            error.Message
            == "Realtime audio playback buffer is full; playback paused, call resumePlayback() to resume at the live edge"
        );
        Assert.False(session.Snapshot.IsPlaying);
        await session.ResumePlayback();
        await Emit(
            new
            {
                type = "audio-chunk",
                delta = AudioUtils.EncodeRealtimeAudio(new float[240]),
                raw = new { },
            }
        );
        Assert.True(session.Snapshot.IsPlaying);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "drains terminal usage already received before the socket close event",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Drains_terminal_usage_already_received_before_the_socket_close_event()
    {
        var session = Create();
        await Ready(session);
        var closing = session.Close();
        await Flush();
        _browser.Socket.Emit(
            new
            {
                type = "session-closed",
                usage = new { seconds = 12 },
                reason = "requested",
                raw = new { },
            }
        );
        _browser.Socket.Close();
        await closing;
        // The close promise settles before the final state is published; JS continues only after that.
        await Flush();

        Assert.Equal(12, session.Snapshot.Session!.Usage!.Seconds);
        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session.Finalization);
        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "keeps terminal finalization when an in-flight audio send fails during socket shutdown",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Keeps_terminal_finalization_when_an_in_flight_audio_send_fails_during_socket_shutdown()
    {
        var serialized = FakeRealtime.Deferred<JsonNode?>();
        var model = LiveModel();
        model.SerializeClientEventHandler = clientEvent =>
            clientEvent.Type == "input-audio-append"
                ? serialized.Task
                : Task.FromResult(FakeLiveSerializer.Serialize(clientEvent));
        var session = Create(model);
        await Ready(session);
        _browser.Contexts[1].Processors[0].OnAudioProcess?.Invoke(new float[1024]);
        await Flush();
        _browser.Socket.Emit(
            new
            {
                type = "session-closed",
                usage = new { seconds = 12 },
                reason = "requested",
                raw = new { },
            }
        );
        _browser.Socket.Close();
        serialized.SetResult(new JsonObject { ["type"] = "input-audio-append", ["audio"] = "" });
        await Flush();

        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session!.Finalization);
        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "drains slow earlier frames in order before confirming finalization",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Drains_slow_earlier_frames_in_order_before_confirming_finalization()
    {
        var session = Create();
        await Ready(session);
        var text = FakeRealtime.Deferred<string>();
        _browser.Socket.Receive(new DelayedLiveBlob(text.Task));
        _browser.Socket.Emit(
            new
            {
                type = "session-closed",
                usage = new { seconds = 12 },
                reason = "requested",
                raw = new { },
            }
        );
        _browser.Socket.Close();
        await Flush();
        Assert.Equal(RealtimeFinalization.Pending, session.Snapshot.Session!.Finalization);
        text.SetResult("""{"type":"session-usage","usage":{"seconds":10},"raw":{}}""");
        await Flush();

        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session!.Finalization);
        Assert.Equal(12, session.Snapshot.Session.Usage!.Seconds);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "keeps the last usage as unconfirmed on loss and has a 15-second graceful close deadline",
        Coverage = UpstreamCoverage.Covered,
        Note = "Waits on the real clock for the 15 s deadline: no clock is injected."
    )]
    public async Task Keeps_the_last_usage_as_unconfirmed_on_loss_and_has_a_15_second_graceful_close_deadline()
    {
        var session = Create();
        await Ready(session);
        await Emit(
            new
            {
                type = "session-usage",
                usage = new { seconds = 5 },
                raw = new { },
            }
        );
        var clock = Stopwatch.StartNew();
        var closing = session.Close();
        await Task.Delay(14_000);
        Assert.Equal(RealtimeStatus.Closing, session.Snapshot.Status);
        Assert.False(closing.IsCompleted);
        await closing.WaitAsync(TimeSpan.FromSeconds(5));
        await Flush();

        Assert.True(clock.ElapsedMilliseconds >= 14_900);
        Assert.Equal(5, session.Snapshot.Session!.Usage!.Seconds);
        Assert.Equal(RealtimeFinalization.Unconfirmed, session.Snapshot.Session.Finalization);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reports an abnormal relay close and preserves unconfirmed finalization",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reports_an_abnormal_relay_close_and_preserves_unconfirmed_finalization()
    {
        var errors = new List<Exception>();
        var session = Create(errors: errors);
        await Ready(session);

        _browser.Socket.CloseFromServer(1007, "Request contains an invalid argument", true);

        // Upstream sees Closing here because its close continuation waits for a microtask. The
        // continuation can finish on another thread first, so Error is also a valid reading.
        Assert.True(session.Snapshot.Status is RealtimeStatus.Closing or RealtimeStatus.Error);
        // A bounded wait, not a fixed delay: wait for the exact conditions asserted below. The
        // close error is reported synchronously only when the codec has no incoming message
        // pending (`reportCloseErrorImmediately` in BrowserRealtimeTransport); otherwise it is
        // reported from the drain's `OnClose`/`Fail` path, as upstream does. Incoming processing
        // runs after a thread-pool `Task.Yield`, so `Ready`'s fixed `Flush` delay does not
        // guarantee the pending message has drained under load. Status/finalization alone do
        // not imply the error was reported: `Fail` publishes Error/Unconfirmed before it calls
        // `ReportError`, so the wait must include `errors` itself.
        await Vercel.AI.Tests.Upstream.ProviderUtils.Wait.UntilAsync(() =>
            errors.Count == 1
            && session.Snapshot.Status == RealtimeStatus.Error
            && session.Snapshot.Session?.Finalization == RealtimeFinalization.Unconfirmed
        );

        var error = Assert.Single(errors);
        Assert.Equal(
            "Realtime WebSocket closed unexpectedly (code 1007: Request contains an invalid argument)",
            error.Message
        );
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Equal(RealtimeFinalization.Unconfirmed, session.Snapshot.Session!.Finalization);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps continuous text application-owned and allows context append",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Keeps_continuous_text_application_owned_and_allows_context_append()
    {
        var session = Create();
        await Ready(session, "client");
        Assert.Equal("client", session.Snapshot.Session!.DelegationMode);
        Assert.Contains(
            "application-owned",
            Assert
                .Throws<UnsupportedFunctionalityException>(() => session.SendTextMessage("hello"))
                .Message
        );
        Assert.Contains(
            "application-owned",
            Assert
                .Throws<UnsupportedFunctionalityException>(() =>
                    session.AddToolOutput("call", JsonSerializer.SerializeToElement("result"))
                )
                .Message
        );
        await session.SendEvent(
            new RealtimeModelV4ClientEvent("context-append")
            {
                DelegationId = "d1",
                Content = "app-owned context",
            }
        );
        Assert.Equal("context-append", _browser.Socket.SentType(^1));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "surfaces malformed incoming JSON and bounds outbound media backpressure",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Surfaces_malformed_incoming_JSON_and_bounds_outbound_media_backpressure()
    {
        var errors = new List<Exception>();
        var session = Create(errors: errors);
        await Ready(session);
        _browser.Socket.Receive("{invalid");
        await Flush();
        Assert.Contains("Invalid JSON", errors[0].Message);
        _browser.Socket.BufferedAmount = 256 * 1024;
        _browser.Contexts[1].Processors[0].OnAudioProcess?.Invoke(new float[1024]);
        await Flush();

        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Equal(1, _browser.Track.StopCount);
    }

    private static FakeRealtimeModel LiveModel() => new();

    private Session Create(
        FakeRealtimeModel? model = null,
        RealtimeSessionApi? api = null,
        List<Exception>? errors = null,
        RealtimeModelV4SessionConfig? sessionConfig = null,
        int? startupTimeoutMs = null,
        BrowserRealtimeTransportFactory? transportFactory = null
    )
    {
        var session = new Session(
            new RealtimeSessionOptions(
                model ?? LiveModel(),
                api
                    ?? new RealtimeSessionApi
                    {
                        Websocket = "wss://app.example/live",
                        Protocols = ["app-protocol"],
                    }
            )
            {
                SessionConfig = sessionConfig,
                StartupTimeoutMs = startupTimeoutMs,
                OnError = errors == null ? null : errors.Add,
                HttpClient = _browser.CreateHttpClient(),
                AudioEnvironment = _browser.Environment,
                CreateWebSocket = _browser.CreateWebSocket,
                TransportFactory = transportFactory,
            }
        );
        _sessions.Add(session);
        return session;
    }

    private async Task Emit(object serverEvent)
    {
        _browser.Socket.Emit(serverEvent);
        await Flush();
    }

    private async Task Ready(Session session, string delegationMode = "client")
    {
        await session.Connect();
        _browser.Socket.Open();
        await Flush();
        await Emit(
            new
            {
                type = "session-started",
                sessionId = "live-1",
                delegationMode,
                raw = new { },
            }
        );
    }

    private static Task Flush() => FakeRealtime.FlushEvents();

    private sealed class Session(RealtimeSessionOptions options) : AbstractRealtimeSession(options)
    {
        public RealtimeState Snapshot => State;

        protected override void SetState(string key, object? value) { }
    }

    /// <summary>Stands in for <c>vi.spyOn(BrowserRealtimeTransport.prototype, 'sendEvent').mockImplementationOnce</c>.</summary>
    private sealed class SpyTransport(BrowserRealtimeTransportOptions options) : Transport(options)
    {
        public Action? BeforeNextSend
        {
            get => _beforeNextSend;
            set => _beforeNextSend = value;
        }

        public override Task SendEvent(
            RealtimeModelV4ClientEvent clientEvent,
            Func<bool>? shouldSend = null,
            bool automaticAudio = false
        )
        {
            var before = Interlocked.Exchange(ref _beforeNextSend, null);
            before?.Invoke();
            return base.SendEvent(clientEvent, shouldSend, automaticAudio);
        }

        private Action? _beforeNextSend;
    }
}
