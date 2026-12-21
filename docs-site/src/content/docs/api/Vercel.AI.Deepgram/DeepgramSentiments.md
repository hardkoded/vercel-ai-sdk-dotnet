---
title: "DeepgramSentiments"
description: "Sentiments of a transcription (sentiment: true). Segments is empty both when Deepgram returned none and when none was readable but the average was."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepgramSentiments"
  hidden: true
---

<a id="Vercel_AI_Deepgram_DeepgramSentiments"></a>

Namespace: [Vercel.AI.Deepgram](/api/Vercel.AI.Deepgram/)


```csharp
public sealed class DeepgramSentiments
```


Sentiments of a transcription (`sentiment: true`). [Segments](#Vercel_AI_Deepgram_DeepgramSentiments_Segments) is empty both when Deepgram returned
none and when none was readable but the average was.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L189)

## Properties

<a id="Vercel_AI_Deepgram_DeepgramSentiments_Average_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSentiments_Average"></a>

### Average


```csharp
public DeepgramSentimentAverage? Average { get; set; }
```


The average sentiment.

**Value:** [DeepgramSentimentAverage](/api/Vercel.AI.Deepgram/DeepgramSentimentAverage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L195)

<a id="Vercel_AI_Deepgram_DeepgramSentiments_Segments_"></a>
<a id="Vercel_AI_Deepgram_DeepgramSentiments_Segments"></a>

### Segments


```csharp
public List<DeepgramSentimentSegment> Segments { get; set; }
```


The segments.

**Value:** [List&lt;DeepgramSentimentSegment&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L192)
