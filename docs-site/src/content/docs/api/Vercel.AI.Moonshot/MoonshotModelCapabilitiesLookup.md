---
title: "MoonshotModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream moonshotaiModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "MoonshotModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Moonshot_MoonshotModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Moonshot](/api/Vercel.AI.Moonshot/)


```csharp
public static class MoonshotModelCapabilitiesLookup
```


Public model capability lookup. Upstream `moonshotaiModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_Moonshot_MoonshotModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Moonshot_MoonshotModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Moonshot/MoonshotModelCapabilitiesLookup.cs#L24)
