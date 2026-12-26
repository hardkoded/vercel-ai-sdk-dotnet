---
title: "ElevenLabsGenerationChunk"
description: "A chunk of generated music. Maps to generationChunk."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsGenerationChunk"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsGenerationChunk"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsGenerationChunk : ElevenLabsCompositionChunk
```


A chunk of generated music. Maps to `generationChunk`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ElevenLabsCompositionChunk](/api/Vercel.AI.ElevenLabs/ElevenLabsCompositionChunk/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L164)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsGenerationChunk_ConditionStrength_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsGenerationChunk_ConditionStrength"></a>

### ConditionStrength


```csharp
public ElevenLabsConditionStrength? ConditionStrength { get; set; }
```


How strongly the chunk follows [ConditioningRef](#Vercel_AI_ElevenLabs_ElevenLabsGenerationChunk_ConditioningRef). Maps to `condition_strength`.

**Value:** `ElevenLabsConditionStrength?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L185)

<a id="Vercel_AI_ElevenLabs_ElevenLabsGenerationChunk_ConditioningRef_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsGenerationChunk_ConditioningRef"></a>

### ConditioningRef


```csharp
public ElevenLabsAudioRefChunk? ConditioningRef { get; set; }
```


A range of a song that conditions the chunk. Maps to `conditioning_ref`.

**Value:** [ElevenLabsAudioRefChunk](/api/Vercel.AI.ElevenLabs/ElevenLabsAudioRefChunk/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L182)

<a id="Vercel_AI_ElevenLabs_ElevenLabsGenerationChunk_ContextAdherence_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsGenerationChunk_ContextAdherence"></a>

### ContextAdherence


```csharp
public ElevenLabsContextAdherence? ContextAdherence { get; set; }
```


How closely the chunk follows its context. Maps to `context_adherence`.

**Value:** `ElevenLabsContextAdherence?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L179)

<a id="Vercel_AI_ElevenLabs_ElevenLabsGenerationChunk_DurationMs_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsGenerationChunk_DurationMs"></a>

### DurationMs


```csharp
public int DurationMs { get; set; }
```


The duration in milliseconds, between 3000 and 120000. Maps to `duration_ms`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L170)

<a id="Vercel_AI_ElevenLabs_ElevenLabsGenerationChunk_NegativeStyles_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsGenerationChunk_NegativeStyles"></a>

### NegativeStyles


```csharp
public IReadOnlyList<string>? NegativeStyles { get; set; }
```


Styles to avoid. Maps to `negative_styles`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L176)

<a id="Vercel_AI_ElevenLabs_ElevenLabsGenerationChunk_PositiveStyles_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsGenerationChunk_PositiveStyles"></a>

### PositiveStyles


```csharp
public IReadOnlyList<string> PositiveStyles { get; set; }
```


Styles to include. Maps to `positive_styles`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L173)

<a id="Vercel_AI_ElevenLabs_ElevenLabsGenerationChunk_Text_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsGenerationChunk_Text"></a>

### Text


```csharp
public string Text { get; set; }
```


The prompt of the chunk.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L167)
