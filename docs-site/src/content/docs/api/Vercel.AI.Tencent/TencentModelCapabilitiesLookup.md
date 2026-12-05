---
title: "TencentModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream tencentModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "TencentModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Tencent_TencentModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Tencent](/api/Vercel.AI.Tencent/)


```csharp
public static class TencentModelCapabilitiesLookup
```


Public model capability lookup. Upstream `tencentModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_Tencent_TencentModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Tencent_TencentModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentModelCapabilitiesLookup.cs#L19)
