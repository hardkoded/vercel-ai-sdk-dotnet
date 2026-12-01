// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Mcp;
using Client = Vercel.AI.Mcp.McpClient;

namespace Vercel.AI.Tests.Upstream.Mcp.McpEventsAdapterCreation;

/// <summary>Port of <c>mcp-events-adapter-creation.test.ts</c> &gt; <c>managed MCP event adapter creation</c>.</summary>
public sealed class ManagedMcpEventAdapterCreationTests
{
    private const string Prefix =
        "packages/mcp/src/tool/mcp-events-adapter-creation.test.ts::managed MCP event adapter creation::";

    private static ManagedSubscribeInput Input() =>
        new()
        {
            Name = "comment.created",
            Arguments = [],
            TtlMs = null,
            IdempotencyKey = "intent_1",
        };

    private static Task<Client> CreateAsync(IMcpTransport transport, IMcpEventAdapter adapter) =>
        Client.CreateAsync(
            transport,
            new McpClientOptions
            {
                ProtocolVersionDiscovery = false,
                Events = new McpEventsConfig { Adapter = adapter },
            }
        );

    [Theory]
    [InlineData("http")]
    [InlineData("sse")]
    [UpstreamTest(
        Prefix + "binds the configured %s URL once before starting, without passing credentials",
        Coverage = UpstreamCoverage.Partial,
        Note = "The port builds transports from instances, so the context carries the endpoint of the HttpMcpTransport or SseMcpTransport. The sse client cannot connect in this test, so the subscribe calls run for http only. Headers are not part of the context type."
    )]
    public async Task BindsTheConfiguredUrlOnceBeforeStartingWithoutPassingCredentials(string type)
    {
        var handler = new EventsHttpHandler();
        var httpClient = new HttpClient(handler);
        var url = new Uri("https://example.com/tenant/mcp?region=west");
        var operations = new RecordingOperations();
        var requestsAtCreation = -1;
        var adapter = new RecordingAdapter(_ =>
        {
            requestsAtCreation = handler.Requests;
            return operations;
        });

        if (type == "http")
        {
            var client = await CreateAsync(new HttpMcpTransport(httpClient, url), adapter);
            await client.ManagedEvents!.SubscribeAsync(Input());
            await client.ManagedEvents.GetSubscriptionAsync("managed_1");
            await client.ManagedEvents.ListSubscriptionsAsync();
            await client.ManagedEvents.UnsubscribeAsync("managed_1");
            Assert.Single(operations.SubscribeCalls);
            Assert.Equal("managed_1", Assert.Single(operations.GetCalls));
            Assert.Null(Assert.Single(operations.ListCalls));
            Assert.Equal("managed_1", Assert.Single(operations.UnsubscribeCalls));
        }
        else
        {
            try
            {
                await CreateAsync(new SseMcpTransport(httpClient, url), adapter);
            }
            catch (Exception)
            {
                // The SSE endpoint is not served; the adapter was created before the transport started.
            }
        }

        Assert.Equal(0, requestsAtCreation);
        var context = Assert.Single(adapter.Contexts);
        Assert.Equal(type, context.Transport.Type);
        Assert.Equal(url.ToString(), context.Transport.Url);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects an invalid operations result (%j) before starting the transport",
        Coverage = UpstreamCoverage.Partial,
        Note = "The typed interface rejects every invalid result except null, so only the null result is checked."
    )]
    public async Task RejectsAnInvalidOperationsResultBeforeStartingTheTransport()
    {
        var transport = new EventsMockTransport();
        var adapter = new RecordingAdapter(_ => null!);

        var error = await Assert.ThrowsAsync<MCPClientError>(() => CreateAsync(transport, adapter));

        Assert.Contains(
            "must return an object implementing subscribe, getSubscription, listSubscriptions, and unsubscribe",
            error.Message
        );
        Assert.Empty(transport.Calls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "accepts operations implemented on a prototype and preserves their receiver",
        Coverage = UpstreamCoverage.Partial,
        Note = "A C# class that inherits its operations from a base class stands in for a JavaScript prototype. Delegating to the instance is checked; there is no receiver to rebind."
    )]
    public async Task AcceptsOperationsImplementedOnAPrototypeAndPreservesTheirReceiver()
    {
        var operations = new DerivedOperations();
        var client = await CreateAsync(
            new EventsMockTransport(),
            new RecordingAdapter(_ => operations)
        );
        var input = Input();

        await client.ManagedEvents!.SubscribeAsync(input);

        Assert.Same(operations, operations.Receiver);
        Assert.Same(input, Assert.Single(operations.SubscribeCalls));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "always invokes createAdapter even if the integration also exposes lifecycle methods",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task AlwaysInvokesCreateAdapterEvenIfTheIntegrationAlsoExposesLifecycleMethods()
    {
        var bound = new RecordingOperations();
        var adapter = new AdapterWithOperations(bound);
        var client = await CreateAsync(new EventsMockTransport(), adapter);
        var input = Input();

        await client.ManagedEvents!.SubscribeAsync(input);

        Assert.Equal(1, adapter.CreateCalls);
        Assert.Same(input, Assert.Single(bound.SubscribeCalls));
        Assert.Empty(adapter.SubscribeCalls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "isolates the transport configuration from adapter metadata mutations",
        Coverage = UpstreamCoverage.Partial,
        Note = "The context type has no setters, so a mutation cannot be written. Only the read of the endpoint and the unchanged transport endpoint are checked."
    )]
    public async Task IsolatesTheTransportConfigurationFromAdapterMetadataMutations()
    {
        var url = new Uri("https://example.com/mcp");
        var transport = new HttpMcpTransport(new HttpClient(new EventsHttpHandler()), url);
        string? seen = null;
        var adapter = new RecordingAdapter(context =>
        {
            seen = context.Transport.Url;
            return new RecordingOperations();
        });

        await CreateAsync(transport, adapter);

        Assert.Equal("https://example.com/mcp", seen);
        Assert.Equal(url, transport.Endpoint);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "does not infer a URL from arbitrary custom transport properties",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task DoesNotInferAUrlFromArbitraryCustomTransportProperties()
    {
        var transport = new UrlTransport();
        var adapter = new RecordingAdapter(_ => new RecordingOperations());

        var client = await CreateAsync(transport, adapter);

        var context = Assert.Single(adapter.Contexts);
        Assert.Equal("custom", context.Transport.Type);
        Assert.Null(context.Transport.Url);
        await client.ManagedEvents!.SubscribeAsync(Input());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "creates separate bound operations for each client when an adapter is reused",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task CreatesSeparateBoundOperationsForEachClientWhenAnAdapterIsReused()
    {
        var adapters = new[] { new RecordingOperations(), new RecordingOperations() };
        var next = 0;
        var adapter = new RecordingAdapter(_ => adapters[next++]);
        var clients = new List<Client>();
        foreach (var url in new[] { "https://first.example/mcp", "https://second.example/mcp" })
        {
            clients.Add(
                await CreateAsync(
                    new HttpMcpTransport(new HttpClient(new EventsHttpHandler()), new Uri(url)),
                    adapter
                )
            );
        }

        var input = Input();
        var second = Input();
        second.IdempotencyKey = "intent_2";
        await clients[0].ManagedEvents!.SubscribeAsync(input);
        await clients[1].ManagedEvents!.SubscribeAsync(second);

        Assert.Equal(
            ["https://first.example/mcp", "https://second.example/mcp"],
            adapter.Contexts.Select(context => context.Transport.Url)
        );
        Assert.All(adapter.Contexts, context => Assert.Equal("http", context.Transport.Type));
        Assert.Same(input, Assert.Single(adapters[0].SubscribeCalls));
        Assert.Same(second, Assert.Single(adapters[1].SubscribeCalls));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves adapter errors without starting or modifying the transport",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PreservesAdapterErrorsWithoutStartingOrModifyingTheTransport()
    {
        var transport = new EventsMockTransport();
        var error = new InvalidOperationException("Missing endpoint configuration");
        var adapter = new RecordingAdapter(_ => throw error);

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            CreateAsync(transport, adapter)
        );

        Assert.Same(error, thrown);
        Assert.Empty(transport.Calls);
    }

    [Theory]
    [InlineData("store")]
    [InlineData("validateArguments")]
    [UpstreamTest(
        Prefix + "rejects mixed configuration before invoking the adapter: %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RejectsMixedConfigurationBeforeInvokingTheAdapter(string direct)
    {
        var transport = new EventsMockTransport();
        var adapter = new RecordingAdapter(_ => new RecordingOperations());
        var config = new McpEventsConfig { Adapter = adapter };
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
        Assert.Empty(adapter.Contexts);
        Assert.Empty(transport.Calls);
    }

    private sealed class DerivedOperations : RecordingOperationsBase
    {
        public object? Receiver { get; private set; }

        public override Task<ManagedSubscription> SubscribeAsync(
            ManagedSubscribeInput input,
            CancellationToken cancellationToken = default
        )
        {
            Receiver = this;
            return base.SubscribeAsync(input, cancellationToken);
        }
    }

    private sealed class AdapterWithOperations(IMcpEventOperations bound)
        : RecordingOperationsBase,
            IMcpEventAdapter
    {
        public int CreateCalls { get; private set; }

        public IMcpEventOperations CreateAdapter(McpEventAdapterContext context)
        {
            CreateCalls++;
            return bound;
        }
    }

    private sealed class UrlTransport : EventsMockTransport
    {
        public string Url { get; } = "https://not-a-standard-property.example";
    }
}

/// <summary>Operations whose members are virtual, standing in for a prototype chain.</summary>
public abstract class RecordingOperationsBase : IMcpEventOperations
{
    public List<ManagedSubscribeInput> SubscribeCalls { get; } = [];

    private static readonly ManagedSubscription Result = new()
    {
        Id = "managed_1",
        Name = "comment.created",
        Arguments = [],
        Status = ManagedSubscriptionStatus.Active,
    };

    public virtual Task<ManagedSubscription> SubscribeAsync(
        ManagedSubscribeInput input,
        CancellationToken cancellationToken = default
    )
    {
        SubscribeCalls.Add(input);
        return Task.FromResult(Result);
    }

    public virtual Task<ManagedSubscription> GetSubscriptionAsync(
        string id,
        CancellationToken cancellationToken = default
    ) => Task.FromResult(Result);

    public virtual Task<ManagedSubscriptionsPage> ListSubscriptionsAsync(
        ManagedListSubscriptionsInput? input = null,
        CancellationToken cancellationToken = default
    ) => Task.FromResult(new ManagedSubscriptionsPage());

    public virtual Task<ManagedSubscription> UnsubscribeAsync(
        string id,
        CancellationToken cancellationToken = default
    ) => Task.FromResult(Result);
}
