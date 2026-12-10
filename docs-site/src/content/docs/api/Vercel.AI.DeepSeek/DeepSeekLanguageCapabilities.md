---
title: "DeepSeekLanguageCapabilities"
description: "The language capabilities of a DeepSeek model. Upstream LanguageCapabilities of deepseek-model-catalog.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepSeekLanguageCapabilities"
  hidden: true
---

<a id="Vercel_AI_DeepSeek_DeepSeekLanguageCapabilities"></a>

Namespace: [Vercel.AI.DeepSeek](/api/Vercel.AI.DeepSeek/)


```csharp
public sealed class DeepSeekLanguageCapabilities : LanguageCapabilities
```


The language capabilities of a DeepSeek model. Upstream `LanguageCapabilities` of `deepseek-model-catalog.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageCapabilities](/api/Vercel.AI/LanguageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekModelCatalog.cs#L94)

## Constructors

<a id="Vercel_AI_DeepSeek_DeepSeekLanguageCapabilities__ctor_"></a>
<a id="Vercel_AI_DeepSeek_DeepSeekLanguageCapabilities__ctor"></a>

### DeepSeekLanguageCapabilities()


```csharp
public DeepSeekLanguageCapabilities()
```


Creates the capabilities with empty sections.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekModelCatalog.cs#L97)

## Properties

<a id="Vercel_AI_DeepSeek_DeepSeekLanguageCapabilities_Reasoning_"></a>
<a id="Vercel_AI_DeepSeek_DeepSeekLanguageCapabilities_Reasoning"></a>

### Reasoning


```csharp
public DeepSeekReasoningCapabilities Reasoning { get; init; }
```


Upstream `reasoning`.

**Value:** [DeepSeekReasoningCapabilities](/api/Vercel.AI.DeepSeek/DeepSeekReasoningCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekModelCatalog.cs#L118)

<a id="Vercel_AI_DeepSeek_DeepSeekLanguageCapabilities_Sampling_"></a>
<a id="Vercel_AI_DeepSeek_DeepSeekLanguageCapabilities_Sampling"></a>

### Sampling


```csharp
public DeepSeekSamplingCapabilities Sampling { get; init; }
```


Upstream `sampling`.

**Value:** [DeepSeekSamplingCapabilities](/api/Vercel.AI.DeepSeek/DeepSeekSamplingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekModelCatalog.cs#L131)

<a id="Vercel_AI_DeepSeek_DeepSeekLanguageCapabilities_StructuredOutput_"></a>
<a id="Vercel_AI_DeepSeek_DeepSeekLanguageCapabilities_StructuredOutput"></a>

### StructuredOutput


```csharp
public DeepSeekStructuredOutputCapabilities StructuredOutput { get; init; }
```


Upstream `structuredOutput`.

**Value:** [DeepSeekStructuredOutputCapabilities](/api/Vercel.AI.DeepSeek/DeepSeekStructuredOutputCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekModelCatalog.cs#L148)

<a id="Vercel_AI_DeepSeek_DeepSeekLanguageCapabilities_TextGeneration_"></a>
<a id="Vercel_AI_DeepSeek_DeepSeekLanguageCapabilities_TextGeneration"></a>

### TextGeneration


```csharp
public ModelCapability TextGeneration { get; init; }
```


Upstream `textGeneration`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekModelCatalog.cs#L145)

<a id="Vercel_AI_DeepSeek_DeepSeekLanguageCapabilities_Tools_"></a>
<a id="Vercel_AI_DeepSeek_DeepSeekLanguageCapabilities_Tools"></a>

### Tools


```csharp
public DeepSeekToolCapabilities Tools { get; init; }
```


Upstream `tools`.

**Value:** [DeepSeekToolCapabilities](/api/Vercel.AI.DeepSeek/DeepSeekToolCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekModelCatalog.cs#L105)
