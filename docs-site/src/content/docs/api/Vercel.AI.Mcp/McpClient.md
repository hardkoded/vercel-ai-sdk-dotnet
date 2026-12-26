---
title: "McpClient"
description: "An MCP client. It connects to a server, keeps what the server announced, and adapts MCP tools to Tool."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpClient"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpClient"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpClient
```


An MCP client. It connects to a server, keeps what the server announced, and adapts MCP tools to [Tool](/api/Vercel.AI/Tool/).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.Subscriptions.cs#L12)

## Fields

<a id="Vercel_AI_Mcp_McpClient_LatestLegacyProtocolVersion"></a>

### LatestLegacyProtocolVersion


```csharp
public const string LatestLegacyProtocolVersion = "2025-11-25"
```


Latest legacy MCP protocol version. Maps to `LATEST_LEGACY_PROTOCOL_VERSION`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L534)

<a id="Vercel_AI_Mcp_McpClient_LatestProtocolVersion"></a>

### LatestProtocolVersion


```csharp
public const string LatestProtocolVersion = "2026-07-28"
```


Latest MCP protocol version. Maps to `LATEST_PROTOCOL_VERSION`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L531)

## Properties

<a id="Vercel_AI_Mcp_McpClient_Events_"></a>
<a id="Vercel_AI_Mcp_McpClient_Events"></a>

### Events


```csharp
public IMcpEvents Events { get; }
```


Experimental event discovery and webhook subscription lifecycle. Maps to `experimental_events`.

**Value:** [IMcpEvents](/api/Vercel.AI.Mcp/IMcpEvents/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L645)

<a id="Vercel_AI_Mcp_McpClient_InitializeResult_"></a>
<a id="Vercel_AI_Mcp_McpClient_InitializeResult"></a>

### InitializeResult


```csharp
public McpInitializeResult InitializeResult { get; }
```


The result of initialization or discovery. Maps to `initializeResult`.

**Value:** [McpInitializeResult](/api/Vercel.AI.Mcp/McpInitializeResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L657)

<a id="Vercel_AI_Mcp_McpClient_Instructions_"></a>
<a id="Vercel_AI_Mcp_McpClient_Instructions"></a>

### Instructions


```csharp
public string? Instructions { get; }
```


The server instructions from initialization or discovery, if any. Maps to `instructions`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L662)

<a id="Vercel_AI_Mcp_McpClient_ManagedEvents_"></a>
<a id="Vercel_AI_Mcp_McpClient_ManagedEvents"></a>

### ManagedEvents


```csharp
public ManagedMcpEvents? ManagedEvents { get; }
```


The managed event operations, when [Events](/api/Vercel.AI.Mcp/McpClientOptions/#Vercel_AI_Mcp_McpClientOptions_Events) configured an adapter; otherwise null.
Maps to `experimental_events` of a `ManagedMCPClient`.

**Value:** [ManagedMcpEvents](/api/Vercel.AI.Mcp/ManagedMcpEvents/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L651)

<a id="Vercel_AI_Mcp_McpClient_ServerInfo_"></a>
<a id="Vercel_AI_Mcp_McpClient_ServerInfo"></a>

### ServerInfo


```csharp
public McpConfiguration ServerInfo { get; }
```


The server name and version from initialization or discovery. Maps to `serverInfo`.

**Value:** [McpConfiguration](/api/Vercel.AI.Mcp/McpConfiguration/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L654)

## Methods

<a id="Vercel_AI_Mcp_McpClient_CallToolAsync_"></a>
<a id="Vercel_AI_Mcp_McpClient_CallToolAsync_System_String_System_Nullable_System_Text_Json_JsonElement__System_Threading_CancellationToken_Vercel_AI_Mcp_McpRequestOptions_"></a>

### CallToolAsync(string, JsonElement?, CancellationToken, McpRequestOptions?)


```csharp
public Task<JsonElement> CallToolAsync(string name, JsonElement? arguments = null, CancellationToken cancellationToken = default, McpRequestOptions? options = null)
```


Calls `tools/call` and returns the normalized result, including tools only the app can see. Maps to `callTool`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `arguments` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |
| `options` | [McpRequestOptions](/api/Vercel.AI.Mcp/McpRequestOptions/) |  |

**Returns:** [Task&lt;JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2147)

<a id="Vercel_AI_Mcp_McpClient_CloseAsync_"></a>
<a id="Vercel_AI_Mcp_McpClient_CloseAsync_System_Threading_CancellationToken_"></a>

### CloseAsync(CancellationToken)


```csharp
public Task CloseAsync(CancellationToken cancellationToken = default)
```


Closes the transport the client started. Maps to `close()`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1086)

<a id="Vercel_AI_Mcp_McpClient_CompleteAsync_"></a>
<a id="Vercel_AI_Mcp_McpClient_CompleteAsync_Vercel_AI_Mcp_McpCompleteParams_System_Threading_CancellationToken_Vercel_AI_Mcp_McpRequestOptions_"></a>

### CompleteAsync(McpCompleteParams, CancellationToken, McpRequestOptions?)


```csharp
public Task<McpCompleteResult> CompleteAsync(McpCompleteParams parameters, CancellationToken cancellationToken = default, McpRequestOptions? options = null)
```


Calls `completion/complete`. Maps to `complete`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `parameters` | [McpCompleteParams](/api/Vercel.AI.Mcp/McpCompleteParams/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |
| `options` | [McpRequestOptions](/api/Vercel.AI.Mcp/McpRequestOptions/) |  |

**Returns:** [Task&lt;McpCompleteResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2286)

<a id="Vercel_AI_Mcp_McpClient_ConnectAsync_"></a>
<a id="Vercel_AI_Mcp_McpClient_ConnectAsync_Vercel_AI_Mcp_IMcpTransport_System_Threading_CancellationToken_"></a>

### ConnectAsync(IMcpTransport, CancellationToken)


```csharp
public static Task<IReadOnlyList<Tool>> ConnectAsync(IMcpTransport transport, CancellationToken cancellationToken = default)
```


Connects to the server and returns its tools: initializes, then calls `tools/list`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `transport` | [IMcpTransport](/api/Vercel.AI.Mcp/IMcpTransport/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;IReadOnlyList&lt;Tool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L665)

<a id="Vercel_AI_Mcp_McpClient_ConnectAsync_Vercel_AI_Mcp_IMcpTransport_Vercel_AI_Mcp_McpClientOptions_System_Threading_CancellationToken_"></a>

### ConnectAsync(IMcpTransport, McpClientOptions, CancellationToken)


```csharp
public static Task<IReadOnlyList<Tool>> ConnectAsync(IMcpTransport transport, McpClientOptions options, CancellationToken cancellationToken = default)
```


Probes with `server/discover` when [ProtocolVersionDiscovery](/api/Vercel.AI.Mcp/McpClientOptions/#Vercel_AI_Mcp_McpClientOptions_ProtocolVersionDiscovery) and the transport allow it,
otherwise calls `initialize`. Then calls `tools/list`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `transport` | [IMcpTransport](/api/Vercel.AI.Mcp/IMcpTransport/) |  |
| `options` | [McpClientOptions](/api/Vercel.AI.Mcp/McpClientOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;IReadOnlyList&lt;Tool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L674)

<a id="Vercel_AI_Mcp_McpClient_CreateAsync_"></a>
<a id="Vercel_AI_Mcp_McpClient_CreateAsync_Vercel_AI_Mcp_IMcpTransport_Vercel_AI_Mcp_McpClientOptions_System_Threading_CancellationToken_"></a>

### CreateAsync(IMcpTransport, McpClientOptions?, CancellationToken)


```csharp
public static Task<McpClient> CreateAsync(IMcpTransport transport, McpClientOptions? options = null, CancellationToken cancellationToken = default)
```


Creates a client and initializes it: probes with `server/discover` when
[ProtocolVersionDiscovery](/api/Vercel.AI.Mcp/McpClientOptions/#Vercel_AI_Mcp_McpClientOptions_ProtocolVersionDiscovery) and the transport allow it, otherwise calls
`initialize` and sends `notifications/initialized`. Maps to `createMCPClient`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `transport` | [IMcpTransport](/api/Vercel.AI.Mcp/IMcpTransport/) |  |
| `options` | [McpClientOptions](/api/Vercel.AI.Mcp/McpClientOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;McpClient&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L691)

<a id="Vercel_AI_Mcp_McpClient_GetPromptAsync_"></a>
<a id="Vercel_AI_Mcp_McpClient_GetPromptAsync_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Text_Json_JsonElement__System_Threading_CancellationToken_Vercel_AI_Mcp_McpRequestOptions_"></a>

### `GetPromptAsync(string, IReadOnlyDictionary<string, JsonElement>?, CancellationToken, McpRequestOptions?)`


```csharp
public Task<McpGetPromptResult> GetPromptAsync(string name, IReadOnlyDictionary<string, JsonElement>? arguments = null, CancellationToken cancellationToken = default, McpRequestOptions? options = null)
```


Calls `prompts/get`. Maps to `getPrompt`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `arguments` | [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |
| `options` | [McpRequestOptions](/api/Vercel.AI.Mcp/McpRequestOptions/) |  |

**Returns:** [Task&lt;McpGetPromptResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2260)

<a id="Vercel_AI_Mcp_McpClient_ListPromptsAsync_"></a>
<a id="Vercel_AI_Mcp_McpClient_ListPromptsAsync_System_String_System_Threading_CancellationToken_Vercel_AI_Mcp_McpRequestOptions_"></a>

### ListPromptsAsync(string?, CancellationToken, McpRequestOptions?)


```csharp
public Task<McpListPromptsResult> ListPromptsAsync(string? cursor = null, CancellationToken cancellationToken = default, McpRequestOptions? options = null)
```


Calls `prompts/list`. Maps to `listPrompts`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cursor` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |
| `options` | [McpRequestOptions](/api/Vercel.AI.Mcp/McpRequestOptions/) |  |

