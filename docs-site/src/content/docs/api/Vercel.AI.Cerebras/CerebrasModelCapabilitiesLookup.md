---
title: "CerebrasModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream cerebrasModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "CerebrasModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Cerebras_CerebrasModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Cerebras](/api/Vercel.AI.Cerebras/)


```csharp
public static class CerebrasModelCapabilitiesLookup
```


Public model capability lookup. Upstream `cerebrasModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_Cerebras_CerebrasModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Cerebras_CerebrasModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasModelCapabilitiesLookup.cs#L24)
