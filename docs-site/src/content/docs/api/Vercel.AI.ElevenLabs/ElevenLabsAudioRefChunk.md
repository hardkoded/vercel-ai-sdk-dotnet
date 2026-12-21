---
title: "ElevenLabsAudioRefChunk"
description: "A chunk that reuses a range of an existing song. Maps to audioRefChunk."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsAudioRefChunk"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsAudioRefChunk"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsAudioRefChunk : ElevenLabsCompositionChunk
```


A chunk that reuses a range of an existing song. Maps to `audioRefChunk`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ElevenLabsCompositionChunk](/api/Vercel.AI.ElevenLabs/ElevenLabsCompositionChunk/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L121)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsAudioRefChunk_Range_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsAudioRefChunk_Range"></a>

### Range


```csharp
public ElevenLabsTimeRange Range { get; set; }
```


The range of the song.

**Value:** [ElevenLabsTimeRange](/api/Vercel.AI.ElevenLabs/ElevenLabsTimeRange/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L127)

<a id="Vercel_AI_ElevenLabs_ElevenLabsAudioRefChunk_SongId_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsAudioRefChunk_SongId"></a>

### SongId


```csharp
public string SongId { get; set; }
```


The ID of the song. Maps to `song_id`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L124)
