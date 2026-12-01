---
title: "IMcpEventOperations"
description: "Bound to an authorized account and destination by the application. The backend owns callback provisioning, verification, persistence, renewal and cleanup. Im..."
editUrl: false
prev: false
next: false
sidebar:
  label: "IMcpEventOperations"
  hidden: true
---

<a id="Vercel_AI_Mcp_IMcpEventOperations"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public interface IMcpEventOperations
```


Bound to an authorized account and destination by the application. The backend owns callback provisioning,
verification, persistence, renewal and cleanup. Implementations must honor the cancellation token and preserve
actionable errors. Cancelling a request does not cancel an already accepted remote subscription.
Maps to `MCPEventOperations`.

**Derived:** [ManagedMcpEvents](/api/Vercel.AI.Mcp/ManagedMcpEvents/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L114)
