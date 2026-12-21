---
title: "MetaModelCapabilitiesLookup"
description: "Public model capability lookup. Maps to metaModelCapabilities in meta-model-capabilities.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public static class MetaModelCapabilitiesLookup
```


Public model capability lookup. Maps to `metaModelCapabilities` in `meta-model-capabilities.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_Meta_MetaModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Meta_MetaModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaModelCapabilitiesLookup.cs#L28)
