---
title: "HttpMcpTransport"
description: "MCP over Streamable HTTP. SendAsync(JsonElement, CancellationToken) posts JSON-RPC messages and accepts a JSON body or an SSE stream. Unless the negotiated p..."
editUrl: false
prev: false
next: false
sidebar:
  label: "HttpMcpTransport"
  hidden: true
---

<a id="Vercel_AI_Mcp_HttpMcpTransport"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class HttpMcpTransport : IMcpProtocolVersionDiscoveryTransport, IMcpToolParameterHeadersTransport, IMcpRequestIdTransport, IMcpCancellationTransport, IMcpNotificationTransport, IMcpLifecycleTransport, IMcpServerRequestTransport, IMcpTransport, IDisposable
```


MCP over Streamable HTTP. [SendAsync(JsonElement, CancellationToken)](#Vercel_AI_Mcp_HttpMcpTransport_SendAsync_System_Text_Json_JsonElement_System_Threading_CancellationToken_) posts JSON-RPC messages and accepts a JSON body or an SSE stream.
Unless the negotiated protocol is the stateless one, the transport also keeps the `mcp-session-id` of the server and
opens an inbound `GET` event stream for server messages. Maps to upstream's `HttpMCPTransport`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IMcpProtocolVersionDiscoveryTransport](/api/Vercel.AI.Mcp/IMcpProtocolVersionDiscoveryTransport/), [IMcpToolParameterHeadersTransport](/api/Vercel.AI.Mcp/IMcpToolParameterHeadersTransport/), [IMcpRequestIdTransport](/api/Vercel.AI.Mcp/IMcpRequestIdTransport/), [IMcpCancellationTransport](/api/Vercel.AI.Mcp/IMcpCancellationTransport/), [IMcpNotificationTransport](/api/Vercel.AI.Mcp/IMcpNotificationTransport/), [IMcpLifecycleTransport](/api/Vercel.AI.Mcp/IMcpLifecycleTransport/), [IMcpServerRequestTransport](/api/Vercel.AI.Mcp/IMcpServerRequestTransport/), [IMcpTransport](/api/Vercel.AI.Mcp/IMcpTransport/), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L21)

## Constructors

<a id="Vercel_AI_Mcp_HttpMcpTransport__ctor_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport__ctor_System_Net_Http_HttpClient_System_Uri_Vercel_AI_Mcp_IOAuthClientProvider_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__Vercel_AI_Mcp_McpRedirectMode_System_String_System_String_System_Action_System_String__System_Action_System_String__System_Boolean_"></a>

### `HttpMcpTransport(HttpClient, Uri, IOAuthClientProvider?, IReadOnlyDictionary<string, string>?, McpRedirectMode, string?, string?, Action<string?>?, Action<string>?, bool)`


```csharp
public HttpMcpTransport(HttpClient httpClient, Uri endpoint, IOAuthClientProvider? authProvider = null, IReadOnlyDictionary<string, string>? headers = null, McpRedirectMode redirect = McpRedirectMode.Error, string? initialSessionId = null, string? initialProtocolVersion = null, Action<string?>? onSessionIdChange = null, Action<string>? onSessionExpired = null, bool terminateSessionOnClose = true)
```


Creates a transport that posts to `endpoint`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) | Client that sends the requests. |
| `endpoint` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri) | MCP endpoint. |
| `authProvider` | [IOAuthClientProvider](/api/Vercel.AI.Mcp/IOAuthClientProvider/) | OAuth provider. When it is set, requests carry its access token, and a `401` response starts the OAuth flow once and retries the request. A flow that ends in a redirect throws [UnauthorizedError](/api/Vercel.AI.Mcp/UnauthorizedError/). |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) | Extra request headers, sent with every request. |
| `redirect` | [McpRedirectMode](/api/Vercel.AI.Mcp/McpRedirectMode/) | How to treat an HTTP redirect. Default [Error](/api/Vercel.AI.Mcp/McpRedirectMode/#Vercel_AI_Mcp_McpRedirectMode_Error). |
| `initialSessionId` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Session id to resume. It is not sent with `initialize`. |
| `initialProtocolVersion` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Protocol version to announce until [SetProtocolVersion(string)](#Vercel_AI_Mcp_HttpMcpTransport_SetProtocolVersion_System_String_) is called. |
| `onSessionIdChange` | [Action&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) | Called with the new session id, or null when the session was cleared. |
| `onSessionExpired` | [Action&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) | Called with the session id the server no longer knows (HTTP 404). |
| `terminateSessionOnClose` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) | Whether [CloseAsync(CancellationToken)](#Vercel_AI_Mcp_HttpMcpTransport_CloseAsync_System_Threading_CancellationToken_) sends a `DELETE` to end the session. Default true. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L77)

## Properties

<a id="Vercel_AI_Mcp_HttpMcpTransport_DropsAbortedResponses_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_DropsAbortedResponses"></a>

### DropsAbortedResponses


```csharp
public bool DropsAbortedResponses { get; }
```


True on the modern protocol, where aborting the request closes the HTTP response and drops any response resolved afterwards.
Maps to `dropsAbortedResponses`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L256)

<a id="Vercel_AI_Mcp_HttpMcpTransport_OnClose_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_OnClose"></a>

### OnClose


```csharp
public Action? OnClose { get; set; }
```


Called when the transport closes after [CloseAsync(CancellationToken)](#Vercel_AI_Mcp_HttpMcpTransport_CloseAsync_System_Threading_CancellationToken_). Maps to `onclose`.

**Value:** [Action](https://learn.microsoft.com/dotnet/api/system.action)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L103)

<a id="Vercel_AI_Mcp_HttpMcpTransport_OnError_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_OnError"></a>

### OnError


```csharp
public Action<Exception>? OnError { get; set; }
```


Called with each transport error, such as a failed inbound stream or an unparsable message. Maps to `onerror`.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L106)

<a id="Vercel_AI_Mcp_HttpMcpTransport_OnMessage_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_OnMessage"></a>

### OnMessage


```csharp
public Action<JsonElement>? OnMessage { get; set; }
```


Called with each JSON-RPC message the server sends. Maps to `onmessage`.

**Value:** [Action&lt;JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L109)

<a id="Vercel_AI_Mcp_HttpMcpTransport_ProtocolVersion_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_ProtocolVersion"></a>

### ProtocolVersion


```csharp
public string? ProtocolVersion { get; set; }
```


The protocol version the transport announces, for example in the `mcp-protocol-version` header.
Maps to `MCPTransport.protocolVersion`. It is get-only so a transport can keep it in its own state.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L118)

<a id="Vercel_AI_Mcp_HttpMcpTransport_SendsCancellationNotification_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_SendsCancellationNotification"></a>

### SendsCancellationNotification


```csharp
public bool SendsCancellationNotification { get; }
```


True when the client sends a best-effort `notifications/cancelled` notification when an in-flight request is aborted or
times out. Maps to `sendsCancellationNotification`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L250)

<a id="Vercel_AI_Mcp_HttpMcpTransport_SupportsMcpToolParameterHeaders_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_SupportsMcpToolParameterHeaders"></a>

### SupportsMcpToolParameterHeaders


```csharp
public bool SupportsMcpToolParameterHeaders { get; }
```


True when the transport mirrors tool parameter headers into requests.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L247)

<a id="Vercel_AI_Mcp_HttpMcpTransport_SupportsProtocolVersionDiscovery_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_SupportsProtocolVersionDiscovery"></a>

### SupportsProtocolVersionDiscovery


```csharp
public bool SupportsProtocolVersionDiscovery { get; }
```


True when the client may probe with `server/discover`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L112)

<a id="Vercel_AI_Mcp_HttpMcpTransport_WaitsForProtocolVersionDiscovery_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_WaitsForProtocolVersionDiscovery"></a>

### WaitsForProtocolVersionDiscovery


```csharp
public bool WaitsForProtocolVersionDiscovery { get; }
```


True when the client waits for the discovery response, with no timeout and no fallback after a network error.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L115)

## Methods

<a id="Vercel_AI_Mcp_HttpMcpTransport_CallAsync_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_CallAsync_System_String_System_Text_Json_JsonElement_System_Action_System_Int32__System_Threading_CancellationToken_"></a>

### `CallAsync(string, JsonElement, Action<int>, CancellationToken)`


```csharp
public Task<JsonElement> CallAsync(string method, JsonElement parameters, Action<int> onRequestId, CancellationToken cancellationToken)
```


Calls `method` like `IMcpTransport.CallAsync` and reports the JSON-RPC id of the request
through `onRequestId` before it is sent.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `method` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `parameters` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `onRequestId` | [Action&lt;int&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L266)

<a id="Vercel_AI_Mcp_HttpMcpTransport_CallAsync_System_String_System_Text_Json_JsonElement_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Int32_System_Threading_CancellationToken_"></a>

### `CallAsync(string, JsonElement, IReadOnlyDictionary<string, string>?, int, CancellationToken)`


```csharp
public Task<JsonElement> CallAsync(string method, JsonElement parameters, IReadOnlyDictionary<string, string>? headers, int requestId, CancellationToken cancellationToken)
```


Calls `method` under `requestId`, which [ReserveRequestId()](/api/Vercel.AI.Mcp/IMcpRequestIdTransport/#Vercel_AI_Mcp_IMcpRequestIdTransport_ReserveRequestId) returned.
`headers` are sent on the request when the transport mirrors tool parameter headers, and ignored otherwise.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `method` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `parameters` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `requestId` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L277)

<a id="Vercel_AI_Mcp_HttpMcpTransport_CallAsync_System_String_System_Text_Json_JsonElement_System_Threading_CancellationToken_"></a>

### CallAsync(string, JsonElement, CancellationToken)


```csharp
public Task<JsonElement> CallAsync(string method, JsonElement parameters, CancellationToken cancellationToken)
```


Calls `method` and returns the JSON-RPC result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `method` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `parameters` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L259)

<a id="Vercel_AI_Mcp_HttpMcpTransport_CallWithHeadersAsync_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_CallWithHeadersAsync_System_String_System_Text_Json_JsonElement_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Threading_CancellationToken_"></a>

### `CallWithHeadersAsync(string, JsonElement, IReadOnlyDictionary<string, string>?, CancellationToken)`


```csharp
public Task<JsonElement> CallWithHeadersAsync(string method, JsonElement parameters, IReadOnlyDictionary<string, string>? headers, CancellationToken cancellationToken)
```


Calls `method`, sending `headers` on the request when set.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `method` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `parameters` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L286)

<a id="Vercel_AI_Mcp_HttpMcpTransport_CloseAsync_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_CloseAsync_System_Threading_CancellationToken_"></a>

### CloseAsync(CancellationToken)


```csharp
public Task CloseAsync(CancellationToken cancellationToken = default)
```


Closes the inbound stream and, when the server gave a session id, ends the session with a `DELETE` request. Maps to `close()`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) | Cancels the session cleanup. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L173)

<a id="Vercel_AI_Mcp_HttpMcpTransport_Dispose_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_Dispose"></a>

### Dispose()


```csharp
public void Dispose()
```


Stops the transport without sending a `DELETE` request.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L210)

<a id="Vercel_AI_Mcp_HttpMcpTransport_NotifyAsync_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_NotifyAsync_System_String_System_Text_Json_JsonElement_System_Threading_CancellationToken_"></a>

### NotifyAsync(string, JsonElement, CancellationToken)


```csharp
public Task NotifyAsync(string method, JsonElement parameters, CancellationToken cancellationToken)
```


Sends the notification `method`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `method` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `parameters` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L341)

<a id="Vercel_AI_Mcp_HttpMcpTransport_ReserveRequestId_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_ReserveRequestId"></a>

### ReserveRequestId()


```csharp
public int ReserveRequestId()
```


Reserves the id of the next request. The client passes it back to [CallAsync(string, JsonElement, IReadOnlyDictionary&lt;string, string&gt;, int, CancellationToken)](/api/Vercel.AI.Mcp/IMcpRequestIdTransport/#Vercel_AI_Mcp_IMcpRequestIdTransport_CallAsync_System_String_System_Text_Json_JsonElement_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Int32_System_Threading_CancellationToken_).

**Returns:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L274)

<a id="Vercel_AI_Mcp_HttpMcpTransport_SendAsync_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_SendAsync_System_Text_Json_JsonElement_System_Threading_CancellationToken_"></a>

### SendAsync(JsonElement, CancellationToken)


```csharp
public Task SendAsync(JsonElement message, CancellationToken cancellationToken = default)
```


Posts one JSON-RPC message. The response, if any, reaches [OnMessage](#Vercel_AI_Mcp_HttpMcpTransport_OnMessage) and the pending call.
A JSON-RPC error answering the request is thrown here and not reported to [OnError](#Vercel_AI_Mcp_HttpMcpTransport_OnError). Maps to `send()`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L227)

<a id="Vercel_AI_Mcp_HttpMcpTransport_SetProtocolVersion_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_SetProtocolVersion_System_String_"></a>

### SetProtocolVersion(string)


```csharp
public void SetProtocolVersion(string version)
```


Sets the protocol version negotiated during discovery or initialization.
The client calls it instead of writing [ProtocolVersion](/api/Vercel.AI.Mcp/IMcpProtocolVersionDiscoveryTransport/#Vercel_AI_Mcp_IMcpProtocolVersionDiscoveryTransport_ProtocolVersion). Maps to `MCPTransport.setProtocolVersion`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `version` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L124)

<a id="Vercel_AI_Mcp_HttpMcpTransport_StartAsync_"></a>
<a id="Vercel_AI_Mcp_HttpMcpTransport_StartAsync_System_Threading_CancellationToken_"></a>

### StartAsync(CancellationToken)


```csharp
public Task StartAsync(CancellationToken cancellationToken = default)
```


Marks the transport as started. When the protocol is not the stateless one, it also opens the inbound `GET` event stream
in the background. Maps to `start()`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/HttpMcpTransport.cs#L152)
