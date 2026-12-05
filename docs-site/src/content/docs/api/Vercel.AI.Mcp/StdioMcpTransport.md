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
public sealed class StdioMcpTransport : IMcpNotificationTransport, IMcpLifecycleTransport, IMcpServerRequestTransport, IMcpTransport, IDisposable
```


MCP over a child process using newline-delimited JSON-RPC messages.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IMcpNotificationTransport](/api/Vercel.AI.Mcp/IMcpNotificationTransport/), [IMcpLifecycleTransport](/api/Vercel.AI.Mcp/IMcpLifecycleTransport/), [IMcpServerRequestTransport](/api/Vercel.AI.Mcp/IMcpServerRequestTransport/), [IMcpTransport](/api/Vercel.AI.Mcp/IMcpTransport/), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1513)

## Constructors

<a id="Vercel_AI_Mcp_StdioMcpTransport__ctor_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport__ctor_Vercel_AI_Mcp_StdioMcpOptions_"></a>

### StdioMcpTransport(StdioMcpOptions)


```csharp
public StdioMcpTransport(StdioMcpOptions options)
```


Creates a transport for the server described by &lt;code class="paramref"&gt;options&lt;/code&gt;. Call [StartAsync(CancellationToken)](#Vercel_AI_Mcp_StdioMcpTransport_StartAsync_System_Threading_CancellationToken_) to spawn it.
Maps to the `StdioMCPTransport` constructor.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [StdioMcpOptions](/api/Vercel.AI.Mcp/StdioMcpOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1535)

## Properties

<a id="Vercel_AI_Mcp_StdioMcpTransport_OnClose_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_OnClose"></a>

### OnClose


```csharp
public Action? OnClose { get; set; }
```


Called once when the transport closes, after [CloseAsync(CancellationToken)](#Vercel_AI_Mcp_StdioMcpTransport_CloseAsync_System_Threading_CancellationToken_) or when the child exits. Maps to `onclose`.

**Value:** [Action](https://learn.microsoft.com/dotnet/api/system.action)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1554)

<a id="Vercel_AI_Mcp_StdioMcpTransport_OnError_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_OnError"></a>

### OnError


```csharp
public Action<Exception>? OnError { get; set; }
```


Called with spawn and stream errors. Maps to `onerror`.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1557)

<a id="Vercel_AI_Mcp_StdioMcpTransport_OnMessage_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_OnMessage"></a>

### OnMessage


```csharp
public Action<JsonElement>? OnMessage { get; set; }
```


Called with each JSON-RPC message the server writes to stdout. Maps to `onmessage`.

**Value:** [Action&lt;JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1560)

<a id="Vercel_AI_Mcp_StdioMcpTransport_ProcessId_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_ProcessId"></a>

### ProcessId


```csharp
public int ProcessId { get; }
```


Child process id.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1563)

<a id="Vercel_AI_Mcp_StdioMcpTransport_StandardError_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_StandardError"></a>

### StandardError


```csharp
public StreamReader? StandardError { get; }
```


The child's stderr, when [RedirectStandardError](/api/Vercel.AI.Mcp/StdioMcpOptions/#Vercel_AI_Mcp_StdioMcpOptions_RedirectStandardError) is true.

**Value:** [StreamReader](https://learn.microsoft.com/dotnet/api/system.io.streamreader)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1566)

## Methods

<a id="Vercel_AI_Mcp_StdioMcpTransport_CallAsync_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_CallAsync_System_String_System_Text_Json_JsonElement_System_Threading_CancellationToken_"></a>

### CallAsync(string, JsonElement, CancellationToken)


```csharp
public Task<JsonElement> CallAsync(string method, JsonElement parameters, CancellationToken cancellationToken)
```


Calls &lt;code class="paramref"&gt;method&lt;/code&gt; and returns the JSON-RPC result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `method` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `parameters` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1800)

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1607)

<a id="Vercel_AI_Mcp_StdioMcpTransport_CreateStartInfo_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_CreateStartInfo_Vercel_AI_Mcp_StdioMcpOptions_"></a>

### CreateStartInfo(StdioMcpOptions)


```csharp
public static ProcessStartInfo CreateStartInfo(StdioMcpOptions options)
```


Builds the process start info. The environment is replaced by `Boolean%7d)`,
so the child does not inherit every variable of this process.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [StdioMcpOptions](/api/Vercel.AI.Mcp/StdioMcpOptions/) |  |

**Returns:** [ProcessStartInfo](https://learn.microsoft.com/dotnet/api/system.diagnostics.processstartinfo)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1708)

<a id="Vercel_AI_Mcp_StdioMcpTransport_Dispose_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_Dispose"></a>

### Dispose()


```csharp
public void Dispose()
```


Kills the child process, if one was started.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1992)

<a id="Vercel_AI_Mcp_StdioMcpTransport_NotifyAsync_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_NotifyAsync_System_String_System_Text_Json_JsonElement_System_Threading_CancellationToken_"></a>

### NotifyAsync(string, JsonElement, CancellationToken)


```csharp
public Task NotifyAsync(string method, JsonElement parameters, CancellationToken cancellationToken)
```


Sends the notification &lt;code class="paramref"&gt;method&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `method` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `parameters` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1968)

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2010)

<a id="Vercel_AI_Mcp_StdioMcpTransport_Start_"></a>
<a id="Vercel_AI_Mcp_StdioMcpTransport_Start_System_String_System_Collections_Generic_IReadOnlyList_System_String__"></a>

### `Start(string, IReadOnlyList<string>?)`


```csharp
public static StdioMcpTransport Start(string fileName, IReadOnlyList<string>? arguments = null)
```


Starts &lt;code class="paramref"&gt;fileName&lt;/code&gt; and speaks MCP on its stdin and stdout.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `fileName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `arguments` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

**Returns:** [StdioMcpTransport](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1633)

<a id="Vercel_AI_Mcp_StdioMcpTransport_Start_Vercel_AI_Mcp_StdioMcpOptions_"></a>

### Start(StdioMcpOptions)


```csharp
public static StdioMcpTransport Start(StdioMcpOptions options)
```


Starts the server described by &lt;code class="paramref"&gt;options&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [StdioMcpOptions](/api/Vercel.AI.Mcp/StdioMcpOptions/) |  |

**Returns:** [StdioMcpTransport](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1639)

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1573)
