---
title: "AnthropicClearThinkingEdit"
description: "Clears old thinking blocks. Maps to the clear_thinking_20251015 edit."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicClearThinkingEdit"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicClearThinkingEdit"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicClearThinkingEdit : AnthropicContextEdit
```


Clears old thinking blocks. Maps to the `clear_thinking_20251015` edit.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [AnthropicContextEdit](/api/Vercel.AI.Anthropic/AnthropicContextEdit/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L572)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicClearThinkingEdit_KeepAll_"></a>
<a id="Vercel_AI_Anthropic_AnthropicClearThinkingEdit_KeepAll"></a>

### KeepAll


```csharp
public bool KeepAll { get; set; }
```


Keeps all thinking blocks. Set either this or [KeepThinkingTurns](#Vercel_AI_Anthropic_AnthropicClearThinkingEdit_KeepThinkingTurns).

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L575)

<a id="Vercel_AI_Anthropic_AnthropicClearThinkingEdit_KeepThinkingTurns_"></a>
<a id="Vercel_AI_Anthropic_AnthropicClearThinkingEdit_KeepThinkingTurns"></a>

### KeepThinkingTurns


```csharp
public double? KeepThinkingTurns { get; set; }
```


The number of most recent thinking turns to keep.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L578)
