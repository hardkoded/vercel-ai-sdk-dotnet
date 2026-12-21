---
title: "HumeModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream humeModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "HumeModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Hume_HumeModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Hume](/api/Vercel.AI.Hume/)


```csharp
public static class HumeModelCapabilitiesLookup
```


Public model capability lookup. Upstream `humeModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_Hume_HumeModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Hume_HumeModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeModelCapabilitiesLookup.cs#L14)
