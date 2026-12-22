---
title: "AnthropicThinkingDisplay"
description: "Whether thinking content is included in the response. Maps to the thinking.display enum."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicThinkingDisplay"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicThinkingDisplay"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public enum AnthropicThinkingDisplay
```


Whether thinking content is included in the response. Maps to the `thinking.display` enum.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L36)

## Fields

<a id="Vercel_AI_Anthropic_AnthropicThinkingDisplay_Omitted"></a>

### Omitted


```csharp
Omitted = 0
```


`omitted`: thinking blocks are present but their text is empty.

**Value:** [AnthropicThinkingDisplay](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L39)

<a id="Vercel_AI_Anthropic_AnthropicThinkingDisplay_Summarized"></a>

### Summarized


```csharp
Summarized = 1
```


`summarized`: thinking content is returned. Opus and Sonnet 5.6 return each summary at the end of its block.

**Value:** [AnthropicThinkingDisplay](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L44)

<a id="Vercel_AI_Anthropic_AnthropicThinkingDisplay_Titles"></a>

### Titles


```csharp
Titles = 3
```


`titles`: streams short titles and estimated token counts on Opus and Sonnet 5.6.

**Value:** [AnthropicThinkingDisplay](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L50)

<a id="Vercel_AI_Anthropic_AnthropicThinkingDisplay_Updates"></a>

### Updates


```csharp
Updates = 2
```


`updates`: thinking updates are returned between tool calls.

**Value:** [AnthropicThinkingDisplay](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L47)
