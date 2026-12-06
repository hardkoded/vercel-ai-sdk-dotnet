---
title: "DeepSeekModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream deepSeekModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepSeekModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_DeepSeek_DeepSeekModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.DeepSeek](/api/Vercel.AI.DeepSeek/)


```csharp
public static class DeepSeekModelCapabilitiesLookup
```


Public model capability lookup. Upstream `deepSeekModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_DeepSeek_DeepSeekModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_DeepSeek_DeepSeekModelCapabilitiesLookup_Get_System_String_"></a>

### Get(string)


```csharp
public static ModelCapabilitiesResult? Get(string modelId)
```


Looks up endpoint-specific metadata for a catalog model under `chat`, and under `responses` when the
model is served there. Returns null for an unlisted id.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ModelCapabilitiesResult](/api/Vercel.AI.ProviderUtils/ModelCapabilitiesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekModelCapabilitiesLookup.cs#L27)
