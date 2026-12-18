---
title: "ConnectRealtime"
description: "Opens a server-owned realtime connection. Maps to connectRealtime in connect-realtime.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "ConnectRealtime"
  hidden: true
---

<a id="Vercel_AI_ConnectRealtime"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public static class ConnectRealtime
```


Opens a server-owned realtime connection. Maps to `connectRealtime` in `connect-realtime.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ConnectRealtime.cs#L113)

## Methods

<a id="Vercel_AI_ConnectRealtime_ConnectAsync_"></a>
<a id="Vercel_AI_ConnectRealtime_ConnectAsync_Vercel_AI_ConnectRealtimeOptions_"></a>

### ConnectAsync(ConnectRealtimeOptions)


```csharp
public static Task<RealtimeConnection> ConnectAsync(ConnectRealtimeOptions options)
```


Opens a server-owned WebSocket connection to a realtime model and returns a connection that sends normalized
client events and yields normalized server events. The model's server credentials stay on the server. Resolves
once the socket is open and, unless [SendStartupEvent](/api/Vercel.AI/ConnectRealtimeOptions/#Vercel_AI_ConnectRealtimeOptions_SendStartupEvent) is false, the model's
startup event has been sent.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [ConnectRealtimeOptions](/api/Vercel.AI/ConnectRealtimeOptions/) |  |

**Returns:** [Task&lt;RealtimeConnection&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ConnectRealtime.cs#L121)
