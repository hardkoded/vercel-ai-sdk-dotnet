---
title: "McpClientOptions"
description: "Options of ConnectAsync(IMcpTransport, McpClientOptions, CancellationToken). Maps to MCPClientConfig."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpClientOptions"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpClientOptions"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpClientOptions
```


Options of [ConnectAsync(IMcpTransport, McpClientOptions, CancellationToken)](/api/Vercel.AI.Mcp/McpClient/#Vercel_AI_Mcp_McpClient_ConnectAsync_Vercel_AI_Mcp_IMcpTransport_Vercel_AI_Mcp_McpClientOptions_System_Threading_CancellationToken_). Maps to `MCPClientConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L397)

## Properties

<a id="Vercel_AI_Mcp_McpClientOptions_Capabilities_"></a>
<a id="Vercel_AI_Mcp_McpClientOptions_Capabilities"></a>

### Capabilities


```csharp
public McpClientCapabilities? Capabilities { get; set; }
```


Client capabilities to advertise during initialization, such as [ClientCapabilities](/api/Vercel.AI.Mcp/McpApps/#Vercel_AI_Mcp_McpApps_ClientCapabilities). Maps to `capabilities`.

**Value:** [McpClientCapabilities](/api/Vercel.AI.Mcp/McpClientCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L437)

<a id="Vercel_AI_Mcp_McpClientOptions_ClientName_"></a>
<a id="Vercel_AI_Mcp_McpClientOptions_ClientName"></a>

### ClientName


```csharp
public string? ClientName { get; set; }
```


Name of the client, sent in `clientInfo` and in the metadata of its tools. Maps to `clientName`. Default `ai-sdk-mcp-client`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L427)

<a id="Vercel_AI_Mcp_McpClientOptions_Events_"></a>
<a id="Vercel_AI_Mcp_McpClientOptions_Events"></a>

### Events


```csharp
public McpEventsConfig? Events { get; set; }
```


Experimental events: choose a private durable store or a managed adapter, not both.
Maps to `experimental_events`.

**Value:** [McpEventsConfig](/api/Vercel.AI.Mcp/McpEventsConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L424)

<a id="Vercel_AI_Mcp_McpClientOptions_InitialInitializeResult_"></a>
<a id="Vercel_AI_Mcp_McpClientOptions_InitialInitializeResult"></a>

### InitialInitializeResult


```csharp
public McpInitializeResult? InitialInitializeResult { get; set; }
```


A previously stored initialize result. When set, the client starts the transport and resumes from it without sending
`initialize` or `server/discover`. Maps to `initialInitializeResult`.

**Value:** [McpInitializeResult](/api/Vercel.AI.Mcp/McpInitializeResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L452)

<a id="Vercel_AI_Mcp_McpClientOptions_InitializationOptions_"></a>
<a id="Vercel_AI_Mcp_McpClientOptions_InitializationOptions"></a>

### InitializationOptions


```csharp
public McpRequestOptions? InitializationOptions { get; set; }
```


Options that bound or cancel transport startup and the `initialize` request. When they time out, initialization throws an
[MCPClientError](/api/Vercel.AI.Mcp/MCPClientError/) and the client closes the transport. Maps to `initializationOptions`.

**Value:** [McpRequestOptions](/api/Vercel.AI.Mcp/McpRequestOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L443)

<a id="Vercel_AI_Mcp_McpClientOptions_MaxRetries_"></a>
<a id="Vercel_AI_Mcp_McpClientOptions_MaxRetries"></a>

### MaxRetries


```csharp
public int? MaxRetries { get; set; }
```


Maximum number of retries for transient MCP tool call failures. Set to 0 to disable retries.
Retries only apply to `tools/call` requests. JSON-RPC application errors, such as invalid params, are not retried.
A result with `isError` is a successful call and is not retried. A failed call may already have run on the server, so transient
failures are retried only for tools annotated with `ReadOnlyHint` or `IdempotentHint`. All other calls, including direct
`CallToolAsync` calls, are retried only when the connection was refused. Maps to `maxRetries`. Default 0.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L418)

<a id="Vercel_AI_Mcp_McpClientOptions_Name_"></a>
<a id="Vercel_AI_Mcp_McpClientOptions_Name"></a>

### Name


```csharp
[Obsolete("Use ClientName instead.")]
public string? Name { get; set; }
```


Deprecated name of the client. Use [ClientName](#Vercel_AI_Mcp_McpClientOptions_ClientName), which wins when both are set. Maps to the deprecated `name`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L430)

<a id="Vercel_AI_Mcp_McpClientOptions_OnUncaughtError_"></a>
<a id="Vercel_AI_Mcp_McpClientOptions_OnUncaughtError"></a>

### OnUncaughtError


```csharp
public Action<Exception>? OnUncaughtError { get; set; }
```


Called with errors the client cannot return to a caller, such as a failing elicitation handler. Maps to `onUncaughtError`.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L446)

<a id="Vercel_AI_Mcp_McpClientOptions_ProtocolVersionDiscovery_"></a>
<a id="Vercel_AI_Mcp_McpClientOptions_ProtocolVersionDiscovery"></a>

### ProtocolVersionDiscovery


```csharp
public bool ProtocolVersionDiscovery { get; set; }
```


Whether transports that support stateless protocol discovery probe with `server/discover` before falling back
to legacy initialization. Disable it for legacy servers that require `initialize` to be the first request. Default true.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L403)

<a id="Vercel_AI_Mcp_McpClientOptions_Schemas_"></a>
<a id="Vercel_AI_Mcp_McpClientOptions_Schemas"></a>

### Schemas


```csharp
public IReadOnlyDictionary<string, McpToolSchema>? Schemas { get; set; }
```


Explicit schemas per tool name. Only the listed tools are returned, as typed tools. Null discovers every tool.
Maps to the `schemas` option of `client.tools()`.

**Value:** [IReadOnlyDictionary&lt;string, McpToolSchema&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L409)

<a id="Vercel_AI_Mcp_McpClientOptions_Version_"></a>
<a id="Vercel_AI_Mcp_McpClientOptions_Version"></a>

### Version


```csharp
public string? Version { get; set; }
```


Version of the client, sent in `clientInfo`. Maps to `version`. Default `1.0.0`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L434)
