---
title: "AnthropicClearToolUsesEdit"
description: "Clears old tool uses. Maps to the clear_tool_uses_20250919 edit."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicClearToolUsesEdit"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicClearToolUsesEdit"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicClearToolUsesEdit : AnthropicContextEdit
```


Clears old tool uses. Maps to the `clear_tool_uses_20250919` edit.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [AnthropicContextEdit](/api/Vercel.AI.Anthropic/AnthropicContextEdit/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L514)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicClearToolUsesEdit_ClearAtLeast_"></a>
<a id="Vercel_AI_Anthropic_AnthropicClearToolUsesEdit_ClearAtLeast"></a>

### ClearAtLeast


```csharp
public double? ClearAtLeast { get; set; }
```


The input tokens that clearing must free at least.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L523)

<a id="Vercel_AI_Anthropic_AnthropicClearToolUsesEdit_ClearToolInputs_"></a>
<a id="Vercel_AI_Anthropic_AnthropicClearToolUsesEdit_ClearToolInputs"></a>

### ClearToolInputs


```csharp
public bool? ClearToolInputs { get; set; }
```


Whether to clear the inputs of the tool uses as well.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L526)

<a id="Vercel_AI_Anthropic_AnthropicClearToolUsesEdit_ExcludeTools_"></a>
<a id="Vercel_AI_Anthropic_AnthropicClearToolUsesEdit_ExcludeTools"></a>

### ExcludeTools


```csharp
public IReadOnlyList<string>? ExcludeTools { get; set; }
```


Tools whose uses are never cleared.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L529)

<a id="Vercel_AI_Anthropic_AnthropicClearToolUsesEdit_Keep_"></a>
<a id="Vercel_AI_Anthropic_AnthropicClearToolUsesEdit_Keep"></a>

### Keep


```csharp
public double? Keep { get; set; }
```


The number of most recent tool uses to keep.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L520)

<a id="Vercel_AI_Anthropic_AnthropicClearToolUsesEdit_Trigger_"></a>
<a id="Vercel_AI_Anthropic_AnthropicClearToolUsesEdit_Trigger"></a>

### Trigger


```csharp
public AnthropicContextTrigger? Trigger { get; set; }
```


When to clear.

**Value:** [AnthropicContextTrigger](/api/Vercel.AI.Anthropic/AnthropicContextTrigger/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L517)
