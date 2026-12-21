---
title: "LanguageSamplingCapabilities"
description: "Upstream ModelCapabilities.language.sampling."
editUrl: false
prev: false
next: false
sidebar:
  label: "LanguageSamplingCapabilities"
  hidden: true
---

<a id="Vercel_AI_LanguageSamplingCapabilities"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public class LanguageSamplingCapabilities
```


Upstream `ModelCapabilities.language.sampling`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [AnthropicSamplingCapabilities](/api/Vercel.AI.Anthropic/AnthropicSamplingCapabilities/), [DeepSeekSamplingCapabilities](/api/Vercel.AI.DeepSeek/DeepSeekSamplingCapabilities/), [GoogleSamplingCapabilities](/api/Vercel.AI.Google/GoogleSamplingCapabilities/), [GroqSamplingCapabilities](/api/Vercel.AI.Groq/GroqSamplingCapabilities/), [PerplexityLanguageSamplingCapabilities](/api/Vercel.AI.Perplexity/PerplexityLanguageSamplingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L150)

## Properties

<a id="Vercel_AI_LanguageSamplingCapabilities_Logprobs_"></a>
<a id="Vercel_AI_LanguageSamplingCapabilities_Logprobs"></a>

### Logprobs


```csharp
public ModelCapability Logprobs { get; init; }
```


Logprobs.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L159)

<a id="Vercel_AI_LanguageSamplingCapabilities_Temperature_"></a>
<a id="Vercel_AI_LanguageSamplingCapabilities_Temperature"></a>

### Temperature


```csharp
public ModelCapability Temperature { get; init; }
```


Temperature.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L153)

<a id="Vercel_AI_LanguageSamplingCapabilities_TopP_"></a>
<a id="Vercel_AI_LanguageSamplingCapabilities_TopP"></a>

### TopP


```csharp
public ModelCapability TopP { get; init; }
```


Top-p.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L156)
