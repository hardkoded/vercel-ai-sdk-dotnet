---
title: "AlibabaLanguageCapabilities"
description: "Language capabilities of an Alibaba model. Upstream capabilities.language."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaLanguageCapabilities"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaLanguageCapabilities"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public sealed class AlibabaLanguageCapabilities : LanguageCapabilities
```


Language capabilities of an Alibaba model. Upstream `capabilities.language`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageCapabilities](/api/Vercel.AI/LanguageCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaModelCatalog.cs#L53)

## Constructors

<a id="Vercel_AI_Alibaba_AlibabaLanguageCapabilities__ctor_"></a>
<a id="Vercel_AI_Alibaba_AlibabaLanguageCapabilities__ctor"></a>

### AlibabaLanguageCapabilities()


```csharp
public AlibabaLanguageCapabilities()
```


Creates the capabilities with empty sections.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaModelCatalog.cs#L56)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaLanguageCapabilities_Reasoning_"></a>
<a id="Vercel_AI_Alibaba_AlibabaLanguageCapabilities_Reasoning"></a>

### Reasoning


```csharp
public AlibabaReasoningCapabilities Reasoning { get; init; }
```


Upstream `reasoning`.

**Value:** [AlibabaReasoningCapabilities](/api/Vercel.AI.Alibaba/AlibabaReasoningCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaModelCatalog.cs#L62)

<a id="Vercel_AI_Alibaba_AlibabaLanguageCapabilities_StructuredOutput_"></a>
<a id="Vercel_AI_Alibaba_AlibabaLanguageCapabilities_StructuredOutput"></a>

### StructuredOutput


```csharp
public AlibabaStructuredOutputCapabilities StructuredOutput { get; init; }
```


Upstream `structuredOutput`.

**Value:** [AlibabaStructuredOutputCapabilities](/api/Vercel.AI.Alibaba/AlibabaStructuredOutputCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaModelCatalog.cs#L75)
