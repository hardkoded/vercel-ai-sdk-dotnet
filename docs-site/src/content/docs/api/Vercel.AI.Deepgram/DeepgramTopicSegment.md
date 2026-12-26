---
title: "DeepgramTopicSegment"
description: "A segment with its topics."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepgramTopicSegment"
  hidden: true
---

<a id="Vercel_AI_Deepgram_DeepgramTopicSegment"></a>

Namespace: [Vercel.AI.Deepgram](/api/Vercel.AI.Deepgram/)


```csharp
public sealed class DeepgramTopicSegment
```


A segment with its topics.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L102)

## Properties

<a id="Vercel_AI_Deepgram_DeepgramTopicSegment_EndWord_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTopicSegment_EndWord"></a>

### EndWord


```csharp
public double EndWord { get; set; }
```


Index of the last word.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L111)

<a id="Vercel_AI_Deepgram_DeepgramTopicSegment_StartWord_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTopicSegment_StartWord"></a>

### StartWord


```csharp
public double StartWord { get; set; }
```


Index of the first word.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L108)

<a id="Vercel_AI_Deepgram_DeepgramTopicSegment_Text_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTopicSegment_Text"></a>

### Text


```csharp
public string Text { get; set; }
```


Text of the segment.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L105)

<a id="Vercel_AI_Deepgram_DeepgramTopicSegment_Topics_"></a>
<a id="Vercel_AI_Deepgram_DeepgramTopicSegment_Topics"></a>

### Topics


```csharp
public List<DeepgramTopic> Topics { get; set; }
```


The topics of the segment.

**Value:** [List&lt;DeepgramTopic&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L114)
