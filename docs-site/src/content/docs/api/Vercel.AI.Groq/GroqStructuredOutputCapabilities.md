---
title: "GroqStructuredOutputCapabilities"
description: "Structured output capabilities of a Groq language model. Maps to the catalog's structuredOutput."
editUrl: false
prev: false
next: false
sidebar:
  label: "GroqStructuredOutputCapabilities"
  hidden: true
---

<a id="Vercel_AI_Groq_GroqStructuredOutputCapabilities"></a>

Namespace: [Vercel.AI.Groq](/api/Vercel.AI.Groq/)


```csharp
public sealed class GroqStructuredOutputCapabilities
```


Structured output capabilities of a Groq language model. Maps to the catalog's `structuredOutput`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqModelCatalog.cs#L62)

## Properties

<a id="Vercel_AI_Groq_GroqStructuredOutputCapabilities_JsonSchema_"></a>
<a id="Vercel_AI_Groq_GroqStructuredOutputCapabilities_JsonSchema"></a>

### JsonSchema


```csharp
public ModelCapability JsonSchema { get; init; }
```


Upstream `jsonSchema`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqModelCatalog.cs#L65)

<a id="Vercel_AI_Groq_GroqStructuredOutputCapabilities_WithFunctionTools_"></a>
<a id="Vercel_AI_Groq_GroqStructuredOutputCapabilities_WithFunctionTools"></a>

### WithFunctionTools


```csharp
public bool WithFunctionTools { get; init; }
```


Upstream `withFunctionTools`. Always false: Groq rejects JSON formatting with function tools.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Groq/GroqModelCatalog.cs#L68)
