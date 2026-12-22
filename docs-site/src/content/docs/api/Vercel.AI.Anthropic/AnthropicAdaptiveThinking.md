---
title: "AnthropicAdaptiveThinking"
description: "Adaptive thinking, for Sonnet 4.6, Opus 4.6 and newer models. Maps to the { type: 'adaptive' } member."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicAdaptiveThinking"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicAdaptiveThinking"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicAdaptiveThinking : AnthropicThinkingOption
```


Adaptive thinking, for Sonnet 4.6, Opus 4.6 and newer models. Maps to the `{ type: 'adaptive' }` member.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [AnthropicThinkingOption](/api/Vercel.AI.Anthropic/AnthropicThinkingOption/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L197)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicAdaptiveThinking_BlockBinding_"></a>
<a id="Vercel_AI_Anthropic_AnthropicAdaptiveThinking_BlockBinding"></a>

### BlockBinding


```csharp
public AnthropicBlockBinding? BlockBinding { get; set; }
```


How thinking blocks are bound to an existing thinking prefix. Defaults to `drop_block` on Opus and
Sonnet 5.6. The provider adds the required beta.

**Value:** [AnthropicBlockBinding](/api/Vercel.AI.Anthropic/AnthropicBlockBinding/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L206)

<a id="Vercel_AI_Anthropic_AnthropicAdaptiveThinking_Display_"></a>
<a id="Vercel_AI_Anthropic_AnthropicAdaptiveThinking_Display"></a>

### Display


```csharp
public AnthropicThinkingDisplay? Display { get; set; }
```


Whether thinking content is included in the response.

**Value:** `AnthropicThinkingDisplay?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L200)
