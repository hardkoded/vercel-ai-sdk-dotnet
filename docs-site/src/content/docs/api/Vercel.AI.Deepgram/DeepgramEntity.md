---
title: "DeepgramEntity"
description: "One entity Deepgram detected (detectentities). StartWord and EndWord index the channel's words. RawValue is the entity as spoken, before formatting, when Dee..."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepgramEntity"
  hidden: true
---

<a id="Vercel_AI_Deepgram_DeepgramEntity"></a>

Namespace: [Vercel.AI.Deepgram](/api/Vercel.AI.Deepgram/)


```csharp
public sealed class DeepgramEntity
```


One entity Deepgram detected (`detect_entities`). [StartWord](#Vercel_AI_Deepgram_DeepgramEntity_StartWord) and [EndWord](#Vercel_AI_Deepgram_DeepgramEntity_EndWord) index the
channel's words. [RawValue](#Vercel_AI_Deepgram_DeepgramEntity_RawValue) is the entity as spoken, before formatting, when Deepgram returns it. Maps
to `DeepgramEntity`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L56)

## Properties

<a id="Vercel_AI_Deepgram_DeepgramEntity_ChannelIndex_"></a>
<a id="Vercel_AI_Deepgram_DeepgramEntity_ChannelIndex"></a>

### ChannelIndex


```csharp
public int ChannelIndex { get; set; }
```


Index of the audio channel.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L59)

<a id="Vercel_AI_Deepgram_DeepgramEntity_Confidence_"></a>
<a id="Vercel_AI_Deepgram_DeepgramEntity_Confidence"></a>

### Confidence


```csharp
public double? Confidence { get; set; }
```


Confidence of the detection.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L71)

<a id="Vercel_AI_Deepgram_DeepgramEntity_EndWord_"></a>
<a id="Vercel_AI_Deepgram_DeepgramEntity_EndWord"></a>

### EndWord


```csharp
public double EndWord { get; set; }
```


Index of the last word.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L77)

<a id="Vercel_AI_Deepgram_DeepgramEntity_Label_"></a>
<a id="Vercel_AI_Deepgram_DeepgramEntity_Label"></a>

### Label


```csharp
public string Label { get; set; }
```


Entity label.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L62)

<a id="Vercel_AI_Deepgram_DeepgramEntity_RawValue_"></a>
<a id="Vercel_AI_Deepgram_DeepgramEntity_RawValue"></a>

### RawValue


```csharp
public string? RawValue { get; set; }
```


The entity as spoken.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L68)

<a id="Vercel_AI_Deepgram_DeepgramEntity_StartWord_"></a>
<a id="Vercel_AI_Deepgram_DeepgramEntity_StartWord"></a>

### StartWord


```csharp
public double StartWord { get; set; }
```


Index of the first word.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L74)

<a id="Vercel_AI_Deepgram_DeepgramEntity_Value_"></a>
<a id="Vercel_AI_Deepgram_DeepgramEntity_Value"></a>

### Value


```csharp
public string Value { get; set; }
```


Entity value.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramTranscriptionProviderMetadata.cs#L65)
