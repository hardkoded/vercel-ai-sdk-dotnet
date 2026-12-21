---
title: "IMcpServerRequestTransport"
description: "A transport that delivers the messages the server sends and accepts the client's replies, so the client can answer server requests such as ping and elicitati..."
editUrl: false
prev: false
next: false
sidebar:
  label: "IMcpServerRequestTransport"
  hidden: true
---

<a id="Vercel_AI_Mcp_IMcpServerRequestTransport"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public interface IMcpServerRequestTransport : IMcpTransport
```


A transport that delivers the messages the server sends and accepts the client's replies, so the client can answer server requests such
as `ping` and `elicitation/create`. Maps to the `onmessage`, `onerror` and `send` members of upstream's
`MCPTransport`. It is a separate interface because [IMcpTransport](/api/Vercel.AI.Mcp/IMcpTransport/) cannot gain members on netstandard2.0.

**Derived:** [HttpMcpTransport](/api/Vercel.AI.Mcp/HttpMcpTransport/), [SseMcpTransport](/api/Vercel.AI.Mcp/SseMcpTransport/), [StdioMcpTransport](/api/Vercel.AI.Mcp/StdioMcpTransport/), [WebMcpTransport](/api/Vercel.AI.Mcp/WebMcpTransport/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L50)
