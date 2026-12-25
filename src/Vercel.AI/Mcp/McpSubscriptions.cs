// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Mcp;

/// <summary>
/// The change notifications a <c>subscriptions/listen</c> request asks for, or the subset the server agreed to honor.
/// Maps to upstream's <c>SubscriptionFilter</c>.
/// </summary>
public sealed class McpSubscriptionFilter
{
    /// <summary>Asks for <c>notifications/tools/list_changed</c>. Maps to <c>toolsListChanged</c>.</summary>
    public bool? ToolsListChanged { get; set; }

    /// <summary>Asks for <c>notifications/prompts/list_changed</c>. Maps to <c>promptsListChanged</c>.</summary>
    public bool? PromptsListChanged { get; set; }

    /// <summary>Asks for <c>notifications/resources/list_changed</c>. Maps to <c>resourcesListChanged</c>.</summary>
    public bool? ResourcesListChanged { get; set; }

    /// <summary>The URIs to receive <c>notifications/resources/updated</c> for. Maps to <c>resourceSubscriptions</c>.</summary>
    public IReadOnlyList<string>? ResourceSubscriptions { get; set; }

    internal JsonObject ToJson()
    {
        var json = new JsonObject();
        if (ToolsListChanged is { } tools)
        {
            json["toolsListChanged"] = tools;
        }

        if (PromptsListChanged is { } prompts)
        {
            json["promptsListChanged"] = prompts;
        }

        if (ResourcesListChanged is { } resources)
        {
            json["resourcesListChanged"] = resources;
        }

        if (ResourceSubscriptions is { } uris)
        {
            var array = new JsonArray();
            foreach (var uri in uris)
            {
                array.Add(uri);
            }

            json["resourceSubscriptions"] = array;
        }

        return json;
    }

    /// <summary>Parses a filter. Returns false when a known property has the wrong type. Maps to <c>SubscriptionFilterSchema</c>.</summary>
    internal static bool TryParse(JsonElement element, out McpSubscriptionFilter? filter)
    {
        filter = null;
        if (element.ValueKind != JsonValueKind.Object)
        {
            return false;
        }

        var parsed = new McpSubscriptionFilter();
        foreach (var property in element.EnumerateObject())
        {
            var kind = property.Value.ValueKind;
            switch (property.Name)
            {
                case "toolsListChanged" or "promptsListChanged" or "resourcesListChanged":
                    if (kind is not (JsonValueKind.True or JsonValueKind.False))
                    {
                        return false;
                    }

                    var flag = kind == JsonValueKind.True;
                    if (property.Name == "toolsListChanged")
                    {
                        parsed.ToolsListChanged = flag;
                    }
                    else if (property.Name == "promptsListChanged")
                    {
                        parsed.PromptsListChanged = flag;
                    }
                    else
                    {
                        parsed.ResourcesListChanged = flag;
                    }

                    break;
                case "resourceSubscriptions":
                    if (
                        kind != JsonValueKind.Array
                        || property
                            .Value.EnumerateArray()
                            .Any(v => v.ValueKind != JsonValueKind.String)
                    )
                    {
                        return false;
                    }

                    parsed.ResourceSubscriptions = property
                        .Value.EnumerateArray()
                        .Select(v => v.GetStringValue()!)
                        .ToList();
                    break;
            }
        }

        filter = parsed;
        return true;
    }
}

/// <summary>
/// A change notification routed to a subscription: <c>notifications/tools/list_changed</c>, <c>notifications/prompts/list_changed</c>,
/// <c>notifications/resources/list_changed</c> or <c>notifications/resources/updated</c> (which carries <c>uri</c> in its parameters).
/// Maps to upstream's <c>MCPSubscriptionNotification</c>.
/// </summary>
public sealed class McpSubscriptionNotification
{
    /// <summary>Creates a notification.</summary>
    public McpSubscriptionNotification(string method, JsonRpcNotificationParams? parameters = null)
    {
        Method = method;
        Params = parameters;
    }

    /// <summary>The notification method.</summary>
    public string Method { get; }

    /// <summary>The notification parameters, when the server sent them.</summary>
    public JsonRpcNotificationParams? Params { get; }
}

/// <summary>How a subscription ended. Maps to upstream's <c>MCPSubscriptionCloseResult</c>.</summary>
public sealed class McpSubscriptionCloseResult
{
    /// <summary>Creates a result.</summary>
    public McpSubscriptionCloseResult(bool graceful, string? reason = null, Exception? error = null)
    {
        Graceful = graceful;
        Reason = reason;
        Error = error;
    }

    /// <summary>True when the server ended the subscription with a terminal result.</summary>
    public bool Graceful { get; }

    /// <summary>Why the subscription ended, when the server cancelled it or the client closed it.</summary>
    public string? Reason { get; }

    /// <summary>The error that ended the subscription, for example a dropped connection.</summary>
    public Exception? Error { get; }
}

/// <summary>An acknowledged <c>subscriptions/listen</c> subscription. Maps to upstream's <c>MCPSubscription</c>.</summary>
public sealed class McpSubscription
{
    private readonly Func<Task> _close;

    internal McpSubscription(
        int id,
        McpSubscriptionFilter notifications,
        Task<McpSubscriptionCloseResult> closed,
        Func<Task> close
    )
    {
        Id = id;
        Notifications = notifications;
        Closed = closed;
        _close = close;
    }

    /// <summary>The JSON-RPC id of the <c>subscriptions/listen</c> request, which is the <c>subscriptionId</c> of its notifications.</summary>
    public int Id { get; }

    /// <summary>The subset of the requested notifications the server agreed to honor.</summary>
    public McpSubscriptionFilter Notifications { get; }

    /// <summary>Completes when the subscription ends, with how it ended. It never faults.</summary>
    public Task<McpSubscriptionCloseResult> Closed { get; }

    /// <summary>
    /// Closes the subscription. It closes the HTTP stream, or sends <c>notifications/cancelled</c> on a transport that does.
    /// Calling it again is harmless. Maps to <c>close</c>.
    /// </summary>
    public Task CloseAsync() => _close();
}
