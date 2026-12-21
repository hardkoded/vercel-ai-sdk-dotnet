---
title: "QuiverAIImageCapabilities"
description: "The image capabilities of a QuiverAI model: the shared ImageCapabilities plus animation and editing. Maps to capabilities.image of getQuiverAIImageModelEntry."
editUrl: false
prev: false
next: false
sidebar:
  label: "QuiverAIImageCapabilities"
  hidden: true
---

<a id="Vercel_AI_QuiverAI_QuiverAIImageCapabilities"></a>

Namespace: [Vercel.AI.QuiverAI](/api/Vercel.AI.QuiverAI/)


```csharp
public sealed class QuiverAIImageCapabilities : ImageCapabilities
```


The image capabilities of a QuiverAI model: the shared [ImageCapabilities](/api/Vercel.AI/ImageCapabilities/) plus animation and editing. Maps to `capabilities.image` of `getQuiverAIImageModelEntry`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ImageCapabilities](/api/Vercel.AI/ImageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/QuiverAI/QuiverAIModelCatalog.cs#L80)

## Properties

<a id="Vercel_AI_QuiverAI_QuiverAIImageCapabilities_Animation_"></a>
<a id="Vercel_AI_QuiverAI_QuiverAIImageCapabilities_Animation"></a>

### Animation


```csharp
public ModelCapability Animation { get; init; }
```


Maps to `animation`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/QuiverAI/QuiverAIModelCatalog.cs#L83)

<a id="Vercel_AI_QuiverAI_QuiverAIImageCapabilities_Editing_"></a>
<a id="Vercel_AI_QuiverAI_QuiverAIImageCapabilities_Editing"></a>

### Editing


```csharp
public ModelCapability Editing { get; init; }
```


Maps to `editing`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/QuiverAI/QuiverAIModelCatalog.cs#L86)
