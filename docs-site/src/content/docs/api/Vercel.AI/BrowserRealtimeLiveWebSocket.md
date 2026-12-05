---
title: "BrowserRealtimeLiveWebSocket"
description: "Continuous PCM16 audio-chunk media over a WebSocket relay or client-secret connection. Maps to BrowserRealtimeLiveWebSocket."
editUrl: false
prev: false
next: false
sidebar:
  label: "BrowserRealtimeLiveWebSocket"
  hidden: true
---

<a id="Vercel_AI_BrowserRealtimeLiveWebSocket"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class BrowserRealtimeLiveWebSocket : IDisposable
```


Continuous PCM16 audio-chunk media over a WebSocket relay or client-secret connection. Maps to `BrowserRealtimeLiveWebSocket`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L104)

## Constructors

<a id="Vercel_AI_BrowserRealtimeLiveWebSocket__ctor_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocket__ctor_Vercel_AI_BrowserRealtimeLiveWebSocketOptions_"></a>

### BrowserRealtimeLiveWebSocket(BrowserRealtimeLiveWebSocketOptions)


```csharp
public BrowserRealtimeLiveWebSocket(BrowserRealtimeLiveWebSocketOptions options)
```


Creates the Live WebSocket.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [BrowserRealtimeLiveWebSocketOptions](/api/Vercel.AI/BrowserRealtimeLiveWebSocketOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L122)

## Methods

<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_Connect_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_Connect_Vercel_AI_BrowserRealtimeLiveConnectOptions_"></a>

### Connect(BrowserRealtimeLiveConnectOptions)


```csharp
public void Connect(BrowserRealtimeLiveConnectOptions options)
```


Opens the relay, after [Prepare(BrowserRealtimeLivePrepareOptions)](#Vercel_AI_BrowserRealtimeLiveWebSocket_Prepare_Vercel_AI_BrowserRealtimeLivePrepareOptions_). Maps to `connect`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [BrowserRealtimeLiveConnectOptions](/api/Vercel.AI/BrowserRealtimeLiveConnectOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L182)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_Dispose_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_Dispose"></a>

### Dispose()


```csharp
public void Dispose()
```


Releases the connection and media. Maps to `dispose`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L413)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_Finish_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_Finish"></a>

### Finish()


```csharp
public Task Finish()
```


Drains accepted incoming events. Maps to `finish`.

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L410)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_Open_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_Open_Vercel_AI_BrowserRealtimeConnectOptions_"></a>

### Open(BrowserRealtimeConnectOptions)


```csharp
public void Open(BrowserRealtimeConnectOptions connection)
```


Opens the socket through an application relay or with a client secret. Maps to `open`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `connection` | [BrowserRealtimeConnectOptions](/api/Vercel.AI/BrowserRealtimeConnectOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L251)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_PlayAudio_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_PlayAudio_System_String_"></a>

### PlayAudio(string)


```csharp
public void PlayAudio(string audio)
```


Plays a base64 encoded PCM16 chunk. Maps to `playAudio`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `audio` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L381)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_Prepare_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_Prepare_Vercel_AI_BrowserRealtimeLivePrepareOptions_"></a>

### Prepare(BrowserRealtimeLivePrepareOptions)


```csharp
public int Prepare(BrowserRealtimeLivePrepareOptions options)
```


Resets media and primes playback; call while still in the user gesture. Maps to `prepare`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [BrowserRealtimeLivePrepareOptions](/api/Vercel.AI/BrowserRealtimeLivePrepareOptions/) |  |

**Returns:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L206)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_ResumeCapture_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_ResumeCapture_Vercel_AI_IRealtimeMediaStream_"></a>

### ResumeCapture(IRealtimeMediaStream?)


```csharp
public Task ResumeCapture(IRealtimeMediaStream? suppliedStream = null)
```


Starts or restarts the microphone. Maps to `resumeCapture`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `suppliedStream` | [IRealtimeMediaStream](/api/Vercel.AI/IRealtimeMediaStream/) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L292)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_ResumePlayback_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_ResumePlayback"></a>

### ResumePlayback()


```csharp
public Task ResumePlayback()
```


Resumes paused playback at the live edge. Maps to `resumePlayback`.

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L397)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_SendEvent_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_SendEvent_Vercel_AI_Provider_RealtimeModelV4ClientEvent_System_Func_System_Boolean__"></a>

### `SendEvent(RealtimeModelV4ClientEvent, Func<bool>?)`


```csharp
public Task SendEvent(RealtimeModelV4ClientEvent clientEvent, Func<bool>? shouldSend = null)
```


Sends a client event. Maps to `sendEvent`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `clientEvent` | [RealtimeModelV4ClientEvent](/api/Vercel.AI.Provider/RealtimeModelV4ClientEvent/) |  |
| `shouldSend` | [Func&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L347)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_StartCapture_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_StartCapture"></a>

### StartCapture()


```csharp
public void StartCapture()
```


Starts the microphone once the provider is ready. Maps to `startCapture`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L280)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_StopCapture_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_StopCapture"></a>

### StopCapture()


```csharp
public void StopCapture()
```


Stops the microphone. Maps to `stopCapture`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L400)

<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_StopPlayback_"></a>
<a id="Vercel_AI_BrowserRealtimeLiveWebSocket_StopPlayback"></a>

### StopPlayback()


```csharp
public void StopPlayback()
```


Stops playback. Maps to `stopPlayback`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeLiveWebSocket.cs#L394)
