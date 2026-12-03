// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.RealtimeFixtures;
using Transport = Vercel.AI.BrowserRealtimeTransport;

namespace Vercel.AI.Tests.Upstream.BrowserRealtimeTransport;

/// <summary>Port of <c>browser-realtime-transport.test.ts</c> &gt; <c>BrowserRealtimeTransport</c>.</summary>
public sealed class BrowserRealtimeTransportTests
{
    private const string Prefix =
        "packages/ai/src/realtime/browser-realtime-transport.test.ts::BrowserRealtimeTransport::";

    private const int MaxFrame = EncodeRealtimeFrame.MaxFrameBytes;
    private const int MaxBuffered = EncodeRealtimeFrame.MaxBufferedBytes;

    private readonly List<MockWebSocket> _instances = [];

    public static TheoryData<string> InvalidUrls =>
        new()
        {
            "",
            "/relative",
            "https://host.test",
            "wss://",
            "wss://[invalid",
            "wss://host.test/#fragment",
            "wss://host.test/#",
        };

    public static TheoryData<string, JsonNode, long, bool> WireBytes =>
        new()
        {
            { "exact UTF-8 frame", JsonValue.Create(new string('é', MaxFrame / 2))!, 0, true },
            {
                "multibyte overflow",
                JsonValue.Create(new string('é', MaxFrame / 2) + "a")!,
                0,
                false
            },
            { "exact backlog", JsonValue.Create("é")!, MaxBuffered - 2, true },
            { "crossing backlog", JsonValue.Create("é")!, MaxBuffered - 1, false },
            {
                "oversized binary on empty backlog",
                JsonValue.Create<byte[]>(new byte[MaxFrame + 1])!,
                0,
                false
            },
            {
                "sliced binary",
                JsonValue.Create(new ArraySegment<byte>(new byte[MaxFrame + 1], 20, 4))!,
                MaxBuffered - 4,
                true
            },
            {
                "sliced DataView",
                JsonValue.Create(new ArraySegment<byte>(new byte[MaxFrame + 1], 10, 3))!,
                MaxBuffered - 2,
                false
            },
            {
                "exact Blob",
                JsonValue.Create<RealtimeBlob>(new RealtimeBlob(new byte[MaxFrame]))!,
                0,
                true
            },
            {
                "oversized Blob",
                JsonValue.Create<RealtimeBlob>(new RealtimeBlob(new byte[MaxFrame + 1]))!,
                0,
                false
            },
        };

    /// <summary>The <c>model</c> of the test: a legacy model that passes the URL and the events through.</summary>
    private static FakeRealtimeModel PlainModel() =>
        new()
        {
            Capabilities = null,
            GetWebSocketConfigHandler = (_, url) => new RealtimeModelV4WebSocketConfig(url),
        };

    private static FakeRealtimeModel LiveModel(
        Func<string, string, RealtimeModelV4WebSocketConfig?>? config = null
    ) => new() { GetWebSocketConfigHandler = config ?? ((_, _) => null) };

    private readonly ManualClock _clock = new();

    private BrowserRealtimeTransportOptions Options(
        IClientRealtimeModel model,
        Func<RealtimeModelV4ServerEvent, Task>? onServerEvent = null,
        Action<Exception>? onError = null,
        Action<Exception?>? onClose = null,
        Action<Exception, Task?>? onFatalError = null,
        Action? onClosing = null
    ) =>
        new(
            model,
            onServerEvent ?? (_ => Task.CompletedTask),
            onError ?? (_ => { }),
            onClose ?? (_ => { })
        )
        {
            OnFatalError = onFatalError,
            OnClosing = onClosing,
            ScheduleTimeout = _clock.Schedule,
            CreateWebSocket = (url, protocols) =>
            {
                var socket = new MockWebSocket(url, protocols);
                lock (_instances)
                {
                    _instances.Add(socket);
                }

                return socket;
            },
        };

    private Transport NewTransport(
        IClientRealtimeModel model,
        Func<RealtimeModelV4ServerEvent, Task>? onServerEvent = null,
        Action<Exception>? onError = null,
        Action<Exception?>? onClose = null,
        Action<Exception, Task?>? onFatalError = null,
        Action? onClosing = null
    ) => new(Options(model, onServerEvent, onError, onClose, onFatalError, onClosing));

    private static BrowserRealtimeConnectOptions Secret(
        string url,
        string token = "token",
        Func<Task?>? onOpen = null
    ) =>
        new()
        {
            Mode = "client-secret",
            Token = token,
            Url = url,
            OnOpen = onOpen ?? (() => Task.CompletedTask),
        };

    private static BrowserRealtimeConnectOptions Relay(
        string url,
        Func<Task?>? onOpen = null,
        IReadOnlyList<string>? protocols = null
    ) =>
        new()
        {
            Mode = "relay",
            Url = url,
            Protocols = protocols,
            OnOpen = onOpen ?? (() => Task.CompletedTask),
        };

    private static RealtimeModelV4ClientEvent ResponseCreate() => new("response-create");

    private static Task Flush() => Task.Delay(200);

    [Theory]
    [MemberData(nameof(InvalidUrls))]
    [UpstreamTest(
        Prefix + "validates the final provider URL %s before allocating a socket",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Validates_the_final_provider_URL_before_allocating_a_socket(string url)
    {
        using var transport = NewTransport(
            LiveModel((_, _) => new RealtimeModelV4WebSocketConfig(url))
        );

        var error = Assert.Throws<InvalidOperationException>(() =>
            transport.Connect(Secret("wss://valid.test"))
        );

        Assert.Contains("Invalid realtime WebSocket URL", error.Message);
        Assert.Empty(_instances);
    }

    [Theory]
    [InlineData("ws://remote.test/path?key=ephemeral")]
    [InlineData("wss://remote.test/path?access_token=ephemeral")]
    [UpstreamTest(
        Prefix + "preserves native authentication queries and recognized URL syntax: %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Preserves_native_authentication_queries_and_recognized_URL_syntax(string url)
    {
        using var transport = NewTransport(PlainModel());

        transport.Connect(Secret(url));

        Assert.Equal(url, _instances[0].Url);
    }

    [Theory]
    [MemberData(nameof(WireBytes))]
    [UpstreamTest(
        Prefix + "enforces actual wire bytes for $name",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Enforces_actual_wire_bytes(
        string name,
        JsonNode data,
        long buffered,
        bool accepted
    )
    {
        Assert.NotNull(name);
        var errors = new List<Exception>();
        var fatal = new List<Exception>();
        var model = LiveModel();
        model.SerializeClientEventHandler = _ => Task.FromResult<JsonNode?>(data);
        using var transport = NewTransport(model, onError: errors.Add, onFatalError: (error, _) =>
            fatal.Add(error)
        );
        transport.Connect(Relay("wss://relay.test"));
        var ws = _instances[0];
        ws.Open();
        await FakeRealtime.FlushEvents();
        ws.BufferedAmount = buffered;

        var sent = transport.SendEvent(ResponseCreate());

        if (accepted)
        {
            await sent;
            var frame = Assert.Single(ws.Sent);
            AssertSameWireData(data, frame);
            Assert.Empty(errors);
        }
        else
        {
            var error = await Assert.ThrowsAsync<InvalidOperationException>(() => sent);
            Assert.Contains("limit", error.Message);
            Assert.Empty(ws.Sent);

            // The channel reports the rejection on its own continuation, after the operation task fails.
            await FakeRealtime.FlushEvents();
            Assert.Single(errors);
        }

        Assert.True(transport.IsOpen);
        Assert.Empty(fatal);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "stringifies once and handles ignored oversized operation promises without poisoning the queue",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Stringifies_once_and_handles_ignored_oversized_operation_promises_without_poisoning_the_queue()
    {
        var toJsonCalls = 0;
        var serializeCalls = 0;
        var model = LiveModel();
        model.SerializeClientEventHandler = _ =>
        {
            switch (Interlocked.Increment(ref serializeCalls))
            {
                case 1:
                    return Task.FromResult<JsonNode?>(
                        JsonValue.Create(
                            new ToJsonProbe(() =>
                            {
                                Interlocked.Increment(ref toJsonCalls);
                                return new JsonObject { ["text"] = new string('é', MaxFrame) };
                            })
                        )
                    );
                case 2:
                    return Task.FromResult<JsonNode?>(new JsonObject { ["ok"] = true });
                default:
                    return Task.FromResult<JsonNode?>(null);
            }
        };
        var errors = new List<Exception>();
        using var transport = NewTransport(model, onError: errors.Add);
        transport.Connect(Relay("wss://relay.test"));
        var ws = _instances[0];
        ws.Open();
        await FakeRealtime.FlushEvents();

        _ = transport.SendEvent(ResponseCreate());
        await transport.SendEvent(ResponseCreate());

        Assert.Equal(1, toJsonCalls);
        Assert.Single(errors);
        Assert.Equal("{\"ok\":true}", Assert.Single(ws.Sent).Text);
        ws.BufferedAmount = MaxBuffered + 1;
        await transport.SendEvent(ResponseCreate());
        Assert.Single(ws.Sent);
        Assert.Single(errors);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "fences JSON toJSON reentry before sending bytes to either connection",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Fences_JSON_toJSON_reentry_before_sending_bytes_to_either_connection()
    {
        var errors = new List<Exception>();
        Transport transport = null!;
        var model = LiveModel();
        model.SerializeClientEventHandler = _ =>
            Task.FromResult<JsonNode?>(
                JsonValue.Create(
                    new ToJsonProbe(() =>
                    {
                        transport.Connect(Relay("wss://new.test"));
                        _instances[1].Open();
                        return new JsonObject { ["old"] = true };
                    })
                )
            );
        transport = NewTransport(model, onError: errors.Add);
        using var _ = transport;
        transport.Connect(Relay("wss://old.test"));
        _instances[0].Open();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            transport.SendEvent(ResponseCreate())
        );

        Assert.Contains("closed", error.Message);
        Assert.Equal(2, _instances.Count);
        Assert.All(_instances, ws => Assert.Empty(ws.Sent));
        Assert.True(transport.IsOpen);
        Assert.Empty(errors);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not overwrite the replacement codec when parser construction reconnects",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_overwrite_the_replacement_codec_when_parser_construction_reconnects()
    {
        Transport transport = null!;
        var createParserCalls = 0;
        var model = LiveModel();
        var parse = model.ParseServerEventHandler;
        model.CreateServerEventParserHandler = () =>
        {
            if (Interlocked.Increment(ref createParserCalls) == 1)
            {
                transport.Connect(Relay("wss://new.test"));
            }

            return parse;
        };
        var events = new List<RealtimeModelV4ServerEvent>();
        transport = NewTransport(model, onServerEvent: e =>
        {
            lock (events)
            {
                events.Add(e);
            }

            return Task.CompletedTask;
        });
        using var _ = transport;

        transport.Connect(Relay("wss://old.test"));

        Assert.Equal(2, _instances.Count);
        Assert.Equal(1, _instances[0].CloseCount);
        var replacement = _instances[1];
        replacement.Open();
        await transport.SendEvent(ResponseCreate());
        replacement.Receive("{\"type\":\"session-created\",\"sessionId\":\"new\",\"raw\":{}}");
        await FakeRealtime.FlushEvents();
        Assert.Single(events);
        Assert.Equal("{\"type\":\"response-create\"}", Assert.Single(replacement.Sent).Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "marks writes closed before onClosing and drains the accepted prefix exactly once",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Marks_writes_closed_before_onClosing_and_drains_the_accepted_prefix_exactly_once()
    {
        var delayed = FakeRealtime.Deferred<string>();
        var blob = new DelayedBlob(delayed.Task);
        var order = new List<string>();
        var closingCalls = 0;
        var openDuringClosing = true;
        string? sendErrorDuringClosing = null;
        Transport transport = null!;
        transport = NewTransport(
            PlainModel(),
            onClosing: () =>
            {
                Interlocked.Increment(ref closingCalls);
                lock (order)
                {
                    order.Add("closing");
                }

                openDuringClosing = transport.IsOpen;
                try
                {
                    transport.SendEvent(ResponseCreate());
                }
                catch (InvalidOperationException error)
                {
                    sendErrorDuringClosing = error.Message;
                }
            },
            onServerEvent: _ =>
            {
                lock (order)
                {
                    order.Add("event");
                }

                return Task.CompletedTask;
            },
            onClose: _ =>
            {
                lock (order)
                {
                    order.Add("close");
                }
            }
        );
        using var _ = transport;
        transport.Connect(Relay("wss://relay.test"));
        var ws = _instances[0];
        ws.Open();
        ws.Receive(blob);
        ws.CloseFromServer();
        ws.CloseFromServer();
        Assert.Equal(["closing"], order);

        delayed.SetResult("{\"type\":\"session-created\"}");
        await FakeRealtime.FlushEvents();

        Assert.Equal(["closing", "event", "close"], order);
        Assert.Equal(1, closingCalls);
        Assert.False(openDuringClosing);
        Assert.Contains("closed", sendErrorDuringClosing);
    }

    [Theory]
    [InlineData("remote")]
    [InlineData("fatal")]
    [UpstreamTest(
        Prefix + "does not let %s onClosing reconnect be torn down by the old drain",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_let_onClosing_reconnect_be_torn_down_by_the_old_drain(string kind)
    {
        var closeCalls = 0;
        var fatalCalls = 0;
        var closingCalls = 0;
        Transport transport = null!;
        transport = NewTransport(
            PlainModel(),
            onClosing: () =>
            {
                Interlocked.Increment(ref closingCalls);
                transport.Connect(Relay("wss://new.test"));
                _instances[1].Open();
            },
            onFatalError: (_, _) => Interlocked.Increment(ref fatalCalls),
            onClose: _ => Interlocked.Increment(ref closeCalls)
        );
        using var _ = transport;
        transport.Connect(Relay("wss://old.test"));
        var old = _instances[0];
        old.Open();
        if (kind == "remote")
        {
            old.CloseFromServer();
        }
        else
        {
            old.Receive("{");
        }

        await FakeRealtime.FlushEvents();
        await _clock.AdvanceAsync(TimeSpan.FromSeconds(2));
        await FakeRealtime.FlushEvents();

        Assert.True(transport.IsOpen);
        Assert.Equal(0, _instances[1].CloseCount);
        Assert.Equal(0, closeCalls);
        Assert.Equal(0, fatalCalls);
        Assert.Equal(1, closingCalls);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [UpstreamTest(
        Prefix + "rejects invalid client-secret token %s instead of selecting relay",
        Note = "The undefined case is null here, and the number 123 cannot be expressed: Token is a string.",
        Coverage = UpstreamCoverage.Partial
    )]
    public void Rejects_invalid_client_secret_token_instead_of_selecting_relay(string? token)
    {
        using var transport = NewTransport(PlainModel());

        var error = Assert.Throws<InvalidOperationException>(() =>
            transport.Connect(
                new BrowserRealtimeConnectOptions
                {
                    Mode = "client-secret",
                    Token = token,
                    Url = "wss://example.com",
                    OnOpen = () => Task.CompletedTask,
                }
            )
        );

        Assert.Contains("nonempty token", error.Message);
        Assert.Empty(_instances);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "requires callers without a token to explicitly select relay mode",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Requires_callers_without_a_token_to_explicitly_select_relay_mode()
    {
        using var transport = NewTransport(PlainModel());

        var error = Assert.Throws<InvalidOperationException>(() =>
            transport.Connect(
                new BrowserRealtimeConnectOptions
                {
                    Url = "wss://example.com",
                    OnOpen = () => Task.CompletedTask,
                }
            )
        );
        Assert.Contains("nonempty token", error.Message);
        Assert.Empty(_instances);

        transport.Connect(Relay("wss://example.com", protocols: ["app"]));

        Assert.Equal(["app"], _instances[0].Protocols);
    }

    [Theory]
    [InlineData("dispose")]
    [InlineData("client-secret")]
    [InlineData("relay")]
    [UpstreamTest(
        Prefix
            + "does not allocate an old socket when provider configuration synchronously selects %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_allocate_an_old_socket_when_provider_configuration_synchronously_selects(
        string action
    )
    {
        var onOpenCalls = 0;
        var replacementOpenCalls = 0;
        var configCalls = 0;
        var events = new List<RealtimeModelV4ServerEvent>();
        var errors = new List<Exception>();
        var closes = 0;
        Transport transport = null!;
        var model = LiveModel(
            (token, url) =>
            {
                Interlocked.Increment(ref configCalls);
                if (token == "old-token")
                {
                    if (action == "dispose")
                    {
                        transport.Dispose();
                    }
                    else
                    {
                        Func<Task?> onOpen = () =>
                        {
                            Interlocked.Increment(ref replacementOpenCalls);
                            return transport.SendEvent(
                                new RealtimeModelV4ClientEvent("session-update")
                                {
                                    Config = new RealtimeModelV4SessionConfig(),
                                }
                            );
                        };
                        transport.Connect(
                            action == "client-secret"
                                ? new BrowserRealtimeConnectOptions
                                {
                                    Mode = "client-secret",
                                    Token = "new-token",
                                    Url = "wss://replacement.test",
                                    OnOpen = onOpen,
                                }
                                : new BrowserRealtimeConnectOptions
                                {
                                    Mode = "relay",
                                    Protocols = ["app-protocol"],
                                    Url = "wss://replacement.test",
                                    OnOpen = onOpen,
                                }
                        );
                    }
                }

                return new RealtimeModelV4WebSocketConfig(
                    token == "old-token" ? "invalid-retired-url" : url,
                    [$"provider-{token}"]
                );
            }
        );
        model.SerializeClientEventHandler = e =>
            Task.FromResult<JsonNode?>(
                e.Type == "session-update"
                    ? new JsonObject { ["type"] = e.Type, ["config"] = new JsonObject() }
                    : new JsonObject { ["type"] = e.Type }
            );
        transport = NewTransport(
            model,
            onServerEvent: e =>
            {
                lock (events)
                {
                    events.Add(e);
                }

                return Task.CompletedTask;
            },
            onError: errors.Add,
            onClose: _ => Interlocked.Increment(ref closes)
        );

        transport.Connect(Secret("wss://retired.test", "old-token", () =>
            {
                Interlocked.Increment(ref onOpenCalls);
                return Task.CompletedTask;
            }));

        Assert.Equal(0, onOpenCalls);
        Assert.Equal(action == "client-secret" ? 2 : 1, configCalls);
        Assert.Equal(action == "dispose" ? 0 : 1, _instances.Count);
        if (action == "dispose")
        {
            Assert.False(transport.IsOpen);
        }
        else
        {
            var socket = _instances[0];
            Assert.Equal("wss://replacement.test", socket.Url);
            Assert.Equal(
                [action == "client-secret" ? "provider-new-token" : "app-protocol"],
                socket.Protocols
            );
            socket.Open();
            await FakeRealtime.FlushEvents();
            Assert.True(transport.IsOpen);
            Assert.Equal(1, replacementOpenCalls);
            Assert.Equal(
                "{\"type\":\"session-update\",\"config\":{}}",
                Assert.Single(socket.Sent).Text
            );
            socket.Receive(
                "{\"type\":\"session-created\",\"sessionId\":\"replacement\",\"raw\":{}}"
            );
            await FakeRealtime.FlushEvents();
            var received = Assert.Single(events);
            Assert.Equal("session-created", received.Type);
            Assert.Equal("replacement", received.SessionId);
            Assert.Equal(0, socket.CloseCount);
            transport.Dispose();
            Assert.Equal(1, socket.CloseCount);
        }

        Assert.Empty(errors);
        Assert.Equal(0, closes);
        Assert.Equal(0, onOpenCalls);
    }

    [Theory]
    [InlineData("reject")]
    [InlineData("timeout")]
    [UpstreamTest(
        Prefix + "settles a %s drain once despite throwing error and close callbacks",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Settles_a_drain_once_despite_throwing_error_and_close_callbacks(
        string outcome
    )
    {
        var pending = FakeRealtime.Deferred<bool>();
        var messages = new List<string>();
        var closes = 0;
        using var transport = new SpyTransport(
            Options(
                PlainModel(),
                onError: error =>
                {
                    lock (messages)
                    {
                        messages.Add(error.Message);
                    }

                    throw new InvalidOperationException("error callback failed");
                },
                onClose: _ =>
                {
                    Interlocked.Increment(ref closes);
                    throw new InvalidOperationException("close callback failed");
                }
            ),
            outcome == "reject"
                ? Task.FromException(new InvalidOperationException("drain failed"))
                : pending.Task
        );
        transport.Connect(Secret("wss://example.com"));
        var socket = _instances[0];
        socket.Open();

        socket.Receive("{");
        await FakeRealtime.FlushEvents();
        await _clock.AdvanceAsync(TimeSpan.FromMilliseconds(1_100));
        Assert.Equal(1, closes);
        pending.SetResult(true);
        await FakeRealtime.FlushEvents();
        await _clock.AdvanceAsync(TimeSpan.FromMilliseconds(1_100));
        await FakeRealtime.FlushEvents();

        Assert.Equal(1, socket.CloseCount);
        Assert.Equal(1, closes);
        Assert.Equal(
            ["Invalid JSON in realtime server message", "close callback failed"],
            messages
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "closes a socket that is still connecting on disconnect",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Closes_a_socket_that_is_still_connecting_on_disconnect()
    {
        using var transport = NewTransport(PlainModel());
        var onOpenCalls = 0;
        transport.Connect(Secret("wss://example.com", onOpen: () =>
            {
                onOpenCalls++;
                return Task.CompletedTask;
            }));
        var ws = _instances[0];
        Assert.Equal(RealtimeWebSocketReadyState.Connecting, ws.ReadyState);

        // Disconnect before the socket finishes connecting.
        transport.Disconnect();
        Assert.Equal(1, ws.CloseCount);

        // A late open for the now-disconnected socket must not fire onOpen
        // (which would send session-update against a disconnected session).
        ws.Open();
        Assert.Equal(0, onOpenCalls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "fires onOpen when the socket opens normally",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Fires_onOpen_when_the_socket_opens_normally()
    {
        using var transport = NewTransport(PlainModel());
        var onOpenCalls = 0;
        transport.Connect(Secret("wss://example.com", onOpen: () =>
            {
                onOpenCalls++;
                return Task.CompletedTask;
            }));

        _instances[0].Open();

        Assert.Equal(1, onOpenCalls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "closes an existing socket and reports closure only from the active socket",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Closes_an_existing_socket_and_reports_closure_only_from_the_active_socket()
    {
        var closed = new List<Exception?>();
        using var transport = NewTransport(PlainModel(), onClose: error =>
        {
            lock (closed)
            {
                closed.Add(error);
            }
        });
        transport.Connect(Secret("wss://example.com/one", "token-1"));
        var firstSocket = _instances[0];
        transport.Connect(Secret("wss://example.com/two", "token-2"));
        var secondSocket = _instances[1];
        Assert.Equal(1, firstSocket.CloseCount);

        firstSocket.CloseFromServer(1000, "", true);
        Assert.Empty(closed);

        secondSocket.CloseFromServer(1007, "Request contains an invalid argument", true);
        await Flush();

        var error = Assert.Single(closed);
        Assert.Equal(
            "Realtime WebSocket closed unexpectedly (code 1007: Request contains an invalid argument)",
            error?.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves an abnormal server close as an error",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_an_abnormal_server_close_as_an_error()
    {
        var closed = new List<Exception?>();
        using var transport = NewTransport(PlainModel(), onClose: error =>
        {
            lock (closed)
            {
                closed.Add(error);
            }
        });
        transport.Connect(Secret("wss://example.com"));
        var socket = _instances[0];
        socket.Open();

        socket.CloseFromServer(1011, "upstream unavailable", true);
        await Flush();

        var error = Assert.Single(closed);
        Assert.Equal(
            "Realtime WebSocket closed unexpectedly (code 1011: upstream unavailable)",
            error?.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reports an unclean close before the close drain completes",
        Note = "The close drain is a real task, so the test checks at the time of the error report that onClose has not run.",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reports_an_unclean_close_before_the_close_drain_completes()
    {
        var closed = new List<Exception?>();
        var errors = new List<Exception>();
        var fatal = new List<Exception>();
        var closedWhenErrorReported = -1;
        using var transport = NewTransport(
            PlainModel(),
            onError: error =>
            {
                closedWhenErrorReported = closed.Count;
                errors.Add(error);
            },
            onFatalError: (error, _) => fatal.Add(error),
            onClose: error =>
            {
                lock (closed)
                {
                    closed.Add(error);
                }
            }
        );
        transport.Connect(Secret("wss://example.com"));
        var socket = _instances[0];
        socket.Open();
        socket.RaiseError();

        Assert.Equal(0, socket.CloseCount);
        Assert.Empty(fatal);

        socket.CloseFromServer(1006, "", false);

        var error = Assert.Single(errors);
        Assert.Equal("Realtime WebSocket closed unexpectedly (code 1006)", error.Message);
        Assert.Empty(fatal);
        Assert.Equal(0, closedWhenErrorReported);
        await Flush();
        var closeError = Assert.Single(closed);
        Assert.Equal("Realtime WebSocket closed unexpectedly (code 1006)", closeError?.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves send order when serialization is async",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Preserves_send_order_when_serialization_is_async()
    {
        var first = FakeRealtime.Deferred<JsonNode?>();
        var model = PlainModel();
        model.SerializeClientEventHandler = e =>
            e.Type == "first"
                ? first.Task
                : Task.FromResult<JsonNode?>(new JsonObject { ["type"] = e.Type });
        using var transport = NewTransport(model);
        transport.Connect(Secret("wss://example.com"));
        var ws = _instances[0];
        ws.Open();

        _ = transport.SendEvent(new RealtimeModelV4ClientEvent("first"));
        _ = transport.SendEvent(new RealtimeModelV4ClientEvent("second"));
        await Flush();
        Assert.Empty(ws.Sent);

        first.SetResult(new JsonObject { ["type"] = "first" });
        await Flush();

        Assert.Equal(
            ["{\"type\":\"first\"}", "{\"type\":\"second\"}"],
            ws.Sent.Select(frame => frame.Text)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends serialized strings and binary data without JSON encoding",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_serialized_strings_and_binary_data_without_JSON_encoding()
    {
        var bytes = new byte[] { 1, 2, 3 };
        var model = PlainModel();
        model.SerializeClientEventHandler = e =>
            Task.FromResult<JsonNode?>(
                e.Type == "binary" ? JsonValue.Create<byte[]>(bytes) : JsonValue.Create("finalize")
            );
        using var transport = NewTransport(model);
        transport.Connect(Secret("wss://example.com"));
        var ws = _instances[0];
        ws.Open();

        _ = transport.SendEvent(new RealtimeModelV4ClientEvent("text"));
        _ = transport.SendEvent(new RealtimeModelV4ClientEvent("binary"));
        await Flush();

        Assert.Equal("finalize", ws.Sent[0].Text);
        Assert.Same(bytes, ws.Sent[1].Bytes!.Value.Array);
        Assert.Equal(3, ws.Sent[1].ByteLength);
    }

    private static void AssertSameWireData(JsonNode data, EncodedRealtimeFrame frame)
    {
        var value = Assert.IsAssignableFrom<JsonValue>(data);
        if (value.TryGetValue<string>(out var text))
        {
            Assert.Equal(text, frame.Text);
        }
        else if (value.TryGetValue<byte[]>(out var array))
        {
            Assert.Same(array, frame.Bytes!.Value.Array);
        }
        else if (value.TryGetValue<ArraySegment<byte>>(out var segment))
        {
            Assert.Equal(segment, frame.Bytes!.Value);
        }
        else
        {
            Assert.Same(value.GetValue<RealtimeBlob>(), frame.Blob);
        }
    }

    /// <summary>The <c>toJSON</c> hook of a JavaScript object: serializing the value calls it once.</summary>
    [JsonConverter(typeof(ToJsonProbeConverter))]
    private sealed class ToJsonProbe(Func<JsonNode?> toJson)
    {
        public JsonNode? ToJson() => toJson();
    }

    private sealed class ToJsonProbeConverter : JsonConverter<ToJsonProbe>
    {
        public override ToJsonProbe Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        ) => throw new NotSupportedException();

        public override void Write(
            Utf8JsonWriter writer,
            ToJsonProbe value,
            JsonSerializerOptions options
        )
        {
            var node = value.ToJson();
            if (node == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                node.WriteTo(writer, options);
            }
        }
    }

    private sealed class DelayedBlob(Task<string> text) : RealtimeBlob
    {
        public override Task<string> TextAsync() => text;
    }

    /// <summary>Stands in for <c>vi.spyOn(transport, 'finish')</c>.</summary>
    /// <summary>The fake timers of <c>vi.useFakeTimers</c>: a scheduled callback runs when the clock advances.</summary>
    private sealed class ManualClock
    {
        private readonly List<(TimeSpan Due, Action Callback)> _pending = [];
        private TimeSpan _now;

        public IDisposable Schedule(TimeSpan delay, Action callback)
        {
            var entry = (Due: _now + delay, Callback: callback);
            lock (_pending)
            {
                _pending.Add(entry);
            }

            return new Handle(() =>
            {
                lock (_pending)
                {
                    _pending.Remove(entry);
                }
            });
        }

        public Task AdvanceAsync(TimeSpan by)
        {
            List<(TimeSpan Due, Action Callback)> due;
            lock (_pending)
            {
                _now += by;
                due = _pending.Where(e => e.Due <= _now).ToList();
                _pending.RemoveAll(e => e.Due <= _now);
            }

            foreach (var entry in due)
            {
                entry.Callback();
            }

            return Task.CompletedTask;
        }

        private sealed class Handle(Action dispose) : IDisposable
        {
            public void Dispose() => dispose();
        }
    }

    private sealed class SpyTransport(BrowserRealtimeTransportOptions options, Task drain)
        : Transport(options)
    {
        public override Task Finish() => drain;
    }

    private sealed class MockWebSocket(string url, IReadOnlyList<string>? protocols)
        : IRealtimeWebSocket
    {
        private int _closeCount;

        public string Url { get; } = url;

        public IReadOnlyList<string>? Protocols { get; } = protocols;

        public RealtimeWebSocketReadyState ReadyState { get; private set; } =
            RealtimeWebSocketReadyState.Connecting;

        public long BufferedAmount { get; set; }

        public List<EncodedRealtimeFrame> Sent { get; } = [];

        public int CloseCount => Volatile.Read(ref _closeCount);

        public Action? OnOpen { get; set; }

        public Action<RealtimeWebSocketMessage>? OnMessage { get; set; }

        public Action? OnError { get; set; }

        public Action<RealtimeWebSocketCloseEvent>? OnClose { get; set; }

        public void Start() { }

        public void Send(EncodedRealtimeFrame frame)
        {
            lock (Sent)
            {
                Sent.Add(frame);
            }
        }

        public void Close()
        {
            Interlocked.Increment(ref _closeCount);
            ReadyState = RealtimeWebSocketReadyState.Closed;
        }

        public void Open()
        {
            ReadyState = RealtimeWebSocketReadyState.Open;
            OnOpen?.Invoke();
        }

        public void Receive(string text) => OnMessage?.Invoke(new RealtimeWebSocketMessage(text));

        public void Receive(RealtimeBlob blob) =>
            OnMessage?.Invoke(new RealtimeWebSocketMessage(blob));

        public void RaiseError() => OnError?.Invoke();

        public void CloseFromServer(int code = 1000, string reason = "", bool wasClean = true)
        {
            ReadyState = RealtimeWebSocketReadyState.Closed;
            OnClose?.Invoke(new RealtimeWebSocketCloseEvent(code, reason, wasClean));
        }
    }
}
