// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Vercel.AI.Mcp;

/// <summary>
/// A value that is either set (possibly to <see langword="null"/>) or not set. Maps to a TypeScript optional property
/// where <c>undefined</c> and <c>null</c> differ, such as <c>ttlMs</c>.
/// </summary>
public readonly struct McpOptional<T> : IEquatable<McpOptional<T>>
{
    private readonly T _value;

    /// <summary>Creates a set value.</summary>
    public McpOptional(T value)
    {
        _value = value;
        IsSet = true;
    }

    /// <summary>Whether a value was set.</summary>
    public bool IsSet { get; }

    /// <summary>The value. Default of <typeparamref name="T"/> when it is not set.</summary>
    public T Value => _value;

    /// <summary>Sets a value.</summary>
    public static implicit operator McpOptional<T>(T value) => new(value);

    /// <summary>Compares two optional values.</summary>
    public static bool operator ==(McpOptional<T> left, McpOptional<T> right) => left.Equals(right);

    /// <summary>Compares two optional values.</summary>
    public static bool operator !=(McpOptional<T> left, McpOptional<T> right) =>
        !left.Equals(right);

    /// <inheritdoc />
    public bool Equals(McpOptional<T> other) =>
        IsSet == other.IsSet && EqualityComparer<T>.Default.Equals(_value, other._value);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is McpOptional<T> other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() =>
        IsSet ? EqualityComparer<T>.Default.GetHashCode(_value!) : 0;
}

/// <summary>The definition of one MCP event as listed by <c>events/list</c>. Maps to <c>MCPEventDefinition</c>.</summary>
public sealed class McpEventDefinition
{
    /// <summary>The event name. Not empty.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The description, if the server sent one.</summary>
    public string? Description { get; set; }

    /// <summary>The delivery modes: <c>webhook</c>, <c>poll</c> or <c>push</c>. At least one.</summary>
    public IReadOnlyList<string> Delivery { get; set; } = [];

    /// <summary>JSON Schema (an object or a boolean) of the subscription arguments.</summary>
    public JsonElement InputSchema { get; set; }

    /// <summary>JSON Schema (an object or a boolean) of the event data.</summary>
    public JsonElement PayloadSchema { get; set; }

    /// <summary>The members the server sent that this type does not model.</summary>
    public JsonObject AdditionalProperties { get; set; } = [];

    /// <summary>Converts the definition to the JSON the server sent.</summary>
    public JsonObject ToJson()
    {
        var json = (JsonObject)AdditionalProperties.DeepClone();
        json["name"] = Name;
        if (Description is not null)
        {
            json["description"] = Description;
        }

        json["delivery"] = new JsonArray(
            Delivery.Select(mode => (JsonNode?)JsonValue.Create(mode)).ToArray()
        );
        json["inputSchema"] = McpEventTypes.ToNode(InputSchema);
        json["payloadSchema"] = McpEventTypes.ToNode(PayloadSchema);
        return json;
    }
}

/// <summary>The result of <c>events/list</c>. Maps to <c>ListEventsResult</c>.</summary>
public sealed class ListEventsResult
{
    /// <summary>The events of this page.</summary>
    public IReadOnlyList<McpEventDefinition> Events { get; set; } = [];

    /// <summary>The cursor of the next page, if there is one.</summary>
    public string? NextCursor { get; set; }
}

/// <summary>The result of <c>events/subscribe</c>. Maps to <c>SubscribeEventResult</c>.</summary>
public sealed class SubscribeEventResult
{
    /// <summary>The subscription ID the server derived. Not empty.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>When the subscription must be refreshed, as an ISO 8601 date time with offset. Null when it never expires.</summary>
    public string? RefreshBefore { get; set; }

    /// <summary>The replay cursor. Null when the server sent none.</summary>
    public string? Cursor { get; set; }

    /// <summary>Whether events were dropped before the cursor.</summary>
    public bool Truncated { get; set; }
}

/// <summary>An event delivered to a webhook. Maps to <c>MCPEvent</c>.</summary>
public sealed class McpEvent
{
    /// <summary>The event ID. Not empty.</summary>
    public string EventId { get; set; } = string.Empty;

    /// <summary>The event name. Not empty.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The event time, as an ISO 8601 date time with offset.</summary>
    public string Timestamp { get; set; } = string.Empty;

    /// <summary>The event data.</summary>
    public JsonObject Data { get; set; } = [];

