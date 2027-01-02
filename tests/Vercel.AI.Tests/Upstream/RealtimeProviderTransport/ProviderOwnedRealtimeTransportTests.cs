// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.Upstream.RealtimeFixtures;
using Vercel.AI.Ui;

namespace Vercel.AI.Tests.Upstream.RealtimeProviderTransport;

/// <summary>Port of <c>realtime-provider-transport.test.ts</c> &gt; <c>provider-owned realtime transport</c>.</summary>
public sealed class ProviderOwnedRealtimeTransportTests : IDisposable
{
    private const string Prefix =
        "packages/ai/src/realtime/realtime-provider-transport.test.ts::provider-owned realtime transport::";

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
        Prefix + "delegates setup and media without creating built-in transports",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Delegates_setup_and_media_without_creating_built_in_transports()
    {
        var builtIns = new BuiltIns();
        var config = new RealtimeModelV4SessionConfig { Instructions = "Be concise" };
        var setup = Setup(builtIns: builtIns, sessionConfig: config);
        var (session, transport) = (setup.Session, setup.Transport);
        var stream = new FakeStream();

        await session.Connect(new RealtimeConnectOptions { Stream = stream, Capture = false });

        var connect = Assert.Single(transport.ConnectCalls);
        Assert.Equal("/provider-session", connect.Api);
        Assert.Same(config, connect.SessionConfig);
        Assert.Same(stream, connect.Stream);
        Assert.False(connect.Capture);
        Assert.True(connect.AbortSignal.CanBeCanceled);
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.False(session.Snapshot.IsCapturing);
        Assert.Equal(0, builtIns.Fetches);
        Assert.Equal(0, builtIns.WebSockets);
        Assert.Equal(0, builtIns.PeerConnections);
        await setup.Callbacks.OnEvent(
            new RealtimeModelV4ServerEvent("input-transcription-completed")
            {
                ItemId = "user",
                Transcript = "Hello",
            }
        );
        var message = session.Snapshot.Messages[0];
        Assert.Equal(UIMessageRole.User, message.Role);
        var part = Assert.IsType<TextUIPart>(Assert.Single(message.Parts));
        Assert.Equal("Hello", part.Text);
        session.StartAudioCapture(stream);
        await FakeRealtime.FlushEvents();
        Assert.Same(stream, Assert.Single(transport.StartCaptureCalls));
        Assert.True(session.Snapshot.IsCapturing);
        session.StopAudioCapture();
        Assert.False(session.Snapshot.IsCapturing);
        await session.ResumePlayback();
        Assert.True(session.Snapshot.IsPlaying);
        session.StopPlayback();
        Assert.False(session.Snapshot.IsPlaying);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "waits for provider cleanup and closes once",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Waits_for_provider_cleanup_and_closes_once()
    {
        var setup = Setup();
        var (session, transport) = (setup.Session, setup.Transport);
        var cleanup = FakeRealtime.Deferred<bool>();
        transport.CloseHandler = () => cleanup.Task;
        await session.Connect();

        var closed = session.Close();

        Assert.Same(closed, session.Close());
        Assert.Equal(RealtimeStatus.Closing, session.Snapshot.Status);
        Assert.Equal(1, transport.CloseCount);
        Assert.Equal(0, transport.DisposeCount);
        cleanup.SetResult(true);
        await closed;
        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
        Assert.True(transport.Signal.IsCancellationRequested);
        Assert.Equal(1, transport.DisposeCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reports cleanup failures and releases local resources",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reports_cleanup_failures_and_releases_local_resources()
    {
        var setup = Setup();
        var (session, transport) = (setup.Session, setup.Transport);
        var error = new InvalidOperationException("Session deletion failed");
        // mockRejectedValue rejects after the call returned.
        transport.CloseHandler = async () =>
        {
            await Task.Yield();
            throw error;
        };
        await session.Connect();

        await session.Close();

        Assert.Same(error, Assert.Single(setup.Errors));
        Assert.Equal(1, transport.DisposeCount);
        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "aborts pending setup and ignores late callbacks after disconnect",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Aborts_pending_setup_and_ignores_late_callbacks_after_disconnect()
    {
        var setup = Setup();
        var (session, transport) = (setup.Session, setup.Transport);
        var pending = FakeRealtime.Deferred<bool>();
        CancellationToken? signal = null;
        transport.ConnectHandler = options =>
        {
            signal = options.AbortSignal;
            return pending.Task;
        };

        var connecting = session.Connect();
        session.Disconnect();

        Assert.True(signal?.IsCancellationRequested);
        Assert.Equal(1, transport.DisposeCount);
        await setup.Callbacks.OnEvent(
            new RealtimeModelV4ServerEvent("session-created") { SessionId = "late" }
        );
        setup.Callbacks.OnCapturing(true);
        pending.SetResult(true);
        await connecting;
        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
        Assert.False(session.Snapshot.IsCapturing);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "bounds startup and cleanup when a provider never settles",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Bounds_startup_and_cleanup_when_a_provider_never_settles()
    {
        var clock = new ManualClock();
        var setup = Setup(clock: clock, startupTimeoutMs: 100);
        var (session, transport) = (setup.Session, setup.Transport);
        var pending = FakeRealtime.Deferred<bool>();
        transport.ConnectHandler = _ => pending.Task;

        var connecting = session.Connect();
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(100));

        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Contains("startup timed out", setup.Errors[0].Message);
        Assert.Equal(1, transport.DisposeCount);
        pending.SetResult(true);
        await connecting;
    }

    [Fact]
    [UpstreamTest(
        Prefix + "closes during setup and does not allow the startup timeout to interrupt cleanup",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Closes_during_setup_and_does_not_allow_the_startup_timeout_to_interrupt_cleanup()
    {
        var clock = new ManualClock();
        var setup = Setup(clock: clock, startupTimeoutMs: 100, closeTimeoutMs: 200);
        var (session, transport) = (setup.Session, setup.Transport);
        var pending = FakeRealtime.Deferred<bool>();
        var cleanup = FakeRealtime.Deferred<bool>();
        transport.ConnectHandler = _ => pending.Task;
        transport.CloseHandler = () => cleanup.Task;

        var connecting = session.Connect();
        var closed = session.Close();
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(100));
        Assert.Empty(setup.Errors);
        Assert.Equal(RealtimeStatus.Closing, session.Snapshot.Status);
        await clock.AdvanceAsync(TimeSpan.FromMilliseconds(100));
        await closed;

        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
        Assert.Contains("cleanup timed out", setup.Errors[0].Message);
        pending.SetResult(true);
        cleanup.SetResult(true);
        await connecting;
    }

    [Fact]
    [UpstreamTest(
        Prefix + "lets the provider continue after tool output without sending response-create",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Lets_the_provider_continue_after_tool_output_without_sending_response_create()
    {
        var setup = Setup(onToolCall: _ =>
            Task.FromResult<JsonElement?>(
                JsonStrings.ParseLiteral("""{"temperature":21}""")!.ToElement()
            )
        );
        var (session, transport) = (setup.Session, setup.Transport);
        await session.Connect();

        await setup.Callbacks.OnEvent(
            new RealtimeModelV4ServerEvent("function-call-arguments-delta")
            {
                ResponseId = "call",
                CallId = "call",
                ItemId = "call",
                Delta = "",
            }
        );
        await setup.Callbacks.OnEvent(
            new RealtimeModelV4ServerEvent("function-call-arguments-done")
            {
                ResponseId = "call",
                CallId = "call",
                ItemId = "call",
                Name = "weather",
                Arguments = "{}",
            }
        );
        await FakeRealtime.FlushEvents();

        var (sent, shouldSend) = Assert.Single(transport.SendEventCalls);
        Assert.Equal("conversation-item-create", sent.Type);
        Assert.Equal("function-call-output", sent.Item!.Type);
        Assert.Equal("call", sent.Item.CallId);
        Assert.Equal("""{"temperature":21}""", sent.Item.Output);
        Assert.NotNull(shouldSend);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects incompatible setup before constructing a transport",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_incompatible_setup_before_constructing_a_transport()
    {
        var setup = Setup(api: new RealtimeSessionApi { Token = "/token" });

        await setup.Session.Connect();

        Assert.Empty(setup.Transport.ConnectCalls);
        Assert.Contains("does not support client-secret-websocket", setup.Errors[0].Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reports asynchronous command failures and rejects the send promise",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reports_asynchronous_command_failures_and_rejects_the_send_promise()
    {
        var setup = Setup();
        var (session, transport) = (setup.Session, setup.Transport);
        var error = new InvalidOperationException("Provider update failed");
        transport.SendEventHandler = () => Task.FromException(error);
        await session.Connect();

        var rejected = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            session.SendEvent(
                new RealtimeModelV4ClientEvent("session-update")
                {
                    Config = new RealtimeModelV4SessionConfig(),
                }
            )
        );

        Assert.Same(error, rejected);
        Assert.Same(error, Assert.Single(setup.Errors));
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
    }

    // Port of setup().
    private SetupResult Setup(
        BuiltIns? builtIns = null,
        RealtimeModelV4SessionConfig? sessionConfig = null,
        RealtimeSessionApi? api = null,
        ManualClock? clock = null,
        int? startupTimeoutMs = null,
        int? closeTimeoutMs = null,
        Func<RealtimeToolCallArgs, Task<JsonElement?>>? onToolCall = null
    )
    {
        var model = new ProviderModel();
        var errors = new List<Exception>();
        var session = new Session(
            new RealtimeSessionOptions(
                model,
                api ?? new RealtimeSessionApi { Provider = "/provider-session" }
            )
            {
                SessionConfig = sessionConfig,
                StartupTimeoutMs = startupTimeoutMs,
                CloseTimeoutMs = closeTimeoutMs,
                OnToolCall = onToolCall,
                OnError = errors.Add,
                ScheduleTimeout = clock == null ? null : clock.Schedule,
                HttpClient = builtIns?.HttpClient,
                CreateWebSocket = builtIns == null ? null : builtIns.CreateWebSocket,
                TransportFactory = builtIns == null ? null : builtIns.CreateTransport,
                WebRTCEnvironment = builtIns?.WebRTCEnvironment,
            }
        );
        _sessions.Add(session);
        return new SetupResult(session, model.Transport, errors);
    }

    private sealed record SetupResult(
        Session Session,
        ProviderTransport Transport,
        List<Exception> Errors
    )
    {
        public RealtimeModelV4TransportOptions Callbacks => Transport.Callbacks!;
    }

    private sealed class Session(RealtimeSessionOptions options) : AbstractRealtimeSession(options)
    {
        public RealtimeState Snapshot => State;

        protected override void SetState(string key, object? value) { }
    }

    private sealed class ProviderModel : FakeRealtimeModel, IProviderTransportRealtimeModel
    {
        public ProviderModel() =>
            Capabilities = new RealtimeModelV4Capabilities
            {
                Conversation = "turn-based",
                Transports = ["webrtc"],
                Connections = ["provider"],
            };

        public ProviderTransport Transport { get; } = new();

        public IRealtimeModelV4Transport CreateTransport(RealtimeModelV4TransportOptions options)
        {
            Transport.Callbacks = options;
            return Transport;
        }
    }

    // The vi.fn() members of the fake transport of setup().
    private sealed class ProviderTransport : IRealtimeModelV4Transport
    {
        public ProviderTransport()
        {
            ConnectHandler = async options =>
            {
                await Callbacks!.OnEvent(
                    new RealtimeModelV4ServerEvent("session-created") { SessionId = "session" }
                );
                Callbacks.OnCapturing(options.Capture != false);
            };
        }

        public RealtimeModelV4TransportOptions? Callbacks { get; set; }

        public CancellationToken Signal { get; private set; }

        public Func<RealtimeModelV4TransportConnectOptions, Task> ConnectHandler { get; set; }

        public Func<Task> SendEventHandler { get; set; } = () => Task.CompletedTask;

        public Func<Task> CloseHandler { get; set; } = () => Task.CompletedTask;

        public List<RealtimeModelV4TransportConnectOptions> ConnectCalls { get; } = [];

        public List<(RealtimeModelV4ClientEvent, Func<bool>?)> SendEventCalls { get; } = [];

        public List<RealtimeModelV4MediaStream?> StartCaptureCalls { get; } = [];

        public int CloseCount { get; private set; }

        public int DisposeCount { get; private set; }

        public Task ConnectAsync(RealtimeModelV4TransportConnectOptions options)
        {
            ConnectCalls.Add(options);
            Signal = options.AbortSignal;
            return ConnectHandler(options);
        }

        public Task SendEventAsync(
            RealtimeModelV4ClientEvent clientEvent,
            Func<bool>? shouldSend = null
        )
        {
            SendEventCalls.Add((clientEvent, shouldSend));
            return SendEventHandler();
        }

        public Task StartCaptureAsync(RealtimeModelV4MediaStream? stream = null)
        {
            StartCaptureCalls.Add(stream);
            Callbacks!.OnCapturing(true);
            return Task.CompletedTask;
        }

        public Task StopCaptureAsync()
        {
            Callbacks!.OnCapturing(false);
            return Task.CompletedTask;
        }

        public void StopPlayback() => Callbacks!.OnPlaying(false);

        public Task ResumePlaybackAsync()
        {
            Callbacks!.OnPlaying(true);
            return Task.CompletedTask;
        }

        public Task FinishAsync() => Task.CompletedTask;

        public Task CloseAsync()
        {
            CloseCount++;
            return CloseHandler();
        }

        public void Dispose() => DisposeCount++;
    }

    // The stubbed fetch, WebSocket and RTCPeerConnection globals.
    private sealed class BuiltIns : HttpMessageHandler
    {
        public BuiltIns()
        {
            HttpClient = new HttpClient(this);
            WebRTCEnvironment = new RealtimeWebRTCEnvironment(
                () =>
                {
                    PeerConnections++;
                    throw new InvalidOperationException("RTCPeerConnection");
                },
                () => throw new InvalidOperationException("getUserMedia"),
                () => throw new InvalidOperationException("audio"),
                _ => throw new InvalidOperationException("MediaStream")
            );
        }

        public HttpClient HttpClient { get; }

        public RealtimeWebRTCEnvironment WebRTCEnvironment { get; }

        public int Fetches { get; private set; }

        public int WebSockets { get; private set; }

        public int PeerConnections { get; private set; }

        public IRealtimeWebSocket CreateWebSocket(string url, IReadOnlyList<string>? protocols)
        {
            WebSockets++;
            throw new InvalidOperationException("WebSocket");
        }

        public IBrowserRealtimeTransport CreateTransport(BrowserRealtimeTransportOptions options)
        {
            WebSockets++;
            throw new InvalidOperationException("WebSocket");
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            Fetches++;
            throw new InvalidOperationException("fetch");
        }
    }
}
