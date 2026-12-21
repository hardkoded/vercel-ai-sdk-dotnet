---
title: "GladiaCustomSpellingConfig"
description: "Maps to the customSpellingConfig option."
editUrl: false
prev: false
next: false
sidebar:
  label: "GladiaCustomSpellingConfig"
  hidden: true
---

<a id="Vercel_AI_Gladia_GladiaCustomSpellingConfig"></a>

Namespace: [Vercel.AI.Gladia](/api/Vercel.AI.Gladia/)


```csharp
public sealed class GladiaCustomSpellingConfig
```


Maps to the `customSpellingConfig` option.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L420)

## Properties

<a id="Vercel_AI_Gladia_GladiaCustomSpellingConfig_SpellingDictionary_"></a>
<a id="Vercel_AI_Gladia_GladiaCustomSpellingConfig_SpellingDictionary"></a>

### SpellingDictionary


```csharp
public IReadOnlyDictionary<string, IReadOnlyList<string>> SpellingDictionary { get; set; }
```


Maps each spelling to the spoken variants it replaces.

**Value:** [IReadOnlyDictionary&lt;string, IReadOnlyList&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L423)
