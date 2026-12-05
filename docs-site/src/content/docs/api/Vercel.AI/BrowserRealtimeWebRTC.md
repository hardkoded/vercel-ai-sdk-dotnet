---
title: "BrowserRealtimeWebRTC"
description: "A realtime session over WebRTC: an SDP exchange through the app's endpoint, a data channel for events, the microphone and the model's audio. Maps to BrowserR..."
editUrl: false
prev: false
next: false
sidebar:
  label: "BrowserRealtimeWebRTC"
  hidden: true
---

<a id="Vercel_AI_BrowserRealtimeWebRTC"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class BrowserRealtimeWebRTC : IDisposable
```


A realtime session over WebRTC: an SDP exchange through the app's endpoint, a data channel for events, the
microphone and the model's audio. Maps to `BrowserRealtimeWebRTC`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L123)

## Constructors

<a id="Vercel_AI_BrowserRealtimeWebRTC__ctor_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTC__ctor_Vercel_AI_BrowserRealtimeWebRTCOptions_"></a>

### BrowserRealtimeWebRTC(BrowserRealtimeWebRTCOptions)


```csharp
public BrowserRealtimeWebRTC(BrowserRealtimeWebRTCOptions options)
```


Creates a transport.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [BrowserRealtimeWebRTCOptions](/api/Vercel.AI/BrowserRealtimeWebRTCOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L152)

## Methods

<a id="Vercel_AI_BrowserRealtimeWebRTC_ConnectAsync_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTC_ConnectAsync_Vercel_AI_BrowserRealtimeWebRTCConnectOptions_"></a>

### ConnectAsync(BrowserRealtimeWebRTCConnectOptions)


```csharp
public Task ConnectAsync(BrowserRealtimeWebRTCConnectOptions connectOptions)
```


Starts a session, replacing any current one. Maps to `connect`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `connectOptions` | [BrowserRealtimeWebRTCConnectOptions](/api/Vercel.AI/BrowserRealtimeWebRTCConnectOptions/) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L165)

<a id="Vercel_AI_BrowserRealtimeWebRTC_Dispose_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTC_Dispose"></a>

### Dispose()


```csharp
public void Dispose()
```


Retires the connection and releases what it owns. Maps to `dispose`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L705)

<a id="Vercel_AI_BrowserRealtimeWebRTC_FinishAsync_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTC_FinishAsync"></a>

### FinishAsync()


```csharp
public Task FinishAsync()
```


Delivers events already received, then stops. Maps to `finish`.

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L591)

<a id="Vercel_AI_BrowserRealtimeWebRTC_ResumePlaybackAsync_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTC_ResumePlaybackAsync"></a>

### ResumePlaybackAsync()


```csharp
public Task ResumePlaybackAsync()
```


Resumes the model's audio. Maps to `resumePlayback`.

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L574)

<a id="Vercel_AI_BrowserRealtimeWebRTC_SendEventAsync_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTC_SendEventAsync_Vercel_AI_Provider_RealtimeModelV4ClientEvent_System_Func_System_Boolean__"></a>

### `SendEventAsync(RealtimeModelV4ClientEvent, Func<bool>?)`


```csharp
public Task SendEventAsync(RealtimeModelV4ClientEvent clientEvent, Func<bool>? shouldSend = null)
```


Sends a client event. Throws before queueing when the data channel is not open. Maps to `sendEvent`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `clientEvent` | [RealtimeModelV4ClientEvent](/api/Vercel.AI.Provider/RealtimeModelV4ClientEvent/) |  |
| `shouldSend` | [Func&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L560)

<a id="Vercel_AI_BrowserRealtimeWebRTC_StartCaptureAsync_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTC_StartCaptureAsync_Vercel_AI_IRealtimeMediaStream_"></a>

### StartCaptureAsync(IRealtimeMediaStream?)


```csharp
public Task StartCaptureAsync(IRealtimeMediaStream? supplied = null)
```


Starts publishing a microphone, replacing the current one. Maps to `startCapture`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `supplied` | [IRealtimeMediaStream](/api/Vercel.AI/IRealtimeMediaStream/) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L627)

<a id="Vercel_AI_BrowserRealtimeWebRTC_StopCaptureAsync_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTC_StopCaptureAsync"></a>

### StopCaptureAsync()


```csharp
public Task StopCaptureAsync()
```


Stops publishing the microphone. Maps to `stopCapture`.

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L594)

<a id="Vercel_AI_BrowserRealtimeWebRTC_StopPlayback_"></a>
<a id="Vercel_AI_BrowserRealtimeWebRTC_StopPlayback"></a>

### StopPlayback()


```csharp
public void StopPlayback()
```


Pauses the model's audio. Maps to `stopPlayback`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeWebRTC.cs#L585)
