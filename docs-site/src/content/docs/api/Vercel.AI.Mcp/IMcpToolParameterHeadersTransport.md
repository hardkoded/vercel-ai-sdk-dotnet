---
title: "IMcpToolParameterHeadersTransport"
description: "A transport that mirrors x-mcp-header tool parameters into request headers on tools/call, for the modern protocol. Maps to the supportsMcpToolParameterHeader..."
editUrl: false
prev: false
next: false
sidebar:
  label: "IMcpToolParameterHeadersTransport"
  hidden: true
---

<a id="Vercel_AI_Mcp_IMcpToolParameterHeadersTransport"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public interface IMcpToolParameterHeadersTransport : IMcpTransport
```


A transport that mirrors `x-mcp-header` tool parameters into request headers on `tools/call`, for the
modern protocol. Maps to the `supportsMcpToolParameterHeaders` member of upstream's `MCPTransport`. It is a
separate interface because [IMcpTransport](/api/Vercel.AI.Mcp/IMcpTransport/) cannot gain members on netstandard2.0.

**Derived:** [HttpMcpTransport](/api/Vercel.AI.Mcp/HttpMcpTransport/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L66)
