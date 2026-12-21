---
title: "IMcpCancellationTransport"
description: "A transport that tells the client how an aborted or timed-out request is cancelled on the wire. Maps to the sendsCancellationNotification and dropsAbortedRes..."
editUrl: false
prev: false
next: false
sidebar:
  label: "IMcpCancellationTransport"
  hidden: true
---

<a id="Vercel_AI_Mcp_IMcpCancellationTransport"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public interface IMcpCancellationTransport : IMcpNotificationTransport, IMcpTransport
```


A transport that tells the client how an aborted or timed-out request is cancelled on the wire. Maps to the
`sendsCancellationNotification` and `dropsAbortedResponses` members of upstream's `MCPTransport`. It is a separate
interface because [IMcpTransport](/api/Vercel.AI.Mcp/IMcpTransport/) cannot gain members on netstandard2.0. Transports that own the request id report
it through `onRequestId`, since the client needs it for `notifications/cancelled`.

**Derived:** [HttpMcpTransport](/api/Vercel.AI.Mcp/HttpMcpTransport/), [SseMcpTransport](/api/Vercel.AI.Mcp/SseMcpTransport/), [StdioMcpTransport](/api/Vercel.AI.Mcp/StdioMcpTransport/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L136)
