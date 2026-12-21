---
title: "XaiImageCapabilities"
description: "Image capabilities of an xAI model. Maps to ImageCapabilities of xai-model-catalog.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "XaiImageCapabilities"
  hidden: true
---

<a id="Vercel_AI_Xai_XaiImageCapabilities"></a>

Namespace: [Vercel.AI.Xai](/api/Vercel.AI.Xai/)


```csharp
public sealed class XaiImageCapabilities : ImageCapabilities
```


Image capabilities of an xAI model. Maps to `ImageCapabilities` of `xai-model-catalog.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ImageCapabilities](/api/Vercel.AI/ImageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiModelCatalog.cs#L110)

## Properties

<a id="Vercel_AI_Xai_XaiImageCapabilities_AspectRatios_"></a>
<a id="Vercel_AI_Xai_XaiImageCapabilities_AspectRatios"></a>

### AspectRatios


```csharp
public IReadOnlyList<string>? AspectRatios { get; init; }
```


Maps to `aspectRatios`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiModelCatalog.cs#L116)

<a id="Vercel_AI_Xai_XaiImageCapabilities_Resolutions_"></a>
<a id="Vercel_AI_Xai_XaiImageCapabilities_Resolutions"></a>

### Resolutions


```csharp
public IReadOnlyList<string>? Resolutions { get; init; }
```


Maps to `resolutions`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiModelCatalog.cs#L113)
