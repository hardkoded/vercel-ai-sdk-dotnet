---
title: "AnthropicLanguageCapabilities"
description: "Maps to AnthropicLanguageCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicLanguageCapabilities"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicLanguageCapabilities"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicLanguageCapabilities : LanguageCapabilities
```


Maps to `AnthropicLanguageCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageCapabilities](/api/Vercel.AI/LanguageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCatalog.cs#L166)

## Constructors

<a id="Vercel_AI_Anthropic_AnthropicLanguageCapabilities__ctor_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageCapabilities__ctor"></a>

### AnthropicLanguageCapabilities()


```csharp
public AnthropicLanguageCapabilities()
```


Creates the capabilities with empty sections.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCatalog.cs#L169)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicLanguageCapabilities_Compaction_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageCapabilities_Compaction"></a>

### Compaction


```csharp
public ModelCapability Compaction { get; init; }
```


Upstream `compaction`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCatalog.cs#L220)

<a id="Vercel_AI_Anthropic_AnthropicLanguageCapabilities_NativeStructuredOutput_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageCapabilities_NativeStructuredOutput"></a>

### NativeStructuredOutput


```csharp
public bool NativeStructuredOutput { get; init; }
```


Upstream `structuredOutput.native`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCatalog.cs#L217)

<a id="Vercel_AI_Anthropic_AnthropicLanguageCapabilities_Reasoning_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageCapabilities_Reasoning"></a>

### Reasoning


```csharp
public AnthropicReasoningCapabilities Reasoning { get; init; }
```


Upstream `reasoning`.

**Value:** [AnthropicReasoningCapabilities](/api/Vercel.AI.Anthropic/AnthropicReasoningCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCatalog.cs#L190)

<a id="Vercel_AI_Anthropic_AnthropicLanguageCapabilities_Sampling_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageCapabilities_Sampling"></a>

### Sampling


```csharp
public AnthropicSamplingCapabilities Sampling { get; init; }
```


Upstream `sampling`.

**Value:** [AnthropicSamplingCapabilities](/api/Vercel.AI.Anthropic/AnthropicSamplingCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCatalog.cs#L203)

<a id="Vercel_AI_Anthropic_AnthropicLanguageCapabilities_Tools_"></a>
<a id="Vercel_AI_Anthropic_AnthropicLanguageCapabilities_Tools"></a>

### Tools


```csharp
public AnthropicToolCapabilities Tools { get; init; }
```


Upstream `tools`.

**Value:** [AnthropicToolCapabilities](/api/Vercel.AI.Anthropic/AnthropicToolCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCatalog.cs#L177)
