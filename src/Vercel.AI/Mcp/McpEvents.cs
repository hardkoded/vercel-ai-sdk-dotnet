// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Vercel.AI.Mcp;

/// <summary>Direct event subscriptions of a client. Maps to <c>mcp-events.ts</c>.</summary>
public static class McpEvents
{
    /// <summary>The query parameter that routes a webhook delivery to its subscription. Maps to <c>MCP_EVENT_CALLBACK_KEY</c>.</summary>
    public const string McpEventCallbackKey = "mcp_event_subscription";

    private const long MaxSafeInteger = 9007199254740991;

    /// <summary>Creates the direct event operations over <paramref name="request"/>. Maps to <c>createMCPEvents</c>.</summary>
    internal static IMcpEvents CreateMcpEvents(
        Func<string, JsonObject?, CancellationToken, Task<JsonElement>> request,
        IMcpEventStore? store = null,
        Func<McpEventArgumentsValidation, CancellationToken, Task>? validateArguments = null
    ) => new DirectMcpEvents(request, store, validateArguments);

    private static void ThrowParse(Exception error) =>
        throw new MCPClientError("Failed to parse server response", cause: error);

    private sealed class DirectMcpEvents : IMcpEvents
    {
        private readonly Func<string, JsonObject?, CancellationToken, Task<JsonElement>> _request;
        private readonly IMcpEventStore? _store;
        private readonly Func<
            McpEventArgumentsValidation,
            CancellationToken,
            Task
        >? _validateArguments;

        public DirectMcpEvents(
            Func<string, JsonObject?, CancellationToken, Task<JsonElement>> request,
            IMcpEventStore? store,
            Func<McpEventArgumentsValidation, CancellationToken, Task>? validateArguments
        )
        {
            _request = request;
            _store = store;
            _validateArguments = validateArguments;
        }

        public async Task<ListEventsResult> ListAsync(
            string? cursor = null,
            CancellationToken cancellationToken = default
        )
        {
            var parameters = cursor is null ? null : new JsonObject { ["cursor"] = cursor };
            var result = await _request("events/list", parameters, cancellationToken)
                .ConfigureAwait(false);
            try
            {
                return McpEventTypes.ParseListEventsResult(result);
            }
            catch (FormatException error)
            {
                ThrowParse(error);
                throw;
            }
        }

