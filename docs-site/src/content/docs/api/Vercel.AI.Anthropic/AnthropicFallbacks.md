---
title: "AnthropicFallbacks"
description: "Server-side fallback configuration: when the safety classifiers of the primary model block a turn, the API retries it on a fallback model. Maps to the fallba..."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicFallbacks"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicFallbacks"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicFallbacks
```


Server-side fallback configuration: when the safety classifiers of the primary model block a turn, the API retries
it on a fallback model. Maps to the `fallbacks` option. Set either [UseDefault](#Vercel_AI_Anthropic_AnthropicFallbacks_UseDefault) or [Models](#Vercel_AI_Anthropic_AnthropicFallbacks_Models).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L436)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicFallbacks_Models_"></a>
<a id="Vercel_AI_Anthropic_AnthropicFallbacks_Models"></a>

### Models


```csharp
public IReadOnlyList<AnthropicFallbackModel>? Models { get; set; }
```


An explicit fallback chain.

**Value:** [IReadOnlyList&lt;AnthropicFallbackModel&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L442)

<a id="Vercel_AI_Anthropic_AnthropicFallbacks_UseDefault_"></a>
<a id="Vercel_AI_Anthropic_AnthropicFallbacks_UseDefault"></a>

### UseDefault


```csharp
public bool UseDefault { get; set; }
```


Lets the API route the retry to the fallback model that Anthropic recommends (`'default'`).

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L439)