    /// <summary>The cursor after this event. Null when the server sent <c>null</c>; see <see cref="HasCursor"/>.</summary>
    public string? Cursor { get; set; }

    /// <summary>Whether the delivery carried a <c>cursor</c> member, even a null one. Maps to <c>cursor !== undefined</c>.</summary>
    public bool HasCursor { get; set; }

    /// <summary>The members the server sent that this type does not model.</summary>
    public JsonObject AdditionalProperties { get; set; } = [];
}

/// <summary>A signed control message of a webhook. Maps to <c>MCPEventControl</c>.</summary>
public abstract class McpEventControl
{
    private protected McpEventControl() { }

    /// <summary>The control type: <c>gap</c> or <c>terminated</c>.</summary>
    public abstract string Type { get; }
}

/// <summary>Some events are no longer available. Maps to the <c>gap</c> control.</summary>
public sealed class McpEventGap : McpEventControl
{
    /// <summary>Creates a gap control.</summary>
    public McpEventGap(string cursor)
    {
        Cursor = cursor;
    }

    /// <inheritdoc />
    public override string Type => "gap";

    /// <summary>The fresh cursor.</summary>
    public string Cursor { get; }

    /// <summary>Always true: the replay was truncated.</summary>
    public bool Truncated => true;
}

/// <summary>The server ended the subscription. Maps to the <c>terminated</c> control.</summary>
public sealed class McpEventTerminated : McpEventControl
{
    /// <summary>Creates a terminated control.</summary>
    public McpEventTerminated(McpEventTerminationError error)
    {
        Error = error;
    }

    /// <inheritdoc />
    public override string Type => "terminated";

    /// <summary>Why the subscription ended.</summary>
    public McpEventTerminationError Error { get; }
}

/// <summary>The error of a <see cref="McpEventTerminated"/> control.</summary>
public sealed class McpEventTerminationError
{
    /// <summary>Creates an error.</summary>
    public McpEventTerminationError(int code, string message, JsonElement? data = null)
    {
        Code = code;
        Message = message;
        Data = data;
    }

    /// <summary>The code.</summary>
    public int Code { get; }

    /// <summary>The message.</summary>
    public string Message { get; }

    /// <summary>The data, if the server sent some.</summary>
    public JsonElement? Data { get; }
}

/// <summary>How a webhook subscription is delivered.</summary>
public sealed class McpEventDelivery
{
    /// <summary>Creates a webhook delivery.</summary>
    public McpEventDelivery(string url, string secret)
    {
        Url = url;
        Secret = secret;
    }

    /// <summary>The delivery mode. Always <c>webhook</c>.</summary>
    public string Mode => "webhook";

    /// <summary>The callback URL.</summary>
    public string Url { get; }

    /// <summary>The signing secret. Never expose it.</summary>
    public string Secret { get; }
}

/// <summary>How a delivery appears in <see cref="McpEventSubscriptionInfo"/>: no secret.</summary>
public sealed class McpEventDeliveryInfo
{
    /// <summary>Creates a delivery info.</summary>
    public McpEventDeliveryInfo(string url)
    {
        Url = url;
    }

    /// <summary>The delivery mode. Always <c>webhook</c>.</summary>
    public string Mode => "webhook";

    /// <summary>The callback URL.</summary>
    public string Url { get; }
}

/// <summary>The state of a stored subscription.</summary>
public enum McpEventSubscriptionStatus
{
    /// <summary>The server has not confirmed the subscription yet.</summary>
    Pending,

    /// <summary>The server confirmed the subscription.</summary>
    Active,
}

/// <summary>Persisted privately by the application, including the signing secret. Maps to <c>MCPEventSubscription</c>.</summary>
public sealed class McpEventSubscription
{
    /// <summary>The routing key, available before the server-derived ID.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>The server-derived subscription ID. Null while the subscription is pending.</summary>
    public string? Id { get; set; }

    /// <summary>The event name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The subscription arguments.</summary>
    public JsonObject Arguments { get; set; } = [];

    /// <summary>The definition the server listed for the event.</summary>
    public McpEventDefinition Definition { get; set; } = new();

    /// <summary>The webhook delivery, including the secret.</summary>
    public McpEventDelivery Delivery { get; set; } = new(string.Empty, string.Empty);

    /// <summary>When the subscription must be refreshed. Null when it never expires; unset before the server answered.</summary>
    public string? RefreshBefore { get; set; }

