---
title: "MiniMaxModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream minimaxModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "MiniMaxModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_MiniMax_MiniMaxModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.MiniMax](/api/Vercel.AI.MiniMax/)


```csharp
public static class MiniMaxModelCapabilitiesLookup
```


Public model capability lookup. Upstream `minimaxModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_MiniMax_MiniMaxModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_MiniMax_MiniMaxModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/MiniMax/MiniMaxModelCapabilitiesLookup.cs#L26)
