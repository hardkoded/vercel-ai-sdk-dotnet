---
title: "GroqSamplingCapabilities"
description: "Sampling capabilities of a Groq language model. Maps to the catalog's LanguageCapabilities['sampling']."
editUrl: false
prev: false
next: false
sidebar:
  label: "GroqSamplingCapabilities"
  hidden: true
---

<a id="Vercel_AI_Groq_GroqSamplingCapabilities"></a>

Namespace: [Vercel.AI.Groq](/api/Vercel.AI.Groq/)


```csharp
public sealed class GroqSamplingCapabilities : LanguageSamplingCapabilities
```


Sampling capabilities of a Groq language model. Maps to the catalog's `LanguageCapabilities['sampling']`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageSamplingCapabilities](/api/Vercel.AI/LanguageSamplingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqModelCatalog.cs#L55)

## Properties

<a id="Vercel_AI_Groq_GroqSamplingCapabilities_TopK_"></a>
<a id="Vercel_AI_Groq_GroqSamplingCapabilities_TopK"></a>

### TopK


```csharp
public bool TopK { get; init; }
```


Upstream `topK`. Always false: Groq has no `top_k`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqModelCatalog.cs#L58)
