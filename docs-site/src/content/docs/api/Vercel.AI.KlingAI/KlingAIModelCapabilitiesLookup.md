---
title: "KlingAIModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream klingaiModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "KlingAIModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_KlingAI_KlingAIModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.KlingAI](/api/Vercel.AI.KlingAI/)


```csharp
public static class KlingAIModelCapabilitiesLookup
```


Public model capability lookup. Upstream `klingaiModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_KlingAI_KlingAIModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_KlingAI_KlingAIModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIModelCapabilitiesLookup.cs#L19)
