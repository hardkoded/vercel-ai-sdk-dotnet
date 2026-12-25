---
title: "BasetenLanguageCapabilities"
description: "Language capabilities of a Baseten model. Adds the catalog's structuredOutput cell."
editUrl: false
prev: false
next: false
sidebar:
  label: "BasetenLanguageCapabilities"
  hidden: true
---

<a id="Vercel_AI_Baseten_BasetenLanguageCapabilities"></a>

Namespace: [Vercel.AI.Baseten](/api/Vercel.AI.Baseten/)


```csharp
public sealed class BasetenLanguageCapabilities : LanguageCapabilities
```


Language capabilities of a Baseten model. Adds the catalog's `structuredOutput` cell.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageCapabilities](/api/Vercel.AI/LanguageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Baseten/BasetenModelCatalog.cs#L33)

## Properties

<a id="Vercel_AI_Baseten_BasetenLanguageCapabilities_StructuredOutput_"></a>
<a id="Vercel_AI_Baseten_BasetenLanguageCapabilities_StructuredOutput"></a>

### StructuredOutput


```csharp
public BasetenStructuredOutputCapabilities StructuredOutput { get; init; }
```


Upstream `structuredOutput`.

**Value:** [BasetenStructuredOutputCapabilities](/api/Vercel.AI.Baseten/BasetenStructuredOutputCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Baseten/BasetenModelCatalog.cs#L36)
