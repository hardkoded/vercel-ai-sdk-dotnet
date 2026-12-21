---
title: "WebMcpTransport"
description: "Adapts WebMCP tools to the MCP client without a network MCP server. Pass document.modelContext through a browser bridge. Tool lists are snapshots; list tools..."
editUrl: false
prev: false
next: false
sidebar:
  label: "WebMcpTransport"
  hidden: true
---

<a id="Vercel_AI_Mcp_WebMcpTransport"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class WebMcpTransport : IMcpLifecycleTransport, IMcpServerRequestTransport, IMcpTransport
```


Adapts WebMCP tools to the MCP client without a network MCP server. Pass `document.modelContext` through a browser bridge.
Tool lists are snapshots; list tools again after a WebMCP `toolchange` event. Maps to `WebMCPTransport`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IMcpLifecycleTransport](/api/Vercel.AI.Mcp/IMcpLifecycleTransport/), [IMcpServerRequestTransport](/api/Vercel.AI.Mcp/IMcpServerRequestTransport/), [IMcpTransport](/api/Vercel.AI.Mcp/IMcpTransport/)

See &lt;a href="https://webmachinelearning.github.io/webmcp/"&gt;https://webmachinelearning.github.io/webmcp/&lt;/a&gt;.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L135)

## Constructors

<a id="Vercel_AI_Mcp_WebMcpTransport__ctor_"></a>
<a id="Vercel_AI_Mcp_WebMcpTransport__ctor_Vercel_AI_Mcp_IWebMcpModelContext_System_Collections_Generic_IReadOnlyList_System_String__"></a>

### `WebMcpTransport(IWebMcpModelContext, IReadOnlyList<string>?)`


```csharp
public WebMcpTransport(IWebMcpModelContext modelContext, IReadOnlyList<string>? fromOrigins = null)
```


Creates the transport.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelContext` | [IWebMcpModelContext](/api/Vercel.AI.Mcp/IWebMcpModelContext/) | Provides WebMCP's `getTools` and `executeTool`. |
| `fromOrigins` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) | Additional origins to discover. Browser permissions still apply. When nonempty, all tool names include a stable origin namespace. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L162)

## Properties

<a id="Vercel_AI_Mcp_WebMcpTransport_OnClose_"></a>
<a id="Vercel_AI_Mcp_WebMcpTransport_OnClose"></a>

### OnClose


```csharp
public Action? OnClose { get; set; }
```


Called when the transport closes. Maps to `onclose`.

**Value:** [Action](https://learn.microsoft.com/dotnet/api/system.action)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L178)

<a id="Vercel_AI_Mcp_WebMcpTransport_OnError_"></a>
<a id="Vercel_AI_Mcp_WebMcpTransport_OnError"></a>

### OnError


```csharp
public Action<Exception>? OnError { get; set; }
```


Called with transport errors. The client sets it. Maps to `onerror`.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L175)

<a id="Vercel_AI_Mcp_WebMcpTransport_OnMessage_"></a>
<a id="Vercel_AI_Mcp_WebMcpTransport_OnMessage"></a>

### OnMessage


```csharp
public Action<JsonElement>? OnMessage { get; set; }
```


Called with each JSON-RPC message the server sends. The client sets it. Maps to `onmessage`.

**Value:** [Action&lt;JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L172)

## Methods

<a id="Vercel_AI_Mcp_WebMcpTransport_CallAsync_"></a>
<a id="Vercel_AI_Mcp_WebMcpTransport_CallAsync_System_String_System_Text_Json_JsonElement_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L197)

<a id="Vercel_AI_Mcp_WebMcpTransport_CloseAsync_"></a>
<a id="Vercel_AI_Mcp_WebMcpTransport_CloseAsync_System_Threading_CancellationToken_"></a>

### CloseAsync(CancellationToken)


```csharp
public Task CloseAsync(CancellationToken cancellationToken = default)
```


Closes the transport. Maps to `close()`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L227)

<a id="Vercel_AI_Mcp_WebMcpTransport_SendAsync_"></a>
<a id="Vercel_AI_Mcp_WebMcpTransport_SendAsync_System_Text_Json_JsonElement_System_Threading_CancellationToken_"></a>

### SendAsync(JsonElement, CancellationToken)


```csharp
public Task SendAsync(JsonElement message, CancellationToken cancellationToken = default)
```


Sends one JSON-RPC message to the server. Maps to `send()`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L221)

<a id="Vercel_AI_Mcp_WebMcpTransport_StartAsync_"></a>
<a id="Vercel_AI_Mcp_WebMcpTransport_StartAsync_System_Threading_CancellationToken_"></a>

### StartAsync(CancellationToken)


```csharp
public Task StartAsync(CancellationToken cancellationToken = default)
```


Starts the transport. Maps to `start()`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L181)
