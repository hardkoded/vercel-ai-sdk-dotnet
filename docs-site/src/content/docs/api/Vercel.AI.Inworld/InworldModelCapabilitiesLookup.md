---
title: "InworldModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream inworldModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "InworldModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Inworld_InworldModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Inworld](/api/Vercel.AI.Inworld/)


```csharp
public static class InworldModelCapabilitiesLookup
```


Public model capability lookup. Upstream `inworldModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_Inworld_InworldModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Inworld_InworldModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldModelCapabilitiesLookup.cs#L14)
