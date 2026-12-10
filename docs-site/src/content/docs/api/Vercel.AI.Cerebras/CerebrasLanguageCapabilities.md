---
title: "CerebrasLanguageCapabilities"
description: "The language capabilities of a Cerebras model: the shared LanguageCapabilities plus StructuredOutput. Upstream LanguageCapabilities of cerebras-model-catalog..."
editUrl: false
prev: false
next: false
sidebar:
  label: "CerebrasLanguageCapabilities"
  hidden: true
---

<a id="Vercel_AI_Cerebras_CerebrasLanguageCapabilities"></a>

Namespace: [Vercel.AI.Cerebras](/api/Vercel.AI.Cerebras/)


```csharp
public sealed class CerebrasLanguageCapabilities : LanguageCapabilities
```


The language capabilities of a Cerebras model: the shared [LanguageCapabilities](/api/Vercel.AI/LanguageCapabilities/) plus
[StructuredOutput](#Vercel_AI_Cerebras_CerebrasLanguageCapabilities_StructuredOutput). Upstream `LanguageCapabilities` of `cerebras-model-catalog.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageCapabilities](/api/Vercel.AI/LanguageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasModelCatalog.cs#L40)

## Properties

<a id="Vercel_AI_Cerebras_CerebrasLanguageCapabilities_StructuredOutput_"></a>
<a id="Vercel_AI_Cerebras_CerebrasLanguageCapabilities_StructuredOutput"></a>

### StructuredOutput


```csharp
public CerebrasStructuredOutputCapabilities StructuredOutput { get; init; }
```


Upstream `structuredOutput`.

**Value:** [CerebrasStructuredOutputCapabilities](/api/Vercel.AI.Cerebras/CerebrasStructuredOutputCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasModelCatalog.cs#L43)
