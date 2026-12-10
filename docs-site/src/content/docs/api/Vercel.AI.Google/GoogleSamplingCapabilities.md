---
title: "GoogleSamplingCapabilities"
description: "Maps to the sampling section of GoogleLanguageCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleSamplingCapabilities"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleSamplingCapabilities"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleSamplingCapabilities : LanguageSamplingCapabilities
```


Maps to the `sampling` section of `GoogleLanguageCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageSamplingCapabilities](/api/Vercel.AI/LanguageSamplingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L355)

## Properties

<a id="Vercel_AI_Google_GoogleSamplingCapabilities_Penalties_"></a>
<a id="Vercel_AI_Google_GoogleSamplingCapabilities_Penalties"></a>

### Penalties


```csharp
public ModelCapability Penalties { get; init; }
```


Upstream `penalties`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L361)

<a id="Vercel_AI_Google_GoogleSamplingCapabilities_TopK_"></a>
<a id="Vercel_AI_Google_GoogleSamplingCapabilities_TopK"></a>

### TopK


```csharp
public ModelCapability TopK { get; init; }
```


Upstream `topK`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleModelCatalog.cs#L358)
