---
title: "TopazProviderSettings"
description: "Topaz provider settings. Maps to TopazProviderSettings: upstream apiKey is ApiKey, baseURL is BaseUrl, headers is Headers, and fetch is the handler passed to..."
editUrl: false
prev: false
next: false
sidebar:
  label: "TopazProviderSettings"
  hidden: true
---

<a id="Vercel_AI_Topaz_TopazProviderSettings"></a>

Namespace: [Vercel.AI.Topaz](/api/Vercel.AI.Topaz/)


```csharp
public sealed class TopazProviderSettings : OpenAICompatibleOptions
```


Topaz provider settings. Maps to `TopazProviderSettings`: upstream `apiKey` is
[ApiKey](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/#Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_ApiKey), `baseURL` is [BaseUrl](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/#Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_BaseUrl),
`headers` is [Headers](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/#Vercel_AI_OpenAICompatible_OpenAICompatibleOptions_Headers), and `fetch` is the handler passed to
[Create(TopazProviderSettings, HttpMessageHandler, int?, int?)](/api/Vercel.AI.Topaz/TopazProvider/#Vercel_AI_Topaz_TopazProvider_Create_Vercel_AI_Topaz_TopazProviderSettings_System_Net_Http_HttpMessageHandler_System_Nullable_System_Int32__System_Nullable_System_Int32__).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [OpenAICompatibleOptions](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L19)
