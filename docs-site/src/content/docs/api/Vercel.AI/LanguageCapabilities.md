---
title: "LanguageCapabilities"
description: "Upstream ModelCapabilities.language. Not sealed: a provider derives its own type to expose the extra fields its catalog declares, and its lookup returns that..."
editUrl: false
prev: false
next: false
sidebar:
  label: "LanguageCapabilities"
  hidden: true
---

<a id="Vercel_AI_LanguageCapabilities"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public class LanguageCapabilities
```


Upstream `ModelCapabilities.language`. Not sealed: a provider derives its own type to expose the extra fields its
catalog declares, and its lookup returns that instance, so a caller reads them with a cast.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [AlibabaLanguageCapabilities](/api/Vercel.AI.Alibaba/AlibabaLanguageCapabilities/), [AnthropicLanguageCapabilities](/api/Vercel.AI.Anthropic/AnthropicLanguageCapabilities/), [BasetenLanguageCapabilities](/api/Vercel.AI.Baseten/BasetenLanguageCapabilities/), [CerebrasLanguageCapabilities](/api/Vercel.AI.Cerebras/CerebrasLanguageCapabilities/), [DeepInfraLanguageCapabilities](/api/Vercel.AI.DeepInfra/DeepInfraLanguageCapabilities/), [DeepSeekLanguageCapabilities](/api/Vercel.AI.DeepSeek/DeepSeekLanguageCapabilities/), [FireworksLanguageCapabilities](/api/Vercel.AI.Fireworks/FireworksLanguageCapabilities/), [GoogleLanguageCapabilities](/api/Vercel.AI.Google/GoogleLanguageCapabilities/), [GroqLanguageCapabilities](/api/Vercel.AI.Groq/GroqLanguageCapabilities/), [MoonshotLanguageCapabilities](/api/Vercel.AI.Moonshot/MoonshotLanguageCapabilities/), [OpenAILanguageCapabilities](/api/Vercel.AI.OpenAI/OpenAILanguageCapabilities/), [ProdiaLanguageCapabilities](/api/Vercel.AI.Prodia/ProdiaLanguageCapabilities/), [SubquadraticLanguageCapabilities](/api/Vercel.AI.Subquadratic/SubquadraticLanguageCapabilities/), [TencentLanguageCapabilities](/api/Vercel.AI.Tencent/TencentLanguageCapabilities/), [TogetherAILanguageCapabilities](/api/Vercel.AI.TogetherAI/TogetherAILanguageCapabilities/), [XaiLanguageCapabilities](/api/Vercel.AI.Xai/XaiLanguageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L101)

## Properties

<a id="Vercel_AI_LanguageCapabilities_Inputs_"></a>
<a id="Vercel_AI_LanguageCapabilities_Inputs"></a>

### Inputs


```csharp
public LanguageInputCapabilities Inputs { get; init; }
```


Upstream `inputs`.

**Value:** [LanguageInputCapabilities](/api/Vercel.AI/LanguageInputCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L104)

<a id="Vercel_AI_LanguageCapabilities_ObjectGeneration_"></a>
<a id="Vercel_AI_LanguageCapabilities_ObjectGeneration"></a>

### ObjectGeneration


```csharp
public ModelCapability ObjectGeneration { get; init; }
```


Upstream `objectGeneration`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L107)

<a id="Vercel_AI_LanguageCapabilities_Reasoning_"></a>
<a id="Vercel_AI_LanguageCapabilities_Reasoning"></a>

### Reasoning


```csharp
public LanguageReasoningCapabilities Reasoning { get; init; }
```


Upstream `reasoning`.

**Value:** [LanguageReasoningCapabilities](/api/Vercel.AI/LanguageReasoningCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L113)

<a id="Vercel_AI_LanguageCapabilities_Sampling_"></a>
<a id="Vercel_AI_LanguageCapabilities_Sampling"></a>

### Sampling


```csharp
public LanguageSamplingCapabilities Sampling { get; init; }
```


Upstream `sampling`.

**Value:** [LanguageSamplingCapabilities](/api/Vercel.AI/LanguageSamplingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L116)

<a id="Vercel_AI_LanguageCapabilities_Tools_"></a>
<a id="Vercel_AI_LanguageCapabilities_Tools"></a>

### Tools


```csharp
public LanguageToolCapabilities Tools { get; init; }
```


Upstream `tools`.

**Value:** [LanguageToolCapabilities](/api/Vercel.AI/LanguageToolCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L110)
