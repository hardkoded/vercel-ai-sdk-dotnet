---
title: "MistralModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream mistralModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "MistralModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Mistral_MistralModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Mistral](/api/Vercel.AI.Mistral/)


```csharp
public static class MistralModelCapabilitiesLookup
```


Public model capability lookup. Upstream `mistralModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCapabilitiesLookup.cs#L29)

## Methods

<a id="Vercel_AI_Mistral_MistralModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Mistral_MistralModelCapabilitiesLookup_Get_System_String_"></a>

### Get(string)


```csharp
public static MistralModelCapabilitiesResult? Get(string modelId)
```


Looks up endpoint-specific metadata for a catalog model. Language models also expose a `conversation`
endpoint. Returns null for an unlisted id.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [MistralModelCapabilitiesResult](/api/Vercel.AI.Mistral/MistralModelCapabilitiesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCapabilitiesLookup.cs#L49)