**Returns:** [Task&lt;McpListPromptsResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2242)

<a id="Vercel_AI_Mcp_McpClient_ListResourceTemplatesAsync_"></a>
<a id="Vercel_AI_Mcp_McpClient_ListResourceTemplatesAsync_System_String_System_Threading_CancellationToken_Vercel_AI_Mcp_McpRequestOptions_"></a>

### ListResourceTemplatesAsync(string?, CancellationToken, McpRequestOptions?)


```csharp
public Task<McpListResourceTemplatesResult> ListResourceTemplatesAsync(string? cursor = null, CancellationToken cancellationToken = default, McpRequestOptions? options = null)
```


Calls `resources/templates/list`. Maps to `listResourceTemplates`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cursor` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |
| `options` | [McpRequestOptions](/api/Vercel.AI.Mcp/McpRequestOptions/) |  |

**Returns:** [Task&lt;McpListResourceTemplatesResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2224)

<a id="Vercel_AI_Mcp_McpClient_ListResourcesAsync_"></a>
<a id="Vercel_AI_Mcp_McpClient_ListResourcesAsync_System_String_System_Threading_CancellationToken_Vercel_AI_Mcp_McpRequestOptions_"></a>

### ListResourcesAsync(string?, CancellationToken, McpRequestOptions?)


```csharp
public Task<McpListResourcesResult> ListResourcesAsync(string? cursor = null, CancellationToken cancellationToken = default, McpRequestOptions? options = null)
```


Calls `resources/list`. Maps to `listResources`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cursor` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |
| `options` | [McpRequestOptions](/api/Vercel.AI.Mcp/McpRequestOptions/) |  |

