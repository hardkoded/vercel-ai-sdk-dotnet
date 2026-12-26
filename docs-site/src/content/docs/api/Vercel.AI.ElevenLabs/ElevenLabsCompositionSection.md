---
title: "ElevenLabsCompositionSection"
description: "A section of a music_v1 composition plan. Maps to an entry of sections."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsCompositionSection"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionSection"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsCompositionSection
```


A section of a `music_v1` composition plan. Maps to an entry of `sections`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L221)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionSection_DurationMs_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionSection_DurationMs"></a>

### DurationMs


```csharp
public int DurationMs { get; set; }
```


The duration in milliseconds, between 3000 and 120000. Maps to `duration_ms`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L233)

<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionSection_Lines_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionSection_Lines"></a>

### Lines


```csharp
public IReadOnlyList<string> Lines { get; set; }
```


The lyric lines, up to 30 of at most 200 characters.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L236)

<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionSection_NegativeLocalStyles_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionSection_NegativeLocalStyles"></a>

### NegativeLocalStyles


```csharp
public IReadOnlyList<string> NegativeLocalStyles { get; set; }
```


Styles to avoid in the section. Maps to `negative_local_styles`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L230)

<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionSection_PositiveLocalStyles_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionSection_PositiveLocalStyles"></a>

### PositiveLocalStyles


```csharp
public IReadOnlyList<string> PositiveLocalStyles { get; set; }
```


Styles to include in the section. Maps to `positive_local_styles`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L227)

<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionSection_SectionName_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionSection_SectionName"></a>

### SectionName


```csharp
public string SectionName { get; set; }
```


The name of the section, 1 to 100 characters. Maps to `section_name`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L224)

<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionSection_SourceFrom_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsCompositionSection_SourceFrom"></a>

### SourceFrom


```csharp
public ElevenLabsSectionSource? SourceFrom { get; set; }
```


The part of a song the section is derived from. Maps to `source_from`.

**Value:** [ElevenLabsSectionSource](/api/Vercel.AI.ElevenLabs/ElevenLabsSectionSource/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L239)
