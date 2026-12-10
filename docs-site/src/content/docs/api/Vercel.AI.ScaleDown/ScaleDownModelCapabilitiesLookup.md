---
title: "ScaleDownModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream scaleDownModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "ScaleDownModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_ScaleDown_ScaleDownModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.ScaleDown](/api/Vercel.AI.ScaleDown/)


```csharp
public static class ScaleDownModelCapabilitiesLookup
```


Public model capability lookup. Upstream `scaleDownModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ScaleDown/ScaleDownModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_ScaleDown_ScaleDownModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_ScaleDown_ScaleDownModelCapabilitiesLookup_Get_System_String_"></a>

### Get(string)


```csharp
public static ModelCapabilitiesResult? Get(string modelId)
```


Looks up declared model operations; undeclared capability details remain omitted. Returns null for an unlisted id.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ModelCapabilitiesResult](/api/Vercel.AI.ProviderUtils/ModelCapabilitiesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ScaleDown/ScaleDownModelCapabilitiesLookup.cs#L14)
