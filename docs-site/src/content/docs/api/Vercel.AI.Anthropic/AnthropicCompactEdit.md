---
title: "AnthropicCompactEdit"
description: "Compacts the conversation. Maps to the compact_20260112 edit."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicCompactEdit"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicCompactEdit"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicCompactEdit : AnthropicContextEdit
```


Compacts the conversation. Maps to the `compact_20260112` edit.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [AnthropicContextEdit](/api/Vercel.AI.Anthropic/AnthropicContextEdit/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L610)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicCompactEdit_Instructions_"></a>
<a id="Vercel_AI_Anthropic_AnthropicCompactEdit_Instructions"></a>

### Instructions


```csharp
public string? Instructions { get; set; }
```


Instructions for the summary.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L619)

<a id="Vercel_AI_Anthropic_AnthropicCompactEdit_PauseAfterCompaction_"></a>
<a id="Vercel_AI_Anthropic_AnthropicCompactEdit_PauseAfterCompaction"></a>

### PauseAfterCompaction


```csharp
public bool? PauseAfterCompaction { get; set; }
```


Whether the response pauses after the compaction.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L616)

<a id="Vercel_AI_Anthropic_AnthropicCompactEdit_TriggerInputTokens_"></a>
<a id="Vercel_AI_Anthropic_AnthropicCompactEdit_TriggerInputTokens"></a>

### TriggerInputTokens


```csharp
public double? TriggerInputTokens { get; set; }
```


The input token count from which the conversation is compacted.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L613)
