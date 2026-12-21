---
title: "AlibabaPromptCacheMode"
description: "Prompt cache mode. Maps to the promptCacheOptions.mode enum of AlibabaLanguageModelChatOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaPromptCacheMode"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaPromptCacheMode"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public enum AlibabaPromptCacheMode
```


Prompt cache mode. Maps to the `promptCacheOptions.mode` enum of `AlibabaLanguageModelChatOptions`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaOptionEnums.cs#L33)

## Fields

<a id="Vercel_AI_Alibaba_AlibabaPromptCacheMode_Explicit"></a>

### Explicit


```csharp
Explicit = 1
```


`explicit`: caches only at `cacheControl` breakpoints.

**Value:** [AlibabaPromptCacheMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaOptionEnums.cs#L39)

<a id="Vercel_AI_Alibaba_AlibabaPromptCacheMode_Implicit"></a>

### Implicit


```csharp
Implicit = 0
```


`implicit`: places an automatic cache breakpoint at the end of the input.

**Value:** [AlibabaPromptCacheMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaOptionEnums.cs#L36)
