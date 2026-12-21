---
title: "OpenAIToolCapabilities"
description: "Tool support of an OpenAI language endpoint. Upstream tools of the responses and chat endpoints."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIToolCapabilities"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIToolCapabilities"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIToolCapabilities : LanguageToolCapabilities
```


Tool support of an OpenAI language endpoint. Upstream `tools` of the `responses` and `chat` endpoints.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [LanguageToolCapabilities](/api/Vercel.AI/LanguageToolCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L11)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIToolCapabilities_Async_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolCapabilities_Async"></a>

### Async


```csharp
public bool? Async { get; init; }
```


Upstream `async`: async tool calling. Declared on the Responses endpoint only.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L17)

<a id="Vercel_AI_OpenAI_OpenAIToolCapabilities_VideoRead_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolCapabilities_VideoRead"></a>

### VideoRead


```csharp
public bool? VideoRead { get; init; }
```


Upstream `videoRead`: the `video_read` tool. Declared on the Responses endpoint only.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L20)

<a id="Vercel_AI_OpenAI_OpenAIToolCapabilities_WithReasoning_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolCapabilities_WithReasoning"></a>

### WithReasoning


```csharp
public bool WithReasoning { get; init; }
```


Upstream `withReasoning`: function tools can be combined with reasoning.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L14)