        public async Task<SubscribeEventResult> SubscribeAsync(
            SubscribeEventOptions options,
            CancellationToken cancellationToken = default
        )
        {
            if (options is null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            var storage = GetStore();
            var delivery = options.Delivery;
            var url = new Uri(delivery.Url, UriKind.Absolute);
            var localHttp =
                delivery.AllowInsecureLocalhost
                && url.Scheme == "http"
                && (url.Host == "127.0.0.1" || url.Host == "[::1]");
            if (
                (url.Scheme != "https" && !localHttp)
                || url.UserInfo.Length > 0
                || url.Fragment.Length > 1
            )
            {
                throw new MCPClientError(
                    "MCP event callback URLs must use HTTPS without credentials or fragments"
                );
            }

            if (delivery.Mode != "webhook")
            {
                throw new MCPClientError("Only webhook event delivery is supported");
            }

            var ttlMs = options.TtlMs;
            var maxAgeMs = options.MaxAgeMs;
            if (
                (ttlMs.IsSet && ttlMs.Value is { } ttl && (ttl > MaxSafeInteger || ttl <= 0))
                || (maxAgeMs is { } maxAge && (maxAge > MaxSafeInteger || maxAge < 0))
            )
            {
                throw new MCPClientError("Invalid MCP event subscription lifetime or replay age");
            }

            string? pageCursor = null;
            var visited = new HashSet<string>(StringComparer.Ordinal);
            McpEventDefinition? definition = null;
            do
            {
                var page = await ListAsync(pageCursor, cancellationToken).ConfigureAwait(false);
                definition = page.Events.FirstOrDefault(item => item.Name == options.Name);
                if (definition is not null)
                {
                    break;
                }

                pageCursor = page.NextCursor;
                if (pageCursor is not null && !visited.Add(pageCursor))
                {
                    throw new MCPClientError("Repeated MCP events pagination cursor");
                }
            } while (pageCursor is not null);

            if (definition is null)
            {
                throw new MCPClientError("Unknown MCP event: " + options.Name);
            }

            if (!definition.Delivery.Contains("webhook"))
            {
                throw new MCPClientError(
                    "MCP event " + options.Name + " does not support webhook delivery"
                );
            }

            var args = options.Arguments ?? [];
            if (_validateArguments is not null)
            {
                await _validateArguments(
                        new McpEventArgumentsValidation(definition, args),
                        cancellationToken
                    )
                    .ConfigureAwait(false);
            }

            var secret = delivery.Secret ?? McpEventSignature.CreateMcpEventSecret();
            McpEventSignature.DecodeMcpEventSecret(secret);

            // A routing key is available before the server-derived subscription ID.
            // Persist it and the secret before the server attempts callback verification.
            var key = Guid.NewGuid().ToString();
            var subscription = new McpEventSubscription
            {
                Key = key,
                Name = options.Name,
                Arguments = (JsonObject)args.DeepClone(),
                Definition = definition,
                Delivery = new McpEventDelivery(
                    SetSearchParam(url, McpEventCallbackKey, key),
                    secret
                ),
                Cursor = options.Cursor,
                Truncated = false,
                TtlMs = ttlMs,
                MaxAgeMs = maxAgeMs,
                Status = McpEventSubscriptionStatus.Pending,
            };
            await storage.SetAsync(subscription, cancellationToken).ConfigureAwait(false);
            // Retain pending state on errors: a timed-out request may have registered
            // the callback remotely. Recover or unsubscribe using the stored key.
            return await SubscribeStoredAsync(subscription, cancellationToken)
                .ConfigureAwait(false);
        }

        public async Task<SubscribeEventResult> RefreshAsync(
            McpEventSubscriptionOptions options,
            CancellationToken cancellationToken = default
        )
        {
            var subscription = await GetSubscriptionAsync(options, cancellationToken)
                .ConfigureAwait(false);
            // Deliveries must retry until the renewed expiration is persisted.
            // Retain pending state on errors, as the server may have renewed already.
            await GetStore()
                .UpdateAsync(
                    subscription.Key,
                    new McpEventSubscriptionPatch { Status = McpEventSubscriptionStatus.Pending },
                    cancellationToken
                )
                .ConfigureAwait(false);
            return await SubscribeStoredAsync(subscription, cancellationToken)
                .ConfigureAwait(false);
        }

        public async Task UnsubscribeAsync(
            McpEventSubscriptionOptions options,
            CancellationToken cancellationToken = default
        )
        {
            var subscription = await GetSubscriptionAsync(options, cancellationToken)
                .ConfigureAwait(false);
            await _request(
                    "events/unsubscribe",
                    new JsonObject
                    {
                        ["name"] = subscription.Name,
                        ["arguments"] = subscription.Arguments.DeepClone(),
                        ["delivery"] = new JsonObject
                        {
                            ["mode"] = "webhook",
                            ["url"] = subscription.Delivery.Url,
                        },
                    },
                    cancellationToken
                )
                .ConfigureAwait(false);
            await GetStore().DeleteAsync(subscription.Key, cancellationToken).ConfigureAwait(false);
        }

        private IMcpEventStore GetStore() =>
            _store
            ?? throw new MCPClientError(
                "Configure experimental_events.store to manage direct event subscriptions"
            );

        private async Task<McpEventSubscription> GetSubscriptionAsync(
            McpEventSubscriptionOptions options,
            CancellationToken cancellationToken
        )
        {
            var storage = GetStore();
            var subscription =
                options.Id is not null
                    ? await storage
                        .GetByIdAsync(options.Id, cancellationToken)
                        .ConfigureAwait(false)
                : options.Key is null ? null
                : await storage.GetAsync(options.Key, cancellationToken).ConfigureAwait(false);
            return subscription
                ?? throw new MCPClientError(
                    "Unknown MCP event subscription: " + (options.Id ?? options.Key)
                );
        }

        private async Task<SubscribeEventResult> SubscribeStoredAsync(
            McpEventSubscription subscription,
            CancellationToken cancellationToken
        )
        {
            var parameters = new JsonObject
            {
                ["name"] = subscription.Name,
                ["arguments"] = subscription.Arguments.DeepClone(),
                ["delivery"] = new JsonObject
                {
                    ["mode"] = subscription.Delivery.Mode,
                    ["url"] = subscription.Delivery.Url,
                    ["secret"] = subscription.Delivery.Secret,
                },
                ["cursor"] = subscription.Cursor,
            };
            if (subscription.TtlMs.IsSet)
            {
                parameters["ttlMs"] = subscription.TtlMs.Value;
            }

            if (subscription.MaxAgeMs is { } maxAgeMs)
            {
                parameters["maxAgeMs"] = maxAgeMs;
            }

            var raw = await _request("events/subscribe", parameters, cancellationToken)
                .ConfigureAwait(false);
            SubscribeEventResult result;
            try
            {
                result = McpEventTypes.ParseSubscribeEventResult(raw);
            }
            catch (FormatException error)
            {
                ThrowParse(error);
                throw;
            }

            await GetStore()
                .UpdateAsync(
                    subscription.Key,
                    new McpEventSubscriptionPatch
                    {
                        Id = result.Id,
                        RefreshBefore = result.RefreshBefore,
                        Cursor = result.Cursor,
                        Truncated = result.Truncated,
                        Status = McpEventSubscriptionStatus.Active,
                    },
                    cancellationToken
                )
                .ConfigureAwait(false);
            return result;
        }
    }

