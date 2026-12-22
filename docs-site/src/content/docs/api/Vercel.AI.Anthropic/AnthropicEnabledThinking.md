---
title: "AnthropicEnabledThinking"
description: "Extended thinking with a token budget, for models before Opus 4.6. Maps to the { type: 'enabled' } member."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicEnabledThinking"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicEnabledThinking"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicEnabledThinking : AnthropicThinkingOption
```


Extended thinking with a token budget, for models before Opus 4.6. Maps to the `{ type: 'enabled' }` member.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [AnthropicThinkingOption](/api/Vercel.AI.Anthropic/AnthropicThinkingOption/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L215)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicEnabledThinking_BudgetTokens_"></a>
<a id="Vercel_AI_Anthropic_AnthropicEnabledThinking_BudgetTokens"></a>

### BudgetTokens


```csharp
public double? BudgetTokens { get; set; }
```


The thinking token budget, at least 1,024. It counts towards `max_tokens`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L218)
