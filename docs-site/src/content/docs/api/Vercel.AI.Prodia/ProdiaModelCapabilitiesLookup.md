---
title: "ProdiaModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream prodiaModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "ProdiaModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Prodia_ProdiaModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Prodia](/api/Vercel.AI.Prodia/)


```csharp
public static class ProdiaModelCapabilitiesLookup
```


Public model capability lookup. Upstream `prodiaModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prodia/ProdiaModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_Prodia_ProdiaModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Prodia_ProdiaModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Prodia/ProdiaModelCapabilitiesLookup.cs#L21)
