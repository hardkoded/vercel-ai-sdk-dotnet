---
title: "CohereModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream cohereModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public static class CohereModelCapabilitiesLookup
```


Public model capability lookup. Upstream `cohereModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_Cohere_CohereModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Cohere_CohereModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereModelCapabilitiesLookup.cs#L26)
