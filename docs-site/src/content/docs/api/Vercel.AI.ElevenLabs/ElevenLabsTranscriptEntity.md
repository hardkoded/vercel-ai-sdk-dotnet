---
title: "ElevenLabsTranscriptEntity"
description: "One detected entity."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsTranscriptEntity"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptEntity"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsTranscriptEntity
```


One detected entity.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L71)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptEntity_EndChar_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptEntity_EndChar"></a>

### EndChar


```csharp
[JsonPropertyName("end_char")]
public int EndChar { get; set; }
```


Where the entity ends in the transcript.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L86)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptEntity_EntityType_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptEntity_EntityType"></a>

### EntityType


```csharp
[JsonPropertyName("entity_type")]
public string EntityType { get; set; }
```


The kind of entity, such as `phone_number`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L78)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptEntity_StartChar_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptEntity_StartChar"></a>

### StartChar


```csharp
[JsonPropertyName("start_char")]
public int StartChar { get; set; }
```


Where the entity starts in the transcript.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L82)

<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptEntity_Text_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsTranscriptEntity_Text"></a>

### Text


```csharp
[JsonPropertyName("text")]
public string Text { get; set; }
```


The text of the entity.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsTranscriptionProviderMetadata.cs#L74)
