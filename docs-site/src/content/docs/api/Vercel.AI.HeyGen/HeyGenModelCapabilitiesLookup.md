---
title: "HeyGenModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream heygenModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "HeyGenModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_HeyGen_HeyGenModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.HeyGen](/api/Vercel.AI.HeyGen/)


```csharp
public static class HeyGenModelCapabilitiesLookup
```


Public model capability lookup. Upstream `heygenModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_HeyGen_HeyGenModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_HeyGen_HeyGenModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenModelCapabilitiesLookup.cs#L13)
