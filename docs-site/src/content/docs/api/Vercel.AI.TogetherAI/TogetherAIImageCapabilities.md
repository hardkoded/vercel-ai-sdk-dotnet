---
title: "TogetherAIImageCapabilities"
description: "Image capabilities of a Together AI model. Maps to the catalog's ImageCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "TogetherAIImageCapabilities"
  hidden: true
---

<a id="Vercel_AI_TogetherAI_TogetherAIImageCapabilities"></a>

Namespace: [Vercel.AI.TogetherAI](/api/Vercel.AI.TogetherAI/)


```csharp
public sealed class TogetherAIImageCapabilities : ImageCapabilities
```


Image capabilities of a Together AI model. Maps to the catalog's `ImageCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ImageCapabilities](/api/Vercel.AI/ImageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIModelCatalog.cs#L91)

## Properties

<a id="Vercel_AI_TogetherAI_TogetherAIImageCapabilities_Diffusion_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageCapabilities_Diffusion"></a>

### Diffusion


```csharp
public bool Diffusion { get; init; }
```


Upstream `diffusion`: false for models that do not accept the image provider options.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIModelCatalog.cs#L94)

<a id="Vercel_AI_TogetherAI_TogetherAIImageCapabilities_EditingDescription_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIImageCapabilities_EditingDescription"></a>

### EditingDescription


```csharp
public string? EditingDescription { get; init; }
```


Upstream `editingDescription`: the editing mode, only on a model that edits images. Null when none.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIModelCatalog.cs#L97)
