---
title: "FireworksImageCapabilities"
description: "Image capabilities of a Fireworks model. Maps to the catalog's image entry type."
editUrl: false
prev: false
next: false
sidebar:
  label: "FireworksImageCapabilities"
  hidden: true
---

<a id="Vercel_AI_Fireworks_FireworksImageCapabilities"></a>

Namespace: [Vercel.AI.Fireworks](/api/Vercel.AI.Fireworks/)


```csharp
public sealed class FireworksImageCapabilities : ImageCapabilities
```


Image capabilities of a Fireworks model. Maps to the catalog's `image` entry type.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ImageCapabilities](/api/Vercel.AI/ImageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksModelCatalog.cs#L95)

## Properties

<a id="Vercel_AI_Fireworks_FireworksImageCapabilities_Size_"></a>
<a id="Vercel_AI_Fireworks_FireworksImageCapabilities_Size"></a>

### Size


```csharp
public bool Size { get; init; }
```


Upstream `size`: true takes an explicit width and height, false takes an aspect ratio.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksModelCatalog.cs#L98)
