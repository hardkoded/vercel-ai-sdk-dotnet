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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L10)

## Properties

<a id="Vercel_AI_BrowserRealtimeAudioOptions_CaptureSampleRate_"></a>
<a id="Vercel_AI_BrowserRealtimeAudioOptions_CaptureSampleRate"></a>

### CaptureSampleRate


```csharp
public int CaptureSampleRate { get; init; }
```


The capture sample rate.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L13)

<a id="Vercel_AI_BrowserRealtimeAudioOptions_OnAudio_"></a>
<a id="Vercel_AI_BrowserRealtimeAudioOptions_OnAudio"></a>

### OnAudio


```csharp
public Action<string>? OnAudio { get; init; }
```


Receives each captured, base64 encoded audio chunk. Maps to `onAudio`.

**Value:** [Action&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L19)

<a id="Vercel_AI_BrowserRealtimeAudioOptions_OnCapturingChange_"></a>
<a id="Vercel_AI_BrowserRealtimeAudioOptions_OnCapturingChange"></a>

### OnCapturingChange


```csharp
public Action<bool>? OnCapturingChange { get; init; }
```


Receives capture state changes. Maps to `onCapturingChange`.

**Value:** [Action&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L25)

<a id="Vercel_AI_BrowserRealtimeAudioOptions_OnError_"></a>
<a id="Vercel_AI_BrowserRealtimeAudioOptions_OnError"></a>

### OnError


```csharp
public Action<Exception>? OnError { get; init; }
```


Receives audio errors. Maps to `onError`.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L22)

<a id="Vercel_AI_BrowserRealtimeAudioOptions_OnPlayingChange_"></a>
<a id="Vercel_AI_BrowserRealtimeAudioOptions_OnPlayingChange"></a>

### OnPlayingChange


```csharp
public Action<bool>? OnPlayingChange { get; init; }
```


Receives playback state changes. Maps to `onPlayingChange`.

**Value:** [Action&lt;bool&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L28)

<a id="Vercel_AI_BrowserRealtimeAudioOptions_PlaybackSampleRate_"></a>
<a id="Vercel_AI_BrowserRealtimeAudioOptions_PlaybackSampleRate"></a>

### PlaybackSampleRate


```csharp
public int PlaybackSampleRate { get; init; }
```


The playback sample rate.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/BrowserRealtimeAudio.cs#L16)
