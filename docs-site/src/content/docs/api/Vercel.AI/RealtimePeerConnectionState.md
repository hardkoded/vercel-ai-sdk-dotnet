---
title: "RealtimePeerConnectionState"
description: "The state of a peer connection. Maps to RTCPeerConnection.connectionState."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimePeerConnectionState"
  hidden: true
---

<a id="Vercel_AI_RealtimePeerConnectionState"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public enum RealtimePeerConnectionState
```


The state of a peer connection. Maps to `RTCPeerConnection.connectionState`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L141)

## Fields

<a id="Vercel_AI_RealtimePeerConnectionState_Closed"></a>

### Closed


```csharp
Closed = 5
```


The connection is closed.

**Value:** [RealtimePeerConnectionState](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L159)

<a id="Vercel_AI_RealtimePeerConnectionState_Connected"></a>

### Connected


```csharp
Connected = 2
```


The connection is connected.

**Value:** [RealtimePeerConnectionState](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L150)

<a id="Vercel_AI_RealtimePeerConnectionState_Connecting"></a>

### Connecting


```csharp
Connecting = 1
```


The connection is connecting.

**Value:** [RealtimePeerConnectionState](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L147)

<a id="Vercel_AI_RealtimePeerConnectionState_Disconnected"></a>

### Disconnected


```csharp
Disconnected = 3
```


The connection lost its transport and may recover.

**Value:** [RealtimePeerConnectionState](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L153)

<a id="Vercel_AI_RealtimePeerConnectionState_Failed"></a>

### Failed


```csharp
Failed = 4
```


The connection failed.

**Value:** [RealtimePeerConnectionState](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L156)

<a id="Vercel_AI_RealtimePeerConnectionState_New"></a>

### New


```csharp
New = 0
```


The connection is new.

**Value:** [RealtimePeerConnectionState](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L144)
