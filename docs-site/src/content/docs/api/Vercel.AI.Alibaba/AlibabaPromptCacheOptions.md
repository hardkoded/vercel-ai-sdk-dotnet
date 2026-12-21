---
title: "AlibabaPromptCacheOptions"
description: "Request-level prompt cache settings. Maps to the promptCacheOptions object of AlibabaLanguageModelChatOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaPromptCacheOptions"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaPromptCacheOptions"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public sealed class AlibabaPromptCacheOptions
```


Request-level prompt cache settings. Maps to the `promptCacheOptions` object of `AlibabaLanguageModelChatOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L13)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaPromptCacheOptions_Mode_"></a>
<a id="Vercel_AI_Alibaba_AlibabaPromptCacheOptions_Mode"></a>

### Mode


```csharp
public AlibabaPromptCacheMode? Mode { get; set; }
```


[Implicit](/api/Vercel.AI.Alibaba/AlibabaPromptCacheMode/#Vercel_AI_Alibaba_AlibabaPromptCacheMode_Implicit) places an automatic cache breakpoint at the end of the input;
[Explicit](/api/Vercel.AI.Alibaba/AlibabaPromptCacheMode/#Vercel_AI_Alibaba_AlibabaPromptCacheMode_Explicit) caches only at `cacheControl` breakpoints.

**Value:** `AlibabaPromptCacheMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L19)

<a id="Vercel_AI_Alibaba_AlibabaPromptCacheOptions_Ttl_"></a>
<a id="Vercel_AI_Alibaba_AlibabaPromptCacheOptions_Ttl"></a>

### Ttl


```csharp
public AlibabaPromptCacheTtl? Ttl { get; set; }
```


The cache lifetime of every breakpoint in the request. Defaults to five minutes.

**Value:** `AlibabaPromptCacheTtl?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaLanguageModelChatOptions.cs#L22)
