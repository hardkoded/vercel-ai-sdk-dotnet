---
title: "BrowserRealtimeTransportFactory"
description: "Creates the transport of a session. Maps to new BrowserRealtimeTransport(options)."
editUrl: false
prev: false
next: false
sidebar:
  label: "BrowserRealtimeTransportFactory"
  hidden: true
---

<a id="Vercel_AI_BrowserRealtimeTransportFactory"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public delegate IBrowserRealtimeTransport BrowserRealtimeTransportFactory(BrowserRealtimeTransportOptions options)
```


Creates the transport of a session. Maps to `new BrowserRealtimeTransport(options)`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [BrowserRealtimeTransportOptions](/api/Vercel.AI/BrowserRealtimeTransportOptions/) |  |

**Returns:** [IBrowserRealtimeTransport](/api/Vercel.AI/IBrowserRealtimeTransport/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeTransport.cs#L110)
