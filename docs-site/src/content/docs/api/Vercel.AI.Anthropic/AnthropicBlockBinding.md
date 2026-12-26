---
title: "AnthropicBlockBinding"
description: "How thinking blocks are bound to an existing thinking prefix. Maps to the thinking.blockBinding object."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicBlockBinding"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicBlockBinding"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicBlockBinding
```


How thinking blocks are bound to an existing thinking prefix. Maps to the `thinking.blockBinding` object.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L177)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicBlockBinding_PrefixMismatchBehavior_"></a>
<a id="Vercel_AI_Anthropic_AnthropicBlockBinding_PrefixMismatchBehavior"></a>

### PrefixMismatchBehavior


```csharp
public AnthropicPrefixMismatchBehavior PrefixMismatchBehavior { get; set; }
```


What happens when a thinking block does not match the prefix. A new instance holds `Error`, so set
`DropBlock` to keep recovery. Omit the whole block binding to get the model's default.

**Value:** [AnthropicPrefixMismatchBehavior](/api/Vercel.AI.Anthropic/AnthropicPrefixMismatchBehavior/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L183)
