---
title: "BasetenModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream basetenModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "BasetenModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Baseten_BasetenModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Baseten](/api/Vercel.AI.Baseten/)


```csharp
public static class BasetenModelCapabilitiesLookup
```


Public model capability lookup. Upstream `basetenModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Baseten/BasetenModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_Baseten_BasetenModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Baseten_BasetenModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Baseten/BasetenModelCapabilitiesLookup.cs#L25)
