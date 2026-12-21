---
title: "ByteDanceModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream byteDanceModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "ByteDanceModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_ByteDance_ByteDanceModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.ByteDance](/api/Vercel.AI.ByteDance/)


```csharp
public static class ByteDanceModelCapabilitiesLookup
```


Public model capability lookup. Upstream `byteDanceModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_ByteDance_ByteDanceModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceModelCapabilitiesLookup.cs#L19)
