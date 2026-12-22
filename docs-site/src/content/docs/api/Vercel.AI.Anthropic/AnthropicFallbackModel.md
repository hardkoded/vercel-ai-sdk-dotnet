---
title: "AnthropicFallbackModel"
description: "An explicit fallback model of AnthropicFallbacks. Maps to an entry of the fallbacks array."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicFallbackModel"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicFallbackModel"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicFallbackModel
```


An explicit fallback model of [AnthropicFallbacks](/api/Vercel.AI.Anthropic/AnthropicFallbacks/). Maps to an entry of the `fallbacks` array.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L388)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicFallbackModel_MaxTokens_"></a>
<a id="Vercel_AI_Anthropic_AnthropicFallbackModel_MaxTokens"></a>

### MaxTokens


```csharp
public int? MaxTokens { get; set; }
```


Overrides `max_tokens` for the attempt.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L394)

<a id="Vercel_AI_Anthropic_AnthropicFallbackModel_Model_"></a>
<a id="Vercel_AI_Anthropic_AnthropicFallbackModel_Model"></a>

### Model


```csharp
public string Model { get; set; }
```


The model of the fallback attempt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L391)

<a id="Vercel_AI_Anthropic_AnthropicFallbackModel_Speed_"></a>
<a id="Vercel_AI_Anthropic_AnthropicFallbackModel_Speed"></a>

### Speed


```csharp
public AnthropicSpeed? Speed { get; set; }
```


Overrides `speed` for the attempt. It requires the speed beta.

**Value:** `AnthropicSpeed?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L400)

<a id="Vercel_AI_Anthropic_AnthropicFallbackModel_Thinking_"></a>
<a id="Vercel_AI_Anthropic_AnthropicFallbackModel_Thinking"></a>

### Thinking


```csharp
public AnthropicThinkingOption? Thinking { get; set; }
```


Overrides `thinking` for the attempt.

**Value:** [AnthropicThinkingOption](/api/Vercel.AI.Anthropic/AnthropicThinkingOption/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L397)
