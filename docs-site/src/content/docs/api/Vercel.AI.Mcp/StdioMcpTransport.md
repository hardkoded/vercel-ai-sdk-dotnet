---
title: "StdioMcpTransport"
description: "MCP over a child process using newline-delimited JSON-RPC messages."
editUrl: false
prev: false
next: false
sidebar:
  label: "StdioMcpTransport"
  hidden: true
---

<a id="Vercel_AI_Mcp_StdioMcpTransport"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class StdioMcpTransport : IMcpRequestIdTransport, IMcpCancellationTransport, IMcpNotificationTransport, IMcpLifecycleTransport, IMcpServerRequestTransport, IMcpTransport, IDisposable
```


MCP over a child process using newline-delimited JSON-RPC messages.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IMcpRequestIdTransport](/api/Vercel.AI.Mcp/IMcpRequestIdTransport/), [IMcpCancellationTransport](/api/Vercel.AI.Mcp/IMcpCancellationTransport/), [IMcpNotificationTransport](/api/Vercel.AI.Mcp/IMcpNotificationTransport/), [IMcpLifecycleTransport](/api/Vercel.AI.Mcp/IMcpLifecycleTransport/), [IMcpServerRequestTransport](/api/Vercel.AI.Mcp/IMcpServerRequestTransport/), [IMcpTransport](/api/Vercel.AI.Mcp/IMcpTransport/), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2492)

## Constructors

<a id="Vercel_AI_Mcp_StdioMcpTransport__ctor_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport__ctor_Vercel_AI_Mcp_StdioMcpOptions_"></a>

### StdioMcpTransport(StdioMcpOptions)


```csharp
public StdioMcpTransport(StdioMcpOptions options)
```


Creates a transport for the server described by `options`. Call [StartAsync(CancellationToken)](#Vercel_AI_Mcp_StdioMcpTransport_StartAsync_System_Threading_CancellationToken_) to spawn it.
Maps to the `StdioMCPTransport` constructor.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [StdioMcpOptions](/api/Vercel.AI.Mcp/StdioMcpOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2514)

## Properties

<a id="Vercel_AI_Mcp_StdioMcpTransport_DropsAbortedResponses_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_DropsAbortedResponses"></a>

### DropsAbortedResponses


```csharp
public bool DropsAbortedResponses { get; }
```


True when the transport guarantees that an aborted request delivers no late response. Maps to `dropsAbortedResponses`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2782)

<a id="Vercel_AI_Mcp_StdioMcpTransport_OnClose_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_OnClose"></a>

### OnClose


```csharp
public Action? OnClose { get; set; }
```


Called once when the transport closes, after [CloseAsync(CancellationToken)](#Vercel_AI_Mcp_StdioMcpTransport_CloseAsync_System_Threading_CancellationToken_) or when the child exits. Maps to `onclose`.

**Value:** [Action](https://learn.microsoft.com/dotnet/api/system.action)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2533)

<a id="Vercel_AI_Mcp_StdioMcpTransport_OnError_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_OnError"></a>

### OnError


```csharp
public Action<Exception>? OnError { get; set; }
```


Called with spawn and stream errors. Maps to `onerror`.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2536)

<a id="Vercel_AI_Mcp_StdioMcpTransport_OnMessage_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_OnMessage"></a>

### OnMessage


```csharp
public Action<JsonElement>? OnMessage { get; set; }
```


Called with each JSON-RPC message the server writes to stdout. Maps to `onmessage`.

**Value:** [Action&lt;JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2539)

<a id="Vercel_AI_Mcp_StdioMcpTransport_ProcessId_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_ProcessId"></a>

### ProcessId


```csharp
public int ProcessId { get; }
```


Child process id.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2542)

<a id="Vercel_AI_Mcp_StdioMcpTransport_SendsCancellationNotification_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_SendsCancellationNotification"></a>

### SendsCancellationNotification


```csharp
public bool SendsCancellationNotification { get; }
```


True when the client sends a best-effort `notifications/cancelled` notification when an in-flight request is aborted or
times out. Maps to `sendsCancellationNotification`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2779)

<a id="Vercel_AI_Mcp_StdioMcpTransport_StandardError_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_StandardError"></a>

### StandardError


```csharp
public StreamReader? StandardError { get; }
```


The child's stderr, when [RedirectStandardError](/api/Vercel.AI.Mcp/StdioMcpOptions/#Vercel_AI_Mcp_StdioMcpOptions_RedirectStandardError) is true.

**Value:** [StreamReader](https://learn.microsoft.com/dotnet/api/system.io.streamreader)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2545)

## Methods

<a id="Vercel_AI_Mcp_StdioMcpTransport_CallAsync_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_CallAsync_System_String_System_Text_Json_JsonElement_System_Action_System_Int32__System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2804)

<a id="Vercel_AI_Mcp_StdioMcpTransport_CallAsync_System_String_System_Text_Json_JsonElement_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Int32_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2795)

<a id="Vercel_AI_Mcp_StdioMcpTransport_CallAsync_System_String_System_Text_Json_JsonElement_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2785)

<a id="Vercel_AI_Mcp_StdioMcpTransport_CloseAsync_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_CloseAsync_System_Threading_CancellationToken_"></a>

### CloseAsync(CancellationToken)


```csharp
public Task CloseAsync(CancellationToken cancellationToken = default)
```


Kills the child process and raises [OnClose](#Vercel_AI_Mcp_StdioMcpTransport_OnClose). Maps to `close()`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2586)

<a id="Vercel_AI_Mcp_StdioMcpTransport_CreateStartInfo_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_CreateStartInfo_Vercel_AI_Mcp_StdioMcpOptions_"></a>

### CreateStartInfo(StdioMcpOptions)


```csharp
public static ProcessStartInfo CreateStartInfo(StdioMcpOptions options)
```


Builds the process start info. The environment is replaced by [GetEnvironment(IReadOnlyDictionary&lt;string, string&gt;, bool?)](/api/Vercel.AI.Mcp/StdioEnvironment/#Vercel_AI_Mcp_StdioEnvironment_GetEnvironment_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Nullable_System_Boolean__),
so the child does not inherit every variable of this process.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [StdioMcpOptions](/api/Vercel.AI.Mcp/StdioMcpOptions/) |  |

**Returns:** [ProcessStartInfo](https://learn.microsoft.com/dotnet/api/system.diagnostics.processstartinfo)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2687)

<a id="Vercel_AI_Mcp_StdioMcpTransport_Dispose_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_Dispose"></a>

### Dispose()


```csharp
public void Dispose()
```


Kills the child process, if one was started.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L3009)

<a id="Vercel_AI_Mcp_StdioMcpTransport_NotifyAsync_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_NotifyAsync_System_String_System_Text_Json_JsonElement_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2985)

<a id="Vercel_AI_Mcp_StdioMcpTransport_ReserveRequestId_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_ReserveRequestId"></a>

### ReserveRequestId()


```csharp
public int ReserveRequestId()
```


Reserves the id of the next request. The client passes it back to [CallAsync(string, JsonElement, IReadOnlyDictionary&lt;string, string&gt;, int, CancellationToken)](/api/Vercel.AI.Mcp/IMcpRequestIdTransport/#Vercel_AI_Mcp_IMcpRequestIdTransport_CallAsync_System_String_System_Text_Json_JsonElement_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Int32_System_Threading_CancellationToken_).

**Returns:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2792)

<a id="Vercel_AI_Mcp_StdioMcpTransport_SendAsync_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_SendAsync_System_Text_Json_JsonElement_System_Threading_CancellationToken_"></a>

### SendAsync(JsonElement, CancellationToken)


```csharp
public Task SendAsync(JsonElement message, CancellationToken cancellationToken = default)
```


Writes one JSON-RPC message to the server's stdin. Maps to `send()`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L3027)

<a id="Vercel_AI_Mcp_StdioMcpTransport_Start_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_Start_System_String_System_Collections_Generic_IReadOnlyList_System_String__"></a>

### `Start(string, IReadOnlyList<string>?)`


```csharp
public static StdioMcpTransport Start(string fileName, IReadOnlyList<string>? arguments = null)
```


Starts `fileName` and speaks MCP on its stdin and stdout.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `fileName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `arguments` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

**Returns:** [StdioMcpTransport](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2612)

<a id="Vercel_AI_Mcp_StdioMcpTransport_Start_Vercel_AI_Mcp_StdioMcpOptions_"></a>

### Start(StdioMcpOptions)


```csharp
public static StdioMcpTransport Start(StdioMcpOptions options)
```


Starts the server described by `options`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [StdioMcpOptions](/api/Vercel.AI.Mcp/StdioMcpOptions/) |  |

**Returns:** [StdioMcpTransport](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2618)

<a id="Vercel_AI_Mcp_StdioMcpTransport_StartAsync_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_StartAsync_System_Threading_CancellationToken_"></a>

### StartAsync(CancellationToken)


```csharp
public Task StartAsync(CancellationToken cancellationToken = default)
```


Spawns the child process. Throws [MCPClientError](/api/Vercel.AI.Mcp/MCPClientError/) when already started. A spawn failure is reported
through [OnError](#Vercel_AI_Mcp_StdioMcpTransport_OnError) and thrown. Maps to `start()`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2552)
