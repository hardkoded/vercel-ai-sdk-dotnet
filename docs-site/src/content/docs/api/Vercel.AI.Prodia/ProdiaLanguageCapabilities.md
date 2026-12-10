---
title: "ProdiaLanguageCapabilities"
description: "Language capabilities of a Prodia model. Maps to the catalog's capabilities.language."
editUrl: false
prev: false
next: false
sidebar:
  label: "ProdiaLanguageCapabilities"
  hidden: true
---

<a id="Vercel_AI_Prodia_ProdiaLanguageCapabilities"></a>

Namespace: [Vercel.AI.Prodia](/api/Vercel.AI.Prodia/)


```csharp
public sealed class ProdiaLanguageCapabilities : LanguageCapabilities
```


Language capabilities of a Prodia model. Maps to the catalog's `capabilities.language`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageCapabilities](/api/Vercel.AI/LanguageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prodia/ProdiaModelCatalog.cs#L10)

## Properties

<a id="Vercel_AI_Prodia_ProdiaLanguageCapabilities_ImageGeneration_"></a>
<a id="Vercel_AI_Prodia_ProdiaLanguageCapabilities_ImageGeneration"></a>

### ImageGeneration


```csharp
public bool ImageGeneration { get; init; }
```


Upstream `imageGeneration`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prodia/ProdiaModelCatalog.cs#L16)

<a id="Vercel_AI_Prodia_ProdiaLanguageCapabilities_TextGeneration_"></a>
<a id="Vercel_AI_Prodia_ProdiaLanguageCapabilities_TextGeneration"></a>

### TextGeneration


```csharp
public bool TextGeneration { get; init; }
```


Upstream `textGeneration`. Prodia language models only produce images.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prodia/ProdiaModelCatalog.cs#L13)
