---
title: "RealtimeDataChannelState"
description: "The state of a data channel. Maps to RTCDataChannel.readyState."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeDataChannelState"
  hidden: true
---

<a id="Vercel_AI_RealtimeDataChannelState"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public enum RealtimeDataChannelState
```


The state of a data channel. Maps to `RTCDataChannel.readyState`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L62)

## Fields

<a id="Vercel_AI_RealtimeDataChannelState_Closed"></a>

### Closed


```csharp
Closed = 3
```


The channel is closed.

**Value:** [RealtimeDataChannelState](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L74)

<a id="Vercel_AI_RealtimeDataChannelState_Closing"></a>

### Closing


```csharp
Closing = 2
```


The channel is closing.

**Value:** [RealtimeDataChannelState](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L71)

<a id="Vercel_AI_RealtimeDataChannelState_Connecting"></a>

### Connecting


```csharp
Connecting = 0
```


The channel is opening.

**Value:** [RealtimeDataChannelState](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L65)

<a id="Vercel_AI_RealtimeDataChannelState_Open"></a>

### Open


```csharp
Open = 1
```


The channel is open.

**Value:** [RealtimeDataChannelState](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L68)
