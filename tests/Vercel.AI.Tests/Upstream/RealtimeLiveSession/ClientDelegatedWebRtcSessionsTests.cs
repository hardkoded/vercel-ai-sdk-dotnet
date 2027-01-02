// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.RealtimeFixtures;

namespace Vercel.AI.Tests.Upstream.RealtimeLiveSession;

/// <summary>Port of <c>realtime-live-session.test.ts</c> &gt; <c>client-delegated WebRTC sessions</c>.</summary>
public sealed class ClientDelegatedWebRtcSessionsTests : IDisposable
{
    private const string Prefix =
        "packages/ai/src/realtime/realtime-live-session.test.ts::client-delegated WebRTC sessions::";

    private readonly FakeBrowser _browser = new();
    private readonly List<Session> _sessions = [];

    public void Dispose()
    {
        foreach (var session in _sessions)
        {
            session.OnPublish = null;
            session.Dispose();
        }
    }

    private sealed class Session(RealtimeSessionOptions options) : AbstractRealtimeSession(options)
    {
        public Action<string>? OnPublish { get; set; }

        public RealtimeState Snapshot => State;

        protected override void SetState(string key, object? value) => OnPublish?.Invoke(key);
    }

    private sealed class DeferredBlob(Task<string> text) : RealtimeBlob
    {
        public override Task<string> TextAsync() => text;
    }

    private sealed class Errors
    {
        private readonly ConcurrentQueue<Exception> _errors = new();

        public bool Throws { get; set; }

        public Action<Exception>? Hook { get; set; }

        public int Count => _errors.Count;

        public string[] Messages => [.. _errors.Select(e => e.Message)];

        public void Report(Exception error)
        {
            _errors.Enqueue(error);
            Hook?.Invoke(error);
            if (Throws)
            {
                throw new InvalidOperationException("application callback");
            }
        }
    }

    private Session Create(
        FakeRealtimeModel? model = null,
        RealtimeModelV4SessionConfig? sessionConfig = null,
        int? startupTimeoutMs = null,
        int? closeTimeoutMs = null,
        int? rtcDisconnectTimeoutMs = null,
        int? maxEvents = null,
        Action<RealtimeModelV4ServerEvent>? onEvent = null,
        Errors? errors = null,
        ManualClock? clock = null
    )
    {
        var session = new Session(
            new RealtimeSessionOptions(
                model ?? FakeRealtimeModel.Live(),
                new RealtimeSessionApi { Session = "/api/session" }
            )
            {
                SessionConfig = sessionConfig,
                StartupTimeoutMs = startupTimeoutMs,
                CloseTimeoutMs = closeTimeoutMs,
                RtcDisconnectTimeoutMs = rtcDisconnectTimeoutMs,
                MaxEvents = maxEvents,
                OnEvent = onEvent,
                OnError = errors == null ? null : errors.Report,
                ScheduleTimeout = clock == null ? null : clock.Schedule,
                WebRTCEnvironment = _browser.Environment,
            }
        );
        _sessions.Add(session);
        return session;
    }

    private FakeDataChannel Channel => _browser.Instances[^1].Dc;

    private static Task Flush() => FakeRealtime.FlushEvents();

    private async Task Emit(string json)
    {
        Channel.Emit(json);
        await Flush();
    }

    private static string Closed(int seconds, string reason = "requested") =>
        $"{{\"type\":\"session-closed\",\"usage\":{{\"seconds\":{seconds}}},\"reason\":\"{reason}\",\"raw\":{{}}}}";

    private static string Usage(int seconds) =>
        $"{{\"type\":\"session-usage\",\"usage\":{{\"seconds\":{seconds}}},\"raw\":{{}}}}";

    private static void AssertSent(FakeDataChannel channel, params string[] expected)
    {
        JsonNode?[] sent;
        lock (channel.Sent)
        {
            sent = [.. channel.Sent];
        }

        Assert.Equal(expected.Length, sent.Length);
        for (var i = 0; i < expected.Length; i++)
        {
            Assert.True(
                JsonNode.DeepEquals(JsonNode.Parse(expected[i]), sent[i]),
                $"sent[{i}] was {sent[i]?.ToJsonString()}, expected {expected[i]}"
            );
        }
    }

    private static async Task Until(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (!condition() && DateTime.UtcNow < deadline)
        {
            await Task.Delay(10);
        }
    }

    private RealtimeTrackEvent RemoteTrack() => new(_browser.Track, [_browser.Stream]);

    private static RealtimeModelV4ClientEvent ClientEvent(
        string type,
        string? eventId = null,
        string? content = null,
        string? delegationId = null
    ) =>
        new(type)
        {
            EventId = eventId,
            Content = content,
            DelegationId = delegationId,
        };

    [Fact]
    [UpstreamTest(
        Prefix
            + "negotiates one session with model-owned channel configuration and microphone media",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Negotiates_one_session_with_model_owned_channel_configuration_and_microphone_media()
    {
        var session = Create(
            sessionConfig: new RealtimeModelV4SessionConfig { Instructions = "Listen carefully" }
        );
        await session.Connect();
        await Flush();
        Assert.Equal(1, _browser.GetUserMediaCount);
        var pc = _browser.Instances[0];
        Assert.Equal(["model-events"], pc.DataChannelLabels);
        var addTrack = Assert.Single(pc.AddTrackCalls);
        Assert.Same(_browser.Track, addTrack.Track);
        Assert.Same(_browser.Stream, addTrack.Stream);
        var request = Assert.Single(_browser.Requests);
        Assert.Equal("/api/session", request.Url);
        Assert.Equal(
            "{\"sdp\":\"local-offer\",\"sessionConfig\":{\"instructions\":\"Listen carefully\"}}",
            request.Body
        );
        Assert.True(request.Signal.CanBeCanceled);
        Assert.Equal(["remote-answer"], pc.RemoteDescriptions);
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.Equal("session-1", session.Snapshot.Session?.SessionId);
        Assert.True(session.Snapshot.IsCapturing);
        AssertSent(Channel);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects submissions before session-started and duplicate connects",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_submissions_before_session_started_and_duplicate_connects()
    {
        _browser.AutoStart = false;
        var session = Create();
        await session.Connect();
        Assert.Equal(RealtimeStatus.Connecting, session.Snapshot.Status);
        var early = Assert.Throws<InvalidOperationException>(() =>
        {
            _ = session.SendEvent(ClientEvent("context-append", content: "too soon"));
        });
        Assert.Contains("not accepting", early.Message);
        var duplicate = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            session.Connect()
        );
        Assert.Contains("already active", duplicate.Message);
        await Emit(
            "{\"type\":\"session-started\",\"sessionId\":\"ready\",\"delegationMode\":\"client\",\"raw\":{}}"
        );
        await session.SendEvent(ClientEvent("context-append", content: "hello"));
        await Flush();
        AssertSent(
            Channel,
            "{\"type\":\"context-append\",\"content\":\"hello\",\"delegationId\":null}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "stops a late acquired microphone after disconnect and ignores stale setup",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Stops_a_late_acquired_microphone_after_disconnect_and_ignores_stale_setup()
    {
        var media = FakeRealtime.Deferred<IRealtimeMediaStream>();
        _browser.GetUserMediaOnce(media.Task);
        var session = Create();
        var connecting = session.Connect();
        session.Disconnect();
        await connecting;
        media.SetResult(_browser.Stream);
        await Flush();
        Assert.Equal(1, _browser.Track.StopCount);
        Assert.Empty(_browser.Requests);
        Assert.Empty(_browser.Instances);
        Assert.Equal(RealtimeFinalization.Unconfirmed, session.Snapshot.Session?.Finalization);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "aborts an SDP request and ignores its late answer after reconnect",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Aborts_an_SDP_request_and_ignores_its_late_answer_after_reconnect()
    {
        var response = FakeRealtime.Deferred<HttpResponseMessage>();
        _browser.FetchOnce(response.Task);
        var session = Create();
        var connecting = session.Connect();
        await Flush();
        var pc = _browser.Instances[0];
        var signal = _browser.Requests[0].Signal;
        session.Disconnect();
        await connecting;
        Assert.True(signal.IsCancellationRequested);
        _browser.GetUserMediaDefault = () => new FakeStream();
        await session.Connect();
        response.SetResult(FakeBrowser.JsonResponse("{\"sdp\":\"late\",\"sessionId\":\"late\"}"));
        await Flush();
        Assert.Empty(pc.RemoteDescriptions);
        Assert.Equal("session-1", session.Snapshot.Session?.SessionId);
    }

    [Theory]
    [InlineData("ice")]
    [InlineData("data-channel")]
    [InlineData("session-started")]
    [UpstreamTest(
        Prefix + "bounds %s startup and releases media",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Bounds_startup_and_releases_media(string stage)
    {
        if (stage == "ice")
        {
            _browser.Gather = false;
        }

        if (stage == "data-channel")
        {
            _browser.AutoOpen = false;
        }

        _browser.AutoStart = false;
        var errors = new Errors();
        var clock = new ManualClock();
        var session = Create(startupTimeoutMs: 50, errors: errors, clock: clock);
        var connecting = session.Connect();
        await Flush();
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(51));
        await connecting;
        await Flush();
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Equal(RealtimeFinalization.Unconfirmed, session.Snapshot.Session?.Finalization);
        Assert.Equal(1, _browser.Track.StopCount);
        Assert.True(errors.Count > 0);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not stop caller-owned tracks",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_stop_caller_owned_tracks()
    {
        var session = Create();
        await session.Connect(new RealtimeConnectOptions { Stream = _browser.Stream });
        session.Disconnect();
        Assert.Equal(0, _browser.GetUserMediaCount);
        Assert.Equal(0, _browser.Track.StopCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "tracks microphone interruption separately from protocol mute and detaches listeners",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Tracks_microphone_interruption_separately_from_protocol_mute_and_detaches_listeners()
    {
        var session = Create();
        await session.Connect(new RealtimeConnectOptions { Stream = _browser.Stream });
        _browser.Track.Muted = true;
        _browser.Track.DispatchEvent("mute");
        Assert.False(session.Snapshot.IsCapturing);
        Assert.False(session.Snapshot.Session?.IsInputMuted);
        _browser.Track.Muted = false;
        _browser.Track.DispatchEvent("unmute");
        Assert.True(session.Snapshot.IsCapturing);
        session.Disconnect();
        Assert.Equal(3, _browser.Track.RemoveListenerCount);
        _browser.Track.DispatchEvent("unmute");
        Assert.False(session.Snapshot.IsCapturing);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "releases media on an invalid SDP response and reports playback recovery failures",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Releases_media_on_an_invalid_SDP_response_and_reports_playback_recovery_failures()
    {
        var errors = new Errors();
        var session = Create(errors: errors);
        _browser.FetchOnce(new FakeBrowserResponse("{\"sdp\":42}").Message);
        await session.Connect();
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Equal(1, _browser.Track.StopCount);
        Assert.Contains("Invalid realtime session answer", errors.Messages);
        _browser.GetUserMediaDefault = () => new FakeStream();
        await session.Connect();
        _browser.Audio.FailNextPlay();
        _browser.Instances[^1].OnTrack?.Invoke(RemoteTrack());
        await Flush();
        Assert.Contains("autoplay blocked", errors.Messages);
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.False(session.Snapshot.IsPlaying);
        await session.ResumePlayback();
        _browser.Audio.OnPlaying?.Invoke();
        Assert.True(session.Snapshot.IsPlaying);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "retains exact overlapping fragments separately from conversation turns with bounded history",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Retains_exact_overlapping_fragments_separately_from_conversation_turns_with_bounded_history()
    {
        var events = new ConcurrentQueue<RealtimeModelV4ServerEvent>();
        var session = Create(maxEvents: 2, onEvent: events.Enqueue);
        await session.Connect();
        string[] fragments =
        [
            "{\"type\":\"transcript-fragment\",\"speaker\":\"user\",\"delta\":\" hello \",\"startMs\":0,\"endMs\":100,\"raw\":{}}",
            "{\"type\":\"transcript-fragment\",\"speaker\":\"assistant\",\"delta\":\"hello\",\"startMs\":50,\"endMs\":200,\"raw\":{}}",
            "{\"type\":\"transcript-fragment\",\"speaker\":\"user\",\"delta\":\"world\",\"startMs\":90,\"endMs\":110,\"raw\":{}}",
        ];
        foreach (var fragment in fragments)
        {
            await Emit(fragment);
        }

        var transcripts = session.Snapshot.Session!.Transcripts;
        Assert.Collection(
            transcripts,
            t =>
            {
                Assert.Equal("assistant", t.Speaker);
                Assert.Equal("hello", t.Delta);
                Assert.Equal(50, t.StartMs);
                Assert.Equal(200, t.EndMs);
            },
            t =>
            {
                Assert.Equal("user", t.Speaker);
                Assert.Equal("world", t.Delta);
                Assert.Equal(90, t.StartMs);
                Assert.Equal(110, t.EndMs);
            }
        );
        Assert.Empty(session.Snapshot.Messages);
        Assert.Equal(2, session.Snapshot.Events.Count);
        Assert.Equal(4, events.Count);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "serializes incoming asynchronous payload decoding",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Serializes_incoming_asynchronous_payload_decoding()
    {
        var session = Create();
        await session.Connect();
        var delayed = FakeRealtime.Deferred<string>();
        Channel.OnMessage?.Invoke(
            RealtimeDataChannelMessage.FromBlob(new DeferredBlob(delayed.Task))
        );
        Channel.Emit(Usage(2));
        await Flush();
        Assert.Null(session.Snapshot.Session?.Usage);
        delayed.SetResult(Usage(1));
        await Flush();
        Assert.Equal(2, session.Snapshot.Session?.Usage?.Seconds);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "waits for final usage on close, rejects submissions, and survives throwing callbacks",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Waits_for_final_usage_on_close_rejects_submissions_and_survives_throwing_callbacks()
    {
        var errors = new Errors { Throws = true };
        var session = Create(
            onEvent: _ => throw new InvalidOperationException("application"),
            errors: errors
        );
        await session.Connect();
        await Flush();
        await Emit(Usage(4));
        var closed = session.Close();
        Assert.Same(closed, session.Close());
        Assert.Equal(RealtimeStatus.Closing, session.Snapshot.Status);
        Assert.Equal(1, _browser.Track.StopCount);
        var late = Assert.Throws<InvalidOperationException>(() =>
        {
            _ = session.SendEvent(ClientEvent("context-append", content: "late"));
        });
        Assert.Contains("not accepting", late.Message);
        await Flush();
        AssertSent(Channel, "{\"type\":\"session-close\"}");
        await Emit(Closed(5));
        await closed;
        var state = session.Snapshot.Session!;
        Assert.Equal(5, state.Usage?.Seconds);
        Assert.Equal(RealtimeFinalization.Confirmed, state.Finalization);
        Assert.Equal("requested", state.TerminationReason);
        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
        Assert.Equal(1, _browser.Track.StopCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves final usage queued just before WebRTC data-channel closure",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_final_usage_queued_just_before_WebRTC_data_channel_closure()
    {
        var session = Create();
        await session.Connect();
        await Flush();
        var closed = session.Close();
        Channel.Emit(Closed(5));
        Channel.Close();
        await closed;
        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session?.Finalization);
        Assert.Equal(5, session.Snapshot.Session?.Usage?.Seconds);
    }

    [Theory]
    [InlineData("timeout")]
    [InlineData("loss")]
    [UpstreamTest(
        Prefix + "preserves last usage with unconfirmed finalization on %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_last_usage_with_unconfirmed_finalization(string reason)
    {
        var clock = new ManualClock();
        var session = Create(closeTimeoutMs: 50, clock: clock);
        await session.Connect();
        await Emit(Usage(4));
        var closed = session.Close();
        if (reason == "loss")
        {
            Channel.Close();
        }
        else
        {
            await clock.AdvanceAsync(TimeSpan.FromMilliseconds(51));
        }

        await closed;
        var state = session.Snapshot.Session!;
        Assert.Equal(4, state.Usage?.Seconds);
        Assert.Equal(RealtimeFinalization.Unconfirmed, state.Finalization);
        Assert.False(session.Snapshot.IsCapturing);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "updates mute from command acknowledgement without pretending capture stopped",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Updates_mute_from_command_acknowledgement_without_pretending_capture_stopped()
    {
        var session = Create();
        await session.Connect();
        await Flush();
        _ = session.SendEvent(ClientEvent("input-audio-mute", eventId: "mute-1"));
        Assert.False(session.Snapshot.Session?.IsInputMuted);
        await Emit(
            "{\"type\":\"command-acknowledged\",\"command\":\"opaque-provider-command\",\"clientEventId\":\"mute-1\",\"raw\":{}}"
        );
        Assert.True(session.Snapshot.Session?.IsInputMuted);
        Assert.True(session.Snapshot.IsCapturing);
        Assert.True(_browser.Track.Enabled);
        var audio = Assert.ThrowsAny<Exception>(() => session.SendAudio("audio"));
        Assert.Contains("JSON audio", audio.Message);
        session.StartAudioCapture(new FakeStream());
        await Flush();
        Assert.NotEmpty(_browser.Instances[0].Sender.ReplaceTrackCalls);
        session.StopAudioCapture();
        await Flush();
        Assert.False(session.Snapshot.IsCapturing);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "reflects media playback and never cuts it off on user speech or custom response events",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reflects_media_playback_and_never_cuts_it_off_on_user_speech_or_custom_response_events()
    {
        var session = Create();
        await session.Connect();
        var pc = _browser.Instances[0];
        pc.OnTrack?.Invoke(RemoteTrack());
        Assert.Same(_browser.Stream, _browser.Audio.SrcObject);
        Assert.False(session.Snapshot.IsPlaying);
        _browser.Audio.OnPlaying?.Invoke();
        Assert.True(session.Snapshot.IsPlaying);
        await Emit("{\"type\":\"speech-started\",\"raw\":{}}");
        await Emit(
            "{\"type\":\"custom\",\"rawType\":\"response.event\",\"raw\":{\"type\":\"response.event\",\"event\":{\"type\":\"response.completed\"}}}"
        );
        Assert.Equal(0, _browser.Audio.PauseCount);
        Assert.True(session.Snapshot.IsPlaying);
        _browser.Audio.OnWaiting?.Invoke();
        Assert.False(session.Snapshot.IsPlaying);
        await session.ResumePlayback();
        Assert.Equal(2, _browser.Audio.PlayCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "leaves client delegation handling and context submission to the application",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Leaves_client_delegation_handling_and_context_submission_to_the_application()
    {
        var toolCalls = 0;
        var events = new ConcurrentQueue<RealtimeModelV4ServerEvent>();
        var session = Create(onEvent: events.Enqueue);
        session.OnToolCall = _ =>
        {
            Interlocked.Increment(ref toolCalls);
            return Task.FromResult<System.Text.Json.JsonElement?>(null);
        };
        await session.Connect();
        await Emit(
            "{\"type\":\"delegation-created\",\"delegationId\":\"d1\",\"target\":\"client\",\"raw\":{}}"
        );
        await Emit(
            "{\"type\":\"custom\",\"rawType\":\"response.event\",\"raw\":{\"type\":\"response.event\",\"event\":{\"type\":\"response.output_item.done\"}}}"
        );
        Assert.Equal(0, toolCalls);
        AssertSent(Channel);
        Assert.Empty(session.Snapshot.Messages);
        Assert.Single(session.Snapshot.Session!.Delegations);
        await session.SendEvent(
            ClientEvent(
                "context-append",
                eventId: "context-1",
                content: "Application result",
                delegationId: "d1"
            )
        );
        await Emit(
            "{\"type\":\"command-acknowledged\",\"clientEventId\":\"context-1\",\"command\":\"session.thinking.append\",\"raw\":{}}"
        );
        AssertSent(
            Channel,
            "{\"type\":\"context-append\",\"content\":\"Application result\",\"delegationId\":\"d1\",\"eventId\":\"context-1\"}"
        );
        Assert.Contains(events, e => e.Type == "command-acknowledged");
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "honors stop capture during initial microphone acquisition and negotiates a reusable sender",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Honors_stop_capture_during_initial_microphone_acquisition_and_negotiates_a_reusable_sender()
    {
        var media = FakeRealtime.Deferred<IRealtimeMediaStream>();
        _browser.GetUserMediaOnce(media.Task);
        var session = Create();
        var connecting = session.Connect();
        session.StopAudioCapture();
        media.SetResult(_browser.Stream);
        await connecting;
        await Flush();
        Assert.Equal(1, _browser.Track.StopCount);
        Assert.False(session.Snapshot.IsCapturing);
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.Empty(_browser.Instances[0].AddTrackCalls);
        Assert.Equal(1, _browser.Instances[0].AddTransceiverCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "keeps a transiently disconnected peer alive, cancels grace on recovery, and expires once",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Keeps_a_transiently_disconnected_peer_alive_cancels_grace_on_recovery_and_expires_once()
    {
        var errors = new Errors();
        var clock = new ManualClock();
        var session = Create(errors: errors, rtcDisconnectTimeoutMs: 500, clock: clock);
        await session.Connect();
        var pc = _browser.Instances[0];
        pc.ConnectionState = RealtimePeerConnectionState.Disconnected;
        pc.OnConnectionStateChange?.Invoke();
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(499));
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.Equal(0, _browser.Track.StopCount);
        pc.ConnectionState = RealtimePeerConnectionState.Connected;
        pc.OnConnectionStateChange?.Invoke();
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(10_000));
        Assert.Equal(0, errors.Count);
        pc.ConnectionState = RealtimePeerConnectionState.Disconnected;
        pc.OnConnectionStateChange?.Invoke();
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(501));
        await Flush();
        Assert.Equal(["Realtime peer disconnected beyond recovery grace period"], errors.Messages);
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Equal(1, _browser.Track.StopCount);
        Assert.Equal(1, pc.CloseCount);
    }

    [Theory]
    [InlineData("ice")]
    [InlineData("data-channel")]
    [UpstreamTest(
        Prefix + "reports pre-open %s failure once even when onError throws",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reports_pre_open_failure_once_even_when_onError_throws(string kind)
    {
        _browser.AutoOpen = false;
        _browser.AutoStart = false;
        var errors = new Errors { Throws = true };
        var session = Create(errors: errors);
        var connecting = session.Connect();
        await Flush();
        var pc = _browser.Instances[0];
        if (kind == "ice")
        {
            pc.IceConnectionState = RealtimeIceConnectionState.Failed;
            pc.OnIceConnectionStateChange?.Invoke();
        }
        else
        {
            pc.Dc.Close();
        }

        await connecting;
        await Flush();
        Assert.Equal(
            [kind == "ice" ? "Realtime ICE connection failed" : "Realtime data channel closed"],
            errors.Messages
        );
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Equal(1, _browser.Track.StopCount);
        Assert.Equal(1, pc.CloseCount);
    }

    [Theory]
    [InlineData("before-close")]
    [InlineData("during-close")]
    [UpstreamTest(
        Prefix + "drains a queued terminal Blob %s with exactly one normalized final event",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Drains_a_queued_terminal_Blob_with_exactly_one_normalized_final_event(
        string timing
    )
    {
        var errors = new Errors();
        var events = new ConcurrentQueue<RealtimeModelV4ServerEvent>();
        var session = Create(errors: errors, onEvent: events.Enqueue);
        await session.Connect();
        var terminal = FakeRealtime.Deferred<string>();
        var closed = timing == "during-close" ? session.Close() : Task.CompletedTask;
        Channel.OnMessage?.Invoke(
            RealtimeDataChannelMessage.FromBlob(new DeferredBlob(terminal.Task))
        );
        Channel.Close();
        Assert.Equal(RealtimeStatus.Closing, session.Snapshot.Status);
        await Flush();
        Assert.False(session.Snapshot.IsCapturing);
        Assert.Equal(0, errors.Count);
        terminal.SetResult(Closed(9));
        await Flush();
        await closed;
        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session?.Finalization);
        Assert.Equal(9, session.Snapshot.Session?.Usage?.Seconds);
        Assert.Equal(0, errors.Count);
        Assert.Equal(1, events.Count(e => e.Type == "session-closed"));
        Assert.Equal(1, _browser.Track.StopCount);
        Assert.Equal(1, _browser.Instances[0].CloseCount);
    }

    [Theory]
    [InlineData("empty")]
    [InlineData("blocked")]
    [UpstreamTest(
        Prefix + "reports unexpected closure once after %s drain and ignores late terminal events",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reports_unexpected_closure_once_after_drain_and_ignores_late_terminal_events(
        string drain
    )
    {
        var errors = new Errors { Throws = true };
        var clock = new ManualClock();
        var session = Create(errors: errors, clock: clock);
        await session.Connect();
        var terminal = FakeRealtime.Deferred<string>();
        if (drain == "blocked")
        {
            Channel.OnMessage?.Invoke(
                RealtimeDataChannelMessage.FromBlob(new DeferredBlob(terminal.Task))
            );
        }

        Channel.Close();
        await Flush();
        if (drain == "blocked")
        {
            Assert.Equal(0, errors.Count);
            await clock.AdvanceAsync(TimeSpan.FromMilliseconds(999));
            Assert.Equal(0, errors.Count);
            await clock.AdvanceAsync(TimeSpan.FromMilliseconds(1));
            await Flush();
        }

        Assert.Equal(["Realtime data channel closed"], errors.Messages);
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Equal(RealtimeFinalization.Unconfirmed, session.Snapshot.Session?.Finalization);
        Assert.Equal(1, _browser.Instances[0].CloseCount);
        terminal.SetResult(Closed(99));
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(20_000));
        await Flush();
        Assert.Equal(RealtimeFinalization.Unconfirmed, session.Snapshot.Session?.Finalization);
        Assert.Equal(1, errors.Count);
    }

    [Theory]
    [InlineData("data-channel", "status")]
    [InlineData("data-channel", "isCapturing")]
    [InlineData("ice", "status")]
    [InlineData("ice", "isCapturing")]
    [UpstreamTest(
        Prefix
            + "joins application close from a %s %s subscriber while retaining queued terminal usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Joins_application_close_from_a_subscriber_while_retaining_queued_terminal_usage(
        string cause,
        string key
    )
    {
        var session = Create();
        await session.Connect(new RealtimeConnectOptions { Stream = _browser.Stream });
        var pc = _browser.Instances[0];
        var terminal = FakeRealtime.Deferred<string>();
        pc.Dc.OnMessage?.Invoke(
            RealtimeDataChannelMessage.FromBlob(new DeferredBlob(terminal.Task))
        );
        Task? first = null;
        Task? second = null;
        var settled = false;
        session.OnPublish = changed =>
        {
            if (changed != key || first != null)
            {
                return;
            }

            session.OnPublish = null;
            first = session.Close();
            second = session.Close();
            _ = first.ContinueWith(_ => settled = true, TaskScheduler.Default);
        };
        if (cause == "data-channel")
        {
            pc.Dc.Close();
        }
        else
        {
            pc.IceConnectionState = RealtimeIceConnectionState.Failed;
            pc.OnIceConnectionStateChange?.Invoke();
        }

        await Flush();
        var settledBeforeTerminal = settled;
        terminal.SetResult(Closed(12));
        await Flush();
        Assert.NotNull(first);
        await first!.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Same(first, second);
        Assert.False(settledBeforeTerminal);
        var state = session.Snapshot.Session!;
        Assert.Equal(RealtimeFinalization.Confirmed, state.Finalization);
        Assert.Equal(12, state.Usage?.Seconds);
        Assert.Equal(
            cause == "ice" ? RealtimeStatus.Error : RealtimeStatus.Disconnected,
            session.Snapshot.Status
        );
        Assert.Equal(1, pc.CloseCount);
        Assert.Equal(0, _browser.Track.StopCount);
        AssertSent(pc.Dc);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves failed ICE as the cause even when queued terminal usage is confirmed",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_failed_ICE_as_the_cause_even_when_queued_terminal_usage_is_confirmed()
    {
        var errors = new Errors();
        var session = Create(errors: errors);
        await session.Connect();
        // A blob keeps the terminal event queued until the failure is observed; a string would race the
        // thread pool, where JavaScript microtasks run after the current task.
        var terminal = FakeRealtime.Deferred<string>();
        Channel.OnMessage?.Invoke(
            RealtimeDataChannelMessage.FromBlob(new DeferredBlob(terminal.Task))
        );
        var pc = _browser.Instances[0];
        pc.IceConnectionState = RealtimeIceConnectionState.Failed;
        pc.OnIceConnectionStateChange?.Invoke();
        terminal.SetResult(Closed(9));
        await Flush();
        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session?.Finalization);
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Equal(["Realtime ICE connection failed"], errors.Messages);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "supports borrowed reattachment after receive-only setup and detaches on close",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Supports_borrowed_reattachment_after_receive_only_setup_and_detaches_on_close()
    {
        var session = Create();
        await session.Connect(new RealtimeConnectOptions { Capture = false });
        Assert.Equal(0, _browser.GetUserMediaCount);
        session.StartAudioCapture(_browser.Stream);
        await Flush();
        session.StopAudioCapture();
        await Flush();
        Assert.False(session.Snapshot.IsCapturing);
        await session.ResumeAudioCapture();
        Assert.True(session.Snapshot.IsCapturing);
        var closed = session.Close();
        await Flush();
        Assert.False(session.Snapshot.IsCapturing);
        var calls = _browser.Instances[0].Sender.ReplaceTrackCalls;
        Assert.Null(calls[^1]);
        await Emit(Closed(1));
        await closed;
        Assert.Equal(0, _browser.Track.StopCount);
        Assert.True(_browser.Track.Enabled);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects provider delegation explicitly before publishing readiness",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_provider_delegation_explicitly_before_publishing_readiness()
    {
        _browser.AutoStart = false;
        var errors = new Errors();
        var session = Create(errors: errors);
        await session.Connect();
        await Emit(
            "{\"type\":\"session-started\",\"sessionId\":\"unsupported\",\"delegationMode\":\"provider\",\"raw\":{}}"
        );
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Null(session.Snapshot.Session?.SessionId);
        Assert.Equal(1, _browser.Track.StopCount);
        Assert.Contains("client delegation only", errors.Messages[0]);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "uses explicit lifecycle capabilities for turn-based RTC without inferring provider delegation",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Uses_explicit_lifecycle_capabilities_for_turn_based_RTC_without_inferring_provider_delegation()
    {
        var model = FakeRealtimeModel.Live();
        var capabilities = model.Capabilities!;
        model.Capabilities = new RealtimeModelV4Capabilities
        {
            Conversation = "turn-based",
            Transports = capabilities.Transports,
            Connections = capabilities.Connections,
            Startup = capabilities.Startup,
            Finalization = capabilities.Finalization,
        };
        var session = Create(model);
        await session.Connect(new RealtimeConnectOptions { Capture = false });
        await Flush();
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.Equal("client", session.Snapshot.Session?.DelegationMode);
        var closed = session.Close();
        await Emit(Closed(2));
        await closed;
        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session?.Finalization);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "keeps turn-based RTC capture on the sender without opting into legacy PCM capture",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Keeps_turn_based_RTC_capture_on_the_sender_without_opting_into_legacy_PCM_capture()
    {
        _browser.AutoStart = false;
        var model = FakeRealtimeModel.Live();
        model.Capabilities = new RealtimeModelV4Capabilities
        {
            Conversation = "turn-based",
            Transports = ["webrtc"],
            Connections = ["webrtc"],
        };
        var session = Create(model);
        await session.Connect(new RealtimeConnectOptions { Capture = false });
        await Emit("{\"type\":\"session-created\",\"sessionId\":\"turn-based\",\"raw\":{}}");
        session.StartAudioCapture(_browser.Stream);
        await Flush();
        var pc = _browser.Instances[0];
        Assert.Same(_browser.Track, pc.Sender.Track);
        Assert.True(session.Snapshot.IsCapturing);
        session.StopAudioCapture();
        await Flush();
        Assert.Null(pc.Sender.Track);
        Assert.False(session.Snapshot.IsCapturing);
        Assert.Equal(0, _browser.Track.StopCount);
        Assert.Equal(0, _browser.GetUserMediaCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "isolates failed close draining and stale media callbacks from an onError reconnect",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Isolates_failed_close_draining_and_stale_media_callbacks_from_an_onError_reconnect()
    {
        var serialized = FakeRealtime.Deferred<bool>();
        var inbound = FakeRealtime.Deferred<string>();
        var model = FakeRealtimeModel.Live();
        model.SerializeClientEventHandler = async clientEvent =>
        {
            if (clientEvent.Type == "session-close")
            {
                await serialized.Task;
                throw new InvalidOperationException("close serialization failed");
            }

            return FakeRealtimeModel.SerializeLive(clientEvent);
        };
        var errors = new Errors();
        var clock = new ManualClock();
        var session = Create(model, errors: errors, clock: clock);
        await session.Connect();
        var pc = _browser.Instances[0];
        var onPlaying = _browser.Audio.OnPlaying;
        var onTrack = pc.OnTrack;
        Channel.OnMessage?.Invoke(
            RealtimeDataChannelMessage.FromBlob(new DeferredBlob(inbound.Task))
        );
        Task? reconnecting = null;
        var reconnected = false;
        errors.Hook = _ =>
        {
            if (reconnected)
            {
                return;
            }

            reconnected = true;
            session.Disconnect();
            reconnecting = session.Connect(new RealtimeConnectOptions { Capture = false });
        };
        var closed = session.Close();
        await Flush();
        serialized.SetResult(true);
        await Flush();
        await reconnecting!;
        await closed;
        inbound.SetResult(Closed(99));
        onPlaying?.Invoke();
        onTrack?.Invoke(RemoteTrack());
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(20_000));
        await Flush();
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.False(session.Snapshot.IsPlaying);
        Assert.Equal(RealtimeFinalization.Pending, session.Snapshot.Session?.Finalization);
        Assert.Null(session.Snapshot.Session?.Usage);
        Assert.Equal(1, pc.CloseCount);
        Assert.Equal(0, _browser.Instances[1].CloseCount);
        await session.SendEvent(ClientEvent("input-audio-mute", eventId: "new-attempt"));
        AssertSent(Channel, "{\"type\":\"input-audio-mute\",\"eventId\":\"new-attempt\"}");
        Assert.Equal(1, errors.Count);
    }

    [Theory]
    [InlineData("configuration")]
    [InlineData("parser")]
    [UpstreamTest(
        Prefix + "abandons old RTC setup when provider %s construction reconnects",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Abandons_old_RTC_setup_when_provider_construction_reconnects(string phase)
    {
        var model = FakeRealtimeModel.Live();
        var session = Create(model);
        Task? reconnecting = null;
        var replaced = false;
        void Reconnect()
        {
            if (replaced)
            {
                return;
            }

            replaced = true;
            session.Disconnect();
            reconnecting = session.Connect(new RealtimeConnectOptions { Capture = false });
        }

        if (phase == "configuration")
        {
            model.GetWebRTCConfigHandler = () =>
            {
                Reconnect();
                return new RealtimeModelV4WebRTCConfig("model-events");
            };
        }
        else
        {
            model.CreateServerEventParserHandler = () =>
            {
                Reconnect();
                return raw => [FakeRealtimeModel.ParseLive(raw)];
            };
        }

        await session.Connect(new RealtimeConnectOptions { Capture = false });
        await reconnecting!;
        await Flush();
        Assert.Single(_browser.Requests);
        Assert.Equal(0, _browser.GetUserMediaCount);
        var peers = _browser.Instances;
        Assert.Equal(phase == "configuration" ? 1 : 2, peers.Count);
        if (phase == "parser")
        {
            Assert.Equal(1, peers[0].CloseCount);
            Assert.Equal(0, peers[0].CreateOfferCount);
        }

        Assert.Equal(0, peers[^1].CloseCount);
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not negotiate an old sender after a capture subscriber disconnects",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_negotiate_an_old_sender_after_a_capture_subscriber_disconnects()
    {
        var session = Create();
        session.OnPublish = key =>
        {
            if (key == "isCapturing" && session.Snapshot.IsCapturing)
            {
                session.Disconnect();
            }
        };
        await session.Connect();
        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
        Assert.Equal(0, _browser.Instances[0].CreateOfferCount);
        Assert.Empty(_browser.Requests);
        Assert.Equal(1, _browser.Track.StopCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "honors a reentrant capture stop while replacing an attached microphone",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Honors_a_reentrant_capture_stop_while_replacing_an_attached_microphone()
    {
        var session = Create();
        await session.Connect();
        session.OnPublish = key =>
        {
            if (key == "isCapturing" && !session.Snapshot.IsCapturing)
            {
                session.StopAudioCapture();
            }
        };
        await session.ResumeAudioCapture();
        Assert.Equal(1, _browser.GetUserMediaCount);
        Assert.Equal(1, _browser.Track.StopCount);
        Assert.Null(_browser.Instances[0].Sender.Track);
        Assert.False(session.Snapshot.IsCapturing);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "selects the active second track once and observes only the transmitted track",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Selects_the_active_second_track_once_and_observes_only_the_transmitted_track()
    {
        var disabled = new FakeTrack { Enabled = false };
        var active = new FakeTrack();
        var stream = new FakeStream(disabled, active);
        var session = Create();
        await session.Connect(new RealtimeConnectOptions { Stream = stream });
        var pc = _browser.Instances[0];
        var addTrack = Assert.Single(pc.AddTrackCalls);
        Assert.Same(active, addTrack.Track);
        Assert.Same(stream, addTrack.Stream);
        Assert.True(session.Snapshot.IsCapturing);
        disabled.Enabled = true;
        active.Muted = true;
        active.DispatchEvent("mute");
        Assert.False(session.Snapshot.IsCapturing);
        Assert.Same(active, pc.Sender.Track);
        Assert.Empty(pc.Sender.ReplaceTrackCalls);
        disabled.DispatchEvent("unmute");
        Assert.False(session.Snapshot.IsCapturing);
        active.Muted = false;
        active.DispatchEvent("unmute");
        Assert.True(session.Snapshot.IsCapturing);
        active.ReadyState = RealtimeMediaStreamTrackState.Ended;
        active.DispatchEvent("ended");
        Assert.False(session.Snapshot.IsCapturing);
        session.Disconnect();
        Assert.Equal(0, disabled.StopCount);
        Assert.Equal(0, active.StopCount);
        Assert.True(disabled.Enabled);
        Assert.True(active.Enabled);
    }

    [Theory]
    [InlineData("disabled")]
    [InlineData("muted")]
    [UpstreamTest(
        Prefix + "reports a single %s transmitted track as inactive",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reports_a_single_transmitted_track_as_inactive(string state)
    {
        if (state == "disabled")
        {
            _browser.Track.Enabled = false;
        }
        else
        {
            _browser.Track.Muted = true;
        }

        var session = Create();
        await session.Connect(new RealtimeConnectOptions { Stream = _browser.Stream });
        Assert.Same(_browser.Track, _browser.Instances[0].Sender.Track);
        Assert.False(session.Snapshot.IsCapturing);
        session.Disconnect();
        Assert.Equal(0, _browser.Track.StopCount);
        Assert.Equal(state != "disabled", _browser.Track.Enabled);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "refreshes silently changed borrowed tracks only through explicit capture controls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Refreshes_silently_changed_borrowed_tracks_only_through_explicit_capture_controls()
    {
        var session = Create();
        await session.Connect(new RealtimeConnectOptions { Stream = _browser.Stream });
        var pc = _browser.Instances[0];
        Assert.True(session.Snapshot.IsCapturing);

        _browser.Track.Enabled = false;
        await Flush();
        Assert.True(session.Snapshot.IsCapturing);
        await session.ResumeAudioCapture();
        Assert.False(session.Snapshot.IsCapturing);
        Assert.Same(_browser.Track, pc.Sender.Track);
        Assert.False(_browser.Track.Enabled);

        _browser.Track.Enabled = true;
        await Flush();
        Assert.False(session.Snapshot.IsCapturing);
        await session.ResumeAudioCapture();
        Assert.True(session.Snapshot.IsCapturing);
        Assert.Same(_browser.Track, pc.Sender.Track);

        _browser.Track.Stop();
        await Flush();
        Assert.True(session.Snapshot.IsCapturing);
        var ended = await Assert.ThrowsAnyAsync<Exception>(() => session.ResumeAudioCapture());
        Assert.Contains("live audio track", ended.Message);
        Assert.False(session.Snapshot.IsCapturing);
        Assert.Null(pc.Sender.Track);

        var disabled = new FakeTrack { Enabled = false };
        var active = new FakeTrack();
        session.StartAudioCapture(new FakeStream(_browser.Track, disabled, active));
        await Flush();
        Assert.Same(active, pc.Sender.Track);
        Assert.True(session.Snapshot.IsCapturing);
        Assert.Equal(0, _browser.GetUserMediaCount);
        Assert.Single(_browser.Requests);
        session.Disconnect();
        Assert.Equal(1, _browser.Track.StopCount);
        Assert.Equal(0, disabled.StopCount);
        Assert.Equal(0, active.StopCount);
        Assert.False(disabled.Enabled);
        Assert.True(active.Enabled);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "uses the same active-track selection when attaching capture after receive-only setup",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Uses_the_same_active_track_selection_when_attaching_capture_after_receive_only_setup()
    {
        var session = Create();
        await session.Connect(new RealtimeConnectOptions { Capture = false });
        var muted = new FakeTrack { Muted = true };
        var active = new FakeTrack();
        session.StartAudioCapture(new FakeStream(muted, active));
        await Flush();
        var pc = _browser.Instances[0];
        Assert.Same(active, pc.Sender.ReplaceTrackCalls[^1]);
        Assert.True(session.Snapshot.IsCapturing);
        active.ReadyState = RealtimeMediaStreamTrackState.Ended;
        active.DispatchEvent("ended");
        Assert.False(session.Snapshot.IsCapturing);
        session.Disconnect();
        Assert.Equal(0, muted.StopCount);
        Assert.Equal(0, active.StopCount);
    }

    private sealed class FakeBrowserResponse(string json)
    {
        public HttpResponseMessage Message { get; } = FakeBrowser.JsonResponse(json);
    }
}
