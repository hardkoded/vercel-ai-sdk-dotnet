---
title: "AnthropicSamplingCapabilities"
description: "Maps to the sampling section of AnthropicLanguageCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicSamplingCapabilities"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicSamplingCapabilities"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicSamplingCapabilities : LanguageSamplingCapabilities
```


Maps to the `sampling` section of `AnthropicLanguageCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageSamplingCapabilities](/api/Vercel.AI/LanguageSamplingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCatalog.cs#L262)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicSamplingCapabilities_TopK_"></a>
<a id="Vercel_AI_Anthropic_AnthropicSamplingCapabilities_TopK"></a>

### TopK


```csharp
public ModelCapability TopK { get; init; }
```


Upstream `topK`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCatalog.cs#L265)
