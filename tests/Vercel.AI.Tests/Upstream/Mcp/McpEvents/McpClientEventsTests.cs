// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Mcp;
using Client = Vercel.AI.Mcp.McpClient;
using Fixtures = Vercel.AI.Tests.Upstream.Mcp.McpEventsFixtures;
using Webhook = Vercel.AI.Mcp.McpEventWebhook;

namespace Vercel.AI.Tests.Upstream.Mcp.McpEvents;

/// <summary>Port of <c>mcp-events.test.ts</c> &gt; <c>MCP client events</c>.</summary>
public sealed class McpClientEventsTests
{
    private const string Prefix = "packages/mcp/src/tool/mcp-events.test.ts::MCP client events::";
    private const string Undefined = "<undefined>";

    private static SubscribeEventOptions SubscribeOptions(
        string url = "https://app.example/events?tenant=one"
    ) =>
        new()
        {
            Name = "comment.created",
            Arguments = new JsonObject { ["document_id"] = "doc_1" },
            Delivery = new SubscribeEventDelivery { Url = url },
        };

    private static async Task<(
        Client Client,
        EventTransport Transport,
        IMcpEventStore Store
    )> Setup(EventTransport? transport = null, IMcpEventStore? store = null)
    {
        transport ??= new EventTransport();
        store ??= new MemoryEventStore();
        var client = await Client.CreateAsync(
            transport,
            new McpClientOptions
            {
                Events = new McpEventsConfig
                {
                    Store = store,
                    ValidateArguments = (validation, _) =>
                    {
                        Assert.Equal(Fixtures.EventDefinition.Name, validation.Definition.Name);
                        // z.object({ document_id: z.string() }).strict()
                        if (
                            validation.Arguments.Count != 1
                            || validation.Arguments["document_id"] is not JsonValue value
                            || value.GetValueKind() != JsonValueKind.String
                        )
                        {
                            throw new InvalidOperationException("Invalid arguments");
                        }

                        return Task.CompletedTask;
                    },
                },
            }
        );
        return (client, transport, store);
    }

    private static string ExpiryIn(TimeSpan span) =>
        (DateTimeOffset.UtcNow + span).ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'");

    private static string KeyOf(string url) =>
        url.Split('?')[1]
            .Split('&')
            .Select(part => part.Split('='))
            .First(pair => pair[0] == "mcp_event_subscription")[1];

    [Theory]
    [InlineData(Undefined)]
    [InlineData(null)]
    [InlineData("cursor_from_server")]
    [UpstreamTest(
        Prefix
            + "normalizes subscribe and refresh response cursor %j without leaving pending state",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task NormalizesSubscribeAndRefreshResponseCursorWithoutLeavingPendingState(
        string? cursor
    )
    {
        var (client, transport, store) = await Setup();
        transport.SubscribeCursor = cursor;
        var result = await client.Events.SubscribeAsync(SubscribeOptions());
        var expected = cursor == Undefined ? null : cursor;
        Assert.Equal(expected, result.Cursor);
        var stored = (await store.GetByIdAsync(result.Id))!;
        Assert.Equal(expected, stored.Cursor);
        Assert.Equal(McpEventSubscriptionStatus.Active, stored.Status);

        await store.UpdateAsync(
            stored.Key,
            new McpEventSubscriptionPatch { Cursor = "cursor_from_delivery" }
        );
        var renewed = await client.Events.RefreshAsync(
            new McpEventSubscriptionOptions { Id = result.Id }
        );
        Assert.Equal("cursor_from_delivery", (string?)transport.Requests.Last().Params["cursor"]);
        Assert.Equal(expected, renewed.Cursor);
        var after = (await store.GetAsync(stored.Key))!;
        Assert.Equal(expected, after.Cursor);
        Assert.Equal(McpEventSubscriptionStatus.Active, after.Status);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends filter arguments without validating inputSchema by default",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task SendsFilterArgumentsWithoutValidatingInputSchemaByDefault()
    {
        var transport = new EventTransport();
        var client = await Client.CreateAsync(
            transport,
            new McpClientOptions { Events = new McpEventsConfig { Store = new MemoryEventStore() } }
        );
        var options = SubscribeOptions();
        options.Arguments = [];
        await client.Events.SubscribeAsync(options);
        var request = transport.Requests.First(request => request.Method == "events/subscribe");
        Assert.Empty(request.Params["arguments"]!.AsObject());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "lists events through existing modern MCP discovery and metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ListsEventsThroughExistingModernMcpDiscoveryAndMetadata()
    {
        var (client, transport, _) = await Setup();
        var events = (await client.Events.ListAsync()).Events;
        Assert.Equal(
            Fixtures.EventDefinition.ToJson().ToJsonString(),
            Assert.Single(events).ToJson().ToJsonString()
        );
        Assert.Equal("events/list", transport.Requests[1].Method);
        Assert.Equal(
            "2026-07-28",
            (string?)
                transport.Requests[1].Params["_meta"]!["io.modelcontextprotocol/protocolVersion"]
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "persists delivery.secret before subscribing and handles signed verification immediately",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PersistsDeliverySecretBeforeSubscribingAndHandlesSignedVerificationImmediately()
    {
        var (client, transport, store) = await Setup();
        var webhook = Webhook.Create(
            new McpEventWebhookOptions
            {
                Store = store,
                OnEvent = (_, _) =>
                    throw new InvalidOperationException("Verification must not call onEvent"),
            }
        );
        transport.BeforeSubscribe = async request =>
        {
            var delivery = request["delivery"]!.AsObject();
            var url = (string)delivery["url"]!;
            var stored = (await store.GetAsync(KeyOf(url)))!;
            Assert.Equal(McpEventSubscriptionStatus.Pending, stored.Status);
            Assert.Equal((string?)delivery["secret"], stored.Delivery.Secret);
            Assert.Equal(
                32,
                Convert.FromBase64String(((string)delivery["secret"]!).Substring(6)).Length
            );
            Assert.Contains("tenant=one", url);
            using var response = await webhook(
                Fixtures.SignedRequest(
                    stored,
                    new JsonObject { ["type"] = "verification", ["challenge"] = "challenge_123" },
                    id: "msg_verification_1"
                ),
                CancellationToken.None
            );
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(
                "challenge_123",
                (string?)JsonNode.Parse(await response.Content.ReadAsStringAsync())!["challenge"]
            );
        };
        var result = await client.Events.SubscribeAsync(SubscribeOptions());
        Assert.Equal("sub_1", result.Id);
        var stored2 = (await store.GetByIdAsync(result.Id))!;
        Assert.Equal(result.Id, stored2.Id);
        Assert.Equal(McpEventSubscriptionStatus.Active, stored2.Status);
        Assert.DoesNotContain(
            "secret",
            typeof(SubscribeEventResult).GetProperties().Select(p => p.Name.ToLowerInvariant())
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "refreshes from persisted state after closing and recreating the client, preserving identity and secret",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RefreshesFromPersistedStateAfterClosingAndRecreatingTheClientPreservingIdentityAndSecret()
    {
        var (_, _, store) = await Setup();
        var (client, _, _) = await Setup(store: store);
        var options = SubscribeOptions();
        options.TtlMs = 60_000L;
        options.MaxAgeMs = 5000;
        var result = await client.Events.SubscribeAsync(options);
        var before = (await store.GetByIdAsync(result.Id))!;
        await store.UpdateAsync(
            before.Key,
            new McpEventSubscriptionPatch { Cursor = "cursor_from_delivery" }
        );
        var restored = await Setup(new EventTransport(), store);
        await restored.Client.Events.RefreshAsync(
            new McpEventSubscriptionOptions { Id = result.Id }
        );
        var request = restored.Transport.Requests.Last();
        Assert.Equal("events/subscribe", request.Method);
        var parameters = request.Params;
        Assert.Equal(before.Name, (string?)parameters["name"]);
        Assert.Equal(before.Arguments.ToJsonString(), parameters["arguments"]!.ToJsonString());
        Assert.Equal(
            new JsonObject
            {
                ["mode"] = "webhook",
                ["url"] = before.Delivery.Url,
                ["secret"] = before.Delivery.Secret,
            }.ToJsonString(),
            parameters["delivery"]!.ToJsonString()
        );
        Assert.Equal("cursor_from_delivery", (string?)parameters["cursor"]);
        Assert.Equal(60_000, (long?)parameters["ttlMs"]);
        Assert.Equal(5000, (long?)parameters["maxAgeMs"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "unsubscribes using the protocol identity and removes persisted state only after success",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task UnsubscribesUsingTheProtocolIdentityAndRemovesPersistedStateOnlyAfterSuccess()
    {
        var (client, transport, store) = await Setup();
        var result = await client.Events.SubscribeAsync(SubscribeOptions());
        var stored = (await store.GetByIdAsync(result.Id))!;
        await client.Events.UnsubscribeAsync(new McpEventSubscriptionOptions { Id = result.Id });
        var request = transport.Requests.Last();
        Assert.Equal("events/unsubscribe", request.Method);
        Assert.Equal(stored.Name, (string?)request.Params["name"]);
        Assert.Equal(stored.Arguments.ToJsonString(), request.Params["arguments"]!.ToJsonString());
        Assert.Equal(
            new JsonObject { ["mode"] = "webhook", ["url"] = stored.Delivery.Url }.ToJsonString(),
            request.Params["delivery"]!.ToJsonString()
        );
        Assert.False(request.Params.ContainsKey("id"));
        Assert.Null(await store.GetAsync(stored.Key));
    }

    [Theory]
    [InlineData("refresh")]
    [InlineData("unsubscribe")]
    [UpstreamTest(
        Prefix
            + "recovers an uncertain non-expiring subscription by key with %s after recreating the client",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RecoversAnUncertainNonExpiringSubscriptionByKeyAfterRecreatingTheClient(
        string action
    )
    {
        var memory = new MemoryEventStore();
        var (client, transport, _) = await Setup(store: memory);
        var remoteSubscriptions = new HashSet<string>();
        transport.BeforeSubscribe = request =>
        {
            remoteSubscriptions.Add((string)request["delivery"]!["url"]!);
            throw new InvalidOperationException("Subscribe response lost");
        };
        var options = SubscribeOptions();
        options.TtlMs = new McpOptional<long?>(null);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            client.Events.SubscribeAsync(options)
        );
        Assert.Contains("Subscribe response lost", error.Message);
        var pending = memory.Records.Values.First();
        Assert.Equal(McpEventSubscriptionStatus.Pending, pending.Status);
        Assert.True(pending.TtlMs.IsSet);
        Assert.Null(pending.TtlMs.Value);
        Assert.Null(pending.Id);
        var original = transport.Requests.Last();

        var restored = await Setup(new EventTransport(), memory);
        restored.Transport.BeforeSend = (method, request) =>
        {
            if (method == "events/unsubscribe")
            {
                remoteSubscriptions.Remove((string)request["delivery"]!["url"]!);
            }

            return Task.CompletedTask;
        };
        restored.Transport.BeforeSubscribe = request =>
        {
            remoteSubscriptions.Add((string)request["delivery"]!["url"]!);
            return Task.CompletedTask;
        };
        if (action == "refresh")
        {
            var result = await restored.Client.Events.RefreshAsync(
                new McpEventSubscriptionOptions { Key = pending.Key }
            );
            Assert.Equal(
                original.Params.ToJsonString(),
                restored.Transport.Requests.Last().Params.ToJsonString()
            );
            Assert.Single(remoteSubscriptions);
            Assert.Single(memory.Records);
            var after = (await memory.GetAsync(pending.Key))!;
            Assert.Equal(result.Id, after.Id);
            Assert.Equal(McpEventSubscriptionStatus.Active, after.Status);
            Assert.Null(after.RefreshBefore);
            Assert.Equal(pending.Delivery.Url, after.Delivery.Url);
            Assert.Equal(pending.Delivery.Secret, after.Delivery.Secret);
        }
        else
        {
            await restored.Client.Events.UnsubscribeAsync(
                new McpEventSubscriptionOptions { Key = pending.Key }
            );
            var request = restored.Transport.Requests.Last();
            Assert.Equal("events/unsubscribe", request.Method);
            Assert.Equal(pending.Name, (string?)request.Params["name"]);
            Assert.Equal(
                pending.Arguments.ToJsonString(),
                request.Params["arguments"]!.ToJsonString()
            );
            Assert.Equal(
                new JsonObject
                {
                    ["mode"] = "webhook",
                    ["url"] = pending.Delivery.Url,
                }.ToJsonString(),
                request.Params["delivery"]!.ToJsonString()
            );
            Assert.Null(await memory.GetAsync(pending.Key));
            Assert.Empty(remoteSubscriptions);
        }
    }

    [Theory]
    [InlineData("refresh")]
    [InlineData("unsubscribe")]
    [UpstreamTest(
        Prefix + "rejects an unknown key before sending %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsAnUnknownKeyBeforeSending(string method)
    {
        var (client, transport, _) = await Setup();
        var options = new McpEventSubscriptionOptions { Key = "missing" };
        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            method == "refresh"
                ? client.Events.RefreshAsync(options)
                : client.Events.UnsubscribeAsync(options)
        );
        Assert.Contains("Unknown MCP event subscription: missing", error.Message);
        Assert.Single(transport.Requests);
    }

    [Theory]
    [InlineData("request")]
    [InlineData("persistence")]
    [UpstreamTest(
        Prefix
            + "returns 503 during renewal %s and accepts delivery after the new expiration is persisted",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Returns503DuringRenewalAndAcceptsDeliveryAfterTheNewExpirationIsPersisted(
        string phase
    )
    {
        var memory = new MemoryEventStore();
        var store = new HookedEventStore(memory);
        var (client, transport, _) = await Setup(store: store);
        var result = await client.Events.SubscribeAsync(SubscribeOptions());
        var stored = (await store.GetByIdAsync(result.Id))!;
        await store.UpdateAsync(
            stored.Key,
            new McpEventSubscriptionPatch { RefreshBefore = ExpiryIn(TimeSpan.FromSeconds(-1)) }
        );
        var onEventCalls = 0;
        var webhook = Webhook.Create(
            new McpEventWebhookOptions
            {
                Store = store,
                OnEvent = (_, _) =>
                {
                    onEventCalls++;
                    return Task.CompletedTask;
                },
            }
        );
        var eventBody = new JsonObject
        {
            ["eventId"] = "evt_1",
            ["name"] = stored.Name,
            ["timestamp"] = DateTimeOffset.UtcNow.ToString("o"),
            ["data"] = new JsonObject { ["text"] = "Delivered during renewal" },
            ["cursor"] = "cursor_2",
        };
        async Task<HttpStatusCode> Deliver() =>
            (
                await webhook(Fixtures.SignedRequest(stored, eventBody), CancellationToken.None)
            ).StatusCode;
        Assert.Equal(HttpStatusCode.Gone, await Deliver());

        async Task DeliverDuringRenewal()
        {
            Assert.Equal(HttpStatusCode.ServiceUnavailable, await Deliver());
            Assert.Equal(0, onEventCalls);
            var current = (await store.GetAsync(stored.Key))!;
            Assert.Equal(McpEventSubscriptionStatus.Pending, current.Status);
            Assert.Equal(stored.Cursor, current.Cursor);
        }

        if (phase == "request")
        {
            transport.BeforeSubscribe = _ => DeliverDuringRenewal();
        }
        else
        {
            store.BeforeUpdate = async patch =>
            {
                if (patch.Status is { IsSet: true, Value: McpEventSubscriptionStatus.Active })
                {
                    await DeliverDuringRenewal();
                }
            };
        }

        var renewed = await client.Events.RefreshAsync(
            new McpEventSubscriptionOptions { Id = result.Id }
        );
        var after = (await store.GetAsync(stored.Key))!;
        Assert.Equal(McpEventSubscriptionStatus.Active, after.Status);
        Assert.Equal(renewed.RefreshBefore, after.RefreshBefore);
        Assert.Equal(stored.Delivery.Url, after.Delivery.Url);
        Assert.Equal(stored.Delivery.Secret, after.Delivery.Secret);
        Assert.Equal(HttpStatusCode.NoContent, await Deliver());
        Assert.Equal(1, onEventCalls);
        Assert.Equal("cursor_2", (await store.GetAsync(stored.Key))?.Cursor);
    }

    [Theory]
    [InlineData("refresh")]
    [InlineData("unsubscribe")]
    [UpstreamTest(
        Prefix + "retains pending state after a failed renewal and allows %s by the saved ID",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RetainsPendingStateAfterAFailedRenewalAndAllowsActionByTheSavedId(
        string action
    )
    {
        var (client, transport, store) = await Setup();
        var result = await client.Events.SubscribeAsync(SubscribeOptions());
        var stored = (await store.GetByIdAsync(result.Id))!;
        transport.SubscribeError = (-32015, "CallbackEndpointError");
        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.Events.RefreshAsync(new McpEventSubscriptionOptions { Id = result.Id })
        );
        Assert.Equal(-32015, error.Code);
        var pending = (await store.GetByIdAsync(result.Id))!;
        Assert.Equal(McpEventSubscriptionStatus.Pending, pending.Status);
        Assert.Equal(stored.RefreshBefore, pending.RefreshBefore);

        transport.SubscribeError = null;
        if (action == "refresh")
        {
            await client.Events.RefreshAsync(new McpEventSubscriptionOptions { Id = result.Id });
            Assert.Equal(
                McpEventSubscriptionStatus.Active,
                (await store.GetByIdAsync(result.Id))!.Status
            );
        }
        else
        {
            await client.Events.UnsubscribeAsync(
                new McpEventSubscriptionOptions { Id = result.Id }
            );
            Assert.Null(await store.GetAsync(stored.Key));
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "handles verified termination after renewal fails because access was revoked",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task HandlesVerifiedTerminationAfterRenewalFailsBecauseAccessWasRevoked()
    {
        var (client, transport, store) = await Setup();
        var result = await client.Events.SubscribeAsync(SubscribeOptions());
        var stored = (await store.GetByIdAsync(result.Id))!;
        transport.SubscribeError = (-32012, "Forbidden");
        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.Events.RefreshAsync(new McpEventSubscriptionOptions { Id = result.Id })
        );
        Assert.Equal(-32012, error.Code);
        Assert.Equal("Forbidden", error.Message);
        var current = (await store.GetAsync(stored.Key))!;
        Assert.Equal(result.Id, current.Id);
        Assert.Equal(McpEventSubscriptionStatus.Pending, current.Status);

        var onEventCalls = 0;
        var terminated = new List<McpEventTerminatedDelivered>();
        var webhook = Webhook.Create(
            new McpEventWebhookOptions
            {
                Store = store,
                OnEvent = (_, _) =>
                {
                    onEventCalls++;
                    return Task.CompletedTask;
                },
                OnTerminated = (delivered, _) =>
                {
                    terminated.Add(delivered);
                    return Task.CompletedTask;
                },
            }
        );
        var termination = new JsonObject
        {
            ["type"] = "terminated",
            ["error"] = new JsonObject { ["code"] = -32012, ["message"] = "Forbidden" },
        };
        var response = await webhook(
            Fixtures.SignedRequest(stored, termination, id: "msg_terminated_1"),
            CancellationToken.None
        );
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var delivered = Assert.Single(terminated);
        Assert.Equal(result.Id, delivered.Subscription.Id);
        Assert.Equal(stored.Name, delivered.Subscription.Name);
        Assert.Equal(
            stored.Arguments.ToJsonString(),
            delivered.Subscription.Arguments.ToJsonString()
        );
        Assert.Equal("webhook", delivered.Subscription.Delivery.Mode);
        Assert.Equal(stored.Delivery.Url, delivered.Subscription.Delivery.Url);
        Assert.Equal(stored.RefreshBefore, delivered.Subscription.RefreshBefore);
        Assert.Equal("msg_terminated_1", delivered.MessageId);
        Assert.Equal("terminated", delivered.Termination.Type);
        Assert.Equal(-32012, delivered.Termination.Error.Code);
        Assert.Equal("Forbidden", delivered.Termination.Error.Message);
        Assert.Equal(0, onEventCalls);
        Assert.Null(await store.GetAsync(stored.Key));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts servers that declare events under capabilities.extensions",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AcceptsServersThatDeclareEventsUnderCapabilitiesExtensions()
    {
        var transport = new EventTransport
        {
            EventsCapability = new JsonObject
            {
                ["extensions"] = new JsonObject
                {
                    ["io.modelcontextprotocol/events"] = new JsonObject(),
                },
            },
        };
        var (client, _, _) = await Setup(transport);
        Assert.Single((await client.Events.ListAsync()).Events);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects unsupported servers without sending event requests",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsUnsupportedServersWithoutSendingEventRequests()
    {
        var transport = new EventTransport { EventsSupported = false };
        var (client, _, _) = await Setup(transport);
        var error = await Assert.ThrowsAsync<MCPClientError>(() => client.Events.ListAsync());
        Assert.Contains("Server does not support events", error.Message);
        Assert.Single(transport.Requests);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "allows discovery without storage but requires storage before subscribing",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AllowsDiscoveryWithoutStorageButRequiresStorageBeforeSubscribing()
    {
        var client = await Client.CreateAsync(new EventTransport());
        Assert.Single((await client.Events.ListAsync()).Events);
        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.Events.SubscribeAsync(SubscribeOptions())
        );
        Assert.Contains("experimental_events.store", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "awaits optional filter validation before persisting a secret or sending subscribe",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AwaitsOptionalFilterValidationBeforePersistingASecretOrSendingSubscribe()
    {
        var memory = new MemoryEventStore();
        var (client, transport, _) = await Setup(store: memory);
        var options = SubscribeOptions();
        options.Arguments = [];
        await Assert.ThrowsAnyAsync<Exception>(() => client.Events.SubscribeAsync(options));
        Assert.Empty(memory.Records);
        Assert.DoesNotContain(transport.Requests, request => request.Method == "events/subscribe");
    }

    [Fact]
    [UpstreamTest(Prefix + "follows event catalog pagination", Coverage = UpstreamCoverage.Covered)]
    public async Task FollowsEventCatalogPagination()
    {
        var (client, transport, _) = await Setup();
        transport.ListResult = new JsonObject
        {
            ["events"] = new JsonArray(),
            ["nextCursor"] = "page_2",
        };
        transport.BeforeSend = (method, request) =>
        {
            if (method == "events/list" && (string?)request["cursor"] == "page_2")
            {
                transport.ListResult = new JsonObject
                {
                    ["events"] = new JsonArray(Fixtures.EventDefinition.ToJson()),
                };
            }

            return Task.CompletedTask;
        };
        await client.Events.SubscribeAsync(SubscribeOptions());
        Assert.Equal(2, transport.Requests.Count(request => request.Method == "events/list"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects repeated pagination cursors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsRepeatedPaginationCursors()
    {
        var (client, transport, _) = await Setup();
        transport.ListResult = new JsonObject
        {
            ["events"] = new JsonArray(),
            ["nextCursor"] = "same",
        };
        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.Events.SubscribeAsync(SubscribeOptions())
        );
        Assert.Contains("Repeated", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects event types that only offer poll/push",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsEventTypesThatOnlyOfferPollPush()
    {
        var (client, transport, _) = await Setup();
        var definition = Fixtures.EventDefinition.ToJson();
        definition["delivery"] = new JsonArray("poll");
        transport.ListResult = new JsonObject { ["events"] = new JsonArray(definition) };
        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.Events.SubscribeAsync(SubscribeOptions())
        );
        Assert.Contains("does not support webhook", error.Message);
    }

    [Theory]
    [InlineData("http://app.example/events")]
    [InlineData("https://user:password@app.example/events")]
    [InlineData("https://app.example/events#fragment")]
    [UpstreamTest(Prefix + "rejects callback URL %s", Coverage = UpstreamCoverage.Covered)]
    public async Task RejectsCallbackUrl(string url)
    {
        var (client, _, _) = await Setup();
        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.Events.SubscribeAsync(SubscribeOptions(url))
        );
        Assert.Contains("HTTPS", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "requires explicit opt-in for literal loopback HTTP and does not forward the development option",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RequiresExplicitOptInForLiteralLoopbackHttpAndDoesNotForwardTheDevelopmentOption()
    {
        var (client, transport, _) = await Setup();
        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.Events.SubscribeAsync(SubscribeOptions("http://127.0.0.1:3003/events"))
        );
        Assert.Contains("HTTPS", error.Message);
        var allowed = SubscribeOptions("http://127.0.0.1:3003/events");
        allowed.Delivery.AllowInsecureLocalhost = true;
        await client.Events.SubscribeAsync(allowed);
        Assert.False(
            transport.Requests.Last().Params["delivery"]!
                .AsObject()
                .ContainsKey("allowInsecureLocalhost")
        );
        var other = SubscribeOptions("http://app.example/events");
        other.Delivery.AllowInsecureLocalhost = true;
        error = await Assert.ThrowsAsync<MCPClientError>(() => client.Events.SubscribeAsync(other));
        Assert.Contains("HTTPS", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects invalid secrets and lifetime options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsInvalidSecretsAndLifetimeOptions()
    {
        var (client, _, _) = await Setup();
        var secret = SubscribeOptions();
        secret.Delivery.Secret = "whsec_c2hvcnQ=";
        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.Events.SubscribeAsync(secret)
        );
        Assert.Contains("24–64", error.Message);
        var ttl = SubscribeOptions();
        ttl.TtlMs = -1L;
        error = await Assert.ThrowsAsync<MCPClientError>(() => client.Events.SubscribeAsync(ttl));
        Assert.Contains("lifetime", error.Message);
        var maxAge = SubscribeOptions();
        maxAge.MaxAgeMs = -1;
        error = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.Events.SubscribeAsync(maxAge)
        );
        Assert.Contains("lifetime", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves error metadata and pending verification state when subscribe fails",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PreservesErrorMetadataAndPendingVerificationStateWhenSubscribeFails()
    {
        var memory = new MemoryEventStore();
        var (client, transport, _) = await Setup(store: memory);
        transport.SubscribeError = (-32015, "CallbackEndpointError");
        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            client.Events.SubscribeAsync(SubscribeOptions())
        );
        Assert.Equal(-32015, error.Code);
        var record = memory.Records.Values.First();
        Assert.Equal(McpEventSubscriptionStatus.Pending, record.Status);
        Assert.StartsWith("whsec_", record.Delivery.Secret);
    }

    private sealed class HookedEventStore(MemoryEventStore inner) : IMcpEventStore
    {
        public Func<McpEventSubscriptionPatch, Task>? BeforeUpdate { get; set; }

        public Task<McpEventSubscription?> GetAsync(
            string key,
            CancellationToken cancellationToken = default
        ) => inner.GetAsync(key, cancellationToken);

        public Task<McpEventSubscription?> GetByIdAsync(
            string id,
            CancellationToken cancellationToken = default
        ) => inner.GetByIdAsync(id, cancellationToken);

        public Task SetAsync(
            McpEventSubscription subscription,
            CancellationToken cancellationToken = default
        ) => inner.SetAsync(subscription, cancellationToken);

        public async Task UpdateAsync(
            string key,
            McpEventSubscriptionPatch patch,
            CancellationToken cancellationToken = default
        )
        {
            if (BeforeUpdate is not null)
            {
                await BeforeUpdate(patch);
            }

            await inner.UpdateAsync(key, patch, cancellationToken);
        }

        public Task DeleteAsync(string key, CancellationToken cancellationToken = default) =>
            inner.DeleteAsync(key, cancellationToken);
    }

    private sealed class EventTransport : IMcpProtocolVersionDiscoveryTransport
    {
        public List<(string Method, JsonObject Params)> Requests { get; } = [];

        public bool EventsSupported { get; set; } = true;

        public JsonObject EventsCapability { get; set; } = new() { ["events"] = new JsonObject() };

        public JsonObject ListResult { get; set; } =
            new() { ["events"] = new JsonArray(Fixtures.EventDefinition.ToJson()) };

        public Func<JsonObject, Task>? BeforeSubscribe { get; set; }

        public Func<string, JsonObject, Task>? BeforeSend { get; set; }

        public (int Code, string Message)? SubscribeError { get; set; }

        /// <summary>The cursor of the subscribe result. <c>Undefined</c> omits it.</summary>
        public string? SubscribeCursor { get; set; } = "cursor_1";

        public bool SupportsProtocolVersionDiscovery => true;

        public bool WaitsForProtocolVersionDiscovery => true;

        public string? ProtocolVersion { get; private set; }

        public void SetProtocolVersion(string version) => ProtocolVersion = version;

        public async Task<JsonElement> CallAsync(
            string method,
            JsonElement parameters,
            CancellationToken cancellationToken
        )
        {
            var request = (JsonObject)JsonNode.Parse(parameters.GetRawText())!;
            Requests.Add((method, request));
            if (BeforeSend is not null)
            {
                await BeforeSend(method, request);
            }

            JsonObject result;
            switch (method)
            {
                case "server/discover":
                    var capabilities = new JsonObject { ["tools"] = new JsonObject() };
                    if (EventsSupported)
                    {
                        foreach (var pair in EventsCapability)
                        {
                            capabilities[pair.Key] = pair.Value!.DeepClone();
                        }
                    }

                    result = new JsonObject
                    {
                        ["supportedVersions"] = new JsonArray("2026-07-28"),
                        ["capabilities"] = capabilities,
                    };
                    break;
                case "events/list":
                    result = (JsonObject)ListResult.DeepClone();
                    break;
                case "events/subscribe":
                    if (BeforeSubscribe is not null)
                    {
                        await BeforeSubscribe(request);
                    }

                    if (SubscribeError is { } error)
                    {
                        throw new MCPClientError(error.Message, code: error.Code);
                    }

                    result = new JsonObject
                    {
                        ["id"] = "sub_1",
                        ["refreshBefore"] =
                            request.ContainsKey("ttlMs") && request["ttlMs"] is null
                                ? null
                                : ExpiryIn(TimeSpan.FromSeconds(60)),
                    };
                    if (SubscribeCursor != Undefined)
                    {
                        result["cursor"] = SubscribeCursor;
                    }

                    result["truncated"] = false;
                    break;
                default:
                    result = [];
                    break;
            }

            var withType = new JsonObject { ["resultType"] = "complete" };
            foreach (var pair in result)
            {
                withType[pair.Key] = pair.Value?.DeepClone();
            }

            using var document = JsonDocument.Parse(withType.ToJsonString());
            return document.RootElement.Clone();
        }
    }
}
