---
title: "Vercel.AI.Mcp"
description: "Model Context Protocol client and transports."
editUrl: false
sidebar:
  label: "Vercel.AI.Mcp"
---

[API reference](/api/)

Model Context Protocol client and transports.

## Classes

| Type | Summary |
| --- | --- |
| [CallToolResults](/api/Vercel.AI.Mcp/CallToolResults/) | Normalizes MCP tools/call results, including structured-only results. |
| [HttpMcpTransport](/api/Vercel.AI.Mcp/HttpMcpTransport/) | MCP over Streamable HTTP. Posts JSON-RPC and accepts a JSON body or an SSE data: payload. |
| [JsonRpcMessages](/api/Vercel.AI.Mcp/JsonRpcMessages/) | Checks JSON-RPC 2.0 requests, notifications, results, and errors. |
| [ListEventsResult](/api/Vercel.AI.Mcp/ListEventsResult/) | The result of events/list. Maps to ListEventsResult. |
| [ManagedListSubscriptionsInput](/api/Vercel.AI.Mcp/ManagedListSubscriptionsInput/) | The input of CancellationToken). |
| [ManagedMcpEvents](/api/Vercel.AI.Mcp/ManagedMcpEvents/) | Catalog discovery uses MCP; all subscription operations use the adapter. Maps to ManagedMCPEvents. |
| [ManagedSubscribeInput](/api/Vercel.AI.Mcp/ManagedSubscribeInput/) | The input of CancellationToken). Maps to ManagedSubscribeInput. |
| [ManagedSubscription](/api/Vercel.AI.Mcp/ManagedSubscription/) | A durable watch owned by the adapter's backend, not an upstream MCP lease. Maps to ManagedSubscription. |
| [ManagedSubscriptionsPage](/api/Vercel.AI.Mcp/ManagedSubscriptionsPage/) | A page of CancellationToken). |
| [McpAppFingerprint](/api/Vercel.AI.Mcp/McpAppFingerprint/) | SHA-256 fingerprint of an MCP app resource. |
| [McpClient](/api/Vercel.AI.Mcp/McpClient/) | An MCP client. It connects to a server, keeps what the server announced, and adapts MCP tools to Tool. |
| [MCPClientError](/api/Vercel.AI.Mcp/MCPClientError/) | An MCP call failed. Carries the JSON-RPC and HTTP details when the transport has them. |
| [McpClientOptions](/api/Vercel.AI.Mcp/McpClientOptions/) | Options of CancellationToken). Maps to MCPClientConfig. |
| [McpConfiguration](/api/Vercel.AI.Mcp/McpConfiguration/) | The name, version and optional title of an MCP client or server. Maps to upstream's Configuration. |
| [McpEvent](/api/Vercel.AI.Mcp/McpEvent/) | An event delivered to a webhook. Maps to MCPEvent. |
| [McpEventAdapterContext](/api/Vercel.AI.Mcp/McpEventAdapterContext/) | The context of CreateAdapter(McpEventAdapterContext). |
| [McpEventAdapterTransport](/api/Vercel.AI.Mcp/McpEventAdapterTransport/) | Transport metadata passed to CreateAdapter(McpEventAdapterContext). |
| [McpEventArgumentsValidation](/api/Vercel.AI.Mcp/McpEventArgumentsValidation/) | The arguments of ValidateArguments. |
| [McpEventControl](/api/Vercel.AI.Mcp/McpEventControl/) | A signed control message of a webhook. Maps to MCPEventControl. |
| [McpEventDefinition](/api/Vercel.AI.Mcp/McpEventDefinition/) | The definition of one MCP event as listed by events/list. Maps to MCPEventDefinition. |
| [McpEventDelivered](/api/Vercel.AI.Mcp/McpEventDelivered/) | The arguments of OnEvent. |
| [McpEventDelivery](/api/Vercel.AI.Mcp/McpEventDelivery/) | How a webhook subscription is delivered. |
| [McpEventDeliveryInfo](/api/Vercel.AI.Mcp/McpEventDeliveryInfo/) | How a delivery appears in McpEventSubscriptionInfo: no secret. |
| [McpEventGap](/api/Vercel.AI.Mcp/McpEventGap/) | Some events are no longer available. Maps to the gap control. |
| [McpEventGapDelivered](/api/Vercel.AI.Mcp/McpEventGapDelivered/) | The arguments of OnGap. |
| [McpEventPayloadValidation](/api/Vercel.AI.Mcp/McpEventPayloadValidation/) | The arguments of ValidatePayload. |
| [McpEvents](/api/Vercel.AI.Mcp/McpEvents/) | Direct event subscriptions of a client. Maps to mcp-events.ts. |
| [McpEventsAdapter](/api/Vercel.AI.Mcp/McpEventsAdapter/) | Maps to the functions of mcp-events-adapter.ts. |
| [McpEventsConfig](/api/Vercel.AI.Mcp/McpEventsConfig/) | Experimental events: choose a private durable Store or a managed Adapter, not both. Maps to MCPEventsConfig. |
| [McpEventSignature](/api/Vercel.AI.Mcp/McpEventSignature/) | Standard Webhooks v1 signing of MCP event deliveries. Maps to mcp-event-signature.ts. |
| [McpEventSubscription](/api/Vercel.AI.Mcp/McpEventSubscription/) | Persisted privately by the application, including the signing secret. Maps to MCPEventSubscription. |
| [McpEventSubscriptionInfo](/api/Vercel.AI.Mcp/McpEventSubscriptionInfo/) | Subscription metadata safe to pass to event handlers; excludes the secret. Maps to MCPEventSubscriptionInfo. |
| [McpEventSubscriptionOptions](/api/Vercel.AI.Mcp/McpEventSubscriptionOptions/) | Identifies a stored subscription by server Id or routing Key, not both. |
| [McpEventSubscriptionPatch](/api/Vercel.AI.Mcp/McpEventSubscriptionPatch/) | The fields CancellationToken) merges into a subscription. A field that is not set is left alone. Maps to Partial<MCPEventSubscription>. |
| [McpEventTerminated](/api/Vercel.AI.Mcp/McpEventTerminated/) | The server ended the subscription. Maps to the terminated control. |
| [McpEventTerminatedDelivered](/api/Vercel.AI.Mcp/McpEventTerminatedDelivered/) | The arguments of OnTerminated. |
| [McpEventTerminationError](/api/Vercel.AI.Mcp/McpEventTerminationError/) | The error of a McpEventTerminated control. |
| [McpEventTypes](/api/Vercel.AI.Mcp/McpEventTypes/) | Event schemas, constants and parsers. Maps to mcp-event-types.ts. |
| [McpEventWebhook](/api/Vercel.AI.Mcp/McpEventWebhook/) | An HTTP handler for MCP webhook deliveries. Maps to mcp-event-webhook.ts. |
| [McpEventWebhookOptions](/api/Vercel.AI.Mcp/McpEventWebhookOptions/) | The options of Create(McpEventWebhookOptions). Maps to MCPEventWebhookOptions. |
| [McpInitializeResult](/api/Vercel.AI.Mcp/McpInitializeResult/) | The result of the initialize request, or its server/discover equivalent. Maps to upstream's InitializeResult. |
| [McpNdjson](/api/Vercel.AI.Mcp/McpNdjson/) | Newline-delimited JSON used by the upstream stdio transport. |
| [McpNdjson.Buffer](/api/Vercel.AI.Mcp/McpNdjson.Buffer/) | Buffer that reassembles newline-delimited messages split across chunks. |
| [McpToolHeaders](/api/Vercel.AI.Mcp/McpToolHeaders/) | Reads x-mcp-header annotations and encodes Mcp-Param- headers. |
| [McpToolHeaders.Binding](/api/Vercel.AI.Mcp/McpToolHeaders.Binding/) | One header bound to a tool argument path. |
| [McpToolHeaders.BindingResult](/api/Vercel.AI.Mcp/McpToolHeaders.BindingResult/) | Result of reading header bindings. |
| [McpToolSchema](/api/Vercel.AI.Mcp/McpToolSchema/) | The schemas of one MCP tool. Maps to an entry of the schemas option of client.tools(). |
| [OAuthResources](/api/Vercel.AI.Mcp/OAuthResources/) | OAuth resource URL checks from the MCP authorization helper. |
| [SseMcpTransport](/api/Vercel.AI.Mcp/SseMcpTransport/) | MCP over the legacy HTTP+SSE transport. StartAsync(CancellationToken) opens a GET event stream, waits for the endpoint event, then CancellationToken) posts JSON-RPC messages to that endpoint. Responses arrive on the stream. |
| [StdioEnvironment](/api/Vercel.AI.Mcp/StdioEnvironment/) | Environment passed to an MCP stdio child. The caller's dictionary is not modified. |
| [StdioMcpOptions](/api/Vercel.AI.Mcp/StdioMcpOptions/) | How to start an MCP stdio server. Mirrors the upstream StdioConfig. |
| [StdioMcpTransport](/api/Vercel.AI.Mcp/StdioMcpTransport/) | MCP over a child process using newline-delimited JSON-RPC messages. |
| [SubscribeEventDelivery](/api/Vercel.AI.Mcp/SubscribeEventDelivery/) | The webhook delivery of SubscribeEventOptions. |
| [SubscribeEventOptions](/api/Vercel.AI.Mcp/SubscribeEventOptions/) | The options of CancellationToken). Maps to SubscribeEventOptions. |
| [SubscribeEventResult](/api/Vercel.AI.Mcp/SubscribeEventResult/) | The result of events/subscribe. Maps to SubscribeEventResult. |

