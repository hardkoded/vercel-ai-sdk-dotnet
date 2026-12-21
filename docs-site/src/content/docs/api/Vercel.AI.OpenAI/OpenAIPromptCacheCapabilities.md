---
title: "OpenAIPromptCacheCapabilities"
description: "Prompt cache support of an OpenAI language model. Upstream promptCache."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIPromptCacheCapabilities"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIPromptCacheCapabilities"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIPromptCacheCapabilities
```


Prompt cache support of an OpenAI language model. Upstream `promptCache`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L41)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIPromptCacheCapabilities_Breakpoints_"></a>
<a id="Vercel_AI_OpenAI_OpenAIPromptCacheCapabilities_Breakpoints"></a>

### Breakpoints


```csharp
public ModelCapability Breakpoints { get; init; }
```


Upstream `breakpoints`. `false` means the model rejects `prompt_cache_breakpoint`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L50)

<a id="Vercel_AI_OpenAI_OpenAIPromptCacheCapabilities_Options_"></a>
<a id="Vercel_AI_OpenAI_OpenAIPromptCacheCapabilities_Options"></a>

### Options


```csharp
public ModelCapability Options { get; init; }
```


Upstream `options`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L47)

<a id="Vercel_AI_OpenAI_OpenAIPromptCacheCapabilities_Retention_"></a>
<a id="Vercel_AI_OpenAI_OpenAIPromptCacheCapabilities_Retention"></a>

### Retention


```csharp
public bool Retention { get; init; }
```


Upstream `retention`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L44)
