---
title: "FireworksModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream fireworksModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "FireworksModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Fireworks_FireworksModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Fireworks](/api/Vercel.AI.Fireworks/)


```csharp
public static class FireworksModelCapabilitiesLookup
```


Public model capability lookup. Upstream `fireworksModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_Fireworks_FireworksModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Fireworks_FireworksModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fireworks/FireworksModelCapabilitiesLookup.cs#L23)
