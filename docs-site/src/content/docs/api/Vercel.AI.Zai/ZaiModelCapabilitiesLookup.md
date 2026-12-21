---
title: "ZaiModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream zaiModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "ZaiModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Zai_ZaiModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Zai](/api/Vercel.AI.Zai/)


```csharp
public static class ZaiModelCapabilitiesLookup
```


Public model capability lookup. Upstream `zaiModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Zai/ZaiModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_Zai_ZaiModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Zai_ZaiModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Zai/ZaiModelCapabilitiesLookup.cs#L24)
