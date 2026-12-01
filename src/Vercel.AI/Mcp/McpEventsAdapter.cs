// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;

namespace Vercel.AI.Mcp;

/// <summary>The state of a <see cref="ManagedSubscription"/>.</summary>
public enum ManagedSubscriptionStatus
{
    /// <summary>The backend is still provisioning the watch.</summary>
    Pending,

    /// <summary>The watch is active.</summary>
    Active,

    /// <summary>The watch needs new authorization.</summary>
    NeedsAuth,

    /// <summary>The watch was stopped.</summary>
    Stopped,

    /// <summary>The watch expired.</summary>
    Expired,

    /// <summary>The watch failed.</summary>
    Failed,
}

/// <summary>The cleanup state of a stopped <see cref="ManagedSubscription"/>.</summary>
public enum ManagedSubscriptionCleanupStatus
{
    /// <summary>Cleanup is pending.</summary>
    Pending,

    /// <summary>Cleanup is complete.</summary>
    Complete,

    /// <summary>Cleanup gave up.</summary>
    Exhausted,
}

/// <summary>A durable watch owned by the adapter's backend, not an upstream MCP lease. Maps to <c>ManagedSubscription</c>.</summary>
public sealed class ManagedSubscription
{
    /// <summary>Backend subscription ID; use it for managed lifecycle operations.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>The event name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The subscription arguments.</summary>
    public JsonObject Arguments { get; set; } = [];

    /// <summary>The status.</summary>
    public ManagedSubscriptionStatus Status { get; set; }

    /// <summary>Application monitoring deadline. Null means until explicitly stopped.</summary>
    public string? ExpiresAt { get; set; }

    /// <summary>The cleanup status, if the backend reports one.</summary>
    public ManagedSubscriptionCleanupStatus? CleanupStatus { get; set; }
}

/// <summary>The input of <see cref="IMcpEventOperations.SubscribeAsync"/>. Maps to <c>ManagedSubscribeInput</c>.</summary>
public sealed class ManagedSubscribeInput
{
    /// <summary>The event name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The subscription arguments.</summary>
    public JsonObject Arguments { get; set; } = [];

    /// <summary>Application metadata, not an authorization grant.</summary>
    public JsonObject? Context { get; set; }

    /// <summary>Reuse the original key when recovering an uncertain create result.</summary>
    public string IdempotencyKey { get; set; } = string.Empty;

    /// <summary>Application lifetime in milliseconds, or null until explicitly stopped.</summary>
    public long? TtlMs { get; set; }
}

/// <summary>The input of <see cref="IMcpEventOperations.ListSubscriptionsAsync"/>.</summary>
public sealed class ManagedListSubscriptionsInput
{
    /// <summary>The page cursor.</summary>
    public string? Cursor { get; set; }

    /// <summary>The page size.</summary>
    public int? Limit { get; set; }

    /// <summary>Only the subscriptions with this status.</summary>
    public ManagedSubscriptionStatus? Status { get; set; }
}

/// <summary>A page of <see cref="IMcpEventOperations.ListSubscriptionsAsync"/>.</summary>
public sealed class ManagedSubscriptionsPage
{
    /// <summary>The subscriptions of the page.</summary>
    public IReadOnlyList<ManagedSubscription> Subscriptions { get; set; } = [];

    /// <summary>The cursor of the next page, if there is one.</summary>
    public string? NextCursor { get; set; }
}

/// <summary>
/// Bound to an authorized account and destination by the application. The backend owns callback provisioning,
/// verification, persistence, renewal and cleanup. Implementations must honor the cancellation token and preserve
/// actionable errors. Cancelling a request does not cancel an already accepted remote subscription.
/// Maps to <c>MCPEventOperations</c>.
/// </summary>
public interface IMcpEventOperations
{
    /// <summary>Creates a managed subscription.</summary>
    Task<ManagedSubscription> SubscribeAsync(
        ManagedSubscribeInput input,
        CancellationToken cancellationToken = default
    );

    /// <summary>Returns the managed subscription with <paramref name="id"/>.</summary>
    Task<ManagedSubscription> GetSubscriptionAsync(
        string id,
        CancellationToken cancellationToken = default
    );

