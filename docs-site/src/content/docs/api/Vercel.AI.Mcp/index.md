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
| [AuthorizationServerMetadata](/api/Vercel.AI.Mcp/AuthorizationServerMetadata/) | Authorization server metadata, either OAuthMetadata or OpenIdProviderDiscoveryMetadata. Maps to AuthorizationServerMetadata. |
| [AuthorizationServerMismatchError](/api/Vercel.AI.Mcp/AuthorizationServerMismatchError/) | The authorization server does not match the one that issued the stored credentials. |
| [CallToolResults](/api/Vercel.AI.Mcp/CallToolResults/) | Normalizes MCP tools/call results, including structured-only results. |
| [HttpMcpTransport](/api/Vercel.AI.Mcp/HttpMcpTransport/) | MCP over Streamable HTTP. SendAsync(JsonElement, CancellationToken) posts JSON-RPC messages and accepts a JSON body or an SSE stream. Unless the negotiated protocol is the stateless one, the transport also keeps the mcp-session-id of the server and opens an inbound GET event stream for server messages. Maps to upstream's HttpMCPTransport. |
| [InvalidClientError](/api/Vercel.AI.Mcp/InvalidClientError/) | OAuth invalid_client. |
| [InvalidGrantError](/api/Vercel.AI.Mcp/InvalidGrantError/) | OAuth invalid_grant. |
| [JsonRpcMessages](/api/Vercel.AI.Mcp/JsonRpcMessages/) | Checks JSON-RPC 2.0 requests, notifications, results, and errors. |
| [JsonRpcNotification](/api/Vercel.AI.Mcp/JsonRpcNotification/) | A JSON-RPC notification the server sent. Maps to upstream's JSONRPCNotification. |
| [JsonRpcNotificationParams](/api/Vercel.AI.Mcp/JsonRpcNotificationParams/) | The params of a JSON-RPC notification. Maps to upstream's NotificationParams: an extensible object with an optional object-valued \_meta. |
| [ListEventsResult](/api/Vercel.AI.Mcp/ListEventsResult/) | The result of events/list. Maps to ListEventsResult. |
| [ManagedListSubscriptionsInput](/api/Vercel.AI.Mcp/ManagedListSubscriptionsInput/) | The input of ListSubscriptionsAsync(ManagedListSubscriptionsInput, CancellationToken). |
| [ManagedMcpEvents](/api/Vercel.AI.Mcp/ManagedMcpEvents/) | Catalog discovery uses MCP; all subscription operations use the adapter. Maps to ManagedMCPEvents. |
| [ManagedSubscribeInput](/api/Vercel.AI.Mcp/ManagedSubscribeInput/) | The input of SubscribeAsync(ManagedSubscribeInput, CancellationToken). Maps to ManagedSubscribeInput. |
| [ManagedSubscription](/api/Vercel.AI.Mcp/ManagedSubscription/) | A durable watch owned by the adapter's backend, not an upstream MCP lease. Maps to ManagedSubscription. |
| [ManagedSubscriptionsPage](/api/Vercel.AI.Mcp/ManagedSubscriptionsPage/) | A page of ListSubscriptionsAsync(ManagedListSubscriptionsInput, CancellationToken). |
| [McpAppFingerprint](/api/Vercel.AI.Mcp/McpAppFingerprint/) | SHA-256 fingerprint of an MCP app resource. |
| [McpAppResource](/api/Vercel.AI.Mcp/McpAppResource/) | HTML and metadata needed by a host to render an MCP App. Maps to MCPAppResource. |
| [McpAppResourceCsp](/api/Vercel.AI.Mcp/McpAppResourceCsp/) | Content security policy metadata requested by an MCP App resource. Maps to MCPAppResourceCSP. |
| [McpAppResourceMeta](/api/Vercel.AI.Mcp/McpAppResourceMeta/) | Host rendering metadata from an MCP App resource. Maps to MCPAppResourceMeta. |
| [McpApps](/api/Vercel.AI.Mcp/McpApps/) | Helpers for MCP Apps. Maps to mcp-apps.ts. |
| [McpAppToolMeta](/api/Vercel.AI.Mcp/McpAppToolMeta/) | Normalized \_meta.ui metadata from an MCP tool definition. Maps to MCPAppToolMeta. |
| [McpClient](/api/Vercel.AI.Mcp/McpClient/) | An MCP client. It connects to a server, keeps what the server announced, and adapts MCP tools to Tool. |
| [McpClientCapabilities](/api/Vercel.AI.Mcp/McpClientCapabilities/) | Client capabilities to advertise to the server. Maps to ClientCapabilities. |
| [MCPClientError](/api/Vercel.AI.Mcp/MCPClientError/) | An MCP call failed. Carries the JSON-RPC and HTTP details when the transport has them. |
| [MCPClientOAuthError](/api/Vercel.AI.Mcp/MCPClientOAuthError/) | An error occurred with the MCP client within the OAuth flow. Maps to MCPClientOAuthError. |
| [McpClientOptions](/api/Vercel.AI.Mcp/McpClientOptions/) | Options of ConnectAsync(IMcpTransport, McpClientOptions, CancellationToken). Maps to MCPClientConfig. |
| [McpCompleteParams](/api/Vercel.AI.Mcp/McpCompleteParams/) | The parameters of completion/complete. Maps to CompleteRequestParams. |
| [McpCompleteResult](/api/Vercel.AI.Mcp/McpCompleteResult/) | The result of completion/complete. Maps to CompleteResult. |
| [McpCompletionReference](/api/Vercel.AI.Mcp/McpCompletionReference/) | A reference to a prompt or a resource template to complete. Maps to ref of CompleteRequestParams. |
| [McpConfiguration](/api/Vercel.AI.Mcp/McpConfiguration/) | The name, version and optional title of an MCP client or server. Maps to upstream's Configuration. |
| [McpElicitationCapability](/api/Vercel.AI.Mcp/McpElicitationCapability/) | The elicitation capability a client advertises. Maps to ElicitationCapability. |
| [McpElicitationRequest](/api/Vercel.AI.Mcp/McpElicitationRequest/) | An elicitation/create request from the server. Maps to ElicitationRequest. |
| [McpElicitResult](/api/Vercel.AI.Mcp/McpElicitResult/) | The answer to an elicitation/create request. Maps to ElicitResult. |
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
| [McpEventSubscriptionPatch](/api/Vercel.AI.Mcp/McpEventSubscriptionPatch/) | The fields UpdateAsync(string, McpEventSubscriptionPatch, CancellationToken) merges into a subscription. A field that is not set is left alone. Maps to Partial&lt;MCPEventSubscription&gt;. |
| [McpEventTerminated](/api/Vercel.AI.Mcp/McpEventTerminated/) | The server ended the subscription. Maps to the terminated control. |
| [McpEventTerminatedDelivered](/api/Vercel.AI.Mcp/McpEventTerminatedDelivered/) | The arguments of OnTerminated. |
| [McpEventTerminationError](/api/Vercel.AI.Mcp/McpEventTerminationError/) | The error of a McpEventTerminated control. |
| [McpEventTypes](/api/Vercel.AI.Mcp/McpEventTypes/) | Event schemas, constants and parsers. Maps to mcp-event-types.ts. |
| [McpEventWebhook](/api/Vercel.AI.Mcp/McpEventWebhook/) | An HTTP handler for MCP webhook deliveries. Maps to mcp-event-webhook.ts. |
| [McpEventWebhookOptions](/api/Vercel.AI.Mcp/McpEventWebhookOptions/) | The options of Create(McpEventWebhookOptions). Maps to MCPEventWebhookOptions. |
| [McpGetPromptResult](/api/Vercel.AI.Mcp/McpGetPromptResult/) | The result of prompts/get. Maps to GetPromptResult. |
| [McpInitializeResult](/api/Vercel.AI.Mcp/McpInitializeResult/) | The result of the initialize request, or its server/discover equivalent. Maps to upstream's InitializeResult. |
| [McpListPromptsResult](/api/Vercel.AI.Mcp/McpListPromptsResult/) | The result of prompts/list. Maps to ListPromptsResult. |
| [McpListResourcesResult](/api/Vercel.AI.Mcp/McpListResourcesResult/) | The result of resources/list. Maps to ListResourcesResult. |
| [McpListResourceTemplatesResult](/api/Vercel.AI.Mcp/McpListResourceTemplatesResult/) | The result of resources/templates/list. Maps to ListResourceTemplatesResult. |
| [McpListToolsResult](/api/Vercel.AI.Mcp/McpListToolsResult/) | A page of tool definitions. Maps to ListToolsResult. |
| [McpNdjson](/api/Vercel.AI.Mcp/McpNdjson/) | Newline-delimited JSON used by the upstream stdio transport. |
| [McpNdjson.Buffer](/api/Vercel.AI.Mcp/McpNdjson.Buffer/) | Buffer that reassembles newline-delimited messages split across chunks. |
| [McpPrompt](/api/Vercel.AI.Mcp/McpPrompt/) | A prompt the server offers. Maps to Prompt. |
| [McpPromptArgument](/api/Vercel.AI.Mcp/McpPromptArgument/) | An argument of a prompt. Maps to PromptArgument. |
| [McpPromptContent](/api/Vercel.AI.Mcp/McpPromptContent/) | The content of a prompt message: text, image, audio, resource link or embedded resource. Maps to the content of PromptMessage. |
| [McpPromptMessage](/api/Vercel.AI.Mcp/McpPromptMessage/) | A message of a prompt. Maps to PromptMessage. |
| [McpReadResourceResult](/api/Vercel.AI.Mcp/McpReadResourceResult/) | The result of resources/read. Maps to ReadResourceResult. |
| [McpRequestOptions](/api/Vercel.AI.Mcp/McpRequestOptions/) | Options that bound or cancel one MCP request. Maps to RequestOptions. |
| [McpResource](/api/Vercel.AI.Mcp/McpResource/) | A resource the server can read. Maps to Resource. |
| [McpResourceContents](/api/Vercel.AI.Mcp/McpResourceContents/) | One entry of the contents of a resources/read result. Maps to the resource contents of ReadResourceResult. |
| [McpResourceTemplate](/api/Vercel.AI.Mcp/McpResourceTemplate/) | A resource template. Maps to ResourceTemplate. |
| [McpSubscription](/api/Vercel.AI.Mcp/McpSubscription/) | An acknowledged subscriptions/listen subscription. Maps to upstream's MCPSubscription. |
| [McpSubscriptionCloseResult](/api/Vercel.AI.Mcp/McpSubscriptionCloseResult/) | How a subscription ended. Maps to upstream's MCPSubscriptionCloseResult. |
| [McpSubscriptionFilter](/api/Vercel.AI.Mcp/McpSubscriptionFilter/) | The change notifications a subscriptions/listen request asks for, or the subset the server agreed to honor. Maps to upstream's SubscriptionFilter. |
| [McpSubscriptionNotification](/api/Vercel.AI.Mcp/McpSubscriptionNotification/) | A change notification routed to a subscription: notifications/tools/list_changed, notifications/prompts/list_changed, notifications/resources/list_changed or notifications/resources/updated (which carries uri in its parameters). Maps to upstream's MCPSubscriptionNotification. |
| [McpTool](/api/Vercel.AI.Mcp/McpTool/) | A tool definition from tools/list. Maps to MCPTool. |
| [McpToolAnnotations](/api/Vercel.AI.Mcp/McpToolAnnotations/) | Behavior hints of an MCP tool. Maps to the annotations of MCPTool. |
| [McpToolHeaders](/api/Vercel.AI.Mcp/McpToolHeaders/) | Reads x-mcp-header annotations and encodes Mcp-Param-\* headers. |
| [McpToolHeaders.Binding](/api/Vercel.AI.Mcp/McpToolHeaders.Binding/) | One header bound to a tool argument path. |
| [McpToolHeaders.BindingResult](/api/Vercel.AI.Mcp/McpToolHeaders.BindingResult/) | Result of reading header bindings. |
| [McpTools](/api/Vercel.AI.Mcp/McpTools/) | Creates tools from MCP tool definitions. Maps to create-mcp-tools.ts. |
| [McpToolSchema](/api/Vercel.AI.Mcp/McpToolSchema/) | The schemas of one MCP tool. Maps to an entry of the schemas option of client.tools(). |
| [OAuth](/api/Vercel.AI.Mcp/OAuth/) | The OAuth client of the MCP SDK. Maps to the functions exported by oauth.ts. |
| [OAuthAuthorizationServerInformation](/api/Vercel.AI.Mcp/OAuthAuthorizationServerInformation/) | Authorization server the stored credentials are bound to. Maps to OAuthAuthorizationServerInformation. |
| [OAuthClientInformation](/api/Vercel.AI.Mcp/OAuthClientInformation/) | OAuth client credentials. Maps to OAuthClientInformationSchema. |
| [OAuthClientInformationFull](/api/Vercel.AI.Mcp/OAuthClientInformationFull/) | Client credentials together with the client metadata they were registered with. Maps to OAuthClientInformationFullSchema. |
| [OAuthClientMetadata](/api/Vercel.AI.Mcp/OAuthClientMetadata/) | OAuth client metadata for dynamic registration (RFC 7591). Maps to OAuthClientMetadataSchema. |
| [OAuthErrors](/api/Vercel.AI.Mcp/OAuthErrors/) | Maps an OAuth error code to its error type. Maps to OAUTH_ERRORS. |
| [OAuthInvalidationContext](/api/Vercel.AI.Mcp/OAuthInvalidationContext/) | The token generation a credential invalidation targets. Maps to the context argument of invalidateCredentials. |
| [OAuthMetadata](/api/Vercel.AI.Mcp/OAuthMetadata/) | OAuth 2.0 authorization server metadata (RFC 8414). Maps to OAuthMetadataSchema. |
| [OAuthProtectedResourceMetadata](/api/Vercel.AI.Mcp/OAuthProtectedResourceMetadata/) | OAuth 2.0 Protected Resource Metadata (RFC 9728). Maps to OAuthProtectedResourceMetadataSchema. |
| [OAuthResources](/api/Vercel.AI.Mcp/OAuthResources/) | OAuth resource URL checks from the MCP authorization helper. |
| [OAuthTokens](/api/Vercel.AI.Mcp/OAuthTokens/) | OAuth 2.1 token response. Maps to OAuthTokensSchema. |
| [OpenIdProviderDiscoveryMetadata](/api/Vercel.AI.Mcp/OpenIdProviderDiscoveryMetadata/) | OpenID Connect Discovery 1.0 provider metadata, which may include the OAuth 2.0 code_challenge_methods_supported field. Maps to OpenIdProviderDiscoveryMetadataSchema. |
| [ProgressNotification](/api/Vercel.AI.Mcp/ProgressNotification/) | A notifications/progress notification. Maps to ProgressNotification. |
| [ProgressNotificationParams](/api/Vercel.AI.Mcp/ProgressNotificationParams/) | The params of a notifications/progress notification. Maps to ProgressNotificationParams. |
| [ProgressToken](/api/Vercel.AI.Mcp/ProgressToken/) | A token that ties notifications/progress notifications to a request. A string or an integer. Maps to ProgressToken. |
| [ServerError](/api/Vercel.AI.Mcp/ServerError/) | OAuth server_error. |
| [SseMcpTransport](/api/Vercel.AI.Mcp/SseMcpTransport/) | MCP over the legacy HTTP+SSE transport. StartAsync(CancellationToken) opens a GET event stream, waits for the endpoint event, then SendAsync(JsonElement, CancellationToken) posts JSON-RPC messages to that endpoint. Responses arrive on the stream. |
| [StdioEnvironment](/api/Vercel.AI.Mcp/StdioEnvironment/) | Environment passed to an MCP stdio child. The caller's dictionary is not modified. |
| [StdioMcpOptions](/api/Vercel.AI.Mcp/StdioMcpOptions/) | How to start an MCP stdio server. Mirrors the upstream StdioConfig. |
| [StdioMcpTransport](/api/Vercel.AI.Mcp/StdioMcpTransport/) | MCP over a child process using newline-delimited JSON-RPC messages. |
| [SubscribeEventDelivery](/api/Vercel.AI.Mcp/SubscribeEventDelivery/) | The webhook delivery of SubscribeEventOptions. |
| [SubscribeEventOptions](/api/Vercel.AI.Mcp/SubscribeEventOptions/) | The options of SubscribeAsync(SubscribeEventOptions, CancellationToken). Maps to SubscribeEventOptions. |
| [SubscribeEventResult](/api/Vercel.AI.Mcp/SubscribeEventResult/) | The result of events/subscribe. Maps to SubscribeEventResult. |
| [UnauthorizedClientError](/api/Vercel.AI.Mcp/UnauthorizedClientError/) | OAuth unauthorized_client. |
| [UnauthorizedError](/api/Vercel.AI.Mcp/UnauthorizedError/) | The server demands authorization that the provider could not complete. Maps to UnauthorizedError. |
| [UrlSearchParams](/api/Vercel.AI.Mcp/UrlSearchParams/) | An ordered list of form parameters. Maps to the JavaScript URLSearchParams that upstream uses to build token requests and authorization URLs. |
| [WebMcpException](/api/Vercel.AI.Mcp/WebMcpException/) | An error with a DOM-style Name, as a browser bridge reports it. The transport turns an OperationError into a tool result with isError. It covers upstream's error.name check, which has no equivalent on a .NET exception. |
| [WebMcpTool](/api/Vercel.AI.Mcp/WebMcpTool/) | A tool returned by WebMCP's ModelContext.getTools(). Maps to WebMCPTool. |
| [WebMcpToolAnnotations](/api/Vercel.AI.Mcp/WebMcpToolAnnotations/) | Behavior hints of a WebMCP tool. Maps to the annotations of WebMCPTool. |
| [WebMcpTransport](/api/Vercel.AI.Mcp/WebMcpTransport/) | Adapts WebMCP tools to the MCP client without a network MCP server. Pass document.modelContext through a browser bridge. Tool lists are snapshots; list tools again after a WebMCP toolchange event. Maps to WebMCPTransport. |
| [WWWAuthenticateParams](/api/Vercel.AI.Mcp/WWWAuthenticateParams/) | The parameters of a WWW-Authenticate: Bearer challenge that OAuth reads. |

## Structs

| Type | Summary |
| --- | --- |
| [McpOptional&lt;T&gt;](/api/Vercel.AI.Mcp/McpOptional-1/) | A value that is either set (possibly to &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt;) or not set. Maps to a TypeScript optional property where undefined and null differ, such as ttlMs. |

## Interfaces

| Type | Summary |
| --- | --- |
| [IMcpCancellationTransport](/api/Vercel.AI.Mcp/IMcpCancellationTransport/) | A transport that tells the client how an aborted or timed-out request is cancelled on the wire. Maps to the sendsCancellationNotification and dropsAbortedResponses members of upstream's MCPTransport. It is a separate interface because IMcpTransport cannot gain members on netstandard2.0. Transports that own the request id report it through onRequestId, since the client needs it for notifications/cancelled. |
| [IMcpEventAdapter](/api/Vercel.AI.Mcp/IMcpEventAdapter/) | Creates bound subscription operations once per client, before the transport starts. Receives transport metadata, not credentials or a live transport instance. HTTP/SSE URLs are the configured endpoints, not resolved redirect targets. Maps to MCPEventAdapter. |
| [IMcpEventOperations](/api/Vercel.AI.Mcp/IMcpEventOperations/) | Bound to an authorized account and destination by the application. The backend owns callback provisioning, verification, persistence, renewal and cleanup. Implementations must honor the cancellation token and preserve actionable errors. Cancelling a request does not cancel an already accepted remote subscription. Maps to MCPEventOperations. |
| [IMcpEvents](/api/Vercel.AI.Mcp/IMcpEvents/) | Direct event operations of a client. Maps to MCPEvents. |
| [IMcpEventStore](/api/Vercel.AI.Mcp/IMcpEventStore/) | Use durable, private storage scoped to one MCP server and authenticated principal. UpdateAsync(string, McpEventSubscriptionPatch, CancellationToken) must atomically merge only the supplied fields. Never expose these records to a browser: Delivery.Secret authenticates webhooks. Maps to MCPEventStore. |
| [IMcpLifecycleTransport](/api/Vercel.AI.Mcp/IMcpLifecycleTransport/) | A transport the client starts and closes. McpClient calls StartAsync(CancellationToken) when it initializes and CloseAsync(CancellationToken) when it closes or when initialization fails. Maps to the start and close members of upstream's MCPTransport. It is a separate interface because IMcpTransport cannot gain members on netstandard2.0. |
| [IMcpNotificationTransport](/api/Vercel.AI.Mcp/IMcpNotificationTransport/) | A transport that can send a JSON-RPC notification, which has no id and gets no response. The client sends notifications/initialized through it after initialize. It is a separate interface because IMcpTransport cannot gain members on netstandard2.0. |
| [IMcpProtocolVersionDiscoveryTransport](/api/Vercel.AI.Mcp/IMcpProtocolVersionDiscoveryTransport/) | A transport that can probe the server with server/discover before legacy initialization. Maps to the supportsProtocolVersionDiscovery and waitsForProtocolVersionDiscovery members of upstream's MCPTransport. It is a separate interface because IMcpTransport cannot gain members on netstandard2.0. |
| [IMcpRequestIdTransport](/api/Vercel.AI.Mcp/IMcpRequestIdTransport/) | A transport that sends a request under a JSON-RPC id the client picked, so the client can use the id as the \_meta.progressToken of the request. Maps to upstream's client, which owns the request ids and sets progressToken: messageId. It is a separate interface because IMcpTransport cannot gain members on netstandard2.0. A transport that does not implement it keeps its own ids, and the client falls back to its own progress tokens. |
| [IMcpServerRequestTransport](/api/Vercel.AI.Mcp/IMcpServerRequestTransport/) | A transport that delivers the messages the server sends and accepts the client's replies, so the client can answer server requests such as ping and elicitation/create. Maps to the onmessage, onerror and send members of upstream's MCPTransport. It is a separate interface because IMcpTransport cannot gain members on netstandard2.0. |
| [IMcpToolParameterHeadersTransport](/api/Vercel.AI.Mcp/IMcpToolParameterHeadersTransport/) | A transport that mirrors x-mcp-header tool parameters into request headers on tools/call, for the modern protocol. Maps to the supportsMcpToolParameterHeaders member of upstream's MCPTransport. It is a separate interface because IMcpTransport cannot gain members on netstandard2.0. |
| [IMcpTransport](/api/Vercel.AI.Mcp/IMcpTransport/) | Sends one JSON-RPC call and returns the result object. |
| [IOAuthClientProvider](/api/Vercel.AI.Mcp/IOAuthClientProvider/) | Stores OAuth state for one MCP server and sends the user to the authorization server. Maps to OAuthClientProvider. Members typed as a delegate are optional in upstream: return null to leave one out. |
| [IWebMcpModelContext](/api/Vercel.AI.Mcp/IWebMcpModelContext/) | The consumer methods of document.modelContext. An application-provided browser bridge can implement the same interface on a backend. Maps to WebMCPModelContext. |

## Enums

| Type | Summary |
| --- | --- |
| [AuthResult](/api/Vercel.AI.Mcp/AuthResult/) | Outcome of AuthAsync(IOAuthClientProvider, string, string, string, string, string, Uri, DownloadFetch, CancellationToken). Maps to AuthResult. |
| [ManagedSubscriptionCleanupStatus](/api/Vercel.AI.Mcp/ManagedSubscriptionCleanupStatus/) | The cleanup state of a stopped ManagedSubscription. |
| [ManagedSubscriptionStatus](/api/Vercel.AI.Mcp/ManagedSubscriptionStatus/) | The state of a ManagedSubscription. |
| [McpAppToolVisibility](/api/Vercel.AI.Mcp/McpAppToolVisibility/) | Where an MCP App tool is visible. Maps to MCPAppToolVisibility. |
| [McpEventSubscriptionStatus](/api/Vercel.AI.Mcp/McpEventSubscriptionStatus/) | The state of a stored subscription. |
| [McpRedirectMode](/api/Vercel.AI.Mcp/McpRedirectMode/) | How SseMcpTransport treats an HTTP redirect (upstream's redirect: 'follow' \| 'error'). |
| [OAuthInvalidationScope](/api/Vercel.AI.Mcp/OAuthInvalidationScope/) | What InvalidateCredentials deletes. |
