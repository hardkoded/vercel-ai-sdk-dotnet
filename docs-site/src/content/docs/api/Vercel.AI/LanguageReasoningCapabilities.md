---
title: "LanguageReasoningCapabilities"
description: "Upstream ModelCapabilities.language.reasoning."
editUrl: false
prev: false
next: false
sidebar:
  label: "LanguageReasoningCapabilities"
  hidden: true
---

<a id="Vercel_AI_LanguageReasoningCapabilities"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public class LanguageReasoningCapabilities
```


Upstream `ModelCapabilities.language.reasoning`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [AlibabaReasoningCapabilities](/api/Vercel.AI.Alibaba/AlibabaReasoningCapabilities/), [AnthropicReasoningCapabilities](/api/Vercel.AI.Anthropic/AnthropicReasoningCapabilities/), [CohereReasoningCapabilities](/api/Vercel.AI.Cohere/CohereReasoningCapabilities/), [DeepSeekReasoningCapabilities](/api/Vercel.AI.DeepSeek/DeepSeekReasoningCapabilities/), [GoogleReasoningCapabilities](/api/Vercel.AI.Google/GoogleReasoningCapabilities/), [GroqReasoningCapabilities](/api/Vercel.AI.Groq/GroqReasoningCapabilities/), [XaiLanguageReasoningCapabilities](/api/Vercel.AI.Xai/XaiLanguageReasoningCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L140)

## Properties

<a id="Vercel_AI_LanguageReasoningCapabilities_Efforts_"></a>
<a id="Vercel_AI_LanguageReasoningCapabilities_Efforts"></a>

### Efforts


```csharp
public IReadOnlyList<string>? Efforts { get; init; }
```


Null means the provider does not declare an exhaustive list.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L146)

<a id="Vercel_AI_LanguageReasoningCapabilities_Support_"></a>
<a id="Vercel_AI_LanguageReasoningCapabilities_Support"></a>

### Support


```csharp
public ModelCapability Support { get; init; }
```


Reasoning support.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/ModelCapabilities.cs#L143)
