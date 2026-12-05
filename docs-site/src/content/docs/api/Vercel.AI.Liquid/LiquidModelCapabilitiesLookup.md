---
title: "LiquidModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream liquidModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "LiquidModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Liquid_LiquidModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Liquid](/api/Vercel.AI.Liquid/)


```csharp
public static class LiquidModelCapabilitiesLookup
```


Public model capability lookup. Upstream `liquidModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Liquid/LiquidModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_Liquid_LiquidModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Liquid_LiquidModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Liquid/LiquidModelCapabilitiesLookup.cs#L13)
