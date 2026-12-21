---
title: "IMcpLifecycleTransport"
description: "A transport the client starts and closes. McpClient calls StartAsync(CancellationToken) when it initializes and CloseAsync(CancellationToken) when it closes..."
editUrl: false
prev: false
next: false
sidebar:
  label: "IMcpLifecycleTransport"
  hidden: true
---

<a id="Vercel_AI_Mcp_IMcpLifecycleTransport"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public interface IMcpLifecycleTransport : IMcpTransport
```


A transport the client starts and closes. [McpClient](/api/Vercel.AI.Mcp/McpClient/) calls [StartAsync(CancellationToken)](#Vercel_AI_Mcp_IMcpLifecycleTransport_StartAsync_System_Threading_CancellationToken_) when it initializes and
[CloseAsync(CancellationToken)](#Vercel_AI_Mcp_IMcpLifecycleTransport_CloseAsync_System_Threading_CancellationToken_) when it closes or when initialization fails. Maps to the `start` and `close` members of upstream's
`MCPTransport`. It is a separate interface because [IMcpTransport](/api/Vercel.AI.Mcp/IMcpTransport/) cannot gain members on netstandard2.0.

**Derived:** [HttpMcpTransport](/api/Vercel.AI.Mcp/HttpMcpTransport/), [SseMcpTransport](/api/Vercel.AI.Mcp/SseMcpTransport/), [StdioMcpTransport](/api/Vercel.AI.Mcp/StdioMcpTransport/), [WebMcpTransport](/api/Vercel.AI.Mcp/WebMcpTransport/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L36)
