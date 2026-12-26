// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Mcp;

/// <summary>The arguments of <see cref="McpEventWebhookOptions.ValidatePayload"/>.</summary>
public sealed class McpEventPayloadValidation
{
    /// <summary>Creates the arguments.</summary>
    public McpEventPayloadValidation(McpEventDefinition definition, JsonObject data)
    {
        Definition = definition;
        Data = data;
    }

    /// <summary>The definition of the event.</summary>
    public McpEventDefinition Definition { get; }

    /// <summary>The event data.</summary>
    public JsonObject Data { get; }
}

/// <summary>The arguments of <see cref="McpEventWebhookOptions.OnEvent"/>.</summary>
public sealed class McpEventDelivered
{
    /// <summary>Creates the arguments.</summary>
    public McpEventDelivered(McpEventSubscriptionInfo subscription, McpEvent @event)
    {
        Subscription = subscription;
        Event = @event;
    }

    /// <summary>The subscription.</summary>
    public McpEventSubscriptionInfo Subscription { get; }

    /// <summary>The event.</summary>
    public McpEvent Event { get; }
}

/// <summary>The arguments of <see cref="McpEventWebhookOptions.OnGap"/>.</summary>
public sealed class McpEventGapDelivered
{
    /// <summary>Creates the arguments.</summary>
    public McpEventGapDelivered(
        McpEventSubscriptionInfo subscription,
        string messageId,
        McpEventGap gap
    )
    {
        Subscription = subscription;
        MessageId = messageId;
        Gap = gap;
    }

    /// <summary>The subscription.</summary>
    public McpEventSubscriptionInfo Subscription { get; }

    /// <summary>The <c>webhook-id</c> of the delivery.</summary>
    public string MessageId { get; }

    /// <summary>The gap.</summary>
    public McpEventGap Gap { get; }
}

/// <summary>The arguments of <see cref="McpEventWebhookOptions.OnTerminated"/>.</summary>
public sealed class McpEventTerminatedDelivered
{
    /// <summary>Creates the arguments.</summary>
    public McpEventTerminatedDelivered(
        McpEventSubscriptionInfo subscription,
        string messageId,
        McpEventTerminated termination
    )
    {
        Subscription = subscription;
        MessageId = messageId;
        Termination = termination;
    }

    /// <summary>The subscription.</summary>
    public McpEventSubscriptionInfo Subscription { get; }

    /// <summary>The <c>webhook-id</c> of the delivery.</summary>
    public string MessageId { get; }

    /// <summary>The termination.</summary>
    public McpEventTerminated Termination { get; }
}

/// <summary>The options of <see cref="McpEventWebhook.Create"/>. Maps to <c>MCPEventWebhookOptions</c>.</summary>
public sealed class McpEventWebhookOptions
{
    /// <summary>The store that holds the subscriptions, including the signing secrets.</summary>
    public IMcpEventStore Store { get; set; } = null!;

    /// <summary>
    /// Optionally validate event data using an application schema or the server's <c>payloadSchema</c>. Throw to reject
    /// the payload with 400 before <see cref="OnEvent"/> runs. The event envelope and signature are always checked.
    /// </summary>
    public Func<McpEventPayloadValidation, CancellationToken, Task>? ValidatePayload { get; set; }

    /// <summary>
    /// Resolve only after durable acceptance or successful processing. Deliveries may be duplicated or reordered;
    /// deduplicate by subscription ID + event ID. Throw to return 503 so the server can retry. The helper does not run agents.
    /// </summary>
    public Func<McpEventDelivered, CancellationToken, Task> OnEvent { get; set; } = null!;

    /// <summary>
    /// Handles a signed replay gap: some events are no longer available. Reconcile application state or notify the agent,
    /// then resolve after durable acceptance. The helper saves the fresh cursor and truncated flag; delivery continues.
    /// Throw to return 503 without changing saved state. Deduplicate by subscription ID + message ID.
    /// </summary>
    public Func<McpEventGapDelivered, CancellationToken, Task>? OnGap { get; set; }

    /// <summary>
    /// Handles signed termination: the server has ended the subscription. Inspect the termination error and notify the
    /// agent, then resolve after durable acceptance. The helper removes the saved subscription after this callback
    /// succeeds. Throw to return 503 without changing saved state. Deduplicate by subscription ID + message ID.
    /// </summary>
    public Func<McpEventTerminatedDelivered, CancellationToken, Task>? OnTerminated { get; set; }

