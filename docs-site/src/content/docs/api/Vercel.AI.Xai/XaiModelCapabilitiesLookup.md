---
title: "XaiModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream xaiModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "XaiModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Xai_XaiModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Xai](/api/Vercel.AI.Xai/)


```csharp
public static class XaiModelCapabilitiesLookup
```


Public model capability lookup. Upstream `xaiModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_Xai_XaiModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Xai_XaiModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiModelCapabilitiesLookup.cs#L28)
