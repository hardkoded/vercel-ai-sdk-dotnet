---
title: "GladiaModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream gladiaModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "GladiaModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Gladia_GladiaModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Gladia](/api/Vercel.AI.Gladia/)


```csharp
public static class GladiaModelCapabilitiesLookup
```


Public model capability lookup. Upstream `gladiaModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_Gladia_GladiaModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Gladia_GladiaModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaModelCapabilitiesLookup.cs#L14)
