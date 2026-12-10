---
title: "DeepInfraLanguageCapabilities"
description: "The language capabilities of a DeepInfra model: the shared LanguageCapabilities plus StructuredOutput."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepInfraLanguageCapabilities"
  hidden: true
---

<a id="Vercel_AI_DeepInfra_DeepInfraLanguageCapabilities"></a>

Namespace: [Vercel.AI.DeepInfra](/api/Vercel.AI.DeepInfra/)


```csharp
public sealed class DeepInfraLanguageCapabilities : LanguageCapabilities
```


The language capabilities of a DeepInfra model: the shared [LanguageCapabilities](/api/Vercel.AI/LanguageCapabilities/) plus [StructuredOutput](#Vercel_AI_DeepInfra_DeepInfraLanguageCapabilities_StructuredOutput).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageCapabilities](/api/Vercel.AI/LanguageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraModelCatalog.cs#L68)

## Properties

<a id="Vercel_AI_DeepInfra_DeepInfraLanguageCapabilities_StructuredOutput_"></a>
<a id="Vercel_AI_DeepInfra_DeepInfraLanguageCapabilities_StructuredOutput"></a>

### StructuredOutput


```csharp
public DeepInfraStructuredOutputCapabilities StructuredOutput { get; init; }
```


Upstream `structuredOutput`.

**Value:** [DeepInfraStructuredOutputCapabilities](/api/Vercel.AI.DeepInfra/DeepInfraStructuredOutputCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraModelCatalog.cs#L71)
