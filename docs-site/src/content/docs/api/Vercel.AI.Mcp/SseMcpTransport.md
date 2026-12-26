---
title: "SseMcpTransport"
description: "MCP over the legacy HTTP+SSE transport. StartAsync(CancellationToken) opens a GET event stream, waits for the endpoint event, then SendAsync(JsonElement, Can..."
editUrl: false
prev: false
next: false
sidebar:
  label: "SseMcpTransport"
  hidden: true
---

<a id="Vercel_AI_Mcp_SseMcpTransport"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class SseMcpTransport : IMcpRequestIdTransport, IMcpCancellationTransport, IMcpNotificationTransport, IMcpLifecycleTransport, IMcpServerRequestTransport, IMcpTransport, IDisposable
```


MCP over the legacy HTTP+SSE transport. [StartAsync(CancellationToken)](#Vercel_AI_Mcp_SseMcpTransport_StartAsync_System_Threading_CancellationToken_) opens a `GET` event stream, waits for the
`endpoint` event, then [SendAsync(JsonElement, CancellationToken)](#Vercel_AI_Mcp_SseMcpTransport_SendAsync_System_Text_Json_JsonElement_System_Threading_CancellationToken_) posts JSON-RPC messages to that endpoint. Responses arrive on the stream.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IMcpRequestIdTransport](/api/Vercel.AI.Mcp/IMcpRequestIdTransport/), [IMcpCancellationTransport](/api/Vercel.AI.Mcp/IMcpCancellationTransport/), [IMcpNotificationTransport](/api/Vercel.AI.Mcp/IMcpNotificationTransport/), [IMcpLifecycleTransport](/api/Vercel.AI.Mcp/IMcpLifecycleTransport/), [IMcpServerRequestTransport](/api/Vercel.AI.Mcp/IMcpServerRequestTransport/), [IMcpTransport](/api/Vercel.AI.Mcp/IMcpTransport/), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L19)

## Constructors

<a id="Vercel_AI_Mcp_SseMcpTransport__ctor_"></a>
<a id="Vercel_AI_Mcp_SseMcpTransport__ctor_System_Net_Http_HttpClient_System_Uri_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__Vercel_AI_Mcp_McpRedirectMode_Vercel_AI_Mcp_IOAuthClientProvider_"></a>

### `SseMcpTransport(HttpClient, Uri, IReadOnlyDictionary<string, string>?, McpRedirectMode, IOAuthClientProvider?)`


```csharp
public SseMcpTransport(HttpClient httpClient, Uri url, IReadOnlyDictionary<string, string>? headers = null, McpRedirectMode redirect = McpRedirectMode.Error, IOAuthClientProvider? authProvider = null)
```


Creates a transport for the SSE endpoint at `url`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) | Client that sends the requests. |
| `url` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri) | SSE endpoint. |
| `headers` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) | Extra request headers. |
| `redirect` | [McpRedirectMode](/api/Vercel.AI.Mcp/McpRedirectMode/) | How to treat an HTTP redirect. |
| `authProvider` | [IOAuthClientProvider](/api/Vercel.AI.Mcp/IOAuthClientProvider/) | OAuth provider. When it is set, requests carry its access token, and a `401` response starts the OAuth flow once and retries the request. A flow that ends in a redirect throws [UnauthorizedError](/api/Vercel.AI.Mcp/UnauthorizedError/). |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L53)

## Fields

<a id="Vercel_AI_Mcp_SseMcpTransport_LatestLegacyProtocolVersion"></a>

### LatestLegacyProtocolVersion


```csharp
public const string LatestLegacyProtocolVersion = "2024-11-05"
```


Protocol version sent in `mcp-protocol-version` until [ProtocolVersion](#Vercel_AI_Mcp_SseMcpTransport_ProtocolVersion) is set.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L26)

## Properties

<a id="Vercel_AI_Mcp_SseMcpTransport_DropsAbortedResponses_"></a>
<a id="Vercel_AI_Mcp_SseMcpTransport_DropsAbortedResponses"></a>

### DropsAbortedResponses


```csharp
public bool DropsAbortedResponses { get; }
```


True when the transport guarantees that an aborted request delivers no late response. Maps to `dropsAbortedResponses`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L273)

<a id="Vercel_AI_Mcp_SseMcpTransport_OnClose_"></a>
<a id="Vercel_AI_Mcp_SseMcpTransport_OnClose"></a>

### OnClose


```csharp
public Action? OnClose { get; set; }
```


Called when the stream closes after [CloseAsync(CancellationToken)](#Vercel_AI_Mcp_SseMcpTransport_CloseAsync_System_Threading_CancellationToken_).

**Value:** [Action](https://learn.microsoft.com/dotnet/api/system.action)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L69)

<a id="Vercel_AI_Mcp_SseMcpTransport_OnError_"></a>
<a id="Vercel_AI_Mcp_SseMcpTransport_OnError"></a>

### OnError


```csharp
public Action<Exception>? OnError { get; set; }
```


Called with each transport error, such as a failed connection or an unparsable message.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L72)

<a id="Vercel_AI_Mcp_SseMcpTransport_OnMessage_"></a>
<a id="Vercel_AI_Mcp_SseMcpTransport_OnMessage"></a>

### OnMessage


```csharp
public Action<JsonElement>? OnMessage { get; set; }
```


Called with each JSON-RPC message the server sends.

**Value:** [Action&lt;JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L75)

<a id="Vercel_AI_Mcp_SseMcpTransport_ProtocolVersion_"></a>
<a id="Vercel_AI_Mcp_SseMcpTransport_ProtocolVersion"></a>

### ProtocolVersion


```csharp
public string? ProtocolVersion { get; set; }
```


Negotiated protocol version. Defaults to [LatestLegacyProtocolVersion](#Vercel_AI_Mcp_SseMcpTransport_LatestLegacyProtocolVersion) when unset.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L78)

<a id="Vercel_AI_Mcp_SseMcpTransport_SendsCancellationNotification_"></a>
<a id="Vercel_AI_Mcp_SseMcpTransport_SendsCancellationNotification"></a>

### SendsCancellationNotification


```csharp
public bool SendsCancellationNotification { get; }
```


True when the client sends a best-effort `notifications/cancelled` notification when an in-flight request is aborted or
times out. Maps to `sendsCancellationNotification`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L270)

## Methods

<a id="Vercel_AI_Mcp_SseMcpTransport_CallAsync_"></a>
<a id="Vercel_AI_Mcp_SseMcpTransport_CallAsync_System_String_System_Text_Json_JsonElement_System_Action_System_Int32__System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L295)

<a id="Vercel_AI_Mcp_SseMcpTransport_CallAsync_System_String_System_Text_Json_JsonElement_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Int32_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L286)

<a id="Vercel_AI_Mcp_SseMcpTransport_CallAsync_System_String_System_Text_Json_JsonElement_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L276)

<a id="Vercel_AI_Mcp_SseMcpTransport_CloseAsync_"></a>
<a id="Vercel_AI_Mcp_SseMcpTransport_CloseAsync_System_Threading_CancellationToken_"></a>

### CloseAsync(CancellationToken)


```csharp
public Task CloseAsync(CancellationToken cancellationToken = default)
```


Closes the event stream and fails pending calls.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L382)

<a id="Vercel_AI_Mcp_SseMcpTransport_DeserializeMessage_"></a>
<a id="Vercel_AI_Mcp_SseMcpTransport_DeserializeMessage_System_String_"></a>

### DeserializeMessage(string)


```csharp
public static JsonElement DeserializeMessage(string line)
```


Parses one JSON-RPC message. Prototype-pollution keys are rejected.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `line` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L416)

<a id="Vercel_AI_Mcp_SseMcpTransport_Dispose_"></a>
<a id="Vercel_AI_Mcp_SseMcpTransport_Dispose"></a>

### Dispose()


```csharp
public void Dispose()
```


Closes the transport.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L406)

<a id="Vercel_AI_Mcp_SseMcpTransport_NotifyAsync_"></a>
<a id="Vercel_AI_Mcp_SseMcpTransport_NotifyAsync_System_String_System_Text_Json_JsonElement_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L352)

<a id="Vercel_AI_Mcp_SseMcpTransport_ReserveRequestId_"></a>
<a id="Vercel_AI_Mcp_SseMcpTransport_ReserveRequestId"></a>

### ReserveRequestId()


```csharp
public int ReserveRequestId()
```


Reserves the id of the next request. The client passes it back to [CallAsync(string, JsonElement, IReadOnlyDictionary&lt;string, string&gt;, int, CancellationToken)](/api/Vercel.AI.Mcp/IMcpRequestIdTransport/#Vercel_AI_Mcp_IMcpRequestIdTransport_CallAsync_System_String_System_Text_Json_JsonElement_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Int32_System_Threading_CancellationToken_).

**Returns:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L283)

<a id="Vercel_AI_Mcp_SseMcpTransport_SendAsync_"></a>
<a id="Vercel_AI_Mcp_SseMcpTransport_SendAsync_System_Text_Json_JsonElement_System_Threading_CancellationToken_"></a>

### SendAsync(JsonElement, CancellationToken)


```csharp
public Task SendAsync(JsonElement message, CancellationToken cancellationToken = default)
```


Posts one JSON-RPC message to the endpoint the server announced.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L183)

<a id="Vercel_AI_Mcp_SseMcpTransport_StartAsync_"></a>
<a id="Vercel_AI_Mcp_SseMcpTransport_StartAsync_System_Threading_CancellationToken_"></a>

### StartAsync(CancellationToken)


```csharp
public Task StartAsync(CancellationToken cancellationToken = default)
```


Opens the event stream and completes once the server has sent its `endpoint` event.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/SseMcpTransport.cs#L81)
