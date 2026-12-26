---
title: "OpenAIResponsesPromptCacheBreakpoint"
description: "An explicit prompt cache breakpoint. mode is always explicit."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIResponsesPromptCacheBreakpoint"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIResponsesPromptCacheBreakpoint"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIResponsesPromptCacheBreakpoint
```


An explicit prompt cache breakpoint. `mode` is always `explicit`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesFilePartOptions.cs#L100)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIResponsesPromptCacheBreakpoint_Ttl_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesPromptCacheBreakpoint_Ttl"></a>

### Ttl


```csharp
public string? Ttl { get; init; }
```


`30m` or `12h`. When omitted, the breakpoint inherits the request's `promptCacheOptions.ttl`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesFilePartOptions.cs#L105)
