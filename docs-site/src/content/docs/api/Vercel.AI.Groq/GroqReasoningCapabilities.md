---
title: "GroqReasoningCapabilities"
description: "Reasoning capabilities of a Groq language model. Maps to the catalog's LanguageCapabilities['reasoning']."
editUrl: false
prev: false
next: false
sidebar:
  label: "GroqReasoningCapabilities"
  hidden: true
---

<a id="Vercel_AI_Groq_GroqReasoningCapabilities"></a>

Namespace: [Vercel.AI.Groq](/api/Vercel.AI.Groq/)


```csharp
public sealed class GroqReasoningCapabilities : LanguageReasoningCapabilities
```


Reasoning capabilities of a Groq language model. Maps to the catalog's `LanguageCapabilities['reasoning']`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageReasoningCapabilities](/api/Vercel.AI/LanguageReasoningCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqModelCatalog.cs#L45)

## Properties

<a id="Vercel_AI_Groq_GroqReasoningCapabilities_Always_"></a>
<a id="Vercel_AI_Groq_GroqReasoningCapabilities_Always"></a>

### Always


```csharp
public bool Always { get; init; }
```


Upstream `always`: whether the model always reasons.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqModelCatalog.cs#L51)

<a id="Vercel_AI_Groq_GroqReasoningCapabilities_Disable_"></a>
<a id="Vercel_AI_Groq_GroqReasoningCapabilities_Disable"></a>

### Disable


```csharp
public bool Disable { get; init; }
```


Upstream `disable`: whether reasoning `none` turns reasoning off.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqModelCatalog.cs#L48)
