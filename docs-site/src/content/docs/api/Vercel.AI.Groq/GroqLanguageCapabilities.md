---
title: "GroqLanguageCapabilities"
description: "Language capabilities of a Groq model. Maps to the catalog's LanguageCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "GroqLanguageCapabilities"
  hidden: true
---

<a id="Vercel_AI_Groq_GroqLanguageCapabilities"></a>

Namespace: [Vercel.AI.Groq](/api/Vercel.AI.Groq/)


```csharp
public sealed class GroqLanguageCapabilities : LanguageCapabilities
```


Language capabilities of a Groq model. Maps to the catalog's `LanguageCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageCapabilities](/api/Vercel.AI/LanguageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqModelCatalog.cs#L72)

## Constructors

<a id="Vercel_AI_Groq_GroqLanguageCapabilities__ctor_"></a>
<a id="Vercel_AI_Groq_GroqLanguageCapabilities__ctor"></a>

### GroqLanguageCapabilities()


```csharp
public GroqLanguageCapabilities()
```


Creates the capabilities with empty sections.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqModelCatalog.cs#L75)

## Properties

<a id="Vercel_AI_Groq_GroqLanguageCapabilities_Reasoning_"></a>
<a id="Vercel_AI_Groq_GroqLanguageCapabilities_Reasoning"></a>

### Reasoning


```csharp
public GroqReasoningCapabilities Reasoning { get; init; }
```


Upstream `reasoning`.

**Value:** [GroqReasoningCapabilities](/api/Vercel.AI.Groq/GroqReasoningCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqModelCatalog.cs#L96)

<a id="Vercel_AI_Groq_GroqLanguageCapabilities_Sampling_"></a>
<a id="Vercel_AI_Groq_GroqLanguageCapabilities_Sampling"></a>

### Sampling


```csharp
public GroqSamplingCapabilities Sampling { get; init; }
```


Upstream `sampling`.

**Value:** [GroqSamplingCapabilities](/api/Vercel.AI.Groq/GroqSamplingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqModelCatalog.cs#L109)

<a id="Vercel_AI_Groq_GroqLanguageCapabilities_StructuredOutput_"></a>
<a id="Vercel_AI_Groq_GroqLanguageCapabilities_StructuredOutput"></a>

### StructuredOutput


```csharp
public GroqStructuredOutputCapabilities StructuredOutput { get; init; }
```


Upstream `structuredOutput`.

**Value:** [GroqStructuredOutputCapabilities](/api/Vercel.AI.Groq/GroqStructuredOutputCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqModelCatalog.cs#L123)

<a id="Vercel_AI_Groq_GroqLanguageCapabilities_Tools_"></a>
<a id="Vercel_AI_Groq_GroqLanguageCapabilities_Tools"></a>

### Tools


```csharp
public GroqToolCapabilities Tools { get; init; }
```


Upstream `tools`.

**Value:** [GroqToolCapabilities](/api/Vercel.AI.Groq/GroqToolCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqModelCatalog.cs#L83)
