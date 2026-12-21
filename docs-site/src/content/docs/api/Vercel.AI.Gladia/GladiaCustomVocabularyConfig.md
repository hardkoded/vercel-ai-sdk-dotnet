---
title: "GladiaCustomVocabularyConfig"
description: "Maps to the customVocabularyConfig option."
editUrl: false
prev: false
next: false
sidebar:
  label: "GladiaCustomVocabularyConfig"
  hidden: true
---

<a id="Vercel_AI_Gladia_GladiaCustomVocabularyConfig"></a>

Namespace: [Vercel.AI.Gladia](/api/Vercel.AI.Gladia/)


```csharp
public sealed class GladiaCustomVocabularyConfig
```


Maps to the `customVocabularyConfig` option.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L312)

## Properties

<a id="Vercel_AI_Gladia_GladiaCustomVocabularyConfig_DefaultIntensity_"></a>
<a id="Vercel_AI_Gladia_GladiaCustomVocabularyConfig_DefaultIntensity"></a>

### DefaultIntensity


```csharp
public double? DefaultIntensity { get; set; }
```


The default intensity of entries without one.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L319)

<a id="Vercel_AI_Gladia_GladiaCustomVocabularyConfig_Vocabulary_"></a>
<a id="Vercel_AI_Gladia_GladiaCustomVocabularyConfig_Vocabulary"></a>

### Vocabulary


```csharp
public IReadOnlyList<GladiaVocabularyEntry> Vocabulary { get; set; }
```


The vocabulary entries.

**Value:** [IReadOnlyList&lt;GladiaVocabularyEntry&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L315)
