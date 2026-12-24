---
title: "OpenAIModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream openaiModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public static class OpenAIModelCapabilitiesLookup
```


Public model capability lookup. Upstream `openaiModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L128)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_OpenAI_OpenAIModelCapabilitiesLookup_Get_System_String_"></a>

### Get(string)


```csharp
public static ModelCapabilitiesResult? Get(string modelId)
```


Returns endpoint-specific catalog metadata, or null for an unlisted id. Provider options are included where
the catalog declares their descriptions and model support (currently the Responses API). The language section
of the `responses` and `chat` endpoints is an [OpenAILanguageCapabilities](/api/Vercel.AI.OpenAI/OpenAILanguageCapabilities/).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ModelCapabilitiesResult](/api/Vercel.AI.ProviderUtils/ModelCapabilitiesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIModelCapabilitiesLookup.cs#L135)
