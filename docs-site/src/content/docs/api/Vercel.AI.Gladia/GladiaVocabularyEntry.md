---
title: "GladiaVocabularyEntry"
description: "A custom vocabulary entry: a plain word, or a word with an intensity, pronunciations and a language."
editUrl: false
prev: false
next: false
sidebar:
  label: "GladiaVocabularyEntry"
  hidden: true
---

<a id="Vercel_AI_Gladia_GladiaVocabularyEntry"></a>

Namespace: [Vercel.AI.Gladia](/api/Vercel.AI.Gladia/)


```csharp
public sealed class GladiaVocabularyEntry
```


A custom vocabulary entry: a plain word, or a word with an intensity, pronunciations and a language.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L292)

## Properties

<a id="Vercel_AI_Gladia_GladiaVocabularyEntry_Intensity_"></a>
<a id="Vercel_AI_Gladia_GladiaVocabularyEntry_Intensity"></a>

### Intensity


```csharp
public double? Intensity { get; set; }
```


How strongly the word is boosted.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L298)

<a id="Vercel_AI_Gladia_GladiaVocabularyEntry_Language_"></a>
<a id="Vercel_AI_Gladia_GladiaVocabularyEntry_Language"></a>

### Language


```csharp
public string? Language { get; set; }
```


The language of the word.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L304)

<a id="Vercel_AI_Gladia_GladiaVocabularyEntry_Pronunciations_"></a>
<a id="Vercel_AI_Gladia_GladiaVocabularyEntry_Pronunciations"></a>

### Pronunciations


```csharp
public IReadOnlyList<string>? Pronunciations { get; set; }
```


Alternative pronunciations of the word.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L301)

<a id="Vercel_AI_Gladia_GladiaVocabularyEntry_Value_"></a>
<a id="Vercel_AI_Gladia_GladiaVocabularyEntry_Value"></a>

### Value


```csharp
public string Value { get; set; }
```


The word or phrase.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L295)

## Operators

<a id="Vercel_AI_Gladia_GladiaVocabularyEntry_op_Implicit_"></a>
<a id="Vercel_AI_Gladia_GladiaVocabularyEntry_op_Implicit_System_String__Vercel_AI_Gladia_GladiaVocabularyEntry"></a>

### implicit operator GladiaVocabularyEntry(string)


```csharp
public static implicit operator GladiaVocabularyEntry(string value)
```


A plain word entry.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `value` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [GladiaVocabularyEntry](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L307)
