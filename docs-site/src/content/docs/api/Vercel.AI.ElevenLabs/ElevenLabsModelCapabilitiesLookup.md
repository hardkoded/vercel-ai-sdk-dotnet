---
title: "ElevenLabsModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream elevenLabsModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public static class ElevenLabsModelCapabilitiesLookup
```


Public model capability lookup. Upstream `elevenLabsModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsModelCapabilitiesLookup.cs#L62)

## Methods

<a id="Vercel_AI_ElevenLabs_ElevenLabsModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsModelCapabilitiesLookup_Get_System_String_"></a>

### Get(string)


```csharp
public static ElevenLabsModelCapabilitiesResult? Get(string modelId)
```


Looks up endpoint-specific metadata for a catalog model. Returns null for an unlisted id.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ElevenLabsModelCapabilitiesResult](/api/Vercel.AI.ElevenLabs/ElevenLabsModelCapabilitiesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsModelCapabilitiesLookup.cs#L71)
