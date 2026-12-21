---
title: "TogetherAIStructuredOutputCapabilities"
description: "Structured output capabilities of a Together AI language model. Maps to the catalog's structuredOutput."
editUrl: false
prev: false
next: false
sidebar:
  label: "TogetherAIStructuredOutputCapabilities"
  hidden: true
---

<a id="Vercel_AI_TogetherAI_TogetherAIStructuredOutputCapabilities"></a>

Namespace: [Vercel.AI.TogetherAI](/api/Vercel.AI.TogetherAI/)


```csharp
public sealed class TogetherAIStructuredOutputCapabilities
```


Structured output capabilities of a Together AI language model. Maps to the catalog's `structuredOutput`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIModelCatalog.cs#L70)

## Properties

<a id="Vercel_AI_TogetherAI_TogetherAIStructuredOutputCapabilities_JsonSchema_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIStructuredOutputCapabilities_JsonSchema"></a>

### JsonSchema


```csharp
public bool JsonSchema { get; init; }
```


Upstream `jsonSchema`: verified to honor `response_format: { type: 'json_schema' }`. False means the request uses `json_object` and drops the schema.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIModelCatalog.cs#L73)
