---
title: "RealtimeWebRTCEnvironment"
description: "The browser APIs BrowserRealtimeWebRTC uses: RTCPeerConnection, navigator.mediaDevices.getUserMedia, the audio element and fetch. They have no .NET counterpa..."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeWebRTCEnvironment"
  hidden: true
---

<a id="Vercel_AI_RealtimeWebRTCEnvironment"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeWebRTCEnvironment
```


The browser APIs [BrowserRealtimeWebRTC](/api/Vercel.AI/BrowserRealtimeWebRTC/) uses: `RTCPeerConnection`,
`navigator.mediaDevices.getUserMedia`, the audio element and `fetch`. They have no .NET counterpart, so
the host supplies them.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L305)

## Constructors

<a id="Vercel_AI_RealtimeWebRTCEnvironment__ctor_"></a>
<a id="Vercel_AI_RealtimeWebRTCEnvironment__ctor_System_Func_Vercel_AI_IRealtimePeerConnection__System_Func_System_Threading_Tasks_Task_Vercel_AI_IRealtimeMediaStream___System_Func_Vercel_AI_IRealtimeAudioElement__System_Func_System_Collections_Generic_IReadOnlyList_Vercel_AI_IRealtimeMediaStreamTrack__Vercel_AI_IRealtimeMediaStream__"></a>

### `RealtimeWebRTCEnvironment(Func<IRealtimePeerConnection>, Func<Task<IRealtimeMediaStream>>, Func<IRealtimeAudioElement>, Func<IReadOnlyList<IRealtimeMediaStreamTrack>, IRealtimeMediaStream>)`


```csharp
public RealtimeWebRTCEnvironment(Func<IRealtimePeerConnection> createPeerConnection, Func<Task<IRealtimeMediaStream>> getUserMediaAsync, Func<IRealtimeAudioElement> createAudioElement, Func<IReadOnlyList<IRealtimeMediaStreamTrack>, IRealtimeMediaStream> createMediaStream)
```


Creates the environment.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `createPeerConnection` | [Func&lt;IRealtimePeerConnection&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |
| `getUserMediaAsync` | [Func&lt;Task&lt;IRealtimeMediaStream&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |
| `createAudioElement` | [Func&lt;IRealtimeAudioElement&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |
| `createMediaStream` | [Func&lt;IReadOnlyList&lt;IRealtimeMediaStreamTrack&gt;, IRealtimeMediaStream&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L310)

## Properties

<a id="Vercel_AI_RealtimeWebRTCEnvironment_CreateAudioElement_"></a>
<a id="Vercel_AI_RealtimeWebRTCEnvironment_CreateAudioElement"></a>

### CreateAudioElement


```csharp
public Func<IRealtimeAudioElement> CreateAudioElement { get; }
```


Creates the audio output. Maps to `document.createElement('audio')`.

**Value:** [Func&lt;IRealtimeAudioElement&gt;](https://learn.microsoft.com/dotnet/api/system.func-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L334)

<a id="Vercel_AI_RealtimeWebRTCEnvironment_CreateMediaStream_"></a>
<a id="Vercel_AI_RealtimeWebRTCEnvironment_CreateMediaStream"></a>

### CreateMediaStream


```csharp
public Func<IReadOnlyList<IRealtimeMediaStreamTrack>, IRealtimeMediaStream> CreateMediaStream { get; }
```


Wraps a remote track in a stream. Maps to `new MediaStream([track])`.

**Value:** [Func&lt;IReadOnlyList&lt;IRealtimeMediaStreamTrack&gt;, IRealtimeMediaStream&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L337)

<a id="Vercel_AI_RealtimeWebRTCEnvironment_CreatePeerConnection_"></a>
<a id="Vercel_AI_RealtimeWebRTCEnvironment_CreatePeerConnection"></a>

### CreatePeerConnection


```csharp
public Func<IRealtimePeerConnection> CreatePeerConnection { get; }
```


Creates a peer connection. Maps to `new RTCPeerConnection()`.

**Value:** [Func&lt;IRealtimePeerConnection&gt;](https://learn.microsoft.com/dotnet/api/system.func-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L328)

<a id="Vercel_AI_RealtimeWebRTCEnvironment_GetUserMediaAsync_"></a>
<a id="Vercel_AI_RealtimeWebRTCEnvironment_GetUserMediaAsync"></a>

### GetUserMediaAsync


```csharp
public Func<Task<IRealtimeMediaStream>> GetUserMediaAsync { get; }
```


Opens the microphone. Maps to `navigator.mediaDevices.getUserMedia({ audio: true })`.

**Value:** [Func&lt;Task&lt;IRealtimeMediaStream&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L331)

<a id="Vercel_AI_RealtimeWebRTCEnvironment_SendAsync_"></a>
<a id="Vercel_AI_RealtimeWebRTCEnvironment_SendAsync"></a>

### SendAsync


```csharp
public Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>>? SendAsync { get; init; }
```


Sends the session request. Maps to `fetch`. Defaults to a shared [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient).

**Value:** [Func&lt;HttpRequestMessage, CancellationToken, Task&lt;HttpResponseMessage&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebRTC.cs#L343)
