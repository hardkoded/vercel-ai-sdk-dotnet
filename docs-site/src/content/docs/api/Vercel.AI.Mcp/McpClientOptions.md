---
title: "McpClientOptions"
description: "Options of CancellationToken). Maps to MCPClientConfig."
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


Options of `CancellationToken)`. Maps to `MCPClientConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L67)

## Properties

<a id="Vercel_AI_Mcp_McpClientOptions_Events_"></a>
<a id="Vercel_AI_Mcp_McpClientOptions_Events"></a>

### Events


```csharp
public McpEventsConfig? Events { get; set; }
```


Experimental events: choose a private durable store or a managed adapter, not both.
Maps to `experimental_events`.

**Value:** [McpEventsConfig](/api/Vercel.AI.Mcp/McpEventsConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L92)

<a id="Vercel_AI_Mcp_McpClientOptions_MaxRetries_"></a>
<a id="Vercel_AI_Mcp_McpClientOptions_MaxRetries"></a>

### MaxRetries


```csharp
public int? MaxRetries { get; set; }
```


Maximum number of retries for transient MCP tool call failures. Set to 0 to disable retries.
Retries only apply to `tools/call` requests. JSON-RPC application errors, such as invalid params, are not retried.
A result with `isError` is a successful call and is not retried. Maps to `maxRetries`. Default 0.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L86)

<a id="Vercel_AI_Mcp_McpClientOptions_ProtocolVersionDiscovery_"></a>
<a id="Vercel_AI_Mcp_McpClientOptions_ProtocolVersionDiscovery"></a>

### ProtocolVersionDiscovery


```csharp
public bool ProtocolVersionDiscovery { get; set; }
```


Whether transports that support stateless protocol discovery probe with `server/discover` before falling back
to legacy initialization. Disable it for legacy servers that require `initialize` to be the first request. Default true.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L73)

<a id="Vercel_AI_Mcp_McpClientOptions_Schemas_"></a>
<a id="Vercel_AI_Mcp_McpClientOptions_Schemas"></a>

### Schemas


```csharp
public IReadOnlyDictionary<string, McpToolSchema>? Schemas { get; set; }
```


Explicit schemas per tool name. Only the listed tools are returned, as typed tools. Null discovers every tool.
Maps to the `schemas` option of `client.tools()`.

**Value:** [IReadOnlyDictionary&lt;string, McpToolSchema&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L79)
