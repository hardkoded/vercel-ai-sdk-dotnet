---
title: "ParallelModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream parallelModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "ParallelModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Parallel_ParallelModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Parallel](/api/Vercel.AI.Parallel/)


```csharp
public static class ParallelModelCapabilitiesLookup
```


Public model capability lookup. Upstream `parallelModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Parallel/ParallelModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_Parallel_ParallelModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Parallel_ParallelModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Parallel/ParallelModelCapabilitiesLookup.cs#L13)
