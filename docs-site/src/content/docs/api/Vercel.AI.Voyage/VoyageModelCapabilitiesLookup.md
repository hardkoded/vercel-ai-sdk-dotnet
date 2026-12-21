---
title: "VoyageModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream voyageModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "VoyageModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Voyage_VoyageModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Voyage](/api/Vercel.AI.Voyage/)


```csharp
public static class VoyageModelCapabilitiesLookup
```


Public model capability lookup. Upstream `voyageModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_Voyage_VoyageModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Voyage_VoyageModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Voyage/VoyageModelCapabilitiesLookup.cs#L20)