    /// <summary>The replay cursor.</summary>
    public string? Cursor { get; set; }

    /// <summary>Whether the replay was truncated.</summary>
    public bool Truncated { get; set; }

    /// <summary>The requested lifetime in milliseconds. Set to null for no expiration.</summary>
    public McpOptional<long?> TtlMs { get; set; }

    /// <summary>The maximum age of replayed events in milliseconds.</summary>
    public long? MaxAgeMs { get; set; }

    /// <summary>The status.</summary>
    public McpEventSubscriptionStatus Status { get; set; }

    /// <summary>Returns a deep copy.</summary>
    public McpEventSubscription Clone() =>
        new()
        {
            Key = Key,
            Id = Id,
            Name = Name,
            Arguments = (JsonObject)Arguments.DeepClone(),
            Definition = new McpEventDefinition
            {
                Name = Definition.Name,
                Description = Definition.Description,
                Delivery = [.. Definition.Delivery],
                InputSchema =
                    Definition.InputSchema.ValueKind == JsonValueKind.Undefined
                        ? default
                        : Definition.InputSchema.Clone(),
                PayloadSchema =
                    Definition.PayloadSchema.ValueKind == JsonValueKind.Undefined
                        ? default
                        : Definition.PayloadSchema.Clone(),
                AdditionalProperties = (JsonObject)Definition.AdditionalProperties.DeepClone(),
            },
            Delivery = new McpEventDelivery(Delivery.Url, Delivery.Secret),
            RefreshBefore = RefreshBefore,
            Cursor = Cursor,
            Truncated = Truncated,
            TtlMs = TtlMs,
            MaxAgeMs = MaxAgeMs,
            Status = Status,
        };
}

/// <summary>
/// The fields <see cref="IMcpEventStore.UpdateAsync"/> merges into a subscription. A field that is not set is left alone.
/// Maps to <c>Partial&lt;MCPEventSubscription&gt;</c>.
/// </summary>
public sealed class McpEventSubscriptionPatch
{
    /// <summary>The new ID.</summary>
    public McpOptional<string?> Id { get; set; }

    /// <summary>The new refresh deadline.</summary>
    public McpOptional<string?> RefreshBefore { get; set; }

    /// <summary>The new cursor.</summary>
    public McpOptional<string?> Cursor { get; set; }

    /// <summary>The new truncated flag.</summary>
    public McpOptional<bool> Truncated { get; set; }

    /// <summary>The new status.</summary>
    public McpOptional<McpEventSubscriptionStatus> Status { get; set; }

    /// <summary>Merges the fields that are set into <paramref name="subscription"/>.</summary>
    public void ApplyTo(McpEventSubscription subscription)
    {
        if (subscription is null)
        {
            throw new ArgumentNullException(nameof(subscription));
        }

        if (Id.IsSet)
        {
            subscription.Id = Id.Value;
        }

        if (RefreshBefore.IsSet)
        {
            subscription.RefreshBefore = RefreshBefore.Value;
        }

        if (Cursor.IsSet)
        {
            subscription.Cursor = Cursor.Value;
        }

        if (Truncated.IsSet)
        {
            subscription.Truncated = Truncated.Value;
        }

        if (Status.IsSet)
        {
            subscription.Status = Status.Value;
        }
    }
}

/// <summary>Subscription metadata safe to pass to event handlers; excludes the secret. Maps to <c>MCPEventSubscriptionInfo</c>.</summary>
public sealed class McpEventSubscriptionInfo
{
    /// <summary>The subscription ID.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>The event name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The subscription arguments.</summary>
    public JsonObject Arguments { get; set; } = [];

    /// <summary>The delivery, without the secret.</summary>
    public McpEventDeliveryInfo Delivery { get; set; } = new(string.Empty);

    /// <summary>When the subscription must be refreshed. Null when it never expires.</summary>
    public string? RefreshBefore { get; set; }
}

/// <summary>
/// Use durable, private storage scoped to one MCP server and authenticated principal. <see cref="UpdateAsync"/> must
/// atomically merge only the supplied fields. Never expose these records to a browser: <c>Delivery.Secret</c>
/// authenticates webhooks. Maps to <c>MCPEventStore</c>.
/// </summary>
public interface IMcpEventStore
{
    /// <summary>Returns the subscription with <paramref name="key"/>, or null.</summary>
    Task<McpEventSubscription?> GetAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>Returns the subscription with the server-derived <paramref name="id"/>, or null.</summary>
    Task<McpEventSubscription?> GetByIdAsync(
        string id,
        CancellationToken cancellationToken = default
    );

    /// <summary>Stores a subscription.</summary>
    Task SetAsync(McpEventSubscription subscription, CancellationToken cancellationToken = default);

    /// <summary>Atomically merges the fields of <paramref name="patch"/> into the subscription with <paramref name="key"/>.</summary>
    Task UpdateAsync(
        string key,
        McpEventSubscriptionPatch patch,
        CancellationToken cancellationToken = default
    );

    /// <summary>Deletes the subscription with <paramref name="key"/>.</summary>
    Task DeleteAsync(string key, CancellationToken cancellationToken = default);
}

/// <summary>The arguments of <see cref="McpEventsConfig.ValidateArguments"/>.</summary>
public sealed class McpEventArgumentsValidation
{
    /// <summary>Creates the arguments.</summary>
    public McpEventArgumentsValidation(McpEventDefinition definition, JsonObject arguments)
    {
        Definition = definition;
        Arguments = arguments;
    }

    /// <summary>The definition of the event.</summary>
    public McpEventDefinition Definition { get; }

    /// <summary>The subscription arguments.</summary>
    public JsonObject Arguments { get; }
}

/// <summary>
/// Experimental events: choose a private durable <see cref="Store"/> or a managed <see cref="Adapter"/>, not both.
/// Maps to <c>MCPEventsConfig</c>.
/// </summary>
public sealed class McpEventsConfig
{
    /// <summary>A private durable store for direct event subscriptions.</summary>
    public IMcpEventStore? Store { get; set; }

    /// <summary>
    /// Optionally validate subscription arguments using an application schema or the server's <c>inputSchema</c>.
    /// Throw to reject before persisting or subscribing. Only with <see cref="Store"/>.
    /// </summary>
    public Func<
        McpEventArgumentsValidation,
        CancellationToken,
        Task
    >? ValidateArguments { get; set; }

    /// <summary>A managed adapter that owns subscriptions.</summary>
    public IMcpEventAdapter? Adapter { get; set; }
}

/// <summary>The webhook delivery of <see cref="SubscribeEventOptions"/>.</summary>
public sealed class SubscribeEventDelivery
{
    /// <summary>The delivery mode. Only <c>webhook</c> is supported.</summary>
    public string Mode { get; set; } = "webhook";

    /// <summary>HTTPS callback served by <see cref="McpEventWebhook.Create"/> before subscribing.</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>Development only: allow HTTP callbacks to literal loopback addresses.</summary>
    public bool AllowInsecureLocalhost { get; set; }

    /// <summary>Generated securely when omitted; persisted before the subscribe request.</summary>
    public string? Secret { get; set; }
}

/// <summary>The options of <see cref="IMcpEvents.SubscribeAsync"/>. Maps to <c>SubscribeEventOptions</c>.</summary>
public sealed class SubscribeEventOptions
{
    /// <summary>The event name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The subscription arguments. Default empty.</summary>
    public JsonObject? Arguments { get; set; }

    /// <summary>The webhook delivery.</summary>
    public SubscribeEventDelivery Delivery { get; set; } = new();

    /// <summary>The cursor to resume from. Default null.</summary>
    public string? Cursor { get; set; }

    /// <summary>The subscription lifetime in milliseconds. Set to null for no expiration. Omitted when not set.</summary>
    public McpOptional<long?> TtlMs { get; set; }

    /// <summary>The maximum age of replayed events in milliseconds.</summary>
    public long? MaxAgeMs { get; set; }
}

/// <summary>Identifies a stored subscription by server <see cref="Id"/> or routing <see cref="Key"/>, not both.</summary>
public sealed class McpEventSubscriptionOptions
{
    /// <summary>The server-derived ID.</summary>
    public string? Id { get; set; }

    /// <summary>The routing key.</summary>
    public string? Key { get; set; }
}