## Structs

| Type | Summary |
| --- | --- |
| [McpOptional&lt;T&gt;](/api/Vercel.AI.Mcp/McpOptional-1/) | A value that is either set (possibly to <a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null">null</a>) or not set. Maps to a TypeScript optional property where undefined and null differ, such as ttlMs. |

## Interfaces

| Type | Summary |
| --- | --- |
| [IMcpEventAdapter](/api/Vercel.AI.Mcp/IMcpEventAdapter/) | Creates bound subscription operations once per client, before the transport starts. Receives transport metadata, not credentials or a live transport instance. HTTP/SSE URLs are the configured endpoints, not resolved redirect targets. Maps to MCPEventAdapter. |
| [IMcpEventOperations](/api/Vercel.AI.Mcp/IMcpEventOperations/) | Bound to an authorized account and destination by the application. The backend owns callback provisioning, verification, persistence, renewal and cleanup. Implementations must honor the cancellation token and preserve actionable errors. Cancelling a request does not cancel an already accepted remote subscription. Maps to MCPEventOperations. |
| [IMcpEvents](/api/Vercel.AI.Mcp/IMcpEvents/) | Direct event operations of a client. Maps to MCPEvents. |
| [IMcpEventStore](/api/Vercel.AI.Mcp/IMcpEventStore/) | Use durable, private storage scoped to one MCP server and authenticated principal. CancellationToken) must atomically merge only the supplied fields. Never expose these records to a browser: Delivery.Secret authenticates webhooks. Maps to MCPEventStore. |
| [IMcpNotificationTransport](/api/Vercel.AI.Mcp/IMcpNotificationTransport/) | A transport that can send a JSON-RPC notification, which has no id and gets no response. The client sends notifications/initialized through it after initialize. It is a separate interface because IMcpTransport cannot gain members on netstandard2.0. |
| [IMcpProtocolVersionDiscoveryTransport](/api/Vercel.AI.Mcp/IMcpProtocolVersionDiscoveryTransport/) | A transport that can probe the server with server/discover before legacy initialization. Maps to the supportsProtocolVersionDiscovery and waitsForProtocolVersionDiscovery members of upstream's MCPTransport. It is a separate interface because IMcpTransport cannot gain members on netstandard2.0. |
| [IMcpTransport](/api/Vercel.AI.Mcp/IMcpTransport/) | Sends one JSON-RPC call and returns the result object. |

## Enums

| Type | Summary |
| --- | --- |
| [ManagedSubscriptionCleanupStatus](/api/Vercel.AI.Mcp/ManagedSubscriptionCleanupStatus/) | The cleanup state of a stopped ManagedSubscription. |
| [ManagedSubscriptionStatus](/api/Vercel.AI.Mcp/ManagedSubscriptionStatus/) | The state of a ManagedSubscription. |
| [McpEventSubscriptionStatus](/api/Vercel.AI.Mcp/McpEventSubscriptionStatus/) | The state of a stored subscription. |
| [McpRedirectMode](/api/Vercel.AI.Mcp/McpRedirectMode/) | How SseMcpTransport treats an HTTP redirect (upstream's redirect: 'follow' \| 'error'). |
