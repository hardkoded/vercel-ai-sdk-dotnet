---
title: "DeepgramIntentSegment"
description: "A segment with its intents."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepgramIntentSegment"
  hidden: true
---

<a id="Vercel_AI_Deepgram_DeepgramIntentSegment"></a>

Namespace: [Vercel.AI.Deepgram](/api/Vercel.AI.Deepgram/)


```csharp
public sealed class DeepgramIntentSegment
```


A segment with its intents.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L134)

## Properties

<a id="Vercel_AI_Deepgram_DeepgramIntentSegment_EndWord_"></a>
<a id="Vercel_AI_Deepgram_DeepgramIntentSegment_EndWord"></a>

### EndWord


```csharp
public double EndWord { get; set; }
```


Index of the last word.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L143)

<a id="Vercel_AI_Deepgram_DeepgramIntentSegment_Intents_"></a>
<a id="Vercel_AI_Deepgram_DeepgramIntentSegment_Intents"></a>

### Intents


```csharp
public List<DeepgramIntent> Intents { get; set; }
```


The intents of the segment.

**Value:** [List&lt;DeepgramIntent&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L146)

<a id="Vercel_AI_Deepgram_DeepgramIntentSegment_StartWord_"></a>
<a id="Vercel_AI_Deepgram_DeepgramIntentSegment_StartWord"></a>

### StartWord


```csharp
public double StartWord { get; set; }
```


Index of the first word.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L140)

<a id="Vercel_AI_Deepgram_DeepgramIntentSegment_Text_"></a>
<a id="Vercel_AI_Deepgram_DeepgramIntentSegment_Text"></a>

### Text


```csharp
public string Text { get; set; }
```


Text of the segment.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L137)