    /// <summary>Lists the managed subscriptions. <paramref name="input"/> is null when the caller passed none.</summary>
    Task<ManagedSubscriptionsPage> ListSubscriptionsAsync(
        ManagedListSubscriptionsInput? input = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>Stops the managed subscription with <paramref name="id"/>.</summary>
    Task<ManagedSubscription> UnsubscribeAsync(
        string id,
        CancellationToken cancellationToken = default
    );
}

/// <summary>Transport metadata passed to <see cref="IMcpEventAdapter.CreateAdapter"/>.</summary>
public sealed class McpEventAdapterTransport
{
    /// <summary>Creates the metadata.</summary>
    public McpEventAdapterTransport(string type, string? url = null)
    {
        Type = type;
        Url = url;
    }

    /// <summary>The transport type: <c>http</c>, <c>sse</c> or <c>custom</c>.</summary>
    public string Type { get; }

    /// <summary>The configured endpoint. Null for a custom transport, which has no standard URL.</summary>
    public string? Url { get; }
}

/// <summary>The context of <see cref="IMcpEventAdapter.CreateAdapter"/>.</summary>
public sealed class McpEventAdapterContext
{
    /// <summary>Creates a context.</summary>
    public McpEventAdapterContext(McpEventAdapterTransport transport)
    {
        Transport = transport;
    }

    /// <summary>The transport metadata.</summary>
    public McpEventAdapterTransport Transport { get; }
}

/// <summary>
/// Creates bound subscription operations once per client, before the transport starts. Receives transport metadata, not
/// credentials or a live transport instance. HTTP/SSE URLs are the configured endpoints, not resolved redirect targets.
/// Maps to <c>MCPEventAdapter</c>.
/// </summary>
public interface IMcpEventAdapter
{
    /// <summary>Creates the operations.</summary>
    IMcpEventOperations CreateAdapter(McpEventAdapterContext context);
}

/// <summary>Catalog discovery uses MCP; all subscription operations use the adapter. Maps to <c>ManagedMCPEvents</c>.</summary>
public sealed class ManagedMcpEvents : IMcpEventOperations
{
    private readonly IMcpEventOperations _operations;
    private readonly Func<string?, CancellationToken, Task<ListEventsResult>> _list;

    internal ManagedMcpEvents(
        IMcpEventOperations operations,
        Func<string?, CancellationToken, Task<ListEventsResult>> list
    )
    {
        _operations = operations;
        _list = list;
    }

    /// <summary>Lists the events of the server (<c>events/list</c>).</summary>
    public Task<ListEventsResult> ListAsync(
        string? cursor = null,
        CancellationToken cancellationToken = default
    ) => _list(cursor, cancellationToken);

    /// <inheritdoc />
    public Task<ManagedSubscription> SubscribeAsync(
        ManagedSubscribeInput input,
        CancellationToken cancellationToken = default
    ) => _operations.SubscribeAsync(input, cancellationToken);

    /// <inheritdoc />
    public Task<ManagedSubscription> GetSubscriptionAsync(
        string id,
        CancellationToken cancellationToken = default
    ) => _operations.GetSubscriptionAsync(id, cancellationToken);

    /// <inheritdoc />
    public Task<ManagedSubscriptionsPage> ListSubscriptionsAsync(
        ManagedListSubscriptionsInput? input = null,
        CancellationToken cancellationToken = default
    ) => _operations.ListSubscriptionsAsync(input, cancellationToken);

    /// <inheritdoc />
    public Task<ManagedSubscription> UnsubscribeAsync(
        string id,
        CancellationToken cancellationToken = default
    ) => _operations.UnsubscribeAsync(id, cancellationToken);
}

/// <summary>Maps to the functions of <c>mcp-events-adapter.ts</c>.</summary>
public static class McpEventsAdapter
{
    /// <summary>Maps to <c>createManagedMCPEvents</c>.</summary>
    internal static ManagedMcpEvents CreateManagedMcpEvents(
        IMcpEventOperations operations,
        Func<string?, CancellationToken, Task<ListEventsResult>> list
    ) => new(operations, list);

    /// <summary>
    /// Rejects an adapter that returned no operations. Maps to <c>validateMCPEventOperations</c>; the other checks of
    /// upstream (a Promise result, a missing member) cannot happen with a typed interface.
    /// </summary>
    internal static void ValidateMcpEventOperations(IMcpEventOperations? operations)
    {
        if (operations is null)
        {
            throw new MCPClientError(
                "experimental_events.adapter.createAdapter() must return an object implementing subscribe, getSubscription, listSubscriptions, and unsubscribe."
            );
        }
    }
}
