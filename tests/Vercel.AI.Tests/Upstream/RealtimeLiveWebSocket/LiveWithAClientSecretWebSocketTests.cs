// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.RealtimeFixtures;

namespace Vercel.AI.Tests.Upstream.RealtimeLiveWebSocket;

/// <summary>Port of <c>realtime-live-websocket.test.ts</c> &gt; <c>Live with a client-secret WebSocket</c>.</summary>
public sealed class LiveWithAClientSecretWebSocketTests : IDisposable
{
    private const string Commit = "44d1cc11a5fccc542413683d5364d28e0cf134db";
    private const string Prefix =
        "packages/ai/src/realtime/realtime-live-websocket.test.ts::Live with a client-secret WebSocket::";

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
        Prefix + "fetches the token, opens the socket with model protocols, and finalizes on close",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Fetches_the_token_opens_the_socket_with_model_protocols_and_finalizes_on_close()
    {
        var setup = FakeRealtime.Deferred<HttpResponseMessage>();
        _browser.Fetch = _ => setup.Task;
        var model = SecretModel();
        var calls = new List<(string Token, string Url)>();
        model.GetWebSocketConfigHandler = (token, url) =>
        {
            calls.Add((token, url));
            return new RealtimeModelV4WebSocketConfig(url, ["live.v1", $"auth.{token}"]);
        };
        var session = Create(model, new RealtimeModelV4SessionConfig { Instructions = "Hi" });
        var connecting = session.Connect();
        // Playback is primed before the token round trip, inside the user gesture.
        Assert.Single(_browser.Contexts);
        Assert.Empty(_browser.Sockets);
        setup.SetResult(Json("""{"token":"vcst_x","url":"wss://gateway.example/live"}"""));
        await connecting;
        await Flush();

        var request = Assert.Single(_browser.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal("/api/live-token", request.Uri);
        Assert.Equal("""{"sessionConfig":{"instructions":"Hi"}}""", request.Body);
        Assert.Equal([("vcst_x", "wss://gateway.example/live")], calls);
        Assert.Equal("wss://gateway.example/live", _browser.Socket.Url);
        Assert.Equal(["live.v1", "auth.vcst_x"], _browser.Socket.Protocols);
        _browser.Socket.Open();
        await Flush();
        Assert.Equal(
            """{"type":"session-start","config":{"instructions":"Hi","inputAudioFormat":{"type":"audio/pcm","rate":24000},"outputAudioFormat":{"type":"audio/pcm","rate":24000}}}""",
            _browser.Socket.Sent[0]!.ToJsonString()
        );
        _browser.Socket.Emit(
            new
            {
                type = "session-started",
                sessionId = "live-1",
                delegationMode = "client",
                raw = new { },
            }
        );
        await Flush();
        Assert.Equal(RealtimeStatus.Connected, session.Snapshot.Status);
        Assert.Equal(1, _browser.GetUserMediaCount);

        var closing = session.Close();
        await Flush();
        Assert.Equal("session-close", _browser.Socket.SentType(^1));
        _browser.Socket.Emit(
            new
            {
                type = "session-closed",
                usage = new { seconds = 3 },
                reason = "close_requested",
                raw = new { },
            }
        );
        _browser.Socket.Close();
        await closing;
        await Flush();

        Assert.Equal(3, session.Snapshot.Session!.Usage!.Seconds);
        Assert.Equal(RealtimeFinalization.Confirmed, session.Snapshot.Session.Finalization);
        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "opens no socket when disconnected during the token request",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Opens_no_socket_when_disconnected_during_the_token_request()
    {
        var setup = FakeRealtime.Deferred<HttpResponseMessage>();
        _browser.Fetch = _ => setup.Task;
        var session = Create(SecretModel());
        var connecting = session.Connect();
        session.Disconnect();
        setup.SetResult(Json("""{"token":"vcst_x","url":"wss://gateway.example/live"}"""));
        await connecting;
        await Flush();

        Assert.Empty(_browser.Sockets);
        Assert.Equal(RealtimeStatus.Disconnected, session.Snapshot.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects setup tools for continuous sessions",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_setup_tools_for_continuous_sessions()
    {
        _browser.Fetch = _ =>
            Task.FromResult(
                Json(
                    """{"token":"vcst_x","url":"wss://gateway.example/live","tools":[{"type":"function","name":"lookup","parameters":{}}]}"""
                )
            );
        var errors = new List<Exception>();
        var session = Create(SecretModel(), errors: errors);
        await session.Connect();
        await Flush();

        Assert.Contains("Realtime setup tools for continuous sessions", errors[0].Message);
        Assert.Empty(_browser.Sockets);
        Assert.Equal(RealtimeStatus.Error, session.Snapshot.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "requires an explicit client-secret declaration for continuous token sessions",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Requires_an_explicit_client_secret_declaration_for_continuous_token_sessions()
    {
        var errors = new List<Exception>();
        var model = SecretModel();
        model.Capabilities = new RealtimeModelV4Capabilities
        {
            Conversation = "continuous",
            Transports = ["websocket"],
            Startup = "session-start",
            Finalization = "session-close",
        };
        var session = Create(model, errors: errors);
        await session.Connect();
        await Flush();

        Assert.Equal("Realtime model does not support client-secret-websocket", errors[0].Message);
        Assert.Empty(_browser.Requests);
        Assert.Empty(_browser.Sockets);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "still rejects tokens for continuous models without client-secret WebSockets",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Still_rejects_tokens_for_continuous_models_without_client_secret_WebSockets()
    {
        var errors = new List<Exception>();
        var session = Create(new FakeRealtimeModel(), errors: errors);
        await session.Connect();
        await Flush();

        Assert.Equal("Realtime model does not support client-secret-websocket", errors[0].Message);
        Assert.Empty(_browser.Requests);
    }

    private static FakeRealtimeModel SecretModel()
    {
        var model = new FakeRealtimeModel();
        model.Capabilities = new RealtimeModelV4Capabilities
        {
            Conversation = "continuous",
            Transports = ["websocket"],
            Connections = ["client-secret-websocket", "server-websocket"],
            Startup = "session-start",
            Finalization = "session-close",
        };
        model.GetWebSocketConfigHandler = (token, url) =>
            new RealtimeModelV4WebSocketConfig(url, ["live.v1", $"auth.{token}"]);
        return model;
    }

    private static HttpResponseMessage Json(string body) =>
        new(System.Net.HttpStatusCode.OK)
        {
            Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json"),
        };

    private Session Create(
        FakeRealtimeModel model,
        RealtimeModelV4SessionConfig? sessionConfig = null,
        List<Exception>? errors = null
    )
    {
        var session = new Session(
            new RealtimeSessionOptions(model, new RealtimeSessionApi { Token = "/api/live-token" })
            {
                SessionConfig = sessionConfig,
                OnError = errors == null ? null : errors.Add,
                HttpClient = _browser.CreateHttpClient(),
                AudioEnvironment = _browser.Environment,
                CreateWebSocket = _browser.CreateWebSocket,
            }
        );
        _sessions.Add(session);
        return session;
    }

    private static Task Flush() => FakeRealtime.FlushEvents();

    private sealed class Session(RealtimeSessionOptions options) : AbstractRealtimeSession(options)
    {
        public RealtimeState Snapshot => State;

        protected override void SetState(string key, object? value) { }
    }
}
