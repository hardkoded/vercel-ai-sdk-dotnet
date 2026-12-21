---
title: "FalModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream falModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "FalModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Fal_FalModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Fal](/api/Vercel.AI.Fal/)


```csharp
public static class FalModelCapabilitiesLookup
```


Public model capability lookup. Upstream `falModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_Fal_FalModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Fal_FalModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalModelCapabilitiesLookup.cs#L22)
