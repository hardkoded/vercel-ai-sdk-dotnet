---
title: "IBrowserRealtimeTransport"
description: "The WebSocket transport of a realtime session. Maps to the public surface of BrowserRealtimeTransport. It is an interface so a session can run over a test tr..."
editUrl: false
prev: false
next: false
sidebar:
  label: "IBrowserRealtimeTransport"
  hidden: true
---

<a id="Vercel_AI_IBrowserRealtimeTransport"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public interface IBrowserRealtimeTransport : IDisposable
```


The WebSocket transport of a realtime session. Maps to the public surface of `BrowserRealtimeTransport`. It is
an interface so a session can run over a test transport, as upstream mocks the module.

**Derived:** [BrowserRealtimeTransport](/api/Vercel.AI/BrowserRealtimeTransport/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L72)
