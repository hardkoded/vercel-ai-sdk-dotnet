// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.RealtimeFixtures;

namespace Vercel.AI.Tests.Upstream.RealtimeLifecycle;

/// <summary>Port of <c>realtime-lifecycle.test.ts</c> &gt; <c>realtime lifecycle recovery and bounded resources</c>.</summary>
public sealed class RealtimeLifecycleRecoveryAndBoundedResourcesTests : IDisposable
{
    private const string Prefix =
        "packages/ai/src/realtime/realtime-lifecycle.test.ts::realtime lifecycle recovery and bounded resources::";

    private const string TokenJson = """{"token":"token","url":"wss://provider.test"}""";

    private readonly LiveBrowser _browser = new();
    private readonly List<Session> _sessions = [];

    public void Dispose()
    {
        foreach (var session in _sessions)
        {
            session.Dispose();
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects an incompatible connection before any browser resources or token request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_an_incompatible_connection_before_any_browser_resources_or_token_request()
    {
        var errors = new List<Exception>();
        var session = Create(api: new RealtimeSessionApi { Token = "/token" }, errors: errors);
        await session.Connect();

        Assert.Single(errors);
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Empty(_browser.Requests);
        Assert.Equal(0, _browser.GetUserMediaCount);
        Assert.Empty(_browser.Sockets);
        Assert.Empty(_browser.Contexts);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "preserves legacy ownership of supplied capture and closes both token socket and microphone on native send failure",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_legacy_ownership_of_supplied_capture_and_closes_both_token_socket_and_microphone_on_native_send_failure()
    {
        var model = LegacyModel();
        _browser.Fetch = _ => Task.FromResult(Json(TokenJson));
        var errors = new List<Exception>();
        var session = Create(model, new RealtimeSessionApi { Token = "/token" }, errors);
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
        session.StartAudioCapture(_browser.Stream);
        await Flush();
        _browser.Socket.SendFailure = new InvalidOperationException("Native WebSocket send failed");
        _browser.Contexts[1].Processors[0].OnAudioProcess?.Invoke(new float[1024]);
        await Flush();

        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.False(session.Snapshot.IsCapturing);
        Assert.Equal(1, _browser.Socket.CloseCount);
        Assert.Equal(1, _browser.Contexts[1].CloseCount);
        Assert.Equal(1, _browser.Track.StopCount);
        Assert.Single(errors);
        var thrown = Assert.ThrowsAny<Exception>(() =>
        {
            _ = session.SendEvent(new RealtimeModelV4ClientEvent("response-create"));
        });
        Assert.Contains("not accepting", thrown.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "fails closed at 512 inbound frames, retains the accepted prefix and queued final usage, and never accepts later frames",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Fails_closed_at_512_inbound_frames_retains_the_accepted_prefix_and_queued_final_usage_and_never_accepts_later_frames()
    {
        var errors = new List<Exception>();
        var events = new List<RealtimeModelV4ServerEvent>();
        var session = Create(
            api: new RealtimeSessionApi { Websocket = "wss://relay.test" },
            errors: errors,
            events: events,
            maxEvents: 600
        );
        await Ready(session);
        lock (events)
        {
            events.Clear();
        }

        var text = FakeRealtime.Deferred<string>();
        _browser.Socket.Receive(new DelayedLiveBlob(text.Task));
        for (var i = 1; i < 511; i++)
        {
            _browser.Socket.Emit(
                new
                {
                    type = "session-usage",
                    usage = new { seconds = i },
                    raw = new { },
                }
            );
        }

        _browser.Socket.Emit(
            new
            {
                type = "session-closed",
                usage = new { seconds = 511 },
                reason = "requested",
                raw = new { },
            }
        );
        _browser.Socket.Emit(
            new
            {
                type = "session-usage",
                usage = new { seconds = 999 },
                raw = new { },
            }
        );

        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.False(session.Snapshot.IsCapturing);
        Assert.Equal(1, _browser.Socket.CloseCount);
        _browser.Socket.Emit(
            new
            {
                type = "session-usage",
                usage = new { seconds = 1000 },
                raw = new { },
            }
        );
        text.SetResult("""{"type":"session-usage","usage":{"seconds":0},"raw":{}}""");
        for (var i = 0; i < 10; i++)
        {
            await Flush();
        }

        Assert.Equal(512, events.Count);
        Assert.Single(errors);
        Assert.Equal(511, session.Snapshot.Session!.Usage!.Seconds);
        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session.Finalization);
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
    }

    [Theory]
    [InlineData("terminal")]
    [InlineData("timeout")]
    [UpstreamTest(
        Prefix
            + "drains Live pending-audio overflow to %s without sending further microphone frames",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Drains_Live_pending_audio_overflow_without_sending_further_microphone_frames(
        string completion
    )
    {
        var errors = new List<Exception>();
        var model = LiveModel();
        var clock = new ManualClock();
        var session = Create(model, errors: errors, clock: clock);
        await Ready(session);
        await Emit(
            new
            {
                type = "session-usage",
                usage = new { seconds = 5 },
                raw = new { },
            }
        );
        var text = FakeRealtime.Deferred<string>();
        _browser.Socket.Receive(new DelayedLiveBlob(text.Task));
        var pending = FakeRealtime.Deferred<bool>();
        var serializeCount = 0;
        model.SerializeClientEventHandler = async clientEvent =>
        {
            Interlocked.Increment(ref serializeCount);
            await pending.Task;
            return FakeLiveSerializer.Serialize(clientEvent);
        };
        var capture = _browser.Contexts[1];
        var process = capture.Processors[0].OnAudioProcess;
        var samples = new float[1024];
        for (var i = 0; i < 8; i++)
        {
            process?.Invoke(samples);
        }

        await Flush();
        Assert.Equal(1, serializeCount);
        Assert.Empty(errors);
        var sentCount = _browser.Socket.Sent.Count;
        process?.Invoke(samples);

        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.False(session.Snapshot.IsCapturing);
        Assert.Equal(RealtimeFinalization.Pending, session.Snapshot.Session?.Finalization);
        Assert.Equal(1, _browser.Socket.CloseCount);
        Assert.Equal(1, capture.CloseCount);
        Assert.Equal(1, _browser.Track.StopCount);
        Assert.Equal("Realtime audio send queue is full", Assert.Single(errors).Message);

        var closed = session.Close();
        var settled = false;
        _ = closed.ContinueWith(_ => settled = true, TaskScheduler.Default);
        process?.Invoke(samples);
        pending.SetResult(true);
        await Flush();
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(999));
        await Flush();
        Assert.False(settled);
        Assert.Equal(sentCount, _browser.Socket.Sent.Count);
        Assert.Equal(1, serializeCount);
        if (completion == "timeout")
        {
            await clock.AdvanceAsync(TimeSpan.FromMilliseconds(1));
        }

        text.SetResult(
            """{"type":"session-closed","usage":{"seconds":9.125},"reason":"requested","raw":{}}"""
        );
        await closed;
        await Flush();

        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Equal(
            completion == "terminal"
                ? RealtimeFinalization.Confirmed
                : RealtimeFinalization.Unconfirmed,
            session.Snapshot.Session!.Finalization
        );
        Assert.Equal(completion == "terminal" ? 9.125 : 5, session.Snapshot.Session.Usage!.Seconds);
        Assert.True(settled);
        Assert.Single(errors);
        Assert.Equal(sentCount, _browser.Socket.Sent.Count);
        Assert.Equal(1, _browser.Socket.CloseCount);
        Assert.Equal(1, _browser.Track.StopCount);
    }

    [Theory]
    [InlineData("serialize")]
    [InlineData("send")]
    [UpstreamTest(
        Prefix
            + "settles close promptly after asynchronous %s failure and lets queued terminal usage win",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Settles_close_promptly_after_asynchronous_failure_and_lets_queued_terminal_usage_win(
        string failure
    )
    {
        var model = LiveModel();
        var errors = new List<Exception>();
        var clock = new ManualClock();
        var session = Create(
            model,
            new RealtimeSessionApi { Websocket = "wss://relay.test" },
            errors,
            clock: clock
        );
        await Ready(session);
        if (failure == "serialize")
        {
            model.SerializeClientEventHandler = clientEvent =>
                clientEvent.Type == "session-close"
                    ? throw new InvalidOperationException("close serialization failed")
                    : Task.FromResult(FakeLiveSerializer.Serialize(clientEvent));
        }
        else
        {
            _browser.Socket.SendFailure = new InvalidOperationException("close send failed");
        }

        var text = FakeRealtime.Deferred<string>();
        _browser.Socket.Receive(new DelayedLiveBlob(text.Task));
        var closed = session.Close();
        var settled = false;
        _ = closed.ContinueWith(_ => settled = true, TaskScheduler.Default);
        await Flush();

        Assert.Equal(1, _browser.Track.StopCount);
        Assert.Single(errors);
        Assert.False(settled);
        text.SetResult(
            """{"type":"session-closed","usage":{"seconds":7},"reason":"requested","raw":{}}"""
        );
        await closed;
        await Flush();
        Assert.True(settled);
        Assert.Equal(7, session.Snapshot.Session!.Usage!.Seconds);
        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session.Finalization);
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(15_000));
        Assert.Equal(1, _browser.Socket.CloseCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "settles an unsent close unconfirmed without waiting 15 seconds",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Settles_an_unsent_close_unconfirmed_without_waiting_15_seconds()
    {
        var model = LiveModel();
        var session = Create(model, new RealtimeSessionApi { Websocket = "wss://relay.test" });
        await Ready(session);
        model.SerializeClientEventHandler = _ =>
            throw new InvalidOperationException("cannot serialize");
        await session.Close().WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
        Assert.Equal(RealtimeFinalization.Unconfirmed, session.Snapshot.Session?.Finalization);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "pauses only audio output when a suspended context exceeds two seconds and resumes at the live edge",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Pauses_only_audio_output_when_a_suspended_context_exceeds_two_seconds_and_resumes_at_the_live_edge()
    {
        var errors = new List<Exception>();
        var session = Create(
            api: new RealtimeSessionApi { Websocket = "wss://relay.test" },
            errors: errors
        );
        await Ready(session);
        var playback = _browser.Contexts[0];
        playback.State = RealtimeAudioContextState.Suspended;
        var chunk = new
        {
            type = "audio-chunk",
            delta = AudioUtils.EncodeRealtimeAudio(new float[24000]),
            raw = new { },
        };
        await Emit(chunk);
        await Emit(chunk);
        await Emit(chunk);
        await Emit(chunk);

        Assert.Single(errors);
        Assert.Equal(2, playback.Sources.Count);
        Assert.All(playback.Sources, source => Assert.Equal(1, source.StopCount));
        Assert.False(session.Snapshot.IsPlaying);
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        await Emit(
            new
            {
                type = "session-usage",
                usage = new { seconds = 8 },
                raw = new { },
            }
        );
        Assert.Equal(8, session.Snapshot.Session!.Usage!.Seconds);
        await session.ResumePlayback();
        await Emit(chunk);
        Assert.Equal(3, playback.Sources.Count);
        Assert.True(session.Snapshot.IsPlaying);
        playback.State = RealtimeAudioContextState.Suspended;
        await Emit(chunk);
        await Emit(chunk);
        Assert.Equal(2, errors.Count);
        Assert.Equal(0, _browser.Socket.CloseCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "supports capture-free websocket setup, borrowed reattachment, and close-time detach",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Supports_capture_free_websocket_setup_borrowed_reattachment_and_close_time_detach()
    {
        var session = Create(api: new RealtimeSessionApi { Websocket = "wss://relay.test" });
        await Ready(session, capture: false);

        Assert.Equal(0, _browser.GetUserMediaCount);
        Assert.False(session.Snapshot.IsCapturing);
        session.StartAudioCapture(_browser.Stream);
        await Flush();
        Assert.True(session.Snapshot.IsCapturing);
        session.StopAudioCapture();
        await Flush();
        Assert.Equal(0, _browser.Track.StopCount);
        Assert.False(session.Snapshot.IsCapturing);
        await session.ResumeAudioCapture();
        Assert.True(session.Snapshot.IsCapturing);
        var closed = session.Close();
        await Flush();
        Assert.False(session.Snapshot.IsCapturing);
        Assert.Equal(0, _browser.Track.StopCount);
        await Emit(
            new
            {
                type = "session-closed",
                usage = new { seconds = 1 },
                reason = "requested",
                raw = new { },
            }
        );
        await closed;
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not let stop capture race a late microphone acquisition",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_let_stop_capture_race_a_late_microphone_acquisition()
    {
        var media = FakeRealtime.Deferred<IRealtimeMediaStream>();
        var session = Create(api: new RealtimeSessionApi { Websocket = "wss://relay.test" });
        await Ready(session, capture: false);
        _browser.GetUserMedia = () => media.Task;
        var resuming = session.ResumeAudioCapture();
        session.StopAudioCapture();
        var late = new FakeStream();
        media.SetResult(late);
        await resuming;

        Assert.Equal(1, late.Track.StopCount);
        Assert.False(session.Snapshot.IsCapturing);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "never evicts pending commands to admit another command and preserves acknowledgement association",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Never_evicts_pending_commands_to_admit_another_command_and_preserves_acknowledgement_association()
    {
        var session = Create();
        await Ready(session);
        for (var i = 0; i < 512; i++)
        {
            await session.SendEvent(
                new RealtimeModelV4ClientEvent("input-audio-mute") { EventId = $"mute-{i}" }
            );
        }

        var overflow = Assert.ThrowsAny<Exception>(() =>
        {
            _ = session.SendEvent(
                new RealtimeModelV4ClientEvent("input-audio-unmute") { EventId = "overflow" }
            );
        });
        Assert.Contains("pending", overflow.Message);
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        await Emit(
            new
            {
                type = "command-acknowledged",
                clientEventId = "mute-0",
                command = "input_audio.mute",
                raw = new { },
            }
        );
        Assert.True(session.Snapshot.Session!.IsInputMuted);
        await session.SendEvent(
            new RealtimeModelV4ClientEvent("input-audio-unmute") { EventId = "unmute" }
        );
        await Emit(
            new
            {
                type = "command-acknowledged",
                clientEventId = "unmute",
                command = "input_audio.unmute",
                raw = new { },
            }
        );
        Assert.False(session.Snapshot.Session.IsInputMuted);
        var fresh = Assert.ThrowsAny<Exception>(() =>
        {
            _ = session.Close("mute-1");
        });
        Assert.Contains("fresh eventId", fresh.Message);
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "uses lifecycle metadata for a non-continuous model without inferring transport from conversation",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Uses_lifecycle_metadata_for_a_non_continuous_model_without_inferring_transport_from_conversation()
    {
        var model = LiveModel();
        model.Capabilities = new RealtimeModelV4Capabilities
        {
            Conversation = "turn-based",
            Transports = ["websocket"],
            Connections = ["server-websocket"],
            Startup = "session-start",
            Finalization = "session-close",
        };
        var session = Create(model);
        await Ready(session, capture: false);

        Assert.Equal("s", session.Snapshot.Session!.SessionId);
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        var closed = session.Close();
        await Emit(
            new
            {
                type = "session-closed",
                usage = new { seconds = 2 },
                reason = "requested",
                raw = new { },
            }
        );
        await closed;
        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session.Finalization);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "stops SDK-owned legacy capture on native send failure and ignores a stale serialization rejection after reconnect",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Stops_SDK_owned_legacy_capture_on_native_send_failure_and_ignores_a_stale_serialization_rejection_after_reconnect()
    {
        var model = LegacyModel();
        _browser.Fetch = _ => Task.FromResult(Json(TokenJson));
        var errors = new List<Exception>();
        var session = Create(model, new RealtimeSessionApi { Token = "/token" }, errors);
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
        await session.ResumeAudioCapture();
        var serialized = FakeRealtime.Deferred<JsonNode?>();
        model.SerializeClientEventHandler = clientEvent =>
            clientEvent.Type == "input-audio-append"
                ? serialized.Task
                : Task.FromResult(FakeLiveSerializer.Serialize(clientEvent));
        _browser.Contexts[1].Processors[0].OnAudioProcess?.Invoke(new float[1024]);
        await Flush();
        session.Disconnect();
        Assert.Equal(1, _browser.Track.StopCount);
        _browser.GetUserMedia = () => Task.FromResult<IRealtimeMediaStream>(new FakeStream());
        await session.Connect();
        _browser.Socket.Open();
        await Emit(
            new
            {
                type = "session-created",
                sessionId = "new",
                raw = new { },
            }
        );
        serialized.SetResult(
            new JsonObject { ["type"] = "input-audio-append", ["audio"] = "late" }
        );
        await Flush();

        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.Empty(errors);
        await session.ResumeAudioCapture();
        model.SerializeClientEventHandler = clientEvent =>
            Task.FromResult(FakeLiveSerializer.Serialize(clientEvent));
        _browser.Socket.SendFailure = new InvalidOperationException("Native WebSocket send failed");
        _browser.Contexts[3].Processors[0].OnAudioProcess?.Invoke(new float[1024]);
        await Flush();

        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Equal(1, _browser.Socket.CloseCount);
        Assert.Single(errors);
    }

    private static FakeRealtimeModel LiveModel() => new();

    private static HttpResponseMessage Json(string body) =>
        new(System.Net.HttpStatusCode.OK)
        {
            Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json"),
        };

    private static FakeRealtimeModel LegacyModel()
    {
        var model = LiveModel();
        model.Capabilities = null;
        model.GetWebSocketConfigHandler = (_, url) => new RealtimeModelV4WebSocketConfig(url);
        return model;
    }

    private Session Create(
        FakeRealtimeModel? model = null,
        RealtimeSessionApi? api = null,
        List<Exception>? errors = null,
        List<RealtimeModelV4ServerEvent>? events = null,
        int? maxEvents = null,
        ManualClock? clock = null
    )
    {
        var session = new Session(
            new RealtimeSessionOptions(
                model ?? LiveModel(),
                api ?? new RealtimeSessionApi { Websocket = "wss://relay.test" }
            )
            {
                MaxEvents = maxEvents,
                OnError = errors == null ? null : errors.Add,
                OnEvent =
                    events == null
                        ? null
                        : serverEvent =>
                        {
                            lock (events)
                            {
                                events.Add(serverEvent);
                            }
                        },
                HttpClient = _browser.CreateHttpClient(),
                AudioEnvironment = _browser.Environment,
                CreateWebSocket = _browser.CreateWebSocket,
                ScheduleTimeout = clock == null ? null : clock.Schedule,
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

    private async Task Ready(Session session, bool capture = true)
    {
        await session.Connect(new RealtimeConnectOptions { Capture = capture });
        _browser.Socket.Open();
        await Flush();
        await Emit(
            new
            {
                type = "session-started",
                sessionId = "s",
                delegationMode = "client",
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
}
