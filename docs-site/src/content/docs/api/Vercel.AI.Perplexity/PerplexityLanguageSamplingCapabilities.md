---
title: "PerplexityLanguageSamplingCapabilities"
description: "Sampling capabilities of a Perplexity language model. Upstream LanguageCapabilities.sampling, which also declares the options the Agent API does not take."
editUrl: false
prev: false
next: false
sidebar:
  label: "PerplexityLanguageSamplingCapabilities"
  hidden: true
---

<a id="Vercel_AI_Perplexity_PerplexityLanguageSamplingCapabilities"></a>

Namespace: [Vercel.AI.Perplexity](/api/Vercel.AI.Perplexity/)


```csharp
public sealed class PerplexityLanguageSamplingCapabilities : LanguageSamplingCapabilities
```


Sampling capabilities of a Perplexity language model. Upstream `LanguageCapabilities.sampling`, which also declares the options the Agent API does not take.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageSamplingCapabilities](/api/Vercel.AI/LanguageSamplingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityModelCatalog.cs#L44)

## Properties

<a id="Vercel_AI_Perplexity_PerplexityLanguageSamplingCapabilities_FrequencyPenalty_"></a>
<a id="Vercel_AI_Perplexity_PerplexityLanguageSamplingCapabilities_FrequencyPenalty"></a>

### FrequencyPenalty


```csharp
public ModelCapability FrequencyPenalty { get; init; }
```


Upstream `frequencyPenalty`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityModelCatalog.cs#L50)

<a id="Vercel_AI_Perplexity_PerplexityLanguageSamplingCapabilities_PresencePenalty_"></a>
<a id="Vercel_AI_Perplexity_PerplexityLanguageSamplingCapabilities_PresencePenalty"></a>

### PresencePenalty


```csharp
public ModelCapability PresencePenalty { get; init; }
```


Upstream `presencePenalty`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityModelCatalog.cs#L53)

<a id="Vercel_AI_Perplexity_PerplexityLanguageSamplingCapabilities_Seed_"></a>
<a id="Vercel_AI_Perplexity_PerplexityLanguageSamplingCapabilities_Seed"></a>

### Seed


```csharp
public ModelCapability Seed { get; init; }
```


Upstream `seed`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityModelCatalog.cs#L59)

<a id="Vercel_AI_Perplexity_PerplexityLanguageSamplingCapabilities_StopSequences_"></a>
<a id="Vercel_AI_Perplexity_PerplexityLanguageSamplingCapabilities_StopSequences"></a>

### StopSequences


```csharp
public ModelCapability StopSequences { get; init; }
```


Upstream `stopSequences`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityModelCatalog.cs#L56)

<a id="Vercel_AI_Perplexity_PerplexityLanguageSamplingCapabilities_TopK_"></a>
<a id="Vercel_AI_Perplexity_PerplexityLanguageSamplingCapabilities_TopK"></a>

### TopK


```csharp
public ModelCapability TopK { get; init; }
```


Upstream `topK`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityModelCatalog.cs#L47)
