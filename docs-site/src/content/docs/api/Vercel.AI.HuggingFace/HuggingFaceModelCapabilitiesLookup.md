---
title: "HuggingFaceModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream huggingFaceModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "HuggingFaceModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_HuggingFace_HuggingFaceModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.HuggingFace](/api/Vercel.AI.HuggingFace/)


```csharp
public static class HuggingFaceModelCapabilitiesLookup
```


Public model capability lookup. Upstream `huggingFaceModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HuggingFace/HuggingFaceModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_HuggingFace_HuggingFaceModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_HuggingFace_HuggingFaceModelCapabilitiesLookup_Get_System_String_"></a>

### Get(string)


```csharp
public static ModelCapabilitiesResult? Get(string modelId)
```


Looks up endpoint-specific metadata for a catalog model under `responses`. Returns null for an unlisted id.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ModelCapabilitiesResult](/api/Vercel.AI.ProviderUtils/ModelCapabilitiesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HuggingFace/HuggingFaceModelCapabilitiesLookup.cs#L25)
