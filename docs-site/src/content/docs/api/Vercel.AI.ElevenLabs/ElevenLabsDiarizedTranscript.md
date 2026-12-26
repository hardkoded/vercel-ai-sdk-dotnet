---
title: "ElevenLabsDiarizedTranscript"
description: "The speaker labels of one committed transcript. An entry of diarizedTranscripts."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsDiarizedTranscript"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsDiarizedTranscript"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsDiarizedTranscript
```


The speaker labels of one committed transcript. An entry of `diarizedTranscripts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L55)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsDiarizedTranscript_SegmentIndex_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsDiarizedTranscript_SegmentIndex"></a>

### SegmentIndex


```csharp
[JsonPropertyName("segment_index")]
public int? SegmentIndex { get; set; }
```


Matches `segmentIndex` of the `transcript-final` part.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L58)

<a id="Vercel_AI_ElevenLabs_ElevenLabsDiarizedTranscript_Text_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsDiarizedTranscript_Text"></a>

### Text


```csharp
[JsonPropertyName("text")]
public string Text { get; set; }
```


The committed text.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L62)

<a id="Vercel_AI_ElevenLabs_ElevenLabsDiarizedTranscript_Words_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsDiarizedTranscript_Words"></a>

### Words


```csharp
[JsonPropertyName("words")]
public IReadOnlyList<ElevenLabsRealtimeTranscriptionWord> Words { get; set; }
```


The words with their final speaker ids.

**Value:** [IReadOnlyList&lt;ElevenLabsRealtimeTranscriptionWord&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L66)
