---
title: "DeepgramModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream deepgramModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepgramModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Deepgram_DeepgramModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Deepgram](/api/Vercel.AI.Deepgram/)


```csharp
public static class DeepgramModelCapabilitiesLookup
```


Public model capability lookup. Upstream `deepgramModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_Deepgram_DeepgramModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Deepgram_DeepgramModelCapabilitiesLookup_Get_System_String_"></a>

### Get(string)


```csharp
public static ModelCapabilitiesResult? Get(string modelId)
```


Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ModelCapabilitiesResult](/api/Vercel.AI.ProviderUtils/ModelCapabilitiesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramModelCapabilitiesLookup.cs#L19)
