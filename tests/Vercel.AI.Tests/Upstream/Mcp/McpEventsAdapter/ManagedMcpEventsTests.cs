// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Mcp;
using Client = Vercel.AI.Mcp.McpClient;

namespace Vercel.AI.Tests.Upstream.Mcp.McpEventsAdapter;

/// <summary>Port of <c>mcp-events-adapter.test.ts</c> &gt; <c>managed MCP events</c>.</summary>
public sealed class ManagedMcpEventsTests
{
    private const string Prefix =
        "packages/mcp/src/tool/mcp-events-adapter.test.ts::managed MCP events::";

    private static async Task<(
        Client Client,
        RecordingOperations Adapter,
        EventsMockTransport Transport
    )> SetupAsync()
    {
        var adapter = new RecordingOperations
        {
            Subscription = new ManagedSubscription
            {
                Id = "managed_1",
                Name = McpEventsFixtures.EventDefinition.Name,
                Arguments = new JsonObject { ["document_id"] = "doc_1" },
                Status = ManagedSubscriptionStatus.Pending,
            },
        };
        adapter.Page = new ManagedSubscriptionsPage
        {
            Subscriptions = [adapter.Subscription],
            NextCursor = "page_2",
        };
        var transport = new EventsMockTransport();
        var client = await Client.CreateAsync(
            transport,
            new McpClientOptions
            {
                Events = new McpEventsConfig { Adapter = new RecordingAdapter(_ => adapter) },
            }
        );
        transport.Calls.Clear();
        return (client, adapter, transport);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "discovers the catalog over MCP without calling the adapter",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DiscoversTheCatalogOverMcpWithoutCallingTheAdapter()
    {
        var (client, adapter, transport) = await SetupAsync();

        var result = await client.ManagedEvents!.ListAsync("catalog_1");

        Assert.Equal("catalog_2", result.NextCursor);
        Assert.Equal(
            McpEventsFixtures.EventDefinition.ToJson().ToJsonString(),
            Assert.Single(result.Events).ToJson().ToJsonString()
        );
        var call = Assert.Single(transport.Calls);
        Assert.Equal("events/list", call.Method);
        Assert.Equal("catalog_1", JsonNode.Parse(call.Parameters)!["cursor"]!.GetValue<string>());
        Assert.Equal(0, adapter.TotalCalls);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(60_000L)]
    [UpstreamTest(
        Prefix + "delegates creation with %j without a store or upstream subscribe",
        Coverage = UpstreamCoverage.Covered,
        Note = "The upstream request options (signal, timeout) map to the CancellationToken, which is checked."
    )]
    public async Task DelegatesCreationWithoutAStoreOrUpstreamSubscribe(long? ttlMs)
    {
        var (client, adapter, transport) = await SetupAsync();
        var input = new ManagedSubscribeInput
        {
            Name = McpEventsFixtures.EventDefinition.Name,
            Arguments = new JsonObject { ["document_id"] = "doc_1" },
            Context = new JsonObject { ["bindingId"] = "binding_1" },
            IdempotencyKey = "intent_1",
            TtlMs = ttlMs,
        };
        using var cancellation = new CancellationTokenSource();

        var result = await client.ManagedEvents!.SubscribeAsync(input, cancellation.Token);

        Assert.Same(adapter.Subscription, result);
        Assert.Same(input, Assert.Single(adapter.SubscribeCalls));
        Assert.Equal(cancellation.Token, Assert.Single(adapter.Tokens));
        Assert.Empty(transport.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "delegates lookup, pagination and stop, preserving cleanup state and options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DelegatesLookupPaginationAndStopPreservingCleanupStateAndOptions()
    {
        var (client, adapter, transport) = await SetupAsync();
        using var cancellation = new CancellationTokenSource();
        var token = cancellation.Token;
        var events = client.ManagedEvents!;

        Assert.Same(
            adapter.Subscription,
            await events.GetSubscriptionAsync(adapter.Subscription.Id, token)
        );
        Assert.Equal(adapter.Subscription.Id, Assert.Single(adapter.GetCalls));
        var listing = new ManagedListSubscriptionsInput
        {
            Cursor = "page_1",
            Limit = 10,
            Status = ManagedSubscriptionStatus.Pending,
        };
        Assert.Same(adapter.Page, await events.ListSubscriptionsAsync(listing, token));
        Assert.Same(listing, Assert.Single(adapter.ListCalls));
        await events.ListSubscriptionsAsync();
        Assert.Null(adapter.ListCalls[^1]);
        Assert.Equal(2, adapter.ListCalls.Count);
        var stopped = await events.UnsubscribeAsync(adapter.Subscription.Id, token);
        Assert.Equal(adapter.Subscription.Id, stopped.Id);
        Assert.Equal(ManagedSubscriptionStatus.Stopped, stopped.Status);
        Assert.Equal(ManagedSubscriptionCleanupStatus.Pending, stopped.CleanupStatus);
        Assert.Equal(adapter.Subscription.Id, Assert.Single(adapter.UnsubscribeCalls));
        Assert.Equal(token, adapter.Tokens[0]);
        Assert.Equal(token, adapter.Tokens[1]);
        Assert.Equal(token, adapter.Tokens[3]);
        Assert.Empty(transport.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves adapter errors and the idempotency key on a create retry",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PreservesAdapterErrorsAndTheIdempotencyKeyOnACreateRetry()
    {
        var (client, adapter, transport) = await SetupAsync();
        var error = new InvalidOperationException("Consent required");
        adapter.NextError = error;
        var input = new ManagedSubscribeInput
        {
            Name = McpEventsFixtures.EventDefinition.Name,
            Arguments = [],
            TtlMs = null,
            IdempotencyKey = "intent_1",
        };

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            client.ManagedEvents!.SubscribeAsync(input)
        );
        Assert.Same(error, thrown);
        Assert.Same(adapter.Subscription, await client.ManagedEvents!.SubscribeAsync(input));

        Assert.Equal(2, adapter.SubscribeCalls.Count);
        Assert.All(adapter.SubscribeCalls, call => Assert.Same(input, call));
        Assert.Empty(transport.Calls);
    }

    [Theory]
    [InlineData("getSubscription")]
    [InlineData("listSubscriptions")]
    [InlineData("unsubscribe")]
    [UpstreamTest(
        Prefix + "preserves errors from %s without falling back to MCP",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PreservesErrorsFromOperationWithoutFallingBackToMcp(string operation)
    {
        var (client, adapter, transport) = await SetupAsync();
        var error = new InvalidOperationException("Temporarily unavailable");
        adapter.NextError = error;
        var events = client.ManagedEvents!;

        Task Run() =>
            operation switch
            {
                "getSubscription" => events.GetSubscriptionAsync("managed_1"),
                "listSubscriptions" => events.ListSubscriptionsAsync(
                    new ManagedListSubscriptionsInput()
                ),
                _ => events.UnsubscribeAsync("managed_1"),
            };

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(Run);
        Assert.Same(error, thrown);
        Assert.Empty(transport.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not expose refresh or unsubscribe watches when the client closes",
        Coverage = UpstreamCoverage.Partial,
        Note = "The port's McpClient has no Close, so the part that closes the client and checks that unsubscribe is not called is not checked."
    )]
    public async Task DoesNotExposeRefreshOrUnsubscribeWatchesWhenTheClientCloses()
    {
        var (client, adapter, _) = await SetupAsync();

        Assert.Null(typeof(ManagedMcpEvents).GetMethod("RefreshAsync"));
        Assert.NotNull(client.ManagedEvents);
        Assert.Empty(adapter.UnsubscribeCalls);
    }

    [Theory]
    [InlineData("store")]
    [InlineData("validateArguments")]
    [UpstreamTest(
        Prefix + "rejects mixed managed/direct configuration before starting a transport: %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsMixedManagedDirectConfigurationBeforeStartingATransport(string direct)
    {
        var (_, adapter, _) = await SetupAsync();
        var transport = new EventsMockTransport();
        var config = new McpEventsConfig { Adapter = new RecordingAdapter(_ => adapter) };
        if (direct == "store")
        {
            config.Store = new MemoryEventStore();
        }
        else
        {
            config.ValidateArguments = (_, _) => Task.CompletedTask;
        }

        var error = await Assert.ThrowsAsync<MCPClientError>(() =>
            Client.CreateAsync(transport, new McpClientOptions { Events = config })
        );

        Assert.Contains("either an adapter or a store", error.Message);
        Assert.Empty(transport.Calls);
    }
}
