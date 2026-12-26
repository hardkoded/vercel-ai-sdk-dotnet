---
title: "IMcpEventStore"
description: "Use durable, private storage scoped to one MCP server and authenticated principal. UpdateAsync(string, McpEventSubscriptionPatch, CancellationToken) must ato..."
editUrl: false
prev: false
next: false
sidebar:
  label: "IMcpEventStore"
  hidden: true
---

<a id="Vercel_AI_Mcp_IMcpEventStore"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public interface IMcpEventStore
```


Use durable, private storage scoped to one MCP server and authenticated principal. [UpdateAsync(string, McpEventSubscriptionPatch, CancellationToken)](#Vercel_AI_Mcp_IMcpEventStore_UpdateAsync_System_String_Vercel_AI_Mcp_McpEventSubscriptionPatch_System_Threading_CancellationToken_) must
atomically merge only the supplied fields. Never expose these records to a browser: `Delivery.Secret`
authenticates webhooks. Maps to `MCPEventStore`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L410)
