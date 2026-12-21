---
title: "ReplicateModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream replicateModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "ReplicateModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Replicate_ReplicateModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Replicate](/api/Vercel.AI.Replicate/)


```csharp
public static class ReplicateModelCapabilitiesLookup
```


Public model capability lookup. Upstream `replicateModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_Replicate_ReplicateModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Replicate_ReplicateModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Replicate/ReplicateModelCapabilitiesLookup.cs#L14)
