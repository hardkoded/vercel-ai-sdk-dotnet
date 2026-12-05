---
title: "McpRequestOptions"
description: "Options that bound or cancel one MCP request. Maps to RequestOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpRequestOptions"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpRequestOptions"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpRequestOptions
```


Options that bound or cancel one MCP request. Maps to `RequestOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L62)

## Properties

<a id="Vercel_AI_Mcp_McpRequestOptions_CancellationToken_"></a>
<a id="Vercel_AI_Mcp_McpRequestOptions_CancellationToken"></a>

### CancellationToken


```csharp
public CancellationToken CancellationToken { get; set; }
```


Cancels the request. Maps to `signal`.

**Value:** [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L65)

<a id="Vercel_AI_Mcp_McpRequestOptions_MaxTotalTimeout_"></a>
<a id="Vercel_AI_Mcp_McpRequestOptions_MaxTotalTimeout"></a>

### MaxTotalTimeout


```csharp
public int? MaxTotalTimeout { get; set; }
```


Upper bound in milliseconds for the whole request. The smaller of it and [Timeout](#Vercel_AI_Mcp_McpRequestOptions_Timeout) applies. Maps to `maxTotalTimeout`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L71)

<a id="Vercel_AI_Mcp_McpRequestOptions_Timeout_"></a>
<a id="Vercel_AI_Mcp_McpRequestOptions_Timeout"></a>

### Timeout


```csharp
public int? Timeout { get; set; }
```


Milliseconds the request may take before it fails with an [MCPClientError](/api/Vercel.AI.Mcp/MCPClientError/). Maps to `timeout`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L68)
