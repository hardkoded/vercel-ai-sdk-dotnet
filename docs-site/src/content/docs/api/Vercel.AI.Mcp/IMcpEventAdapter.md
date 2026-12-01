---
title: "IMcpEventAdapter"
description: "Creates bound subscription operations once per client, before the transport starts. Receives transport metadata, not credentials or a live transport instance..."
editUrl: false
prev: false
next: false
sidebar:
  label: "IMcpEventAdapter"
  hidden: true
---

<a id="Vercel_AI_Mcp_IMcpEventAdapter"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public interface IMcpEventAdapter
```


Creates bound subscription operations once per client, before the transport starts. Receives transport metadata, not
credentials or a live transport instance. HTTP/SSE URLs are the configured endpoints, not resolved redirect targets.
Maps to `MCPEventAdapter`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L176)
