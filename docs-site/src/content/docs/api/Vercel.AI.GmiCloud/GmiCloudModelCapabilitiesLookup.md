---
title: "GmiCloudModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream gmicloudModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "GmiCloudModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_GmiCloud_GmiCloudModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.GmiCloud](/api/Vercel.AI.GmiCloud/)


```csharp
public static class GmiCloudModelCapabilitiesLookup
```


Public model capability lookup. Upstream `gmicloudModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GmiCloud/GmiCloudModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_GmiCloud_GmiCloudModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_GmiCloud_GmiCloudModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GmiCloud/GmiCloudModelCapabilitiesLookup.cs#L24)