    /// <summary>Called with each error the handler turns into a 400 or 503.</summary>
    public Action<Exception>? OnError { get; set; }

    /// <summary>The clock for the timestamp tolerance and the expiration. .NET-only test seam that maps to vitest's fake <c>Date</c>.</summary>
    internal Func<DateTimeOffset>? Now { get; set; }
}

/// <summary>An HTTP handler for MCP webhook deliveries. Maps to <c>mcp-event-webhook.ts</c>.</summary>
public static class McpEventWebhook
{
    private const int MaxBodyBytes = 256 * 1024;

    /// <summary>
    /// Creates an <see cref="HttpRequestMessage"/> to <see cref="HttpResponseMessage"/> handler for MCP webhook deliveries.
    /// Mount it at the callback URL before subscribing. Verification is enabled automatically using the pending delivery
    /// secret saved by the client's subscribe method. Maps to <c>createMCPEventWebhook</c>.
    /// </summary>
    public static Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> Create(
        McpEventWebhookOptions options
    )
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        return (request, cancellationToken) => HandleAsync(options, request, cancellationToken);
    }

    private static HttpResponseMessage Status(int status) => new((HttpStatusCode)status);

    private static async Task<HttpResponseMessage> HandleAsync(
        McpEventWebhookOptions options,
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        if (request.Method != HttpMethod.Post)
        {
            var response = Status(405);
            response.Content = new ByteArrayContent([]);
            response.Content.Headers.Allow.Add("POST");
            return response;
        }

        var contentType = request.Content?.Headers.ContentType?.MediaType;
        if (
            !string.Equals(
                contentType?.Trim(),
                "application/json",
                StringComparison.OrdinalIgnoreCase
            )
        )
        {
            return Status(415);
        }

        if (request.Content?.Headers.ContentLength is { } declared && declared > MaxBodyBytes)
        {
            return Status(413);
        }

        try
        {
            var key = GetQueryParam(request.RequestUri, McpEvents.McpEventCallbackKey);
            var id = request.Headers.TryGetValues("X-MCP-Subscription-Id", out var ids)
                ? string.Join(",", ids)
                : null;
            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(id))
            {
                return Status(401);
            }

            var subscription = await options
                .Store.GetAsync(key!, cancellationToken)
                .ConfigureAwait(false);
            if (subscription is null || (subscription.Id is not null && subscription.Id != id))
            {
                return Status(401);
            }

            // Bound streamed bodies too; Content-Length is optional and untrusted.
            if (request.Content is null)
            {
                return Status(400);
            }

            byte[] body;
            using (var stream = await request.Content.ReadAsStreamAsync().ConfigureAwait(false))
            using (var buffer = new MemoryStream())
            {
                var chunk = new byte[8192];
                int read;
                while (
                    (
                        read = await stream
                            .ReadAsync(chunk, 0, chunk.Length, cancellationToken)
                            .ConfigureAwait(false)
                    ) > 0
                )
                {
                    if (buffer.Length + read > MaxBodyBytes)
                    {
                        return Status(413);
                    }

                    buffer.Write(chunk, 0, read);
                }

                body = buffer.ToArray();
            }

            if (
                !McpEventSignature.VerifyMcpEventSignature(
                    request.Headers,
                    body,
                    subscription.Delivery.Secret,
                    options.Now?.Invoke()
                )
            )
            {
                return Status(401);
            }

            JsonDocument parsed;
            try
            {
                parsed = JsonStrings.ParseDocument(new UTF8Encoding(false, true).GetString(body));
            }
            catch (Exception error) when (error is JsonException or DecoderFallbackException)
            {
                return Status(400);
            }

            using (parsed)
            {
                var value = parsed.RootElement;
                McpEventControl? control = null;
                if (
                    value.ValueKind == JsonValueKind.Object
                    && value.TryGetProperty("type", out var type)
                )
                {
                    if (
                        type.ValueKind == JsonValueKind.String
                        && type.GetStringValue() == "verification"
                    )
                    {
                        if (
                            !value.TryGetProperty("challenge", out var challenge)
                            || challenge.ValueKind != JsonValueKind.String
                            || challenge.GetStringValue()!.Length == 0
                        )
                        {
                            return Status(400);
                        }

                        var verified = new HttpResponseMessage(HttpStatusCode.OK)
                        {
                            Content = new StringContent(
                                new JsonObject
                                {
                                    ["challenge"] = challenge.GetStringValue(),
                                }.StringifyJson(),
                                Encoding.UTF8,
                                "application/json"
                            ),
                        };
                        return verified;
                    }

                    if (!McpEventTypes.TryParseControl(value, out control))
                    {
                        return Status(400);
                    }
                }

                // Servers can POST before a subscribe or refresh response is persisted.
                // Events and gaps must retry until the ID and renewed expiration are saved.
                // A verified termination for a known ID can end a pending renewal too:
                // access may have been revoked, so renewal can no longer succeed.
                if (
                    subscription.Id is null
                    || (
                        subscription.Status != McpEventSubscriptionStatus.Active
                        && control is not McpEventTerminated
                    )
                )
                {
                    return Status(503);
                }

                var info = new McpEventSubscriptionInfo
                {
                    Id = subscription.Id,
                    Name = subscription.Name,
                    Arguments = subscription.Arguments,
                    Delivery = new McpEventDeliveryInfo(subscription.Delivery.Url),
                    RefreshBefore = subscription.RefreshBefore,
                };
                if (control is not null)
                {
                    var messageId = request.Headers.GetValues("webhook-id").First();
                    if (control is McpEventGap gap)
                    {
                        if (options.OnGap is not null)
                        {
                            await options
                                .OnGap(
                                    new McpEventGapDelivered(info, messageId, gap),
                                    cancellationToken
                                )
                                .ConfigureAwait(false);
                        }

                        await options
                            .Store.UpdateAsync(
                                subscription.Key,
                                new McpEventSubscriptionPatch
                                {
                                    Cursor = gap.Cursor,
                                    Truncated = true,
                                },
                                cancellationToken
                            )
                            .ConfigureAwait(false);
                    }
                    else
                    {
                        if (options.OnTerminated is not null)
                        {
                            await options
                                .OnTerminated(
                                    new McpEventTerminatedDelivered(
                                        info,
                                        messageId,
                                        (McpEventTerminated)control
                                    ),
                                    cancellationToken
                                )
                                .ConfigureAwait(false);
                        }

                        await options
                            .Store.DeleteAsync(subscription.Key, cancellationToken)
                            .ConfigureAwait(false);
                    }

                    return Status(204);
                }

                if (
                    subscription.RefreshBefore is not null
                    && DateTimeOffset.Parse(
                        subscription.RefreshBefore,
                        CultureInfo.InvariantCulture
                    ) <= (options.Now?.Invoke() ?? DateTimeOffset.UtcNow)
                )
                {
                    return Status(410);
                }

                if (
                    !McpEventTypes.TryParseEvent(value, out var @event)
                    || @event!.Name != subscription.Name
                )
                {
                    return Status(400);
                }

                try
                {
                    if (options.ValidatePayload is not null)
                    {
                        await options
                            .ValidatePayload(
                                new McpEventPayloadValidation(subscription.Definition, @event.Data),
                                cancellationToken
                            )
                            .ConfigureAwait(false);
                    }
                }
                catch (Exception error) when (error is not OperationCanceledException)
                {
                    options.OnError?.Invoke(error);
                    return Status(400);
                }

                await options
                    .OnEvent(new McpEventDelivered(info, @event), cancellationToken)
                    .ConfigureAwait(false);
                if (@event.HasCursor)
                {
                    await options
                        .Store.UpdateAsync(
                            subscription.Key,
                            new McpEventSubscriptionPatch { Cursor = @event.Cursor },
                            cancellationToken
                        )
                        .ConfigureAwait(false);
                }

                return Status(204);
            }
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            options.OnError?.Invoke(error);
            return Status(503);
        }
    }

    private static string? GetQueryParam(Uri? url, string name)
    {
        if (url is null)
        {
            return null;
        }

        var query = url.IsAbsoluteUri ? url.Query : string.Empty;
        if (query.Length <= 1)
        {
            return null;
        }

        foreach (var part in query.Substring(1).Split('&'))
        {
            var index = part.IndexOf('=');
            var pairName = McpEvents.Decode(index < 0 ? part : part.Substring(0, index));
            if (pairName == name)
            {
                return index < 0 ? string.Empty : McpEvents.Decode(part.Substring(index + 1));
            }
        }

        return null;
    }
}
