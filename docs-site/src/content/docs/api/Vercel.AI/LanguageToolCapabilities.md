---
title: "LanguageToolCapabilities"
description: "Upstream ModelCapabilities.language.tools."
editUrl: false
prev: false
next: false
sidebar:
  label: "LanguageToolCapabilities"
  hidden: true
---

<a id="Vercel_AI_LanguageToolCapabilities"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public class LanguageToolCapabilities
```


Upstream `ModelCapabilities.language.tools`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [AnthropicToolCapabilities](/api/Vercel.AI.Anthropic/AnthropicToolCapabilities/), [DeepSeekToolCapabilities](/api/Vercel.AI.DeepSeek/DeepSeekToolCapabilities/), [GoogleToolCapabilities](/api/Vercel.AI.Google/GoogleToolCapabilities/), [GroqToolCapabilities](/api/Vercel.AI.Groq/GroqToolCapabilities/), [MoonshotLanguageToolCapabilities](/api/Vercel.AI.Moonshot/MoonshotLanguageToolCapabilities/), [OpenAIToolCapabilities](/api/Vercel.AI.OpenAI/OpenAIToolCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L130)

## Properties

<a id="Vercel_AI_LanguageToolCapabilities_Streaming_"></a>
<a id="Vercel_AI_LanguageToolCapabilities_Streaming"></a>

### Streaming


```csharp
public ModelCapability Streaming { get; init; }
```


Tool streaming.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L136)

<a id="Vercel_AI_LanguageToolCapabilities_Usage_"></a>
<a id="Vercel_AI_LanguageToolCapabilities_Usage"></a>

### Usage


```csharp
public ModelCapability Usage { get; init; }
```


Tool usage.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L133)
