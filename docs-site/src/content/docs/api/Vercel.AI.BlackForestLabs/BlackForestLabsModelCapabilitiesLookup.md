---
title: "BlackForestLabsModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream blackForestLabsModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "BlackForestLabsModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.BlackForestLabs](/api/Vercel.AI.BlackForestLabs/)


```csharp
public static class BlackForestLabsModelCapabilitiesLookup
```


Public model capability lookup. Upstream `blackForestLabsModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsModelCapabilitiesLookup.cs#L20)
