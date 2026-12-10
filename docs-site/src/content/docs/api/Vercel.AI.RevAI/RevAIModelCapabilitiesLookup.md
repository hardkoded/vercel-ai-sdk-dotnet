---
title: "RevAIModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream revaiModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "RevAIModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_RevAI_RevAIModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.RevAI](/api/Vercel.AI.RevAI/)


```csharp
public static class RevAIModelCapabilitiesLookup
```


Public model capability lookup. Upstream `revaiModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAIModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_RevAI_RevAIModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_RevAI_RevAIModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAIModelCapabilitiesLookup.cs#L14)
