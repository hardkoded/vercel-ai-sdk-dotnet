// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.ProviderUtils;
using static Vercel.AI.Tests.Upstream.ConnectRealtime.ConnectRealtimeFixtures;
using Connect = Vercel.AI.ConnectRealtime;

namespace Vercel.AI.Tests.Upstream.ConnectRealtime;

/// <summary>Port of <c>connect-realtime.test.ts</c> &gt; <c>connectRealtime</c>.</summary>
public sealed class ConnectRealtimeTests
{
    private const string Prefix =
        "packages/ai/src/realtime/connect-realtime.test.ts::connectRealtime::";
    private const string DefaultsCommit = "24f345bbb4c8a18ae24d971d7668ce670f64ac74";
    private const string Commit = "56dde4b9f9513d7854c79b74469c4eae514506f7";

    public static TheoryData<string?, string> StartupEvents =>
        new()
        {
            { null, "session-update" },
            { "session-update", "session-update" },
            { "session-start", "session-start" },
        };

    [Fact]
    [UpstreamTest(
        Prefix + "connects with the model server config and the intent",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Connects_with_the_model_server_config_and_the_intent()
    {
        var model = new TestRealtimeModel();
        var (_, socket) = await OpenAsync(model, intent: RealtimeModelV4SessionIntent.Conversation);

        Assert.Equal(
            [RealtimeModelV4SessionIntent.Conversation],
            model.Intents.Select(intent => intent!.Value)
        );
        Assert.Equal("wss://example.com/live", socket.Url.ToString());
        Assert.Equal(["proto"], socket.Protocols);
        Assert.Equal(new Dictionary<string, string> { ["x-api-key"] = "secret" }, socket.Headers);
    }

    [Theory]
    [MemberData(nameof(StartupEvents))]
    [UpstreamTest(
        Prefix + "sends the session config as the %s startup event",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_the_session_config_as_the_startup_event(
        string? startup,
        string expected
    )
    {
        var model = new TestRealtimeModel
        {
            Capabilities = Capabilities("continuous", startup, connections: ["server-websocket"]),
        };
        var (_, socket) = await OpenAsync(
            model,
            new RealtimeModelV4SessionConfig { Instructions = "Be brief." }
        );

        Assert.Equal(
            [
                "{\"wire\":\""
                    + expected
                    + "\",\"event\":{\"type\":\""
                    + expected
                    + "\",\"config\":{\"instructions\":\"Be brief.\"}}}",
            ],
            socket.Sent
        );
    }

    [Theory]
    [InlineData("session-update")]
    [InlineData("session-start")]
    [UpstreamTest(
        Prefix + "starts with an empty config for %s when sessionConfig is omitted",
        Coverage = UpstreamCoverage.Covered,
        Commit = DefaultsCommit
    )]
    public async Task Starts_with_an_empty_config_when_sessionConfig_is_omitted(string startup)
    {
        var model = new TestRealtimeModel { Capabilities = Capabilities("continuous", startup) };
        var (_, socket) = await OpenAsync(model);

        Assert.Equal(
            [
                "{\"wire\":\""
                    + startup
                    + "\",\"event\":{\"type\":\""
                    + startup
                    + "\",\"config\":{}}}",
            ],
            socket.Sent
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "lets the caller start the session manually with sessionConfig: false",
        Coverage = UpstreamCoverage.Covered,
        Commit = DefaultsCommit,
        Note = "sessionConfig: false is SendStartupEvent = false."
    )]
    public async Task Lets_the_caller_start_the_session_manually_with_sessionConfig_false()
    {
        var (connection, socket) = await OpenAsync(sendStartupEvent: false);
        Assert.Empty(socket.Sent);

        await connection.SendAsync(
            new RealtimeModelV4ClientEvent("session-update")
            {
                Config = new RealtimeModelV4SessionConfig { Instructions = "Be brief." },
            }
        );

        Assert.Equal(
            [
                """{"wire":"session-update","event":{"type":"session-update","config":{"instructions":"Be brief."}}}""",
            ],
            socket.Sent
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends events in call order and skips events serialized to null",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_events_in_call_order_and_skips_events_serialized_to_null()
    {
        var model = new TestRealtimeModel
        {
            SerializeHandler = async clientEvent =>
            {
                switch (clientEvent.Type)
                {
                    case "input-audio-append":
                        await Task.Delay(10);
                        return new JsonObject { ["audio"] = clientEvent.Audio };
                    case "response-create":
                        return null;
                    case "input-audio-commit":
                        return JsonValue.Create("finalize");
                    case "input-audio-clear":
                        return JsonValue.Create(new byte[] { 1, 2 });
                    default:
                        return new JsonObject { ["type"] = clientEvent.Type };
                }
            },
        };
        var (connection, socket) = await OpenAsync(model, sendStartupEvent: false);

        await Task.WhenAll(
            connection.SendAsync(
                new RealtimeModelV4ClientEvent("input-audio-append") { Audio = "AA==" }
            ),
            connection.SendAsync(new RealtimeModelV4ClientEvent("response-create")),
            connection.SendAsync(new RealtimeModelV4ClientEvent("input-audio-commit")),
            connection.SendAsync(new RealtimeModelV4ClientEvent("input-audio-clear"))
        );

        var sent = socket.Sent;
        Assert.Equal(3, sent.Count);
        Assert.Equal("""{"audio":"AA=="}""", sent[0]);
        Assert.Equal("finalize", sent[1]);
        Assert.Equal(new byte[] { 1, 2 }, Assert.IsType<byte[]>(sent[2]));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects sends that fail to serialize without blocking later sends",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_sends_that_fail_to_serialize_without_blocking_later_sends()
    {
        var model = new TestRealtimeModel
        {
            SerializeHandler = clientEvent =>
                clientEvent.Type == "session-start"
                    ? throw new InvalidOperationException("unsupported")
                    : Task.FromResult<JsonNode?>(new JsonObject { ["type"] = clientEvent.Type }),
        };
        var (connection, socket) = await OpenAsync(model, sendStartupEvent: false);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            connection.SendAsync(
                new RealtimeModelV4ClientEvent("session-start")
                {
                    Config = new RealtimeModelV4SessionConfig(),
                }
            )
        );
        Assert.Contains("unsupported", error.Message);
        await connection.SendAsync(new RealtimeModelV4ClientEvent("response-create"));
        Assert.Equal(["""{"type":"response-create"}"""], socket.Sent);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "yields parsed events from a per-connection parser and ends on a normal close",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Yields_parsed_events_from_a_per_connection_parser_and_ends_on_a_normal_close()
    {
        var parsers = new List<int>();
        var model = new TestRealtimeModel
        {
            CreateParserHandler = () =>
            {
                parsers.Add(parsers.Count + 1);
                var id = parsers.Count;
                return raw =>
                    [
                        TestRealtimeModel.Custom($"parser-{id}", raw),
                        TestRealtimeModel.Custom($"parser-{id}-second", raw),
                    ];
            },
        };
        var (connection, socket) = await OpenAsync(model);

        socket.Message(Json("""{"n":1}"""));
        socket.Message(Json("""{"n":2}"""));
        await Wait.FlushAsync();
        socket.ServerClose(1000);

        var events = await CollectAsync(connection.Events);
        Assert.Equal(
            [
                ("parser-1", """{"n":1}"""),
                ("parser-1-second", """{"n":1}"""),
                ("parser-1", """{"n":2}"""),
                ("parser-1-second", """{"n":2}"""),
            ],
            events.Select(e => (e.RawType!, RawText(e)))
        );
        Assert.Single(parsers);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "calls parseServerEvent on the model when it has no per-connection parser",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Calls_parseServerEvent_on_the_model_when_it_has_no_per_connection_parser()
    {
        var model = new TestRealtimeModel();
        model.ParseHandler = raw => [TestRealtimeModel.Custom(model.ModelId, raw)];
        var (connection, socket) = await OpenAsync(model);

        socket.Message(Json("""{"n":1}"""));
        await Wait.FlushAsync();
        socket.ServerClose(1000);

        var events = await CollectAsync(connection.Events);
        var single = Assert.Single(events);
        Assert.Equal("custom", single.Type);
        Assert.Equal("test-model", single.RawType);
        Assert.Equal("""{"n":1}""", RawText(single));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "delivers events to a consumer that is already waiting",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Delivers_events_to_a_consumer_that_is_already_waiting()
    {
        var (connection, socket) = await OpenAsync();
        var iterator = Iterator(connection);
        var next = iterator.NextAsync();

        socket.Message(Json("""{"n":1}"""));

        var result = await next;
        Assert.Equal("parsed", result!.RawType);
        Assert.Equal("""{"n":1}""", RawText(result));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "throws from the events after an abnormal close",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Throws_from_the_events_after_an_abnormal_close()
    {
        var (connection, socket) = await OpenAsync();
        socket.Message(Json("""{"n":1}"""));
        await Wait.FlushAsync();
        socket.ServerClose(1008, "policy violation");

        var events = new List<RealtimeModelV4ServerEvent>();
        var error = await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await foreach (var serverEvent in connection.Events)
            {
                events.Add(serverEvent);
            }
        });
        Assert.Contains(
            "Realtime WebSocket closed with code 1008: policy violation",
            error.Message
        );
        Assert.Single(events);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "throws from the events and closes the socket on invalid JSON",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Throws_from_the_events_and_closes_the_socket_on_invalid_JSON()
    {
        var (connection, socket) = await OpenAsync();
        socket.OnMessage?.Invoke("not json");
        await Wait.FlushAsync();

        var error = await Assert.ThrowsAsync<AiSdkException>(() => CollectAsync(connection.Events));
        Assert.Contains("Invalid JSON in realtime server message", error.Message);
        await Wait.FlushAsync();
        Assert.Equal<int?>([1000], socket.Closes);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "answers provider health checks",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Answers_provider_health_checks()
    {
        var model = new TestRealtimeModel
        {
            HealthCheckHandler = raw =>
                raw.TryGetProperty("type", out var type) && type.GetString() == "ping"
                    ? new JsonObject { ["type"] = "pong" }
                    : null,
        };
        var (_, socket) = await OpenAsync(model, sendStartupEvent: false);

        socket.Message(Json("""{"type":"ping"}"""));
        socket.Message(Json("""{"type":"other"}"""));
        await Wait.FlushAsync();

        Assert.Equal(["""{"type":"pong"}"""], socket.Sent);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "closes the connection when the consumer stops iterating early",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Closes_the_connection_when_the_consumer_stops_iterating_early()
    {
        var (connection, socket) = await OpenAsync();
        socket.Message(Json("""{"n":1}"""));
        socket.Message(Json("""{"n":2}"""));
        await Wait.FlushAsync();

        await foreach (var serverEvent in connection.Events)
        {
            Assert.Equal("""{"n":1}""", RawText(serverEvent));
            break;
        }

        Assert.Equal<int?>([1000], socket.Closes);
        await connection.CloseAsync();
    }

    [Fact]
    [UpstreamTest(
        Prefix + "serves overlapping reads in order and settles pending reads on return",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Serves_overlapping_reads_in_order_and_settles_pending_reads_on_return()
    {
        var (connection, socket) = await OpenAsync();
        var iterator = Iterator(connection);
        var reads = new[] { iterator.NextAsync(), iterator.NextAsync(), iterator.NextAsync() };
        socket.Message(Json("""{"n":1}"""));
        socket.Message(Json("""{"n":2}"""));
        await Wait.FlushAsync();
        await iterator.DisposeAsync();

        var results = await Task.WhenAll(reads);
        Assert.Equal("""{"n":1}""", RawText(results[0]!));
        Assert.Equal("""{"n":2}""", RawText(results[1]!));
        Assert.Null(results[2]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects every pending read on failure",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Rejects_every_pending_read_on_failure()
    {
        var (connection, socket) = await OpenAsync();
        var iterator = Iterator(connection);
        var reads = new[] { iterator.NextAsync(), iterator.NextAsync() };
        socket.ServerClose(1011);

        foreach (var read in reads)
        {
            var error = await Assert.ThrowsAsync<InvalidOperationException>(() => read);
            Assert.Contains("1011", error.Message);
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "allows iterating the events only once",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Allows_iterating_the_events_only_once()
    {
        var (connection, _) = await OpenAsync();
        connection.Events.GetAsyncEnumerator();

        var error = Assert.Throws<InvalidOperationException>(() =>
            connection.Events.GetAsyncEnumerator()
        );
        Assert.Contains("only be iterated once", error.Message);
    }

    private static JsonNode Json(string text) => ConnectRealtimeFixtures.Json(text);
}
