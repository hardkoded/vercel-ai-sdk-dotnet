---
title: "HumeSpeechContextOptions"
description: "Context of a Hume speech request: a previous generation (GenerationId) or a list of utterances."
editUrl: false
prev: false
next: false
sidebar:
  label: "HumeSpeechContextOptions"
  hidden: true
---

<a id="Vercel_AI_Hume_HumeSpeechContextOptions"></a>

Namespace: [Vercel.AI.Hume](/api/Vercel.AI.Hume/)


```csharp
public sealed class HumeSpeechContextOptions
```


Context of a Hume speech request: a previous generation ([GenerationId](#Vercel_AI_Hume_HumeSpeechContextOptions_GenerationId)) or a list of utterances.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeSpeechModelOptions.cs#L108)

## Properties

<a id="Vercel_AI_Hume_HumeSpeechContextOptions_GenerationId_"></a>
<a id="Vercel_AI_Hume_HumeSpeechContextOptions_GenerationId"></a>

### GenerationId


```csharp
public string? GenerationId { get; set; }
```


Id of a previously generated speech. Wins over [Utterances](#Vercel_AI_Hume_HumeSpeechContextOptions_Utterances).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeSpeechModelOptions.cs#L111)

<a id="Vercel_AI_Hume_HumeSpeechContextOptions_Utterances_"></a>
<a id="Vercel_AI_Hume_HumeSpeechContextOptions_Utterances"></a>

### Utterances


```csharp
public IReadOnlyList<HumeUtteranceOptions>? Utterances { get; set; }
```


Utterances that give the context.

**Value:** [IReadOnlyList&lt;HumeUtteranceOptions&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeSpeechModelOptions.cs#L114)
