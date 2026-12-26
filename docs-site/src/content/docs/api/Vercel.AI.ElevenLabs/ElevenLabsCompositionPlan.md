---
title: "ElevenLabsCompositionPlan"
description: "A composition plan sent in place of the prompt: either a music_v1 plan (global styles and Sections) or a chunked plan (Chunks). Maps to compositionPlanSchema."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsCompositionPlan"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionPlan"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsCompositionPlan
```


A composition plan sent in place of the prompt: either a `music_v1` plan (global styles and
[Sections](#Vercel_AI_ElevenLabs_ElevenLabsCompositionPlan_Sections)) or a chunked plan ([Chunks](#Vercel_AI_ElevenLabs_ElevenLabsCompositionPlan_Chunks)). Maps to `compositionPlanSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L246)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionPlan_Chunks_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionPlan_Chunks"></a>

### Chunks


```csharp
public IReadOnlyList<ElevenLabsCompositionChunk>? Chunks { get; set; }
```


The chunks of a `music_v2` and later plan. Cannot be combined with [Sections](#Vercel_AI_ElevenLabs_ElevenLabsCompositionPlan_Sections).

**Value:** [IReadOnlyList&lt;ElevenLabsCompositionChunk&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L258)

<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionPlan_NegativeGlobalStyles_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionPlan_NegativeGlobalStyles"></a>

### NegativeGlobalStyles


```csharp
public IReadOnlyList<string> NegativeGlobalStyles { get; set; }
```


Styles to avoid in the whole song. Maps to `negative_global_styles`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L252)

<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionPlan_PositiveGlobalStyles_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionPlan_PositiveGlobalStyles"></a>

### PositiveGlobalStyles


```csharp
public IReadOnlyList<string> PositiveGlobalStyles { get; set; }
```


Styles to include in the whole song. Maps to `positive_global_styles`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L249)

<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionPlan_Sections_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionPlan_Sections"></a>

### Sections


```csharp
public IReadOnlyList<ElevenLabsCompositionSection>? Sections { get; set; }
```


The sections of a `music_v1` plan.

**Value:** [IReadOnlyList&lt;ElevenLabsCompositionSection&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L255)
