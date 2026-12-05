---
title: "BrowserRealtimeAudio"
description: "Microphone capture and speaker playback over an audio context. Maps to BrowserRealtimeAudio. Members are serialized by a lock, and callbacks run on the calli..."
editUrl: false
prev: false
next: false
sidebar:
  label: "BrowserRealtimeAudio"
  hidden: true
---

<a id="Vercel_AI_BrowserRealtimeAudio"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class BrowserRealtimeAudio : IBrowserRealtimeAudio, IDisposable
```


Microphone capture and speaker playback over an audio context. Maps to `BrowserRealtimeAudio`. Members are
serialized by a lock, and callbacks run on the calling thread.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IBrowserRealtimeAudio](/api/Vercel.AI/IBrowserRealtimeAudio/), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L73)

## Constructors

<a id="Vercel_AI_BrowserRealtimeAudio__ctor_"></a>
<a id="Vercel_AI_BrowserRealtimeAudio__ctor_Vercel_AI_BrowserRealtimeAudioOptions_"></a>

### BrowserRealtimeAudio(BrowserRealtimeAudioOptions)


```csharp
public BrowserRealtimeAudio(BrowserRealtimeAudioOptions options)
```


Creates the audio.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [BrowserRealtimeAudioOptions](/api/Vercel.AI/BrowserRealtimeAudioOptions/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L97)

## Methods

<a id="Vercel_AI_BrowserRealtimeAudio_Dispose_"></a>
<a id="Vercel_AI_BrowserRealtimeAudio_Dispose"></a>

### Dispose()


```csharp
public void Dispose()
```


Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L367)

<a id="Vercel_AI_BrowserRealtimeAudio_EnsurePlaybackContext_"></a>
<a id="Vercel_AI_BrowserRealtimeAudio_EnsurePlaybackContext"></a>

### EnsurePlaybackContext()


```csharp
public void EnsurePlaybackContext()
```


Prepares playback. Maps to `ensurePlaybackContext`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L111)

<a id="Vercel_AI_BrowserRealtimeAudio_GetPlaybackPosition_"></a>
<a id="Vercel_AI_BrowserRealtimeAudio_GetPlaybackPosition"></a>

### GetPlaybackPosition()


```csharp
public (string ItemId, int AudioEndMs)? GetPlaybackPosition()
```


The playback position, when known. Maps to `getPlaybackPosition`.

**Returns:** [(string ItemId, int AudioEndMs)?](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L322)

<a id="Vercel_AI_BrowserRealtimeAudio_PlayAudio_"></a>
<a id="Vercel_AI_BrowserRealtimeAudio_PlayAudio_System_String_System_String_"></a>

### PlayAudio(string, string?)


```csharp
public void PlayAudio(string delta, string? itemId = null)
```


Plays a base64 encoded audio chunk. Maps to `playAudio`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `delta` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `itemId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L280)

<a id="Vercel_AI_BrowserRealtimeAudio_ResumePlaybackAsync_"></a>
<a id="Vercel_AI_BrowserRealtimeAudio_ResumePlaybackAsync"></a>

### ResumePlaybackAsync()


```csharp
public Task ResumePlaybackAsync()
```


Resumes playback. Maps to `resumePlayback`.

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L120)

<a id="Vercel_AI_BrowserRealtimeAudio_StartCapture_"></a>
<a id="Vercel_AI_BrowserRealtimeAudio_StartCapture_Vercel_AI_IRealtimeMediaStream_System_Boolean_"></a>

### StartCapture(IRealtimeMediaStream, bool)


```csharp
public void StartCapture(IRealtimeMediaStream stream, bool ownsStream = true)
```


Starts capturing a stream. Maps to `startCapture`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `stream` | [IRealtimeMediaStream](/api/Vercel.AI/IRealtimeMediaStream/) |  |
| `ownsStream` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L159)

<a id="Vercel_AI_BrowserRealtimeAudio_StopCapture_"></a>
<a id="Vercel_AI_BrowserRealtimeAudio_StopCapture"></a>

### StopCapture()


```csharp
public void StopCapture()
```


Stops capturing. Maps to `stopCapture`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L271)

<a id="Vercel_AI_BrowserRealtimeAudio_StopPlayback_"></a>
<a id="Vercel_AI_BrowserRealtimeAudio_StopPlayback"></a>

### StopPlayback()


```csharp
public void StopPlayback()
```


Stops playback. Maps to `stopPlayback`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L313)
