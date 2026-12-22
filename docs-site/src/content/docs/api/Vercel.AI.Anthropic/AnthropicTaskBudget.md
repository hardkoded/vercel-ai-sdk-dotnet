---
title: "AnthropicTaskBudget"
description: "A token budget for agentic turns. Advisory only. Maps to the taskBudget option."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicTaskBudget"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicTaskBudget"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicTaskBudget
```


A token budget for agentic turns. Advisory only. Maps to the `taskBudget` option.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L386)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicTaskBudget_Remaining_"></a>
<a id="Vercel_AI_Anthropic_AnthropicTaskBudget_Remaining"></a>

### Remaining


```csharp
public int? Remaining { get; set; }
```


The tokens that remain of the budget.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L392)

<a id="Vercel_AI_Anthropic_AnthropicTaskBudget_Total_"></a>
<a id="Vercel_AI_Anthropic_AnthropicTaskBudget_Total"></a>

### Total


```csharp
public int Total { get; set; }
```


The total token budget of the task, at least 20,000.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L389)
