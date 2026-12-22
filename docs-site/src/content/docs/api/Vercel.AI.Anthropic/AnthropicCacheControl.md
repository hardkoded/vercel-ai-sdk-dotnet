---
title: "AnthropicCacheControl"
description: "A cache breakpoint. Maps to the cacheControl option of AnthropicLanguageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicCacheControl"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicCacheControl"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicCacheControl
```


A cache breakpoint. Maps to the `cacheControl` option of `AnthropicLanguageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L265)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicCacheControl_Ttl_"></a>
<a id="Vercel_AI_Anthropic_AnthropicCacheControl_Ttl"></a>

### Ttl


```csharp
public AnthropicCacheTtl? Ttl { get; set; }
```


The lifetime of the breakpoint. The default is five minutes.

**Value:** `AnthropicCacheTtl?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicLanguageModelOptions.cs#L268)