/// <summary>Direct event operations of a client. Maps to <c>MCPEvents</c>.</summary>
public interface IMcpEvents
{
    /// <summary>Lists the events of the server (<c>events/list</c>).</summary>
    Task<ListEventsResult> ListAsync(
        string? cursor = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>Subscribes to an event with webhook delivery (<c>events/subscribe</c>).</summary>
    Task<SubscribeEventResult> SubscribeAsync(
        SubscribeEventOptions options,
        CancellationToken cancellationToken = default
    );

    /// <summary>Renews a stored subscription (<c>events/subscribe</c>).</summary>
    Task<SubscribeEventResult> RefreshAsync(
        McpEventSubscriptionOptions options,
        CancellationToken cancellationToken = default
    );

    /// <summary>Ends a stored subscription (<c>events/unsubscribe</c>).</summary>
    Task UnsubscribeAsync(
        McpEventSubscriptionOptions options,
        CancellationToken cancellationToken = default
    );
}

/// <summary>Event schemas, constants and parsers. Maps to <c>mcp-event-types.ts</c>.</summary>
public static class McpEventTypes
{
    /// <summary>Extension identifier for MCP Events (SEP-3415). Maps to <c>MCP_EVENTS_EXTENSION_NAME</c>.</summary>
    public const string McpEventsExtensionName = "io.modelcontextprotocol/events";

    private static readonly Regex IsoDateTime = new(
        @"^\d{4}-(0[1-9]|1[0-2])-(0[1-9]|[12]\d|3[01])T([01]\d|2[0-3]):[0-5]\d(:[0-5]\d(\.\d+)?)?(Z|[+-]([01]\d|2[0-3]):?[0-5]\d)\z",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    internal static JsonNode? ToNode(JsonElement element) =>
        element.ValueKind == JsonValueKind.Undefined ? null : JsonNode.Parse(element.GetRawText());

    internal static bool IsIsoDateTime(string value) =>
        IsoDateTime.IsMatch(value)
        && DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    /// <summary>Parses a <c>events/list</c> result. Maps to <c>ListEventsResultSchema</c>.</summary>
    internal static ListEventsResult ParseListEventsResult(JsonElement result)
    {
        var obj = RequireObject(result, "result");
        var events = new List<McpEventDefinition>();
        foreach (var item in RequireArray(obj, "events"))
        {
            events.Add(ParseDefinition(item));
        }

        return new ListEventsResult
        {
            Events = events,
            NextCursor = OptionalString(obj, "nextCursor"),
        };
    }

    /// <summary>Parses a <c>events/subscribe</c> result. Maps to <c>SubscribeEventResultSchema</c>.</summary>
    internal static SubscribeEventResult ParseSubscribeEventResult(JsonElement result)
    {
        var obj = RequireObject(result, "result");
        var id = RequireString(obj, "id");
        if (id.Length == 0)
        {
            throw new FormatException("id must not be empty");
        }

        if (!obj.TryGetProperty("refreshBefore", out var refreshBefore))
        {
            throw new FormatException("refreshBefore is required");
        }

        string? refresh = null;
        if (refreshBefore.ValueKind == JsonValueKind.String)
        {
            refresh = refreshBefore.GetString()!;
            if (!IsIsoDateTime(refresh))
            {
                throw new FormatException("refreshBefore must be an ISO date time with offset");
            }
        }
        else if (refreshBefore.ValueKind != JsonValueKind.Null)
        {
            throw new FormatException("refreshBefore must be a string or null");
        }

        if (
            !obj.TryGetProperty("truncated", out var truncated)
            || truncated.ValueKind is not (JsonValueKind.True or JsonValueKind.False)
        )
        {
            throw new FormatException("truncated must be a boolean");
        }

        return new SubscribeEventResult
        {
            Id = id,
            RefreshBefore = refresh,
            Cursor = OptionalString(obj, "cursor"),
            Truncated = truncated.GetBoolean(),
        };
    }

    /// <summary>Parses an event delivery. Maps to <c>MCPEventSchema</c>.</summary>
    internal static bool TryParseEvent(JsonElement value, out McpEvent? parsed)
    {
        parsed = null;
        try
        {
            var obj = RequireObject(value, "event");
            var eventId = RequireString(obj, "eventId");
            var name = RequireString(obj, "name");
            var timestamp = RequireString(obj, "timestamp");
            if (
                eventId.Length == 0
                || name.Length == 0
                || !IsIsoDateTime(timestamp)
                || !obj.TryGetProperty("data", out var data)
                || data.ValueKind != JsonValueKind.Object
            )
            {
                return false;
            }

            var hasCursor = obj.TryGetProperty("cursor", out var cursorElement);
            string? cursor = null;
            if (hasCursor && cursorElement.ValueKind == JsonValueKind.String)
            {
                cursor = cursorElement.GetString();
            }
            else if (hasCursor && cursorElement.ValueKind != JsonValueKind.Null)
            {
                return false;
            }

            var additional = new JsonObject();
            foreach (var property in obj.EnumerateObject())
            {
                if (property.Name is not ("eventId" or "name" or "timestamp" or "data" or "cursor"))
                {
                    additional[property.Name] = JsonNode.Parse(property.Value.GetRawText());
                }
            }

            parsed = new McpEvent
            {
                EventId = eventId,
                Name = name,
                Timestamp = timestamp,
                Data = (JsonObject)JsonNode.Parse(data.GetRawText())!,
                Cursor = cursor,
                HasCursor = hasCursor,
                AdditionalProperties = additional,
            };
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    /// <summary>Parses a control message. Maps to <c>MCPEventControlSchema</c>.</summary>
    internal static bool TryParseControl(JsonElement value, out McpEventControl? parsed)
    {
        parsed = null;
        try
        {
            var obj = RequireObject(value, "control");
            switch (RequireString(obj, "type"))
            {
                case "gap":
                    parsed = new McpEventGap(RequireString(obj, "cursor"));
                    return true;
                case "terminated":
                    if (
                        !obj.TryGetProperty("error", out var error)
                        || error.ValueKind != JsonValueKind.Object
                        || !error.TryGetProperty("code", out var code)
                        || code.ValueKind != JsonValueKind.Number
                        || !code.TryGetInt32(out var codeValue)
                    )
                    {
                        return false;
                    }

                    JsonElement? data = null;
                    if (
                        error.TryGetProperty("data", out var dataElement)
                        && dataElement.ValueKind
                            is not (JsonValueKind.Null or JsonValueKind.Undefined)
                    )
                    {
                        data = dataElement.Clone();
                    }

                    parsed = new McpEventTerminated(
                        new McpEventTerminationError(
                            codeValue,
                            RequireString(error, "message"),
                            data
                        )
                    );
                    return true;
                default:
                    return false;
            }
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static McpEventDefinition ParseDefinition(JsonElement element)
    {
        var obj = RequireObject(element, "event definition");
        var name = RequireString(obj, "name");
        if (name.Length == 0)
        {
            throw new FormatException("name must not be empty");
        }

        var modes = new List<string>();
        foreach (var mode in RequireArray(obj, "delivery"))
        {
            if (
                mode.ValueKind != JsonValueKind.String
                || mode.GetString() is not ("webhook" or "poll" or "push")
            )
            {
                throw new FormatException("delivery must contain webhook, poll or push");
            }

            modes.Add(mode.GetString()!);
        }

        if (modes.Count == 0)
        {
            throw new FormatException("delivery must not be empty");
        }

        var additional = new JsonObject();
        foreach (var property in obj.EnumerateObject())
        {
            if (
                property.Name
                is not ("name" or "description" or "delivery" or "inputSchema" or "payloadSchema")
            )
            {
                additional[property.Name] = JsonNode.Parse(property.Value.GetRawText());
            }
        }

        return new McpEventDefinition
        {
            Name = name,
            Description = OptionalString(obj, "description"),
            Delivery = modes,
            InputSchema = RequireSchema(obj, "inputSchema"),
            PayloadSchema = RequireSchema(obj, "payloadSchema"),
            AdditionalProperties = additional,
        };
    }

    private static JsonElement RequireSchema(JsonElement obj, string name)
    {
        if (
            !obj.TryGetProperty(name, out var value)
            || value.ValueKind
                is not (JsonValueKind.Object or JsonValueKind.True or JsonValueKind.False)
        )
        {
            throw new FormatException(name + " must be an object or a boolean");
        }

        return value.Clone();
    }

    private static JsonElement RequireObject(JsonElement element, string name)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            throw new FormatException(name + " must be an object");
        }

        return element;
    }

    private static IEnumerable<JsonElement> RequireArray(JsonElement obj, string name)
    {
        if (!obj.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.Array)
        {
            throw new FormatException(name + " must be an array");
        }

        return value.EnumerateArray();
    }

    private static string RequireString(JsonElement obj, string name)
    {
        if (!obj.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.String)
        {
            throw new FormatException(name + " must be a string");
        }

        return value.GetString()!;
    }

    private static string? OptionalString(JsonElement obj, string name)
    {
        if (!obj.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.String)
        {
            throw new FormatException(name + " must be a string");
        }

        return value.GetString();
    }
}
