---
title: "AlibabaModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream alibabaModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public static class AlibabaModelCapabilitiesLookup
```


Public model capability lookup. Upstream `alibabaModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_Alibaba_AlibabaModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Alibaba_AlibabaModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaModelCapabilitiesLookup.cs#L26)
