---
title: "AlibabaProviderSettings"
description: "Alibaba provider settings. Adds the native DashScope embedding origin to OpenAICompatibleOptions. Maps to AlibabaProviderSettings."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaProviderSettings"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaProviderSettings"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public sealed class AlibabaProviderSettings : OpenAICompatibleOptions
```


Alibaba provider settings. Adds the native DashScope embedding origin to [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/).
Maps to `AlibabaProviderSettings`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/)

[IncludeUsage](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/#Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_IncludeUsage) defaults to `true` here, so streaming responses include token usage
in the final chunk. Set it to `false` on these settings to leave `stream_options` out. Plain
[OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/) cannot tell an unset value from `false`, so the provider turns usage on for them.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaProvider.cs#L23)

## Constructors

<a id="Vercel_AI_Alibaba_AlibabaProviderSettings__ctor_"></a>
<a id="Vercel_AI_Alibaba_AlibabaProviderSettings__ctor"></a>

### AlibabaProviderSettings()


```csharp
public AlibabaProviderSettings()
```


Creates settings with [IncludeUsage](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/#Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_IncludeUsage) set to `true`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaProvider.cs#L26)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaProviderSettings_EmbeddingBaseUrl_"></a>
<a id="Vercel_AI_Alibaba_AlibabaProviderSettings_EmbeddingBaseUrl"></a>

### EmbeddingBaseUrl


```csharp
public string? EmbeddingBaseUrl { get; set; }
```


Use a different URL prefix for embedding API calls. The embedding API uses the DashScope native endpoint
(not the OpenAI-compatible endpoint). The default prefix is `https://dashscope-intl.aliyuncs.com/api/v1`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaProvider.cs#L35)
