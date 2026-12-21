---
title: "PerplexityModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream perplexityModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "PerplexityModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Perplexity_PerplexityModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Perplexity](/api/Vercel.AI.Perplexity/)


```csharp
public static class PerplexityModelCapabilitiesLookup
```


Public model capability lookup. Upstream `perplexityModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_Perplexity_PerplexityModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Perplexity_PerplexityModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityModelCapabilitiesLookup.cs#L26)
