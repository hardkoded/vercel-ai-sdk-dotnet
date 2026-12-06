---
title: "QuiverAIModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream quiveraiModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "QuiverAIModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_QuiverAI_QuiverAIModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.QuiverAI](/api/Vercel.AI.QuiverAI/)


```csharp
public static class QuiverAIModelCapabilitiesLookup
```


Public model capability lookup. Upstream `quiveraiModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/QuiverAI/QuiverAIModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_QuiverAI_QuiverAIModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_QuiverAI_QuiverAIModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/QuiverAI/QuiverAIModelCapabilitiesLookup.cs#L25)
