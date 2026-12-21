---
title: "OpenAIPromptCacheOptions"
description: "Prompt cache behavior for GPT-5.6 and later models. Maps to promptCacheOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIPromptCacheOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIPromptCacheOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIPromptCacheOptions
```


Prompt cache behavior for GPT-5.6 and later models. Maps to `promptCacheOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L165)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIPromptCacheOptions_ComparisonResponseId_"></a>
<a id="Vercel_AI_OpenAI_OpenAIPromptCacheOptions_ComparisonResponseId"></a>

### ComparisonResponseId


```csharp
public string? ComparisonResponseId { get; set; }
```


The id of a response to compare the cache behavior with. Responses only.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L177)

<a id="Vercel_AI_OpenAI_OpenAIPromptCacheOptions_Mode_"></a>
<a id="Vercel_AI_OpenAI_OpenAIPromptCacheOptions_Mode"></a>

### Mode


```csharp
public OpenAIPromptCacheMode? Mode { get; set; }
```


Whether OpenAI also places an implicit breakpoint.

**Value:** `OpenAIPromptCacheMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L168)

<a id="Vercel_AI_OpenAI_OpenAIPromptCacheOptions_Prewarm_"></a>
<a id="Vercel_AI_OpenAI_OpenAIPromptCacheOptions_Prewarm"></a>

### Prewarm


```csharp
public bool? Prewarm { get; set; }
```


Writes the prompt to the cache without generating output. Responses only.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L174)

<a id="Vercel_AI_OpenAI_OpenAIPromptCacheOptions_Ttl_"></a>
<a id="Vercel_AI_OpenAI_OpenAIPromptCacheOptions_Ttl"></a>

### Ttl


```csharp
public OpenAIPromptCacheTtl? Ttl { get; set; }
```


The minimum cache lifetime. The Chat API supports only [Minutes30](/api/Vercel.AI.OpenAI/OpenAIPromptCacheTtl/#Vercel_AI_OpenAI_OpenAIPromptCacheTtl_Minutes30).

**Value:** `OpenAIPromptCacheTtl?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L171)
