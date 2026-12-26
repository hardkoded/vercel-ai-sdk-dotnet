---
title: "ElevenLabsSectionSource"
description: "The part of a song a section is derived from. Maps to source_from."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsSectionSource"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsSectionSource"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsSectionSource
```


The part of a song a section is derived from. Maps to `source_from`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L208)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsSectionSource_NegativeRanges_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSectionSource_NegativeRanges"></a>

### NegativeRanges


```csharp
public IReadOnlyList<ElevenLabsTimeRange>? NegativeRanges { get; set; }
```


Ranges to leave out. Maps to `negative_ranges`.

**Value:** [IReadOnlyList&lt;ElevenLabsTimeRange&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L217)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSectionSource_Range_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSectionSource_Range"></a>

### Range


```csharp
public ElevenLabsTimeRange Range { get; set; }
```


The range to use.

**Value:** [ElevenLabsTimeRange](/api/Vercel.AI.ElevenLabs/ElevenLabsTimeRange/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L214)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSectionSource_SongId_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSectionSource_SongId"></a>

### SongId


```csharp
public string SongId { get; set; }
```


The ID of the song. Maps to `song_id`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L211)
