---
title: "RealtimeTrackEvent"
description: "A remote track. Maps to the RTCTrackEvent of ontrack."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeTrackEvent"
  hidden: true
---

<a id="Vercel_AI_RealtimeTrackEvent"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeTrackEvent
```


A remote track. Maps to the `RTCTrackEvent` of `ontrack`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L201)

## Constructors

<a id="Vercel_AI_RealtimeTrackEvent__ctor_"></a>
<a id="Vercel_AI_RealtimeTrackEvent__ctor_Vercel_AI_IRealtimeMediaStreamTrack_System_Collections_Generic_IReadOnlyList_Vercel_AI_IRealtimeMediaStream__"></a>

### `RealtimeTrackEvent(IRealtimeMediaStreamTrack, IReadOnlyList<IRealtimeMediaStream>)`


```csharp
public RealtimeTrackEvent(IRealtimeMediaStreamTrack track, IReadOnlyList<IRealtimeMediaStream> streams)
```


Creates a track event.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `track` | [IRealtimeMediaStreamTrack](/api/Vercel.AI/IRealtimeMediaStreamTrack/) |  |
| `streams` | [IReadOnlyList&lt;IRealtimeMediaStream&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L204)

## Properties

<a id="Vercel_AI_RealtimeTrackEvent_Streams_"></a>
<a id="Vercel_AI_RealtimeTrackEvent_Streams"></a>

### Streams


```csharp
public IReadOnlyList<IRealtimeMediaStream> Streams { get; }
```


The streams the track belongs to.

**Value:** [IReadOnlyList&lt;IRealtimeMediaStream&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L217)

<a id="Vercel_AI_RealtimeTrackEvent_Track_"></a>
<a id="Vercel_AI_RealtimeTrackEvent_Track"></a>

### Track


```csharp
public IRealtimeMediaStreamTrack Track { get; }
```


The remote track.

**Value:** [IRealtimeMediaStreamTrack](/api/Vercel.AI/IRealtimeMediaStreamTrack/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L214)
