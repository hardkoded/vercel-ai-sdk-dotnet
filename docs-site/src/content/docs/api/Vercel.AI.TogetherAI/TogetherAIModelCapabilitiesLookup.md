---
title: "TogetherAIModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream togetheraiModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "TogetherAIModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_TogetherAI_TogetherAIModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.TogetherAI](/api/Vercel.AI.TogetherAI/)


```csharp
public static class TogetherAIModelCapabilitiesLookup
```


Public model capability lookup. Upstream `togetheraiModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_TogetherAI_TogetherAIModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_TogetherAI_TogetherAIModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TogetherAI/TogetherAIModelCapabilitiesLookup.cs#L24)
