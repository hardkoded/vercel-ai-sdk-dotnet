---
title: "FishAudioModelCapabilitiesLookup"
description: "Public model capability lookup. Upstream fishAudioModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "FishAudioModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_FishAudio_FishAudioModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.FishAudio](/api/Vercel.AI.FishAudio/)


```csharp
public static class FishAudioModelCapabilitiesLookup
```


Public model capability lookup. Upstream `fishAudioModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioModelCapabilitiesLookup.cs#L11)

## Methods

<a id="Vercel_AI_FishAudio_FishAudioModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_FishAudio_FishAudioModelCapabilitiesLookup_Get_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/FishAudio/FishAudioModelCapabilitiesLookup.cs#L14)
