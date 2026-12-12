---
title: "IMcpRequestIdTransport"
description: "A transport that sends a request under a JSON-RPC id the client picked, so the client can use the id as the meta.progressToken of the request. Maps to upstre..."
editUrl: false
prev: false
next: false
sidebar:
  label: "IMcpRequestIdTransport"
  hidden: true
---

<a id="Vercel_AI_Mcp_IMcpRequestIdTransport"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public interface IMcpRequestIdTransport : IMcpCancellationTransport, IMcpNotificationTransport, IMcpTransport
```


A transport that sends a request under a JSON-RPC id the client picked, so the client can use the id as the
`_meta.progressToken` of the request. Maps to upstream's client, which owns the request ids and sets
`progressToken: messageId`. It is a separate interface because [IMcpTransport](/api/Vercel.AI.Mcp/IMcpTransport/) cannot gain members on
netstandard2.0. A transport that does not implement it keeps its own ids, and the client falls back to its own progress tokens.

**Derived:** [HttpMcpTransport](/api/Vercel.AI.Mcp/HttpMcpTransport/), [SseMcpTransport](/api/Vercel.AI.Mcp/SseMcpTransport/), [StdioMcpTransport](/api/Vercel.AI.Mcp/StdioMcpTransport/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L338)