**Returns:** [Task&lt;McpListResourcesResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2206)

<a id="Vercel_AI_Mcp_McpClient_ListToolDefinitionsAsync_"></a>
<a id="Vercel_AI_Mcp_McpClient_ListToolDefinitionsAsync_System_String_Vercel_AI_Mcp_McpRequestOptions_System_Threading_CancellationToken_"></a>

### ListToolDefinitionsAsync(string?, McpRequestOptions?, CancellationToken)


```csharp
public Task<McpListToolsResult> ListToolDefinitionsAsync(string? cursor = null, McpRequestOptions? options = null, CancellationToken cancellationToken = default)
```


Fetches one page of tool definitions, without creating tools. Cache the result, for example with
[ToJson()](/api/Vercel.AI.Mcp/McpListToolsResult/#Vercel_AI_Mcp_McpListToolsResult_ToJson), and create tools from it later with [ToolsFromDefinitions(McpListToolsResult, IReadOnlyDictionary&lt;string, McpToolSchema&gt;)](#Vercel_AI_Mcp_McpClient_ToolsFromDefinitions_Vercel_AI_Mcp_McpListToolsResult_System_Collections_Generic_IReadOnlyDictionary_System_String_Vercel_AI_Mcp_McpToolSchema__).
Maps to `listTools()`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cursor` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `options` | [McpRequestOptions](/api/Vercel.AI.Mcp/McpRequestOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;McpListToolsResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L774)

<a id="Vercel_AI_Mcp_McpClient_ListToolsAsync_"></a>
<a id="Vercel_AI_Mcp_McpClient_ListToolsAsync_System_Collections_Generic_IReadOnlyDictionary_System_String_Vercel_AI_Mcp_McpToolSchema__System_Threading_CancellationToken_Vercel_AI_Mcp_McpRequestOptions_"></a>

### `ListToolsAsync(IReadOnlyDictionary<string, McpToolSchema>?, CancellationToken, McpRequestOptions?)`


```csharp
public Task<IReadOnlyList<Tool>> ListToolsAsync(IReadOnlyDictionary<string, McpToolSchema>? schemas, CancellationToken cancellationToken = default, McpRequestOptions? options = null)
```


Maps `tools/list` onto SDK tools. With `schemas`, only the listed tools are returned,
typed by their schemas. Maps to `client.tools({ schemas })`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `schemas` | [IReadOnlyDictionary&lt;string, McpToolSchema&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |
| `options` | [McpRequestOptions](/api/Vercel.AI.Mcp/McpRequestOptions/) |  |

**Returns:** [Task&lt;IReadOnlyList&lt;Tool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L730)

<a id="Vercel_AI_Mcp_McpClient_ListToolsAsync_System_Threading_CancellationToken_"></a>

### ListToolsAsync(CancellationToken)


```csharp
public Task<IReadOnlyList<Tool>> ListToolsAsync(CancellationToken cancellationToken = default)
```


Maps `tools/list` onto SDK tools. Execution calls `tools/call`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;IReadOnlyList&lt;Tool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L722)

<a id="Vercel_AI_Mcp_McpClient_ListToolsAsync_Vercel_AI_Mcp_IMcpTransport_System_Threading_CancellationToken_"></a>

### ListToolsAsync(IMcpTransport, CancellationToken)


```csharp
public static Task<IReadOnlyList<Tool>> ListToolsAsync(IMcpTransport transport, CancellationToken cancellationToken = default)
```


Maps `tools/list` onto SDK tools without initializing. Execution calls `tools/call`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `transport` | [IMcpTransport](/api/Vercel.AI.Mcp/IMcpTransport/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;IReadOnlyList&lt;Tool&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L708)

<a id="Vercel_AI_Mcp_McpClient_OnElicitationRequest_"></a>
<a id="Vercel_AI_Mcp_McpClient_OnElicitationRequest_System_Func_Vercel_AI_Mcp_McpElicitationRequest_System_Threading_Tasks_Task_Vercel_AI_Mcp_McpElicitResult___"></a>

### `OnElicitationRequest(Func<McpElicitationRequest, Task<McpElicitResult>>)`


```csharp
public void OnElicitationRequest(Func<McpElicitationRequest, Task<McpElicitResult>> handler)
```


Registers the handler for `elicitation/create` requests from the server. Advertise
[Elicitation](/api/Vercel.AI.Mcp/McpClientCapabilities/#Vercel_AI_Mcp_McpClientCapabilities_Elicitation) so servers send them. Maps to `onElicitationRequest`.
The upstream `schema` argument, which only accepts `ElicitationRequestSchema`, has no C# counterpart.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `handler` | [Func&lt;McpElicitationRequest, Task&lt;McpElicitResult&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1082)

<a id="Vercel_AI_Mcp_McpClient_OnNotification_"></a>
<a id="Vercel_AI_Mcp_McpClient_OnNotification_System_Func_Vercel_AI_Mcp_JsonRpcNotification_System_Threading_Tasks_Task__"></a>

### `OnNotification(Func<JsonRpcNotification, Task>)`


```csharp
public IDisposable OnNotification(Func<JsonRpcNotification, Task> handler)
```


Registers a handler for incoming JSON-RPC notifications from the server. Dispose the result to unsubscribe. Errors a handler
throws go to [OnUncaughtError](/api/Vercel.AI.Mcp/McpClientOptions/#Vercel_AI_Mcp_McpClientOptions_OnUncaughtError). Maps to `onNotification`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `handler` | [Func&lt;JsonRpcNotification, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

**Returns:** [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L1214)

<a id="Vercel_AI_Mcp_McpClient_ReadResourceAsync_"></a>
<a id="Vercel_AI_Mcp_McpClient_ReadResourceAsync_System_String_System_Threading_CancellationToken_Vercel_AI_Mcp_McpRequestOptions_"></a>

### ReadResourceAsync(string, CancellationToken, McpRequestOptions?)


```csharp
public Task<McpReadResourceResult> ReadResourceAsync(string uri, CancellationToken cancellationToken = default, McpRequestOptions? options = null)
```


Calls `resources/read`. Maps to `readResource`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `uri` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |
| `options` | [McpRequestOptions](/api/Vercel.AI.Mcp/McpRequestOptions/) |  |

**Returns:** [Task&lt;McpReadResourceResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L2188)

<a id="Vercel_AI_Mcp_McpClient_SubscribeAsync_"></a>
<a id="Vercel_AI_Mcp_McpClient_SubscribeAsync_Vercel_AI_Mcp_McpSubscriptionFilter_System_Func_Vercel_AI_Mcp_McpSubscriptionNotification_System_Threading_Tasks_Task__Vercel_AI_Mcp_McpRequestOptions_System_Threading_CancellationToken_"></a>

### `SubscribeAsync(McpSubscriptionFilter, Func<McpSubscriptionNotification, Task>, McpRequestOptions?, CancellationToken)`


```csharp
public Task<McpSubscription> SubscribeAsync(McpSubscriptionFilter notifications, Func<McpSubscriptionNotification, Task> onNotification, McpRequestOptions? options = null, CancellationToken cancellationToken = default)
```


Opens a `subscriptions/listen` subscription (MCP `2026-07-28`) and completes once the server sends
`notifications/subscriptions/acknowledged`. Change notifications for the subscription go to `onNotification`.
The transport must report request ids ([IMcpCancellationTransport](/api/Vercel.AI.Mcp/IMcpCancellationTransport/)), which the built-in HTTP and stdio transports do.
Maps to `subscribe`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `notifications` | [McpSubscriptionFilter](/api/Vercel.AI.Mcp/McpSubscriptionFilter/) | The change notifications to ask for. |
| `onNotification` | [Func&lt;McpSubscriptionNotification, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) | Receives each change notification of the subscription. A failure goes to [OnUncaughtError](/api/Vercel.AI.Mcp/McpClientOptions/#Vercel_AI_Mcp_McpClientOptions_OnUncaughtError). |
| `options` | [McpRequestOptions](/api/Vercel.AI.Mcp/McpRequestOptions/) | Bounds the wait for the acknowledgment and can abort the subscription. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) | Cancels the wait for the acknowledgment, and closes the subscription once it is acknowledged. |

**Returns:** [Task&lt;McpSubscription&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.Subscriptions.cs#L26)

<a id="Vercel_AI_Mcp_McpClient_ToolsFromDefinitions_"></a>
<a id="Vercel_AI_Mcp_McpClient_ToolsFromDefinitions_Vercel_AI_Mcp_McpListToolsResult_System_Collections_Generic_IReadOnlyDictionary_System_String_Vercel_AI_Mcp_McpToolSchema__"></a>

### `ToolsFromDefinitions(McpListToolsResult, IReadOnlyDictionary<string, McpToolSchema>?)`


```csharp
public IReadOnlyList<Tool> ToolsFromDefinitions(McpListToolsResult definitions, IReadOnlyDictionary<string, McpToolSchema>? schemas = null)
```


Creates tools from tool definitions, without fetching them from the server. Calling a tool sends `tools/call`.
With `schemas`, only the listed tools are returned, typed by their schemas. Maps to `toolsFromDefinitions()`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `definitions` | [McpListToolsResult](/api/Vercel.AI.Mcp/McpListToolsResult/) |  |
| `schemas` | [IReadOnlyDictionary&lt;string, McpToolSchema&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |

**Returns:** [IReadOnlyList&lt;Tool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L887)
