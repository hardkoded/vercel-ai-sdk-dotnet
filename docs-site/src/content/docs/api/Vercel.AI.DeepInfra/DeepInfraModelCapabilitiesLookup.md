---
title: "DeepInfraModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream deepInfraModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepInfraModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_DeepInfra_DeepInfraModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.DeepInfra](/api/Vercel.AI.DeepInfra/)


```csharp
public static class DeepInfraModelCapabilitiesLookup
```


Public model capability lookup. Upstream `deepInfraModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_DeepInfra_DeepInfraModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_DeepInfra_DeepInfraModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepInfra/DeepInfraModelCapabilitiesLookup.cs#L26)
