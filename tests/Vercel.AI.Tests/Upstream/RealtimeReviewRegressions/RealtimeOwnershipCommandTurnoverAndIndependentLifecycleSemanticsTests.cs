// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.ProviderUtils;
using Vercel.AI.Tests.Upstream.RealtimeFixtures;
using Vercel.AI.Ui;

namespace Vercel.AI.Tests.Upstream.RealtimeReviewRegressions;

/// <summary>
/// Port of <c>realtime-review-regressions.test.ts</c> &gt; <c>realtime ownership, command turnover, and independent lifecycle semantics</c>.
/// The upstream fake timers become real timers with short deadlines.
/// </summary>
public sealed class RealtimeOwnershipCommandTurnoverAndIndependentLifecycleSemanticsTests
    : IDisposable
{
    private const string Prefix =
        "packages/ai/src/realtime/realtime-review-regressions.test.ts::realtime ownership, command turnover, and independent lifecycle semantics::";
    private const string ManualPrefix =
        "packages/ai/src/realtime/realtime-review-regressions.test.ts::realtime ownership, command turnover, and independent lifecycle semantics > %s manual audio rejection ownership::";

    private static readonly JsonSerializerOptions s_relaxed = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly LiveBrowser _browser = new();
    private readonly List<Session> _sessions = [];

    public RealtimeOwnershipCommandTurnoverAndIndependentLifecycleSemanticsTests()
    {
        _browser.Fetch = _ => Task.FromResult(TokenResponse());
    }

    public void Dispose()
    {
        foreach (var session in _sessions)
        {
            session.Dispose();
        }
    }

    [Theory]
    [InlineData("subscriber", "terminal")]
    [InlineData("onError", "terminal")]
    [InlineData("subscriber", "timeout")]
    [InlineData("onError", "timeout")]
    [UpstreamTest(
        "packages/ai/src/realtime/realtime-review-regressions.test.ts::realtime ownership, command turnover, and independent lifecycle semantics::joins failure draining when $from calls close, completing via $completion",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Joins_failure_draining_when_from_calls_close_completing_via_completion(
        string from,
        string completion
    )
    {
        var errors = new ErrorLog();
        var clock = new ManualClock();
        var session = Create(errors: errors, clock: clock);
        await StartWebSocket(session);
        await Emit(
            new
            {
                type = "session-usage",
                usage = new { seconds = 5 },
                raw = new { },
            }
        );
        var text = FakeRealtime.Deferred<string>();
        Task? closed = null;
        var settled = 0;
        void Close()
        {
            if (closed != null)
            {
                return;
            }

            session.OnUpdate = null;
            closed = session.Close();
            _ = closed.ContinueWith(_ => Interlocked.Increment(ref settled));
        }

        if (from == "subscriber")
        {
            session.OnUpdate = () =>
            {
                if (session.Snapshot.Status == RealtimeStatus.Error)
                {
                    Close();
                }
            };
        }
        else
        {
            errors.Hook = _ => Close();
        }

        // .NET-only: upstream queues both messages in one tick, before any of them is processed. Here the incoming
        // queue runs on the thread pool and can reject the audio-delta (and start draining) before the second message
        // arrives, so the delta is held back until both are queued.
        var audioDelta = FakeRealtime.Deferred<string>();
        Socket.Receive(new DelayedLiveBlob(audioDelta.Task));
        Socket.Receive(new DelayedLiveBlob(text.Task));
        audioDelta.SetResult(
            JsonSerializer.Serialize(
                new
                {
                    type = "audio-delta",
                    responseId = "r",
                    itemId = "a",
                    delta = "AAA=",
                    raw = new { },
                }
            )
        );
        await Flush();
        Assert.NotNull(closed);
        Assert.Equal(0, Volatile.Read(ref settled));
        Assert.Same(closed, session.Close());
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(999));
        Assert.Equal(0, Volatile.Read(ref settled));
        if (completion == "timeout")
        {
            await clock.AdvanceAsync(TimeSpan.FromMilliseconds(1));
        }

        text.SetResult(Closed(7.125));
        await closed!.WaitAsync(TimeSpan.FromSeconds(5));
        await Flush();

        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Equal(
            completion == "terminal"
                ? RealtimeFinalization.Confirmed
                : RealtimeFinalization.Unconfirmed,
            session.Snapshot.Session!.Finalization
        );
        Assert.Equal(completion == "terminal" ? 7.125 : 5, session.Snapshot.Session.Usage!.Seconds);
        Assert.Equal(1, Volatile.Read(ref settled));
        var error = Assert.Single(errors.All);
        Assert.Contains("Turn-based audio-delta", error.Message);
        Assert.Equal(1, Socket.CloseCount);
        Assert.DoesNotContain(Types(Socket), type => type == "session-close");
    }

    [Theory]
    [InlineData("legacy", "dispose")]
    [InlineData("legacy", "disconnect")]
    [InlineData("continuous", "dispose")]
    [InlineData("continuous", "disconnect")]
    [UpstreamTest(
        ManualPrefix + "suppresses a queued manual audio rejection after ordinary %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Suppresses_a_queued_manual_audio_rejection_after_ordinary_teardown(
        string profile,
        string teardown
    )
    {
        var (session, model, errors, _) = await SetupManual(profile);
        var ws = Socket;
        ws.ClearSendCount();
        // Park the queued send in serialization, as upstream's tick ordering parks it in the promise
        // queue: without the gate the thread-pool send can transmit before the teardown below runs.
        var pending = FakeRealtime.Deferred<bool>();
        model.SerializeClientEventHandler = async clientEvent =>
        {
            await pending.Task;
            return Identity(clientEvent);
        };
        session.SendAudio(ManualAudio);
        await Flush();
        if (teardown == "dispose")
        {
            session.Dispose();
        }
        else
        {
            session.Disconnect();
        }

        pending.SetResult(true);
        var snapshot = session.Snapshot;
        await Flush();
        Assert.Equal(0, errors.Count);
        Assert.Equal(0, ws.SendCount);
        Assert.Equal(1, ws.CloseCount);
        Assert.Same(snapshot, session.Snapshot);
        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
    }

    [Theory]
    [InlineData("legacy")]
    [InlineData("continuous")]
    [UpstreamTest(
        ManualPrefix + "reports active manual audio errors recoverably and permits the next send",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reports_active_manual_audio_errors_recoverably_and_permits_the_next_send(
        string profile
    )
    {
        var (session, _, errors, _) = await SetupManual(profile);
        var error = new InvalidOperationException("Manual audio send failed");
        Socket.SendFailure = error;
        session.SendAudio(ManualAudio);
        await Flush();
        Assert.Same(error, Assert.Single(errors.All));
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        session.SendAudio(ManualAudio);
        await Flush();
        Assert.True(
            JsonNode.DeepEquals(
                new JsonObject { ["type"] = "input-audio-append", ["audio"] = ManualAudio },
                Socket.Sent[^1]
            )
        );
        Assert.Equal(0, Socket.CloseCount);
        Assert.Equal(1, errors.Count);
    }

    [Theory]
    [InlineData("legacy")]
    [InlineData("continuous")]
    [UpstreamTest(
        ManualPrefix
            + "ignores a retired connection rejection without suppressing replacement errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Ignores_a_retired_connection_rejection_without_suppressing_replacement_errors(
        string profile
    )
    {
        var (session, model, errors, connect) = await SetupManual(profile);
        var pending = FakeRealtime.Deferred<bool>();
        var original = model.SerializeClientEventHandler;
        model.SerializeClientEventHandler = async clientEvent =>
        {
            await pending.Task;
            return Identity(clientEvent);
        };
        session.SendAudio(ManualAudio);
        await Flush();
        var oldSocket = Socket;
        session.Disconnect();
        model.SerializeClientEventHandler = original;
        await connect();
        var replacement = Socket;
        pending.SetResult(true);
        await Flush();
        Assert.Equal(0, errors.Count);
        Assert.Equal(1, oldSocket.CloseCount);
        var error = new InvalidOperationException("Replacement audio send failed");
        replacement.SendFailure = error;
        session.SendAudio(ManualAudio);
        await Flush();
        Assert.Same(error, Assert.Single(errors.All));
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.Equal(0, replacement.CloseCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "starts explicit legacy capture immediately before connect and keeps the same engine through asynchronous setup",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Starts_explicit_legacy_capture_immediately_before_connect_and_keeps_the_same_engine_through_asynchronous_setup()
    {
        var setup = FakeRealtime.Deferred<HttpResponseMessage>();
        _browser.Fetch = _ => setup.Task;
        var errors = new ErrorLog();
        var session = Create(TokenModel(), new RealtimeSessionApi { Token = "/token" }, errors);
        session.StartAudioCapture(_browser.Stream);
        Assert.True(session.Snapshot.IsCapturing);
        Assert.Single(_browser.Contexts);
        var capture = _browser.Contexts[0];
        void Process() => capture.Processors[0].OnAudioProcess?.Invoke(new float[1024]);
        Process();
        Assert.Empty(_browser.Sockets);
        var connecting = session.Connect();
        Process();
        Assert.True(session.Snapshot.IsCapturing);
        Assert.Equal(0, capture.CloseCount);
        setup.SetResult(TokenResponse());
        await connecting;
        Socket.Open();
        Process();
        await Flush();
        Assert.Equal(["session-update"], Types(Socket));
        await Emit(
            new
            {
                type = "session-created",
                sessionId = "legacy",
                raw = new { },
            }
        );
        Process();
        await Flush();
        Assert.Equal("input-audio-append", Types(Socket)[^1]);
        Assert.Equal(0, capture.CloseCount);
        Assert.Same(_browser.Stream, Assert.Single(capture.MediaSourceStreams));
        Assert.Equal(0, _browser.GetUserMediaCount);
        session.Dispose();
        Assert.Equal(1, _browser.Track.StopCount);
        Assert.Equal(1, capture.CloseCount);
        Assert.Equal(0, errors.Count);
    }

    [Theory]
    [InlineData("stop")]
    [InlineData("dispose")]
    [UpstreamTest(
        Prefix
            + "releases preconnect legacy tracks on %s and preserves stop intent through connect",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Releases_preconnect_legacy_tracks_and_preserves_stop_intent_through_connect(
        string action
    )
    {
        var session = Create(TokenModel(), new RealtimeSessionApi { Token = "/token" });
        session.StartAudioCapture(_browser.Stream);
        if (action == "stop")
        {
            session.StopAudioCapture();
        }
        else
        {
            session.Dispose();
        }

        Assert.Equal(1, _browser.Track.StopCount);
        Assert.False(session.Snapshot.IsCapturing);
        await session.Connect();
        Socket.Open();
        await Emit(
            new
            {
                type = "session-created",
                sessionId = "legacy",
                raw = new { },
            }
        );
        Assert.False(session.Snapshot.IsCapturing);
        Assert.Equal(0, _browser.GetUserMediaCount);
        var next = new FakeStream();
        _browser.GetUserMedia = () => Task.FromResult<IRealtimeMediaStream>(next);
        await session.ResumeAudioCapture();
        session.Dispose();
        Assert.Equal(1, next.Track.StopCount);
        Assert.Equal(1, _browser.Track.StopCount);
    }

    [Theory]
    [InlineData("explicit-capture")]
    [InlineData("connect-stream")]
    [UpstreamTest(
        Prefix + "replaces preconnect legacy capture with a new stream via %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Replaces_preconnect_legacy_capture_with_a_new_stream(string action)
    {
        var session = Create(TokenModel(), new RealtimeSessionApi { Token = "/token" });
        var next = new FakeStream();
        session.StartAudioCapture(_browser.Stream);
        if (action == "explicit-capture")
        {
            session.StartAudioCapture(next);
        }

        if (action == "connect-stream")
        {
            await session.Connect(new RealtimeConnectOptions { Stream = next });
        }
        else
        {
            await session.Connect();
        }

        Assert.Equal(1, _browser.Track.StopCount);
        Assert.Same(next, Assert.Single(_browser.Contexts[1].MediaSourceStreams));
        Assert.True(session.Snapshot.IsCapturing);
        session.Dispose();
        Assert.Equal(1, next.Track.StopCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "honors capture:false for an already capturing legacy engine",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Honors_capture_false_for_an_already_capturing_legacy_engine()
    {
        var session = Create(TokenModel(), new RealtimeSessionApi { Token = "/token" });
        session.StartAudioCapture(_browser.Stream);
        await session.Connect(new RealtimeConnectOptions { Capture = false });
        Socket.Open();
        await Emit(
            new
            {
                type = "session-created",
                sessionId = "legacy",
                raw = new { },
            }
        );
        Assert.False(session.Snapshot.IsCapturing);
        Assert.Equal(1, _browser.Track.StopCount);
        Assert.Equal(0, _browser.GetUserMediaCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects unsupported Live preconnect capture explicitly without allocating audio",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_unsupported_Live_preconnect_capture_explicitly_without_allocating_audio()
    {
        var session = Create();
        var error = Assert.Throws<InvalidOperationException>(() =>
            session.StartAudioCapture(_browser.Stream)
        );
        Assert.Contains("not accepting capture", error.Message);
        var resumed = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            session.ResumeAudioCapture()
        );
        Assert.Contains("not accepting capture", resumed.Message);
        Assert.Empty(_browser.Contexts);
        Assert.Equal(0, _browser.Track.StopCount);
    }

    [Theory]
    [InlineData("continuous")]
    [InlineData("legacy-session-close")]
    [UpstreamTest(
        Prefix + "joins a subscriber close to remote draining and keeps terminal usage for %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Joins_a_subscriber_close_to_remote_draining_and_keeps_terminal_usage(
        string profile
    )
    {
        var model = LiveModel();
        var errors = new ErrorLog();
        var toolCalls = 0;
        if (profile == "legacy-session-close")
        {
            model.Capabilities = new RealtimeModelV4Capabilities
            {
                Transports = ["websocket"],
                Connections = ["server-websocket"],
                Finalization = "session-close",
                Conversation = "turn-based",
                Startup = "session-update",
            };
        }

        var clock = new ManualClock();
        var session = Create(
            model,
            errors: errors,
            onToolCall: _ =>
            {
                Interlocked.Increment(ref toolCalls);
                return Task.FromResult<JsonElement?>(null);
            },
            startupTimeoutMs: 50,
            closeTimeoutMs: 50,
            clock: clock
        );
        await session.Connect(new RealtimeConnectOptions { Capture = false });
        Socket.Open();
        await Emit(
            profile == "continuous"
                ? new
                {
                    type = "session-started",
                    sessionId = "s",
                    delegationMode = "client",
                    raw = new { },
                }
                : (object)
                    new
                    {
                        type = "session-created",
                        sessionId = "s",
                        raw = new { },
                    }
        );
        await session.ResumeAudioCapture();
        Assert.True(session.Snapshot.IsCapturing);
        var text = FakeRealtime.Deferred<string>();
        Socket.Receive(new DelayedLiveBlob(text.Task));
        Task? joined = null;
        session.OnUpdate = () =>
        {
            if (session.Snapshot.Status == RealtimeStatus.Closing)
            {
                joined ??= session.Close();
            }
        };
        Socket.CloseFromServer(1006, wasClean: false);
        Assert.Equal(RealtimeStatus.Closing, session.Snapshot.Status);
        Assert.False(session.Snapshot.IsCapturing);
        Assert.Equal(1, _browser.Track.StopCount);
        Assert.NotNull(joined);
        Assert.Same(joined, session.Close());
        var thrown = Assert.Throws<InvalidOperationException>(() =>
        {
            _ = session.SendEvent(new RealtimeModelV4ClientEvent("response-create"));
        });
        Assert.Contains("not accepting", thrown.Message);
        var settled = 0;
        _ = joined!.ContinueWith(_ => Interlocked.Increment(ref settled));
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(100));
        Assert.Equal(0, Volatile.Read(ref settled));
        text.SetResult(Closed(7.125));
        await Flush();
        await joined.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session!.Finalization);
        Assert.Equal(7.125, session.Snapshot.Session.Usage!.Seconds);
        await Flush();
        Assert.Equal(1, Volatile.Read(ref settled));
        Assert.Equal(0, errors.Count);
        Assert.Equal(0, toolCalls);
    }

    [Theory]
    [InlineData("startup")]
    [InlineData("close")]
    [UpstreamTest(
        Prefix
            + "cancels the old %s deadline while draining a delayed terminal after socket closure",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Cancels_the_old_deadline_while_draining_a_delayed_terminal_after_socket_closure(
        string deadline
    )
    {
        var errors = new ErrorLog();
        var clock = new ManualClock();
        var session = Create(
            errors: errors,
            startupTimeoutMs: 50,
            closeTimeoutMs: 50,
            clock: clock
        );
        await session.Connect(new RealtimeConnectOptions { Capture = false });
        Socket.Open();
        if (deadline == "close")
        {
            await Emit(
                new
                {
                    type = "session-started",
                    sessionId = "s",
                    delegationMode = "client",
                    raw = new { },
                }
            );
            _ = session.Close();
        }

        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(49));
        var text = FakeRealtime.Deferred<string>();
        Socket.Receive(new DelayedLiveBlob(text.Task));
        Socket.Emit(
            new
            {
                type = "session-closed",
                usage = new { seconds = 2 },
                reason = "requested",
                raw = new { },
            }
        );
        Socket.CloseFromServer(1006, wasClean: false);
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(100));
        Assert.Equal(RealtimeStatus.Closing, session.Snapshot.Status);
        text.SetResult(
            """{"type":"session-started","sessionId":"s","delegationMode":"client","raw":{}}"""
        );
        await Flush();
        Assert.Equal(0, _browser.GetUserMediaCount);
        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session?.Finalization);
        Assert.Equal(0, errors.Count);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not publish delayed readiness or run queued legacy tools after remote close",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_publish_delayed_readiness_or_run_queued_legacy_tools_after_remote_close()
    {
        var errors = new ErrorLog();
        var toolCalls = 0;
        var session = Create(
            TokenModel(),
            new RealtimeSessionApi { Token = "/token" },
            errors,
            onToolCall: _ =>
            {
                Interlocked.Increment(ref toolCalls);
                return Task.FromResult<JsonElement?>(null);
            }
        );
        var statuses = new List<RealtimeStatus>();
        session.OnUpdate = () =>
        {
            lock (statuses)
            {
                statuses.Add(session.Snapshot.Status);
            }
        };
        await session.Connect();
        Socket.Open();
        var text = FakeRealtime.Deferred<string>();
        Socket.Receive(new DelayedLiveBlob(text.Task));
        Socket.Emit(
            new
            {
                type = "function-call-arguments-done",
                responseId = "r",
                itemId = "i",
                callId = "c",
                name = "lookup",
                arguments = "{}",
                raw = new { },
            }
        );
        Socket.CloseFromServer();
        text.SetResult("""{"type":"session-created","sessionId":"legacy","raw":{}}""");
        await Flush();
        lock (statuses)
        {
            Assert.DoesNotContain(RealtimeStatus.Connected, statuses);
        }

        Assert.Equal(0, toolCalls);
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        var error = Assert.Single(errors.All);
        Assert.Equal("Realtime connection closed before becoming ready", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "does not rearm a close deadline when a closing subscriber receives the remote close",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_rearm_a_close_deadline_when_a_closing_subscriber_receives_the_remote_close()
    {
        var errors = new ErrorLog();
        var clock = new ManualClock();
        var session = Create(errors: errors, closeTimeoutMs: 50, clock: clock);
        await StartWebSocket(session);
        var text = FakeRealtime.Deferred<string>();
        Socket.Receive(new DelayedLiveBlob(text.Task));
        session.OnUpdate = () =>
        {
            if (session.Snapshot.Status != RealtimeStatus.Closing)
            {
                return;
            }

            session.OnUpdate = null;
            Socket.CloseFromServer();
        };
        var closing = session.Close();
        var settled = 0;
        _ = closing.ContinueWith(_ => Interlocked.Increment(ref settled));
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(100));
        Assert.Equal(RealtimeStatus.Closing, session.Snapshot.Status);
        Assert.Equal(0, Volatile.Read(ref settled));
        Assert.DoesNotContain(Types(Socket), type => type == "session-close");
        text.SetResult(Closed(1));
        await closing.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session!.Finalization);
        Assert.Equal(0, errors.Count);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps a replacement session alive when the closing subscriber reconnects",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Keeps_a_replacement_session_alive_when_the_closing_subscriber_reconnects()
    {
        var clock = new ManualClock();
        var session = Create(clock: clock);
        await StartWebSocket(session);
        var old = Socket;
        Task? connecting = null;
        session.OnUpdate = () =>
        {
            if (session.Snapshot.Status != RealtimeStatus.Closing)
            {
                return;
            }

            session.OnUpdate = null;
            session.Disconnect();
            connecting = session.Connect(new RealtimeConnectOptions { Capture = false });
        };
        old.CloseFromServer();
        await connecting!;
        var replacement = Socket;
        replacement.Open();
        await Emit(
            new
            {
                type = "session-started",
                sessionId = "new",
                delegationMode = "client",
                raw = new { },
            }
        );
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(31_000));
        await Flush();
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.Equal(0, replacement.CloseCount);
        await session.SendEvent(
            new RealtimeModelV4ClientEvent("context-append") { Content = "new" }
        );
    }

    [Theory]
    [InlineData(1000)]
    [InlineData(1011)]
    [UpstreamTest(
        Prefix + "retains normal versus abnormal remote close classification for code %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Retains_normal_versus_abnormal_remote_close_classification_for_code(int code)
    {
        var errors = new ErrorLog();
        var session = Create(errors: errors);
        await StartWebSocket(session);
        var microtasks = Microtasks.Hold(() => Socket.CloseFromServer(code));
        Assert.Equal(RealtimeStatus.Closing, session.Snapshot.Status);
        var closed = session.Close();
        microtasks.Release();
        await closed;
        Assert.Equal(
            code == 1000 ? RealtimeStatus.Disconnected : RealtimeStatus.Error,
            session.Snapshot.Status
        );
        Assert.Equal(RealtimeFinalization.Unconfirmed, session.Snapshot.Session!.Finalization);
        Assert.Equal(code == 1000 ? 0 : 1, errors.Count);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "fences pending automatic audio serialization when a remote close accepts terminal usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Fences_pending_automatic_audio_serialization_when_a_remote_close_accepts_terminal_usage()
    {
        var serialized = FakeRealtime.Deferred<bool>();
        var model = TokenModel();
        model.SerializeClientEventHandler = async clientEvent =>
        {
            if (clientEvent.Type == "input-audio-append")
            {
                await serialized.Task;
            }

            return Identity(clientEvent);
        };
        var errors = new ErrorLog();
        var session = Create(model, new RealtimeSessionApi { Token = "/token" }, errors);
        await session.Connect();
        Socket.Open();
        await Emit(
            new
            {
                type = "session-created",
                sessionId = "s",
                raw = new { },
            }
        );
        session.StartAudioCapture(_browser.Stream);
        _browser.Contexts[1].Processors[0].OnAudioProcess?.Invoke(new float[1024]);
        await Flush();
        var text = FakeRealtime.Deferred<string>();
        Socket.Receive(new DelayedLiveBlob(text.Task));
        Socket.CloseFromServer();
        serialized.SetResult(true);
        await Flush();
        Assert.Equal(RealtimeStatus.Closing, session.Snapshot.Status);
        Assert.Equal(["session-update"], Types(Socket));
        text.SetResult(
            """{"type":"response-done","responseId":"r","status":"completed","raw":{}}"""
        );
        await session.Close();
        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
        Assert.Equal(0, errors.Count);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "drains accepted final usage on fatal automatic legacy audio send failure",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Drains_accepted_final_usage_on_fatal_automatic_legacy_audio_send_failure()
    {
        var model = LiveModel();
        model.Capabilities = new RealtimeModelV4Capabilities
        {
            Transports = ["websocket"],
            Connections = ["server-websocket"],
            Conversation = "turn-based",
            Startup = "session-update",
            Finalization = "session-close",
        };
        var errors = new ErrorLog();
        var session = Create(model, errors: errors);
        await session.Connect();
        Socket.Open();
        await Emit(
            new
            {
                type = "session-created",
                sessionId = "s",
                raw = new { },
            }
        );
        await session.ResumeAudioCapture();
        var text = FakeRealtime.Deferred<string>();
        Socket.Receive(new DelayedLiveBlob(text.Task));
        Socket.SendFailure = new InvalidOperationException("Native WebSocket send failed");
        _browser.Contexts[1].Processors[0].OnAudioProcess?.Invoke(new float[1024]);
        await Flush();
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.False(session.Snapshot.IsCapturing);
        text.SetResult(Closed(9));
        await session.Close();
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session!.Finalization);
        Assert.Equal(9, session.Snapshot.Session.Usage!.Seconds);
        Assert.Equal(1, errors.Count);
        Assert.Equal(1, Socket.CloseCount);
    }

    [Theory]
    [InlineData("legacy-token")]
    [InlineData("turn-based-relay")]
    [UpstreamTest(
        Prefix + "preserves large startup, text, tool output and audio with a large backlog for %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_large_startup_text_tool_output_and_audio_with_a_large_backlog(
        string profile
    )
    {
        var content = new string('é', 128 * 1024);
        var audio = string.Concat(Enumerable.Repeat("AAAA", 64 * 1024));
        var errors = new ErrorLog();
        var toolCalls = 0;
        FakeRealtimeModel model;
        RealtimeSessionApi api;
        if (profile == "legacy-token")
        {
            model = TokenModel();
            api = new RealtimeSessionApi { Token = "/token" };
        }
        else
        {
            model = LiveModel();
            model.Capabilities = new RealtimeModelV4Capabilities
            {
                Transports = ["websocket"],
                Connections = ["server-websocket"],
                Conversation = "turn-based",
                Startup = "session-start",
                Finalization = "session-close",
            };
            api = new RealtimeSessionApi { Websocket = "wss://relay.test" };
        }

        var session = Create(
            model,
            api,
            errors,
            sessionConfig: new RealtimeModelV4SessionConfig { Instructions = content },
            onToolCall: _ =>
            {
                Interlocked.Increment(ref toolCalls);
                return Task.FromResult<JsonElement?>(
                    JsonSerializer.SerializeToElement(content, s_relaxed)
                );
            }
        );
        await session.Connect();
        Socket.BufferedAmount = 8 * 1024 * 1024;
        Socket.Open();
        // .NET-only: large frames are sent on the thread pool, so wait for them. Upstream's flushEvents is deterministic.
        await Wait.UntilAsync(() => SentSnapshot(Socket).Length >= 1);
        await Flush();
        var start = Assert.Single(Socket.Sent)!;
        Assert.Equal(
            profile == "legacy-token" ? "session-update" : "session-start",
            start["type"]!.GetValue<string>()
        );
        Assert.Equal(content, start["config"]!["instructions"]!.GetValue<string>());
        await Emit(
            profile == "legacy-token"
                ? new
                {
                    type = "session-created",
                    sessionId = "large",
                    raw = new { },
                }
                : (object)
                    new
                    {
                        type = "session-started",
                        sessionId = "large",
                        delegationMode = "client",
                        raw = new { },
                    }
        );
        await Wait.UntilAsync(() => session.Snapshot.Status == RealtimeStatus.Connected);
        session.SendTextMessage(content);
        session.SendAudio(audio);
        await Emit(
            new
            {
                type = "function-call-arguments-done",
                responseId = "r",
                itemId = "tool",
                callId = "call",
                name = "lookup",
                arguments = "{}",
                raw = new { },
            }
        );
        // session start, text message, response request, audio and tool output
        await Wait.UntilAsync(() => SentSnapshot(Socket).Length >= 5);
        Assert.Equal(1, Volatile.Read(ref toolCalls));
        var sent = SentSnapshot(Socket);
        Assert.Contains(sent, e =>
            e!["type"]!.GetValue<string>() == "conversation-item-create"
            && e["item"]!["type"]!.GetValue<string>() == "text-message"
            && e["item"]!["role"]!.GetValue<string>() == "user"
            && e["item"]!["text"]!.GetValue<string>() == content
        );
        Assert.Contains(sent, e =>
            e!["type"]!.GetValue<string>() == "input-audio-append"
            && e["audio"]!.GetValue<string>() == audio
        );
        Assert.Contains(sent, e =>
            e!["type"]!.GetValue<string>() == "conversation-item-create"
            && e["item"]!["type"]!.GetValue<string>() == "function-call-output"
            && e["item"]!["callId"]!.GetValue<string>() == "call"
            && e["item"]!["name"]!.GetValue<string>() == "lookup"
            && e["item"]!["output"]!.GetValue<string>()
                == JsonSerializer.Serialize(content, s_relaxed)
        );
        await session.ResumeAudioCapture();
        var sentCount = Socket.Sent.Count;
        _browser.Contexts[1].Processors[0].OnAudioProcess?.Invoke(new float[1024]);
        await Wait.UntilAsync(() => SentSnapshot(Socket).Length > sentCount);
        await Flush();
        Assert.Equal(sentCount + 1, Socket.Sent.Count);
        Assert.Equal("input-audio-append", Types(Socket)[^1]);
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.True(session.Snapshot.IsCapturing);
        Assert.Equal(0, errors.Count);
        Assert.Equal(0, Socket.CloseCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "keeps oversized Live manual audio and control sends recoverable while rejecting oversized startup",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Keeps_oversized_Live_manual_audio_and_control_sends_recoverable_while_rejecting_oversized_startup()
    {
        var errors = new ErrorLog();
        var session = Create(errors: errors);
        await StartWebSocket(session);
        var content = new string('é', 128 * 1024);
        var first = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            session.SendEvent(
                new RealtimeModelV4ClientEvent("context-append") { Content = content }
            )
        );
        Assert.Contains("frame exceeds", first.Message);
        var second = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            session.SendEvent(
                new RealtimeModelV4ClientEvent("input-audio-append") { Audio = content }
            )
        );
        Assert.Contains("frame exceeds", second.Message);
        session.SendAudio(content);
        await Flush();
        Assert.Equal(2, errors.Count);
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        await session.SendEvent(
            new RealtimeModelV4ClientEvent("context-append") { Content = "small" }
        );
        session.Disconnect();
        var startupErrors = new ErrorLog();
        var oversized = Create(
            errors: startupErrors,
            sessionConfig: new RealtimeModelV4SessionConfig { Instructions = content }
        );
        await oversized.Connect(new RealtimeConnectOptions { Capture = false });
        Socket.Open();
        await Flush();
        Assert.Equal(RealtimeStatus.Error, oversized.Snapshot.Status);
        var startupError = Assert.Single(startupErrors.All);
        Assert.Contains("reduce the event payload", startupError.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "isolates failed-close draining from a synchronous onError reconnect",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Isolates_failed_close_draining_from_a_synchronous_onError_reconnect()
    {
        var closeSerialization = FakeRealtime.Deferred<bool>();
        var oldInbound = FakeRealtime.Deferred<string>();
        var failure = new InvalidOperationException("close serialization failed");
        var model = LiveModel();
        model.SerializeClientEventHandler = async clientEvent =>
        {
            if (clientEvent.Type == "session-close")
            {
                await closeSerialization.Task;
                throw failure;
            }

            return Identity(clientEvent);
        };
        var errors = new ErrorLog();
        var clock = new ManualClock();
        var session = Create(
            model,
            new RealtimeSessionApi { Websocket = "wss://relay.test" },
            errors,
            clock: clock
        );
        await StartWebSocket(session);
        var oldSocket = Socket;
        oldSocket.Receive(new DelayedLiveBlob(oldInbound.Task));
        Task? reconnecting = null;
        var reconnected = 0;
        errors.Hook = _ =>
        {
            if (Interlocked.Increment(ref reconnected) != 1)
            {
                return;
            }

            session.Disconnect();
            reconnecting = session.Connect(new RealtimeConnectOptions { Capture = false });
        };
        var closed = session.Close();
        var settled = 0;
        _ = closed.ContinueWith(_ => Interlocked.Increment(ref settled));
        await Flush();
        Assert.Equal(0, errors.Count);
        Assert.Equal(0, Volatile.Read(ref settled));
        closeSerialization.SetResult(true);
        await Flush();
        await reconnecting!;
        await closed.WaitAsync(TimeSpan.FromSeconds(5));
        await Flush();
        Assert.Equal(1, Volatile.Read(ref settled));
        Assert.Equal(1, oldSocket.CloseCount);
        var replacement = Socket;
        Assert.NotSame(oldSocket, replacement);
        replacement.Open();
        await Emit(
            new
            {
                type = "session-started",
                sessionId = "replacement",
                delegationMode = "client",
                raw = new { },
            }
        );
        await session.SendEvent(
            new RealtimeModelV4ClientEvent("context-append")
            {
                Content = "connected",
                EventId = "first",
            }
        );
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(16_000));
        await Flush();
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.Equal(0, replacement.CloseCount);
        oldInbound.SetResult(Closed(99));
        await Flush();
        await session.SendEvent(
            new RealtimeModelV4ClientEvent("context-append")
            {
                Content = "still connected",
                EventId = "second",
            }
        );
        var sent = SentSnapshot(replacement);
        Assert.Contains(sent, e =>
            e!["type"]!.GetValue<string>() == "context-append"
            && e["eventId"]?.GetValue<string>() == "first"
        );
        Assert.Contains(sent, e =>
            e!["type"]!.GetValue<string>() == "context-append"
            && e["eventId"]?.GetValue<string>() == "second"
        );
        Assert.Equal("replacement", session.Snapshot.Session!.SessionId);
        Assert.Equal(RealtimeFinalization.Pending, session.Snapshot.Session.Finalization);
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.Equal(0, replacement.CloseCount);
        Assert.Equal(2, _browser.Sockets.Count);
        Assert.Same(failure, Assert.Single(errors.All));
        Assert.Equal(1, Volatile.Read(ref settled));
    }

    [Theory]
    [InlineData("acquired")]
    [InlineData("supplied")]
    [UpstreamTest(
        Prefix + "retains and disposes early legacy %s capture while token setup is pending",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Retains_and_disposes_early_legacy_capture_while_token_setup_is_pending(
        string ownership
    )
    {
        var setup = FakeRealtime.Deferred<HttpResponseMessage>();
        _browser.Fetch = _ => setup.Task;
        var errors = new ErrorLog();
        var session = Create(TokenModel(), new RealtimeSessionApi { Token = "/token" }, errors);
        var connecting = session.Connect();
        if (ownership == "supplied")
        {
            session.StartAudioCapture(_browser.Stream);
            await Flush();
        }
        else
        {
            await session.ResumeAudioCapture();
        }

        Assert.True(session.Snapshot.IsCapturing);
        Assert.Same(_browser.Stream, _browser.Contexts[0].MediaSourceStreams.First());
        Assert.Empty(_browser.Sockets);
        session.Disconnect();
        Assert.Equal(1, _browser.Track.StopCount);
        setup.SetResult(TokenResponse());
        await connecting;
        Assert.Empty(_browser.Sockets);
        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
        Assert.False(session.Snapshot.IsCapturing);
        Assert.Equal(0, errors.Count);
    }

    [Theory]
    [InlineData("stop")]
    [InlineData("disconnect")]
    [UpstreamTest(
        Prefix + "stops a late acquired legacy microphone after %s during slow token setup",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Stops_a_late_acquired_legacy_microphone_during_slow_token_setup(string action)
    {
        var setup = FakeRealtime.Deferred<HttpResponseMessage>();
        var media = FakeRealtime.Deferred<IRealtimeMediaStream>();
        _browser.Fetch = _ => setup.Task;
        _browser.GetUserMedia = () => media.Task;
        var session = Create(TokenModel(), new RealtimeSessionApi { Token = "/token" });
        var connecting = session.Connect();
        var resuming = session.ResumeAudioCapture();
        if (action == "stop")
        {
            session.StopAudioCapture();
        }
        else
        {
            session.Disconnect();
        }

        media.SetResult(_browser.Stream);
        await resuming;
        Assert.Equal(1, _browser.Track.StopCount);
        Assert.False(session.Snapshot.IsCapturing);
        Assert.Empty(_browser.Contexts);
        setup.SetResult(TokenResponse());
        await connecting;
        Assert.False(session.Snapshot.IsCapturing);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "keeps early supplied legacy capture through token completion and resumes with a fresh owned stream after stopping",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Keeps_early_supplied_legacy_capture_through_token_completion_and_resumes_with_a_fresh_owned_stream_after_stopping()
    {
        var setup = FakeRealtime.Deferred<HttpResponseMessage>();
        _browser.Fetch = _ => setup.Task;
        var session = Create(TokenModel(), new RealtimeSessionApi { Token = "/token" });
        var connecting = session.Connect();
        session.StartAudioCapture(_browser.Stream);
        await Flush();
        setup.SetResult(TokenResponse());
        await connecting;
        Socket.Open();
        await Emit(
            new
            {
                type = "session-created",
                sessionId = "legacy",
                raw = new { },
            }
        );
        Assert.True(session.Snapshot.IsCapturing);
        Assert.Equal(0, _browser.GetUserMediaCount);
        session.StopAudioCapture();
        Assert.Equal(1, _browser.Track.StopCount);
        var next = new FakeStream();
        _browser.GetUserMedia = () => Task.FromResult<IRealtimeMediaStream>(next);
        await session.ResumeAudioCapture();
        session.Disconnect();
        Assert.Equal(1, next.Track.StopCount);
        Assert.Equal(1, _browser.Track.StopCount);
    }

    [Theory]
    [InlineData("session-start")]
    [InlineData("session-update")]
    [UpstreamTest(
        Prefix
            + "keeps turn-based text, audio, tools and commit semantics with %s startup plus session-close finalization",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Keeps_turn_based_text_audio_tools_and_commit_semantics_with_startup_plus_session_close_finalization(
        string startup
    )
    {
        var model = LiveModel();
        model.Capabilities = new RealtimeModelV4Capabilities
        {
            Conversation = "turn-based",
            Transports = ["websocket"],
            Connections = ["server-websocket"],
            Startup = startup,
            Finalization = "session-close",
        };
        var toolCalls = 0;
        var errors = new ErrorLog();
        var session = Create(
            model,
            new RealtimeSessionApi { Websocket = "wss://relay.test" },
            errors,
            onToolCall: _ =>
            {
                Interlocked.Increment(ref toolCalls);
                return Task.FromResult<JsonElement?>(
                    JsonSerializer.SerializeToElement("tool output")
                );
            }
        );
        await session.Connect();
        Socket.Open();
        await Flush();
        Assert.Equal(startup, Types(Socket)[0]);
        await Emit(
            new
            {
                type = "session-created",
                sessionId = "turns",
                raw = new { },
            }
        );
        if (startup == "session-start")
        {
            Assert.Equal(RealtimeStatus.Connecting, session.Snapshot.Status);
            await Emit(
                new
                {
                    type = "session-started",
                    sessionId = "turns",
                    delegationMode = "client",
                    raw = new { },
                }
            );
        }

        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        session.SendTextMessage("hello");
        session.CommitAudio();
        session.ClearAudioBuffer();
        await Emit(
            new
            {
                type = "text-delta",
                responseId = "r",
                itemId = "text",
                delta = "Hello back",
                raw = new { },
            }
        );
        await Emit(
            new
            {
                type = "audio-delta",
                responseId = "r",
                itemId = "audio",
                delta = AudioUtils.EncodeRealtimeAudio(new float[240]),
                raw = new { },
            }
        );
        await Emit(
            new
            {
                type = "function-call-arguments-delta",
                responseId = "r",
                itemId = "tool",
                callId = "call",
                delta = "{}",
                raw = new { },
            }
        );
        await Emit(
            new
            {
                type = "function-call-arguments-done",
                responseId = "r",
                itemId = "tool",
                callId = "call",
                name = "lookup",
                arguments = "{}",
                raw = new { },
            }
        );
        await Emit(
            new
            {
                type = "response-done",
                responseId = "r",
                status = "completed",
                raw = new { },
            }
        );
        Assert.Equal(1, Volatile.Read(ref toolCalls));
        var parts = session.Snapshot.Messages.SelectMany(message => message.Parts).ToList();
        Assert.Contains(parts, part => part is TextUIPart { Text: "hello" });
        Assert.Contains(parts, part => part is TextUIPart { Text: "Hello back" });
        Assert.Contains(parts, part =>
            part
                is ToolUIPart
                {
                    Type: "dynamic-tool",
                    ToolCallId: "call",
                    State: ToolUIPartState.OutputAvailable,
                    Output: { } output,
                }
            && output.GetString() == "tool output"
        );
        Assert.Single(_browser.Contexts[0].Sources);
        var types = Types(Socket);
        Assert.Contains("conversation-item-create", types);
        Assert.Contains("input-audio-commit", types);
        Assert.Contains("input-audio-clear", types);
        Assert.Equal(2, types.Count(type => type == "response-create"));
        var closed = session.Close();
        await Emit(Closed(3, parsed: true));
        await closed;
        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session!.Finalization);
        Assert.Equal(0, errors.Count);
    }

    private static string ManualAudio { get; } = AudioUtils.EncodeRealtimeAudio(new float[240]);

    private FakeLiveWebSocket Socket => _browser.Socket;

    private static Task Flush() => FakeRealtime.FlushEvents();

    private static HttpResponseMessage TokenResponse() =>
        new(System.Net.HttpStatusCode.OK)
        {
            Content = new StringContent(
                """{"token":"token","url":"wss://provider.test"}""",
                System.Text.Encoding.UTF8,
                "application/json"
            ),
        };

    private static string Closed(double seconds) =>
        $"{{\"type\":\"session-closed\",\"usage\":{{\"seconds\":{seconds.ToString(System.Globalization.CultureInfo.InvariantCulture)}}},\"reason\":\"requested\",\"raw\":{{}}}}";

    private static object Closed(double seconds, bool parsed) =>
        new
        {
            type = "session-closed",
            usage = new { seconds },
            reason = "requested",
            raw = new { },
        };

    private static string[] Types(FakeLiveWebSocket socket) =>
        [.. SentSnapshot(socket).Select(e => e!["type"]!.GetValue<string>())];

    private static JsonNode?[] SentSnapshot(FakeLiveWebSocket socket)
    {
        lock (socket.Sent)
        {
            return [.. socket.Sent];
        }
    }

    private async Task Emit(object serverEvent)
    {
        Socket.Emit(serverEvent);
        await Flush();
    }

    private async Task StartWebSocket(Session session, string delegationMode = "client")
    {
        await session.Connect(new RealtimeConnectOptions { Capture = false });
        Socket.Open();
        await Emit(
            new
            {
                type = "session-started",
                sessionId = "session",
                delegationMode,
                raw = new { },
            }
        );
    }

    private async Task<(
        Session Session,
        FakeRealtimeModel Model,
        ErrorLog Errors,
        Func<Task> Connect
    )> SetupManual(string profile)
    {
        var model = profile == "legacy" ? TokenModel() : LiveModel();
        var errors = new ErrorLog();
        var session = Create(
            model,
            profile == "legacy"
                ? new RealtimeSessionApi { Token = "/token" }
                : new RealtimeSessionApi { Websocket = "wss://relay.test" },
            errors
        );
        async Task Connect()
        {
            await session.Connect(new RealtimeConnectOptions { Capture = false });
            Socket.Open();
            await Emit(
                profile == "legacy"
                    ? new
                    {
                        type = "session-created",
                        sessionId = "s",
                        raw = new { },
                    }
                    : (object)
                        new
                        {
                            type = "session-started",
                            sessionId = "s",
                            delegationMode = "client",
                            raw = new { },
                        }
            );
        }

        await Connect();
        return (session, model, errors, Connect);
    }

    private static FakeRealtimeModel LiveModel() =>
        new()
        {
            ParseServerEventHandler = raw => [Parse(raw)],
            SerializeClientEventHandler = clientEvent => Task.FromResult(Identity(clientEvent)),
        };

    private static FakeRealtimeModel TokenModel()
    {
        var model = LiveModel();
        model.Capabilities = null;
        model.GetWebSocketConfigHandler = (_, url) => new RealtimeModelV4WebSocketConfig(url);
        return model;
    }

    private Session Create(
        FakeRealtimeModel? model = null,
        RealtimeSessionApi? api = null,
        ErrorLog? errors = null,
        RealtimeModelV4SessionConfig? sessionConfig = null,
        Func<RealtimeToolCallArgs, Task<JsonElement?>>? onToolCall = null,
        int? startupTimeoutMs = null,
        int? closeTimeoutMs = null,
        ManualClock? clock = null
    )
    {
        var session = new Session(
            new RealtimeSessionOptions(
                model ?? LiveModel(),
                api ?? new RealtimeSessionApi { Websocket = "wss://relay.test" }
            )
            {
                SessionConfig = sessionConfig,
                StartupTimeoutMs = startupTimeoutMs,
                CloseTimeoutMs = closeTimeoutMs,
                OnError = errors == null ? null : errors.Report,
                OnToolCall = onToolCall,
                HttpClient = _browser.CreateHttpClient(),
                AudioEnvironment = _browser.Environment,
                ScheduleTimeout = clock == null ? null : clock.Schedule,
                CreateWebSocket = _browser.CreateWebSocket,
            }
        );
        _sessions.Add(session);
        return session;
    }

    /// <summary>The identity parser of <c>liveModel</c>: <c>event =&gt; event as RealtimeServerEvent</c>.</summary>
    private static RealtimeModelV4ServerEvent Parse(JsonElement raw)
    {
        string? Str(string name) =>
            raw.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String
                ? v.GetString()
                : null;
        var serverEvent = new RealtimeModelV4ServerEvent(Str("type")!)
        {
            Raw = raw,
            SessionId = Str("sessionId"),
            ResponseId = Str("responseId"),
            ItemId = Str("itemId"),
            CallId = Str("callId"),
            Name = Str("name"),
            Delta = Str("delta"),
            Arguments = Str("arguments"),
            Status = Str("status"),
            Reason = Str("reason"),
            DelegationMode = Str("delegationMode"),
            ClientEventId = Str("clientEventId"),
            Command = Str("command"),
        };
        if (
            raw.TryGetProperty("usage", out var usage)
            && usage.TryGetProperty("seconds", out var seconds)
        )
        {
            serverEvent.Usage = new RealtimeModelV4Usage { Seconds = seconds.GetDouble() };
        }

        return serverEvent;
    }

    /// <summary>The identity serializer of <c>liveModel</c>: <c>async event =&gt; event</c>.</summary>
    private static JsonNode? Identity(RealtimeModelV4ClientEvent clientEvent)
    {
        var node = new JsonObject { ["type"] = clientEvent.Type };
        if (clientEvent.EventId != null)
        {
            node["eventId"] = clientEvent.EventId;
        }

        if (clientEvent.Audio != null)
        {
            node["audio"] = clientEvent.Audio;
        }

        if (clientEvent.DelegationId != null)
        {
            node["delegationId"] = clientEvent.DelegationId;
        }

        if (clientEvent.Content != null)
        {
            node["content"] = clientEvent.Content;
        }

        if (clientEvent.Config is { } config)
        {
            var json = new JsonObject();
            if (config.Instructions != null)
            {
                json["instructions"] = config.Instructions;
            }

            node["config"] = json;
        }

        if (clientEvent.Item is { } item)
        {
            var json = new JsonObject { ["type"] = item.Type };
            if (item.Role != null)
            {
                json["role"] = item.Role;
            }

            if (item.Text != null)
            {
                json["text"] = item.Text;
            }

            if (item.CallId != null)
            {
                json["callId"] = item.CallId;
            }

            if (item.Name != null)
            {
                json["name"] = item.Name;
            }

            if (item.Output != null)
            {
                json["output"] = item.Output;
            }

            node["item"] = json;
        }

        return node;
    }

    private sealed class ErrorLog
    {
        private readonly List<Exception> _errors = [];

        public Action<Exception>? Hook { get; set; }

        public int Count
        {
            get
            {
                lock (_errors)
                {
                    return _errors.Count;
                }
            }
        }

        public IReadOnlyList<Exception> All
        {
            get
            {
                lock (_errors)
                {
                    return [.. _errors];
                }
            }
        }

        public void Report(Exception error)
        {
            lock (_errors)
            {
                _errors.Add(error);
            }

            Hook?.Invoke(error);
        }
    }

    private sealed class Session(RealtimeSessionOptions options) : AbstractRealtimeSession(options)
    {
        public Action? OnUpdate { get; set; }

        public RealtimeState Snapshot => State;

        protected override void SetState(string key, object? value) => OnUpdate?.Invoke();
    }
}
