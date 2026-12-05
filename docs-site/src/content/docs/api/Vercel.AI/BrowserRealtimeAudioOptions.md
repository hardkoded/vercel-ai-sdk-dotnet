---
title: "BrowserRealtimeAudioOptions"
description: "Options of a IBrowserRealtimeAudio. Maps to BrowserRealtimeAudioOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "BrowserRealtimeAudioOptions"
  hidden: true
---

<a id="Vercel_AI_BrowserRealtimeAudioOptions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class BrowserRealtimeAudioOptions
```


Options of a [IBrowserRealtimeAudio](/api/Vercel.AI/IBrowserRealtimeAudio/). Maps to `BrowserRealtimeAudioOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L8)

## Properties

<a id="Vercel_AI_BrowserRealtimeAudioOptions_CaptureSampleRate_"></a>
<a id="Vercel_AI_BrowserRealtimeAudioOptions_CaptureSampleRate"></a>

### CaptureSampleRate


```csharp
public int CaptureSampleRate { get; init; }
```


The capture sample rate.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L11)

<a id="Vercel_AI_BrowserRealtimeAudioOptions_Environment_"></a>
<a id="Vercel_AI_BrowserRealtimeAudioOptions_Environment"></a>

### Environment


```csharp
public RealtimeAudioEnvironment? Environment { get; init; }
```


The audio APIs [BrowserRealtimeAudio](/api/Vercel.AI/BrowserRealtimeAudio/) needs. Required by [BrowserRealtimeAudio](/api/Vercel.AI/BrowserRealtimeAudio/), unused
by a host supplied [IBrowserRealtimeAudio](/api/Vercel.AI/IBrowserRealtimeAudio/). .NET-only: the browser provides them as globals.

**Value:** [RealtimeAudioEnvironment](/api/Vercel.AI/RealtimeAudioEnvironment/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L38)

<a id="Vercel_AI_BrowserRealtimeAudioOptions_MaxPlaybackSeconds_"></a>
<a id="Vercel_AI_BrowserRealtimeAudioOptions_MaxPlaybackSeconds"></a>

### MaxPlaybackSeconds


```csharp
public double? MaxPlaybackSeconds { get; init; }
```


The playback buffer budget in seconds. Playback pauses past it until `ResumePlaybackAsync`. Defaults to no
bound. Maps to `maxPlaybackSeconds`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L32)

<a id="Vercel_AI_BrowserRealtimeAudioOptions_OnAudio_"></a>
<a id="Vercel_AI_BrowserRealtimeAudioOptions_OnAudio"></a>

### OnAudio


```csharp
public Action<string>? OnAudio { get; init; }
```


Receives each captured, base64 encoded audio chunk. Maps to `onAudio`.

**Value:** [Action&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L17)

<a id="Vercel_AI_BrowserRealtimeAudioOptions_OnCapturingChange_"></a>
<a id="Vercel_AI_BrowserRealtimeAudioOptions_OnCapturingChange"></a>

### OnCapturingChange


```csharp
public Action<bool>? OnCapturingChange { get; init; }
```


Receives capture state changes. Maps to `onCapturingChange`.

**Value:** [Action&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L23)

<a id="Vercel_AI_BrowserRealtimeAudioOptions_OnError_"></a>
<a id="Vercel_AI_BrowserRealtimeAudioOptions_OnError"></a>

### OnError


```csharp
public Action<Exception>? OnError { get; init; }
```


Receives audio errors. Maps to `onError`.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L20)

<a id="Vercel_AI_BrowserRealtimeAudioOptions_OnPlayingChange_"></a>
<a id="Vercel_AI_BrowserRealtimeAudioOptions_OnPlayingChange"></a>

### OnPlayingChange


```csharp
public Action<bool>? OnPlayingChange { get; init; }
```


Receives playback state changes. Maps to `onPlayingChange`.

**Value:** [Action&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L26)

<a id="Vercel_AI_BrowserRealtimeAudioOptions_PlaybackSampleRate_"></a>
<a id="Vercel_AI_BrowserRealtimeAudioOptions_PlaybackSampleRate"></a>

### PlaybackSampleRate


```csharp
public int PlaybackSampleRate { get; init; }
```


The playback sample rate.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L14)