    /// <summary>Sets a query parameter like <c>URL.searchParams.set</c> and returns <c>URL.href</c>.</summary>
    private static string SetSearchParam(Uri url, string name, string value)
    {
        var pairs = new List<KeyValuePair<string, string>>();
        var query = url.Query;
        if (query.Length > 1)
        {
            foreach (var part in query.Substring(1).Split('&'))
            {
                if (part.Length == 0)
                {
                    continue;
                }

                var index = part.IndexOf('=');
                var pairName = index < 0 ? part : part.Substring(0, index);
                var pairValue = index < 0 ? string.Empty : part.Substring(index + 1);
                pairs.Add(new KeyValuePair<string, string>(Decode(pairName), Decode(pairValue)));
            }
        }

        var replaced = false;
        var result = new List<KeyValuePair<string, string>>();
        foreach (var pair in pairs)
        {
            if (pair.Key != name)
            {
                result.Add(pair);
            }
            else if (!replaced)
            {
                replaced = true;
                result.Add(new KeyValuePair<string, string>(name, value));
            }
        }

        if (!replaced)
        {
            result.Add(new KeyValuePair<string, string>(name, value));
        }

        var builder = new UriBuilder(url)
        {
            Query = string.Join(
                "&",
                result.Select(pair => FormEncode(pair.Key) + "=" + FormEncode(pair.Value))
            ),
        };
        return builder.Uri.AbsoluteUri;
    }

    internal static string Decode(string value) => Uri.UnescapeDataString(value.Replace('+', ' '));

    private static string FormEncode(string value)
    {
        var builder = new StringBuilder();
        foreach (var b in Encoding.UTF8.GetBytes(value))
        {
            var c = (char)b;
            if (
                (c >= 'a' && c <= 'z')
                || (c >= 'A' && c <= 'Z')
                || (c >= '0' && c <= '9')
                || c is '*' or '-' or '.' or '_'
            )
            {
                builder.Append(c);
            }
            else if (c == ' ')
            {
                builder.Append('+');
            }
            else
            {
                builder.Append('%').Append(((int)b).ToString("X2", CultureInfo.InvariantCulture));
            }
        }

        return builder.ToString();
    }
}
