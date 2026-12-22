---
title: "PerplexityReasoningOptions"
description: "Agent API reasoning configuration."
editUrl: false
prev: false
next: false
sidebar:
  label: "PerplexityReasoningOptions"
  hidden: true
---

<a id="Vercel_AI_Perplexity_PerplexityReasoningOptions"></a>

Namespace: [Vercel.AI.Perplexity](/api/Vercel.AI.Perplexity/)


```csharp
public sealed class PerplexityReasoningOptions
```


Agent API reasoning configuration.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L400)

## Properties

<a id="Vercel_AI_Perplexity_PerplexityReasoningOptions_AdditionalProperties_"></a>
<a id="Vercel_AI_Perplexity_PerplexityReasoningOptions_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


Other keys, sent as they are. A typed property wins over a key of the same name.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L403)

<a id="Vercel_AI_Perplexity_PerplexityReasoningOptions_Effort_"></a>
<a id="Vercel_AI_Perplexity_PerplexityReasoningOptions_Effort"></a>

### Effort


```csharp
public PerplexityReasoningEffort? Effort { get; set; }
```


Reasoning effort.

**Value:** `PerplexityReasoningEffort?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L406)
