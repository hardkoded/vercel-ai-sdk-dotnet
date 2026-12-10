---
title: "LumaModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream lumaModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "LumaModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Luma_LumaModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Luma](/api/Vercel.AI.Luma/)


```csharp
public static class LumaModelCapabilitiesLookup
```


Public model capability lookup. Upstream `lumaModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Luma/LumaModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_Luma_LumaModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Luma_LumaModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Luma/LumaModelCapabilitiesLookup.cs#L14)
