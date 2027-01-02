// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.RealtimeFixtures;

namespace Vercel.AI.Tests.Upstream.RealtimeClientRuntime;

/// <summary>Port of <c>realtime-client-runtime.test.ts</c> &gt; <c>client-delegation runtime correctness</c>.</summary>
public sealed class ClientDelegationRuntimeCorrectnessTests : IDisposable
{
    private const string Prefix =
        "packages/ai/src/realtime/realtime-client-runtime.test.ts::client-delegation runtime correctness::";

    private const string ToolDone =
        """{"type":"function-call-arguments-done","responseId":"response","itemId":"tool","callId":"call","name":"lookup","arguments":"{}","raw":{}}""";

    private const string Terminal =
        """{"type":"session-closed","usage":{"seconds":12.345},"reason":"requested","raw":{}}""";

    private static readonly FieldInfo s_attempt = typeof(AbstractRealtimeSession).GetField(
        "_attempt",
        BindingFlags.Instance | BindingFlags.NonPublic
    )!;

    private static readonly FieldInfo s_timers = typeof(RealtimeAttempt).GetField(
        "_timers",
        BindingFlags.Instance | BindingFlags.NonPublic
    )!;

    private readonly LiveBrowser _browser = new();
    private readonly List<Session> _sessions = [];

    public static TheoryData<int, string> MalformedSetups =>
        new()
        {
            { 0, "null" },
            { 1, "{}" },
            { 2, """{"url":"wss://provider.test"}""" },
            { 3, """{"token":null,"url":"wss://provider.test"}""" },
            { 4, """{"token":42,"url":"wss://provider.test"}""" },
            { 5, """{"token":"","url":"wss://provider.test"}""" },
            { 6, """{"token":"  ","url":"wss://provider.test"}""" },
            { 7, """{"token":"secret"}""" },
            { 8, """{"token":"secret","url":42}""" },
            { 9, """{"token":"secret","url":"https://provider.test"}""" },
            { 10, """{"token":"secret","url":"/relative"}""" },
            { 11, """{"token":"secret","url":"wss://provider.test","expiresAt":"later"}""" },
            { 12, """{"token":"secret","url":"wss://provider.test","expiresAt":-1}""" },
            { 13, """{"token":"secret","url":"wss://provider.test","tools":{}}""" },
            {
                14,
                """{"token":"secret","url":"wss://provider.test","tools":[{"type":"function","name":"tool"}]}"""
            },
        };

    public ClientDelegationRuntimeCorrectnessTests()
    {
        _browser.Fetch = _ =>
            Task.FromResult(Json("""{"token":"secret","url":"wss://provider.test"}"""));
    }

    public void Dispose()
    {
        foreach (var session in _sessions)
        {
            session.OnPublish = null;
            session.Dispose();
        }
    }

    [Theory]
    [InlineData("status")]
    [InlineData("session")]
    [UpstreamTest(
        Prefix + "retires startup during the first %s publication without allocating resources",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Retires_startup_during_the_first_publication_without_allocating_resources(
        string key
    )
    {
        var session = Create();
        session.OnPublish = published =>
        {
            if (published != key)
            {
                return;
            }

            session.OnPublish = null;
            session.Disconnect();
        };

        await session.Connect();

        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
        Assert.Empty(_browser.Sockets);
        Assert.Empty(_browser.Contexts);
        Assert.Equal(0, _browser.GetUserMediaCount);
        Assert.Equal(0, TimerCount(session));
    }

    [Theory]
    [InlineData("status")]
    [InlineData("session")]
    [UpstreamTest(
        Prefix
            + "does not overwrite replacement resources after a reentrant %s startup publication",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_overwrite_replacement_resources_after_a_reentrant_startup_publication(
        string key
    )
    {
        var errors = new Errors();
        var clock = new ManualClock();
        var session = Create(startupTimeoutMs: 50, errors: errors, clock: clock);
        Task? replacement = null;
        session.OnPublish = published =>
        {
            if (published != key)
            {
                return;
            }

            session.OnPublish = null;
            session.Disconnect();
            replacement = session.Connect(new RealtimeConnectOptions { Capture = false });
        };

        await session.Connect();
        await replacement!;

        Assert.Single(_browser.Sockets);
        Assert.Single(_browser.Contexts);
        Assert.Equal(1, TimerCount(session));
        _browser.Socket.Open();
        await Emit("""{"type":"session-started","sessionId":"replacement","raw":{}}""");
        await Flush();
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(51));
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.Equal("replacement", session.Snapshot.Session?.SessionId);
        await session.SendEvent(
            new RealtimeModelV4ClientEvent("context-append")
            {
                DelegationId = null,
                Content = "works",
            }
        );
        Assert.Equal("context-append", _browser.Socket.SentType(^1));
        Assert.Equal(0, _browser.Socket.CloseCount);
        Assert.Equal(0, errors.Count);
        Assert.Equal(0, _browser.GetUserMediaCount);
        session.Disconnect();
        Assert.Equal(1, _browser.Socket.CloseCount);
        Assert.Equal(1, _browser.Contexts[0].CloseCount);
        Assert.Equal(0, TimerCount(session));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "detaches retired resources before abort listeners can reconnect",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Detaches_retired_resources_before_abort_listeners_can_reconnect()
    {
        var session = Create(LegacyModel(), new RealtimeSessionApi { Token = "/token" });
        await Ready(session, true);
        var old = _browser.Socket;
        Task? replacement = null;
        ((RealtimeAttempt)s_attempt.GetValue(session)!).AbortSignal.Register(() =>
            replacement = session.Connect()
        );

        session.Disconnect();
        await replacement!;

        Assert.Equal(1, old.CloseCount);
        Assert.NotSame(old, _browser.Socket);
        Assert.Equal(0, _browser.Socket.CloseCount);
        _browser.Socket.Open();
        await Emit("""{"type":"session-created","sessionId":"new","raw":{}}""");
        session.SendTextMessage("new attempt");
        await Flush();
        Assert.Equal("response-create", _browser.Socket.SentType(^1));
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "does not start capture or notify readiness after a connected subscriber disconnects",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_start_capture_or_notify_readiness_after_a_connected_subscriber_disconnects()
    {
        var events = new Events();
        var session = Create(events: events);
        await session.Connect();
        _browser.Socket.Open();
        session.OnPublish = key =>
        {
            if (key == "status" && session.Snapshot.Status == RealtimeStatus.Connected)
            {
                session.Disconnect();
            }
        };

        await Emit("""{"type":"session-started","sessionId":"old","raw":{}}""");

        Assert.Equal(0, _browser.GetUserMediaCount);
        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
        Assert.Empty(events.Received);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "does not arm an old close deadline or send close through a subscriber replacement",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_arm_an_old_close_deadline_or_send_close_through_a_subscriber_replacement()
    {
        var clock = new ManualClock();
        var session = Create(closeTimeoutMs: 20, clock: clock);
        await Ready(session);
        var old = _browser.Socket;
        Task? replacement = null;
        session.OnPublish = key =>
        {
            if (key != "status" || session.Snapshot.Status != RealtimeStatus.Closing)
            {
                return;
            }

            session.OnPublish = null;
            session.Disconnect();
            replacement = session.Connect(new RealtimeConnectOptions { Capture = false });
        };

        await session.Close();
        await replacement!;
        _browser.Socket.Open();
        await Emit("""{"type":"session-started","sessionId":"new","raw":{}}""");
        await Flush();
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(21));

        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.Equal(["session-start"], SentTypes(_browser.Socket));
        Assert.Equal(["session-start"], SentTypes(old));
        Assert.Equal(0, _browser.Socket.CloseCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "ignores a late onEvent rejection from a retired attempt",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Ignores_a_late_onEvent_rejection_from_a_retired_attempt()
    {
        var callback = FakeRealtime.Deferred<bool>();
        var errors = new Errors();
        var session = Create(errors: errors, onEventAsync: async serverEvent =>
        {
            if (serverEvent.Type == "session-usage")
            {
                await callback.Task;
                throw new InvalidOperationException("old callback");
            }
        });
        await Ready(session);
        await Emit("""{"type":"session-usage","usage":{"seconds":1},"raw":{}}""");
        session.Disconnect();
        await Ready(session);

        callback.SetResult(true);
        await Flush();

        Assert.Equal(0, errors.Count);
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
    }

    [Theory]
    [InlineData("throw")]
    [InlineData("reject")]
    [UpstreamTest(
        Prefix + "reports a current onEvent %s recoverably",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reports_a_current_onEvent_recoverably(string kind)
    {
        var errors = new Errors();
        var error = new InvalidOperationException("application callback");
        var session =
            kind == "throw"
                ? Create(errors: errors, events: new Events { Throw = error })
                : Create(errors: errors, onEventAsync: _ => Task.FromException(error));

        await Ready(session);

        Assert.Same(error, Assert.Single(errors.Received));
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "delivers final session.closed once after intentional retirement with exact duration",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Delivers_final_session_closed_once_after_intentional_retirement_with_exact_duration()
    {
        var events = new Events();
        var session = Create(events: events);
        await Ready(session);
        events.Clear();

        var closed = session.Close();
        _browser.Socket.Receive(Terminal);
        _browser.Socket.Receive(Terminal);
        await closed;
        await Flush();

        var received = Assert.Single(events.Received);
        Assert.Equal("session-closed", received.Type);
        Assert.Equal(12.345, received.Usage!.Seconds);
        Assert.Equal("requested", received.Reason);
        Assert.Equal(12.345, session.Snapshot.Session?.Usage?.Seconds);
        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session?.Finalization);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not notify an old error after onError synchronously reconnects",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_notify_an_old_error_after_onError_synchronously_reconnects()
    {
        var events = new Events();
        var session = Create(events: events);
        await Ready(session);
        events.Clear();
        session.OnError = reported =>
        {
            session.Disconnect();
            _ = session.Connect(new RealtimeConnectOptions { Capture = false });
        };

        await Emit("""{"type":"error","message":"old","raw":{}}""");

        Assert.Empty(events.Received);
        Assert.Equal(RealtimeStatus.Connecting, session.Snapshot.Status);
        Assert.Equal(2, _browser.Sockets.Count);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not run a legacy tool or notify its old event after publication reconnects",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_run_a_legacy_tool_or_notify_its_old_event_after_publication_reconnects()
    {
        var toolCalls = 0;
        var events = new Events();
        var session = Create(
            LegacyModel(),
            new RealtimeSessionApi { Token = "/token" },
            events: events,
            onToolCall: _ =>
            {
                Interlocked.Increment(ref toolCalls);
                return Task.FromResult<JsonElement?>(Str("result"));
            }
        );
        await Ready(session, true);
        events.Clear();
        session.OnPublish = key =>
        {
            if (key != "events")
            {
                return;
            }

            session.OnPublish = null;
            session.Disconnect();
            _ = session.Connect();
        };

        await Emit(ToolDone);

        Assert.Equal(0, toolCalls);
        Assert.Empty(events.Received);
        Assert.Empty(_browser.Socket.Sent);
    }

    [Theory]
    [InlineData("result")]
    [InlineData("error")]
    [UpstreamTest(
        Prefix + "ignores a legacy tool %s completing after reconnect",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Ignores_a_legacy_tool_completing_after_reconnect(string outcome)
    {
        var tool = FakeRealtime.Deferred<bool>();
        var errors = new Errors();
        var session = Create(
            LegacyModel(),
            new RealtimeSessionApi { Token = "/token" },
            errors: errors,
            onToolCall: async _ =>
            {
                await tool.Task;
                if (outcome == "error")
                {
                    throw new InvalidOperationException("old tool");
                }

                return Str("old output");
            }
        );
        await Ready(session, true);
        await Emit(ToolDone);
        session.Disconnect();
        await Ready(session, true);

        tool.SetResult(true);
        await Flush();

        Assert.Equal(["session-update"], SentTypes(_browser.Socket));
        Assert.Equal(0, errors.Count);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "fences automatic legacy output when publishing that output reconnects",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Fences_automatic_legacy_output_when_publishing_that_output_reconnects()
    {
        var result = FakeRealtime.Deferred<JsonElement?>();
        var session = Create(
            LegacyModel(),
            new RealtimeSessionApi { Token = "/token" },
            onToolCall: _ => result.Task
        );
        await Ready(session, true);
        await Emit(
            """{"type":"function-call-arguments-delta","responseId":"response","itemId":"tool","callId":"call","delta":"{}","raw":{}}"""
        );
        await Emit(ToolDone);
        session.OnPublish = key =>
        {
            if (key != "messages")
            {
                return;
            }

            session.OnPublish = null;
            session.Disconnect();
            _ = session.Connect();
        };

        result.SetResult(Str("output"));
        await Flush();
        _browser.Socket.Open();
        await Emit("""{"type":"session-created","sessionId":"new","raw":{}}""");

        Assert.Equal(["session-update"], SentTypes(_browser.Socket));
    }

    [Theory]
    [InlineData("play")]
    [InlineData("barge-in")]
    [UpstreamTest(
        Prefix + "fences notification and truncation when a legacy %s publication reconnects",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Fences_notification_and_truncation_when_a_legacy_publication_reconnects(
        string phase
    )
    {
        var events = new Events();
        var errors = new Errors();
        var session = Create(
            LegacyModel(),
            new RealtimeSessionApi { Token = "/token" },
            events: events,
            errors: errors
        );
        await Ready(session, true);
        var old = _browser.Socket;
        var playback = _browser.Contexts[0];
        playback.State = RealtimeAudioContextState.Running;
        var audio =
            $$$"""{"type":"audio-delta","responseId":"r","itemId":"i","delta":"{{{AudioUtils.EncodeRealtimeAudio(new float[240])}}}","raw":{}}""";
        if (phase == "barge-in")
        {
            await Emit(audio);
        }

        events.Clear();
        session.OnPublish = key =>
        {
            if (key != "isPlaying")
            {
                return;
            }

            session.OnPublish = null;
            session.Disconnect();
            _ = session.Connect();
        };

        await Emit(phase == "play" ? audio : """{"type":"speech-started","raw":{}}""");

        Assert.Empty(events.Received);
        Assert.Equal(0, errors.Count);
        Assert.Equal(1, playback.CloseCount);
        Assert.Equal(["session-update"], SentTypes(old));
        Assert.Empty(_browser.Socket.Sent);
        Assert.Equal(RealtimeStatus.Connecting, session.Snapshot.Status);
    }

    [Theory]
    [InlineData("legacy")]
    [InlineData("continuous")]
    [UpstreamTest(
        Prefix + "does not reacquire %s capture after a stop publication retires it",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_reacquire_capture_after_a_stop_publication_retires_it(string profile)
    {
        var session =
            profile == "legacy"
                ? Create(LegacyModel(), new RealtimeSessionApi { Token = "/token" })
                : Create();
        await Ready(session, profile == "legacy");
        await session.ResumeAudioCapture();
        Assert.True(session.Snapshot.IsCapturing);
        var contexts = _browser.Contexts.Count;
        session.OnPublish = key =>
        {
            if (key != "isCapturing" || session.Snapshot.IsCapturing)
            {
                return;
            }

            session.OnPublish = null;
            session.Disconnect();
        };

        await session.ResumeAudioCapture();

        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
        Assert.False(session.Snapshot.IsCapturing);
        Assert.Equal(contexts, _browser.Contexts.Count);
        Assert.All(_browser.Contexts, context => Assert.Equal(1, context.CloseCount));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "preserves legacy queued playback beyond two seconds and truncates the heard prefix on barge-in",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_legacy_queued_playback_beyond_two_seconds_and_truncates_the_heard_prefix_on_barge_in()
    {
        var errors = new Errors();
        var session = Create(
            LegacyModel(),
            new RealtimeSessionApi { Token = "/token" },
            errors: errors
        );
        await Ready(session, true);
        var playback = _browser.Contexts[0];
        playback.State = RealtimeAudioContextState.Running;
        for (var index = 0; index < 4; index++)
        {
            await Emit(
                $$$"""{"type":"audio-delta","responseId":"response","itemId":"audio","delta":"{{{AudioUtils.EncodeRealtimeAudio(new float[24000])}}}","raw":{}}"""
            );
        }

        Assert.Equal(4, playback.Sources.Count);
        Assert.Equal([0d, 1, 2, 3], playback.Sources.Select(source => source.StartTimes[0]));
        Assert.All(playback.Sources, source => Assert.Equal(0, source.StopCount));
        playback.CurrentTime = 0.75;
        await Emit("""{"type":"speech-started","raw":{}}""");

        Assert.Equal(
            """{"type":"conversation-item-truncate","itemId":"audio","contentIndex":0,"audioEndMs":750}""",
            _browser.Socket.Sent[^1]!.ToJsonString()
        );
        Assert.All(playback.Sources, source => Assert.Equal(1, source.StopCount));
        Assert.Equal(0, errors.Count);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects a legacy playback budget before token or browser effects",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_a_legacy_playback_budget_before_token_or_browser_effects()
    {
        var errors = new Errors();
        await Create(
                LegacyModel(),
                new RealtimeSessionApi { Token = "/token" },
                errors: errors,
                maxPlaybackBufferSeconds: 2
            )
            .Connect();

        Assert.Contains("only for continuous PCM", errors.Received[0].Message);
        Assert.Empty(_browser.Requests);
        Assert.Empty(_browser.Sockets);
        Assert.Empty(_browser.Contexts);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects server-confirmed provider delegation before readiness or capture",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_server_confirmed_provider_delegation_before_readiness_or_capture()
    {
        var errors = new Errors();
        var session = Create(errors: errors);
        await session.Connect();
        _browser.Socket.Open();

        await Emit(
            """{"type":"session-started","sessionId":"unsupported","delegationMode":"provider","raw":{}}"""
        );

        Assert.Contains("client delegation only", errors.Received[0].Message);
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Equal(0, _browser.GetUserMediaCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "fails explicitly when a continuous model emits turn-based audio instead of dropping it",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Fails_explicitly_when_a_continuous_model_emits_turn_based_audio_instead_of_dropping_it()
    {
        var errors = new Errors();
        var session = Create(errors: errors);
        await Ready(session);

        await Emit(
            """{"type":"audio-delta","responseId":"r","itemId":"i","delta":"AAAA","raw":{}}"""
        );

        Assert.Contains("use audio-chunk", errors.Received[0].Message);
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "delivers client delegations and context without calling the legacy tool handler",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Delivers_client_delegations_and_context_without_calling_the_legacy_tool_handler()
    {
        var toolCalls = 0;
        var events = new Events();
        var session = Create(events: events, onToolCall: _ =>
        {
            Interlocked.Increment(ref toolCalls);
            return Task.FromResult<JsonElement?>(Str("unused"));
        });
        await Ready(session);

        await Emit("""{"type":"delegation-created","delegationId":"d","raw":{}}""");
        await Emit(ToolDone);

        var delivered = Assert.Single(events.Received, e => e.Type == "delegation-created");
        Assert.Equal("d", delivered.DelegationId);
        var delegation = Assert.Single(session.Snapshot.Session!.Delegations);
        Assert.Same(delivered, delegation);
        Assert.Equal(0, toolCalls);
        await session.SendEvent(
            new RealtimeModelV4ClientEvent("context-append")
            {
                DelegationId = "d",
                Content = "app result",
            }
        );
        Assert.Equal(["session-start", "context-append"], SentTypes(_browser.Socket));
    }

    [Theory]
    [MemberData(nameof(MalformedSetups))]
    [UpstreamTest(
        Prefix + "rejects malformed token setup %# without falling back to relay",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_malformed_token_setup_without_falling_back_to_relay(
        int index,
        string payload
    )
    {
        _browser.Fetch = _ => Task.FromResult(Json(payload));
        var webSocketConfigCalls = 0;
        var model = LegacyModel(() => Interlocked.Increment(ref webSocketConfigCalls));
        var errors = new Errors();
        var session = Create(model, new RealtimeSessionApi { Token = "/token" }, errors: errors);

        await session.Connect();

        Assert.True(index >= 0);
        var error = Assert.Single(errors.Received);
        Assert.Contains("Invalid realtime setup", error.Message);
        Assert.DoesNotContain("secret", error.Message);
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Equal(0, webSocketConfigCalls);
        Assert.Empty(_browser.Sockets);
        Assert.Empty(_browser.Contexts);
        Assert.Equal(0, _browser.GetUserMediaCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not expose malformed token response contents through the error callback",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_expose_malformed_token_response_contents_through_the_error_callback()
    {
        _browser.Fetch = _ => Task.FromResult(Json("""{"token":"private-credential",bad}"""));
        var errors = new Errors();

        await Create(LegacyModel(), new RealtimeSessionApi { Token = "/token" }, errors: errors)
            .Connect();

        var error = Assert.Single(errors.Received);
        Assert.Equal("Invalid realtime setup response", error.Message);
        Assert.Empty(_browser.Sockets);
    }

    [Theory]
    [InlineData("ws")]
    [InlineData("wss")]
    [UpstreamTest(
        Prefix + "accepts valid %s token setup with optional tools and expiration",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Accepts_valid_token_setup_with_optional_tools_and_expiration(string scheme)
    {
        var expiresAt = DateTimeOffset.UtcNow.AddMilliseconds(60_000).ToUnixTimeMilliseconds();
        _browser.Fetch = _ =>
            Task.FromResult(
                Json(
                    $$$"""{"token":"secret","url":"{{{scheme}}}://provider.test","expiresAt":{{{expiresAt}}},"tools":[{"type":"function","name":"lookup","parameters":{"type":"object"}}]}"""
                )
            );
        var calls = new List<(string Token, string Url)>();
        var model = LegacyModel(token: (t, u) => calls.Add((t, u)));
        var errors = new Errors();
        var session = Create(
            model,
            new RealtimeSessionApi { Token = "/token" },
            errors: errors,
            sessionConfig: new RealtimeModelV4SessionConfig { Instructions = "Be concise." }
        );

        await Ready(session, true);

        Assert.Equal(("secret", $"{scheme}://provider.test"), Assert.Single(calls));
        Assert.Equal(
            """{"type":"session-update","config":{"instructions":"Be concise.","tools":[{"type":"function","name":"lookup","parameters":{"type":"object"}}]}}""",
            _browser.Socket.Sent[0]!.ToJsonString()
        );
        Assert.Equal(0, errors.Count);
    }

    private static HttpResponseMessage Json(string body) =>
        new(System.Net.HttpStatusCode.OK)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };

    private static JsonElement Str(string value) => JsonSerializer.SerializeToElement(value);

    private static int TimerCount(AbstractRealtimeSession session) =>
        s_attempt.GetValue(session) is RealtimeAttempt attempt
            ? ((System.Collections.ICollection)s_timers.GetValue(attempt)!).Count
            : 0;

    private static string[] SentTypes(FakeLiveWebSocket socket)
    {
        lock (socket.Sent)
        {
            return
            [
                .. socket.Sent.Select(sent => sent?["type"]?.GetValue<string>() ?? string.Empty),
            ];
        }
    }

    private static Task Flush() => FakeRealtime.FlushEvents();

    private async Task Emit(string json)
    {
        _browser.Socket.Receive(json);
        await Flush();
    }

    private async Task Ready(Session session, bool legacy = false)
    {
        await session.Connect(new RealtimeConnectOptions { Capture = false });
        _browser.Socket.Open();
        await Emit(
            legacy
                ? """{"type":"session-created","sessionId":"legacy","raw":{}}"""
                : """{"type":"session-started","sessionId":"client","delegationMode":"client","raw":{}}"""
        );
    }

    private FakeRealtimeModel LegacyModel(
        Action? count = null,
        Action<string, string>? token = null
    )
    {
        var model = FakeRealtimeModel.Live();
        model.Capabilities = null;
        model.SerializeClientEventHandler = clientEvent =>
            Task.FromResult(FakeLiveSerializer.Serialize(clientEvent));
        model.GetWebSocketConfigHandler = (t, url) =>
        {
            count?.Invoke();
            token?.Invoke(t, url);
            return new RealtimeModelV4WebSocketConfig(url);
        };
        return model;
    }

    private Session Create(
        FakeRealtimeModel? model = null,
        RealtimeSessionApi? api = null,
        Errors? errors = null,
        Events? events = null,
        Func<RealtimeModelV4ServerEvent, Task>? onEventAsync = null,
        Func<RealtimeToolCallArgs, Task<JsonElement?>>? onToolCall = null,
        int? startupTimeoutMs = null,
        int? closeTimeoutMs = null,
        double? maxPlaybackBufferSeconds = null,
        RealtimeModelV4SessionConfig? sessionConfig = null,
        ManualClock? clock = null
    )
    {
        var session = new Session(
            new RealtimeSessionOptions(
                model ?? FakeRealtimeModel.Live(),
                api ?? new RealtimeSessionApi { Websocket = "wss://relay.test" }
            )
            {
                SessionConfig = sessionConfig,
                StartupTimeoutMs = startupTimeoutMs,
                CloseTimeoutMs = closeTimeoutMs,
                MaxPlaybackBufferSeconds = maxPlaybackBufferSeconds,
                OnToolCall = onToolCall,
                OnEvent = events == null ? null : events.Receive,
                OnEventAsync = onEventAsync,
                OnError = errors == null ? null : errors.Report,
                HttpClient = _browser.CreateHttpClient(),
                AudioEnvironment = _browser.Environment,
                ScheduleTimeout = clock == null ? null : clock.Schedule,
                CreateWebSocket = _browser.CreateWebSocket,
            }
        );
        _sessions.Add(session);
        return session;
    }

    private sealed class Session(RealtimeSessionOptions options) : AbstractRealtimeSession(options)
    {
        public Action<string>? OnPublish { get; set; }

        public RealtimeState Snapshot => State;

        protected override void SetState(string key, object? value) => OnPublish?.Invoke(key);
    }

    private sealed class Errors
    {
        private readonly ConcurrentQueue<Exception> _errors = new();

        public int Count => _errors.Count;

        public IReadOnlyList<Exception> Received => [.. _errors];

        public void Report(Exception error) => _errors.Enqueue(error);
    }

    private sealed class Events
    {
        private readonly ConcurrentQueue<RealtimeModelV4ServerEvent> _events = new();

        public Exception? Throw { get; init; }

        public IReadOnlyList<RealtimeModelV4ServerEvent> Received => [.. _events];

        public void Clear() => _events.Clear();

        public void Receive(RealtimeModelV4ServerEvent serverEvent)
        {
            _events.Enqueue(serverEvent);
            if (Throw != null)
            {
                throw Throw;
            }
        }
    }
}
