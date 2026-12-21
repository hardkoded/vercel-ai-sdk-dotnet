---
title: "TopazModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream topazModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "TopazModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Topaz_TopazModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Topaz](/api/Vercel.AI.Topaz/)


```csharp
public static class TopazModelCapabilitiesLookup
```


Public model capability lookup. Upstream `topazModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_Topaz_TopazModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Topaz_TopazModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazModelCapabilitiesLookup.cs#L19)
