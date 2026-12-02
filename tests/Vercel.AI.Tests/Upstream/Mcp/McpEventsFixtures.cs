// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Mcp;

namespace Vercel.AI.Tests.Upstream.Mcp;

/// <summary>Port of <c>__fixtures__/mcp-events.ts</c>.</summary>
internal static class McpEventsFixtures
{
    public static McpEventDefinition EventDefinition { get; } =
        new()
        {
            Name = "comment.created",
            Description = "A new document comment",
            Delivery = ["webhook"],
            InputSchema = JsonDocument
                .Parse(
                    "{\"type\":\"object\",\"properties\":{\"document_id\":{\"type\":\"string\"}},\"required\":[\"document_id\"],\"additionalProperties\":false}"
                )
                .RootElement.Clone(),
            PayloadSchema = JsonDocument
                .Parse(
                    "{\"type\":\"object\",\"properties\":{\"text\":{\"type\":\"string\"}},\"required\":[\"text\"],\"additionalProperties\":false}"
                )
                .RootElement.Clone(),
        };

    /// <summary>Port of <c>signedRequest</c>. Signs independently of the implementation.</summary>
    public static HttpRequestMessage SignedRequest(
        McpEventSubscription subscription,
        JsonNode? value,
        string id = "evt_1",
        string? timestamp = null,
        string? secret = null,
        string? body = null
    )
    {
        timestamp ??= DateTimeOffset
            .UtcNow.ToUnixTimeSeconds()
            .ToString(System.Globalization.CultureInfo.InvariantCulture);
        secret ??= subscription.Delivery.Secret;
        body ??= value?.ToJsonString() ?? "null";
        using var hmac = new HMACSHA256(Convert.FromBase64String(secret.Substring(6)));
        var signature = Convert.ToBase64String(
            hmac.ComputeHash(Encoding.UTF8.GetBytes(id + "." + timestamp + "." + body))
        );
        var request = new HttpRequestMessage(HttpMethod.Post, subscription.Delivery.Url)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        request.Headers.TryAddWithoutValidation("webhook-id", id);
        request.Headers.TryAddWithoutValidation("webhook-timestamp", timestamp);
        request.Headers.TryAddWithoutValidation("webhook-signature", "v1," + signature);
        request.Headers.TryAddWithoutValidation(
            "X-MCP-Subscription-Id",
            subscription.Id ?? "sub_1"
        );
        return request;
    }
}

/// <summary>Port of <c>MemoryEventStore</c> of <c>__fixtures__/mcp-events.ts</c>.</summary>
internal sealed class MemoryEventStore : IMcpEventStore
{
    public Dictionary<string, McpEventSubscription> Records { get; } = [];

    public Task<McpEventSubscription?> GetAsync(
        string key,
        CancellationToken cancellationToken = default
    ) => Task.FromResult(Records.TryGetValue(key, out var value) ? value.Clone() : null);

    public Task<McpEventSubscription?> GetByIdAsync(
        string id,
        CancellationToken cancellationToken = default
    ) => Task.FromResult(Records.Values.FirstOrDefault(value => value.Id == id)?.Clone());

    public Task SetAsync(
        McpEventSubscription subscription,
        CancellationToken cancellationToken = default
    )
    {
        Records[subscription.Key] = subscription.Clone();
        return Task.CompletedTask;
    }

    public Task UpdateAsync(
        string key,
        McpEventSubscriptionPatch patch,
        CancellationToken cancellationToken = default
    )
    {
        if (!Records.TryGetValue(key, out var existing))
        {
            throw new InvalidOperationException("Unknown subscription");
        }

        patch.ApplyTo(existing);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(string key, CancellationToken cancellationToken = default)
    {
        Records.Remove(key);
        return Task.CompletedTask;
    }
}
