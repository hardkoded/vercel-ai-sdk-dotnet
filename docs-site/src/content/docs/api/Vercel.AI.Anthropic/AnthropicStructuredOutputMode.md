---
title: "AnthropicStructuredOutputMode"
description: "How structured outputs are generated. Maps to the structuredOutputMode enum."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicStructuredOutputMode"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicStructuredOutputMode"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public enum AnthropicStructuredOutputMode
```


How structured outputs are generated. Maps to the `structuredOutputMode` enum.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L24)

## Fields

<a id="Vercel_AI_Anthropic_AnthropicStructuredOutputMode_Auto"></a>

### Auto


```csharp
Auto = 2
```


`auto`: uses `outputFormat` when supported, otherwise `jsonTool` (the default).

**Value:** [AnthropicStructuredOutputMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L33)

<a id="Vercel_AI_Anthropic_AnthropicStructuredOutputMode_JsonTool"></a>

### JsonTool


```csharp
JsonTool = 1
```


`jsonTool`: uses a special `json` tool.

**Value:** [AnthropicStructuredOutputMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L30)

<a id="Vercel_AI_Anthropic_AnthropicStructuredOutputMode_OutputFormat"></a>

### OutputFormat


```csharp
OutputFormat = 0
```


`outputFormat`: uses the `output_config.format` parameter.

**Value:** [AnthropicStructuredOutputMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L27)
