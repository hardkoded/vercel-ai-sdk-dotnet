// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.RealtimeFixtures;

namespace Vercel.AI.Tests.Upstream.RealtimeSession;

/// <summary>Port of <c>realtime-session.test.ts</c> &gt; <c>AbstractRealtimeSession</c>.</summary>
public sealed class AbstractRealtimeSessionTests
{
    private const string Prefix =
        "packages/ai/src/realtime/realtime-session.test.ts::AbstractRealtimeSession::";

    [Theory]
    [InlineData("websocket")]
    [InlineData("webrtc")]
    [UpstreamTest(
        Prefix + "rejects incompatible %s connection capabilities before requesting a token",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_incompatible_connection_capabilities_before_requesting_a_token(
        string transport
    )
    {
        var fixture = new SessionFixture();
        var model = new SessionModel(
            new RealtimeModelV4Capabilities
            {
                Conversation = "continuous",
                Transports = [transport],
                Connections = [transport == "webrtc" ? "webrtc" : "server-websocket"],
            }
        );
        var errors = new List<Exception>();

        await fixture
            .CreateSession(model, new RealtimeSessionApi { Token = "/api/token" }, errors)
            .Connect();

        var error = Assert.Single(errors);
        Assert.Equal("Realtime model does not support client-secret-websocket", error.Message);
        Assert.Empty(fixture.Requests);
        Assert.Equal(0, model.DoCreateClientSecretCalls);
        Assert.Equal(0, model.GetWebSocketConfigCalls);
        Assert.Empty(fixture.SentEvents);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("turn-based")]
    [UpstreamTest(
        Prefix + "preserves the token connection flow with %s conversation capabilities",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_the_token_connection_flow_with_conversation_capabilities(
        string? conversation
    )
    {
        var fixture = new SessionFixture();
        var errors = new List<Exception>();
        var session = fixture.CreateSession(
            new SessionModel(
                conversation == null
                    ? null
                    : new RealtimeModelV4Capabilities
                    {
                        Conversation = conversation,
                        Transports = ["websocket"],
                    }
            ),
            new RealtimeSessionApi { Token = "/api/token" },
            errors,
            new RealtimeModelV4SessionConfig { Instructions = "Be concise." }
        );

        await session.Connect();

        Assert.Empty(errors);
        var request = Assert.Single(fixture.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal("/api/token", request.Uri);
        Assert.Equal("application/json", request.ContentType);
        Assert.Equal("{\"sessionConfig\":{\"instructions\":\"Be concise.\"}}", request.Body);
        var transport = fixture.Transports[0];
        var connect = Assert.Single(transport.ConnectCalls);
        Assert.Equal("client-secret", connect.Mode);
        Assert.Equal("secret", connect.Token);
        Assert.Equal("wss://example.com/realtime", connect.Url);
        Assert.NotNull(connect.OnOpen);
        await connect.OnOpen!()!;
        session.SendTextMessage("Hello");
        await fixture.Flush();
        Assert.Collection(
            fixture.SentEvents,
            e =>
            {
                Assert.Equal("session-update", e.Type);
                Assert.Equal("Be concise.", e.Config!.Instructions);
            },
            e =>
            {
                Assert.Equal("conversation-item-create", e.Type);
                Assert.Equal("text-message", e.Item!.Type);
                Assert.Equal("user", e.Item.Role);
                Assert.Equal("Hello", e.Item.Text);
            },
            e => Assert.Equal("response-create", e.Type)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "forwards input-video-append events to the transport unchanged",
        Coverage = UpstreamCoverage.Covered,
        Commit = "afb8e010f4a417a0f864056c5d6bb2b99cdbdd20"
    )]
    public async Task Forwards_input_video_append_events_to_the_transport_unchanged()
    {
        var fixture = new SessionFixture();
        var errors = new List<Exception>();
        var session = fixture.CreateSession(
            new SessionModel(
                new RealtimeModelV4Capabilities
                {
                    Conversation = "turn-based",
                    Transports = ["websocket"],
                }
            ),
            new RealtimeSessionApi { Token = "/api/token" },
            errors
        );

        await session.Connect();
        var connect = Assert.Single(fixture.Transports[0].ConnectCalls);
        await connect.OnOpen!()!;
        var frame = new RealtimeModelV4ClientEvent("input-video-append")
        {
            Frame = "AA==",
            MediaType = "image/jpeg",
            EventId = "frame-1",
        };
        await session.SendEvent(frame);
        var second = new RealtimeModelV4ClientEvent("input-video-append")
        {
            Frame = "AA==",
            MediaType = "image/jpeg",
            EventId = "frame-2",
        };
        await session.SendEvent(second);
        await fixture.Flush();

        Assert.Empty(errors);
        var sent = fixture.SentEvents.Skip(fixture.SentEvents.Count - 2).ToList();
        Assert.Same(frame, sent[0]);
        Assert.Same(second, sent[1]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reports an abnormal close after a legacy session becomes ready",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reports_an_abnormal_close_after_a_legacy_session_becomes_ready()
    {
        var fixture = new SessionFixture();
        var errors = new List<Exception>();
        var session = fixture.CreateSession(
            new SessionModel(null),
            new RealtimeSessionApi { Token = "/api/token" },
            errors
        );

        await session.Connect();
        var transport = fixture.Transports[0];
        await transport.EmitServerEvent(SessionCreated());
        transport.EmitClose(
            new InvalidOperationException("Realtime WebSocket closed unexpectedly (code 1011)")
        );
        await fixture.Flush();

        var error = Assert.Single(errors);
        Assert.Equal("Realtime WebSocket closed unexpectedly (code 1011)", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not error when onToolCall returns undefined (manual flow)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_error_when_onToolCall_returns_undefined_manual_flow()
    {
        var fixture = new SessionFixture();
        var errors = new List<Exception>();
        var session = fixture.CreateSession(
            new SessionModel(null),
            new RealtimeSessionApi { Token = "token" },
            errors,
            onToolCall: _ => Task.FromResult<JsonElement?>(null)
        );
        await session.Connect();

        await fixture.Transports[^1].EmitServerEvent(FunctionCallDone("call-1", "getWeather"));
        await fixture.Flush();

        // Returning undefined is the documented "submit later" pattern and must not
        // be treated as a missing handler.
        Assert.Empty(errors);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "errors when no onToolCall handler is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Errors_when_no_onToolCall_handler_is_provided()
    {
        var fixture = new SessionFixture();
        var errors = new List<Exception>();
        var session = fixture.CreateSession(
            new SessionModel(null),
            new RealtimeSessionApi { Token = "token" },
            errors
        );
        await session.Connect();

        await fixture.Transports[^1].EmitServerEvent(FunctionCallDone("call-1", "getWeather"));
        await fixture.Flush();

        var error = Assert.Single(errors);
        Assert.Contains("No handler provided for tool", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "requests a single response after all tool outputs are submitted",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Requests_a_single_response_after_all_tool_outputs_are_submitted()
    {
        var fixture = new SessionFixture();
        var session = fixture.CreateSession(
            new SessionModel(null),
            new RealtimeSessionApi { Token = "token" },
            [],
            onToolCall: _ =>
                Task.FromResult<JsonElement?>(JsonDocument.Parse("{\"ok\":true}").RootElement)
        );
        await session.Connect();

        var transport = fixture.Transports[^1];
        await transport.EmitServerEvent(SessionCreated());
        await transport.EmitServerEvent(FunctionCallDone("call-1", "a"));
        await transport.EmitServerEvent(FunctionCallDone("call-2", "b"));
        await transport.EmitServerEvent(ResponseDone());
        await fixture.Flush();

        Assert.Single(fixture.SentEvents, e => e.Type == "response-create");
        Assert.Equal(
            2,
            fixture.SentEvents.Count(e =>
                e.Type == "conversation-item-create" && e.Item?.Type == "function-call-output"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not request a response before the tool-bearing response is done",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_request_a_response_before_the_tool_bearing_response_is_done()
    {
        var fixture = new SessionFixture();
        var session = fixture.CreateSession(
            new SessionModel(null),
            new RealtimeSessionApi { Token = "token" },
            [],
            onToolCall: _ =>
                Task.FromResult<JsonElement?>(JsonDocument.Parse("{\"ok\":true}").RootElement)
        );
        await session.Connect();

        var transport = fixture.Transports[^1];
        await transport.EmitServerEvent(SessionCreated());
        // Output submitted before response-done arrives.
        await transport.EmitServerEvent(FunctionCallDone("call-1", "a"));
        await fixture.Flush();
        Assert.DoesNotContain(fixture.SentEvents, e => e.Type == "response-create");

        await transport.EmitServerEvent(ResponseDone());
        await fixture.Flush();
        Assert.Single(fixture.SentEvents, e => e.Type == "response-create");
    }

    private static RealtimeModelV4ServerEvent SessionCreated() =>
        new("session-created")
        {
            SessionId = "session",
            Raw = JsonDocument.Parse("{}").RootElement,
        };

    private static RealtimeModelV4ServerEvent FunctionCallDone(string callId, string name) =>
        new("function-call-arguments-done")
        {
            ResponseId = "resp-1",
            ItemId = $"item-{callId}",
            CallId = callId,
            Name = name,
            Arguments = "{}",
            Raw = JsonDocument.Parse("{}").RootElement,
        };

    private static RealtimeModelV4ServerEvent ResponseDone() =>
        new("response-done")
        {
            ResponseId = "resp-1",
            Status = "completed",
            Raw = JsonDocument.Parse("{}").RootElement,
        };

    private sealed class TestSession(RealtimeSessionOptions options)
        : AbstractRealtimeSession(options)
    {
        protected override void SetState(string key, object? value) { }
    }

    private sealed record RecordedRequest(
        HttpMethod Method,
        string Uri,
        string? ContentType,
        string Body
    );

    private sealed class SessionModel
        : IClientRealtimeModel,
            ICapableRealtimeModel,
            IWebSocketConfigRealtimeModel,
            IClientSecretRealtimeModel,
            IRealtimeEventChannelObserver,
            IRealtimeTaskObserver
    {
        private int _doCreateClientSecretCalls;
        private int _getWebSocketConfigCalls;

        public SessionModel(RealtimeModelV4Capabilities? capabilities)
        {
            Capabilities = capabilities;
            FakeRealtime.TrackChannels();
        }

        void IRealtimeEventChannelObserver.OnChannelCreated(
            Vercel.AI.RealtimeEventChannel channel
        ) => FakeRealtime.Track(channel);

        void IRealtimeTaskObserver.OnTaskStarted(Task task) => FakeRealtime.Track(task);

        public int DoCreateClientSecretCalls => _doCreateClientSecretCalls;

        public Task<RealtimeModelV4ClientSecretResult> DoCreateClientSecretAsync(
            RealtimeModelV4ClientSecretOptions? options,
            CancellationToken cancellationToken = default
        )
        {
            Interlocked.Increment(ref _doCreateClientSecretCalls);
            return Task.FromResult(
                new RealtimeModelV4ClientSecretResult("token", "wss://example.test")
            );
        }

        public int GetWebSocketConfigCalls => _getWebSocketConfigCalls;

        public string Provider => "test";

        public string ModelId => "test";

        public RealtimeModelV4Capabilities? Capabilities { get; }

        public Uri BuildUri() => new("wss://example.test");

        public Task<IRealtimeSession> ConnectAsync(CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public RealtimeModelV4WebSocketConfig? GetWebSocketConfig(string token, string url)
        {
            Interlocked.Increment(ref _getWebSocketConfigCalls);
            return new RealtimeModelV4WebSocketConfig(url);
        }

        public IReadOnlyList<RealtimeModelV4ServerEvent> ParseServerEvent(JsonElement raw) => [];

        public Func<
            JsonElement,
            IReadOnlyList<RealtimeModelV4ServerEvent>
        >? CreateServerEventParser() => null;

        public Task<JsonNode?> SerializeClientEventAsync(
            RealtimeModelV4ClientEvent clientEvent,
            RealtimeModelV4SessionIntent? intent = null
        ) => Task.FromResult<JsonNode?>(new JsonObject { ["type"] = clientEvent.Type });

        public JsonNode? GetHealthCheckResponse(JsonElement raw) => null;

        public RealtimeModelV4WebRTCConfig? GetWebRTCConfig() => null;
    }

    private sealed class FakeTransport(
        BrowserRealtimeTransportOptions options,
        List<RealtimeModelV4ClientEvent> sent
    ) : IBrowserRealtimeTransport
    {
        public List<BrowserRealtimeConnectOptions> ConnectCalls { get; } = [];

        public bool IsOpen => true;

        public void Connect(BrowserRealtimeConnectOptions connectOptions) =>
            ConnectCalls.Add(connectOptions);

        public void Disconnect() { }

        public Task SendEvent(
            RealtimeModelV4ClientEvent clientEvent,
            Func<bool>? shouldSend = null,
            bool automaticAudio = false
        )
        {
            lock (sent)
            {
                sent.Add(clientEvent);
            }

            return Task.CompletedTask;
        }

        public Task Finish() => Task.CompletedTask;

        public void Fail(Exception error) { }

        public Task EmitServerEvent(RealtimeModelV4ServerEvent serverEvent) =>
            options.OnServerEvent(serverEvent);

        public void EmitClose(Exception? error = null) => options.OnClose(error);

        public void Dispose() { }
    }

    private sealed class StubHandler(List<RecordedRequest> requests) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            requests.Add(
                new RecordedRequest(
                    request.Method,
                    request.RequestUri!.AbsolutePath,
                    request.Content?.Headers.ContentType?.MediaType,
                    request.Content == null
                        ? string.Empty
                        : await request.Content.ReadAsStringAsync()
                )
            );
            return new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent(
                    "{\"token\":\"secret\",\"url\":\"wss://example.com/realtime\"}",
                    System.Text.Encoding.UTF8,
                    "application/json"
                ),
            };
        }
    }

    private sealed class SessionFixture
    {
        public List<RecordedRequest> Requests { get; } = [];

        public List<RealtimeModelV4ClientEvent> SentEvents { get; } = [];

        public List<FakeTransport> Transports { get; } = [];

        public Task Flush() => FakeRealtime.FlushEvents();

        public AbstractRealtimeSession CreateSession(
            SessionModel model,
            RealtimeSessionApi api,
            List<Exception> errors,
            RealtimeModelV4SessionConfig? sessionConfig = null,
            Func<RealtimeToolCallArgs, Task<JsonElement?>>? onToolCall = null
        ) =>
            new TestSession(
                new RealtimeSessionOptions(model, api)
                {
                    SessionConfig = sessionConfig,
                    OnToolCall = onToolCall,
                    OnError = errors.Add,
                    HttpClient = new HttpClient(new StubHandler(Requests))
                    {
                        BaseAddress = new Uri("https://app.example/"),
                    },
                    TransportFactory = options =>
                    {
                        var transport = new FakeTransport(options, SentEvents);
                        Transports.Add(transport);
                        return transport;
                    },
                }
            );
    }
}
