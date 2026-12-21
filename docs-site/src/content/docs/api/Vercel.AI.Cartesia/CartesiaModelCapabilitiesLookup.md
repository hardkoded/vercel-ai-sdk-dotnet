---
title: "CartesiaModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream cartesiaModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "CartesiaModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Cartesia_CartesiaModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Cartesia](/api/Vercel.AI.Cartesia/)


```csharp
public static class CartesiaModelCapabilitiesLookup
```


Public model capability lookup. Upstream `cartesiaModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_Cartesia_CartesiaModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Cartesia_CartesiaModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaModelCapabilitiesLookup.cs#L14)
