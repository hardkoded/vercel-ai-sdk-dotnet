---
title: "AudioUtils"
description: "PCM16 audio helpers. Maps to audio-utils.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "AudioUtils"
  hidden: true
---

<a id="Vercel_AI_AudioUtils"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public static class AudioUtils
```


PCM16 audio helpers. Maps to `audio-utils.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/AudioUtils.cs#L10)

## Methods

<a id="Vercel_AI_AudioUtils_DecodeRealtimeAudio_"></a>
<a id="Vercel_AI_AudioUtils_DecodeRealtimeAudio_System_String_"></a>

### DecodeRealtimeAudio(string)


```csharp
public static float[] DecodeRealtimeAudio(string base64Audio)
```


Converts a base64 encoded PCM16 string back to float samples in the range [-1, 1]. Maps to
`decodeRealtimeAudio`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `base64Audio` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [float\[\]](https://learn.microsoft.com/dotnet/api/system.single)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/AudioUtils.cs#L42)

<a id="Vercel_AI_AudioUtils_EncodeRealtimeAudio_"></a>
<a id="Vercel_AI_AudioUtils_EncodeRealtimeAudio_System_Single___"></a>

### EncodeRealtimeAudio(float[])


```csharp
public static string EncodeRealtimeAudio(float[] float32Array)
```


Converts float samples in the range [-1, 1] to a base64 encoded PCM16 string (16-bit signed, little-endian).
Maps to `encodeRealtimeAudio`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `float32Array` | [float\[\]](https://learn.microsoft.com/dotnet/api/system.single) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/AudioUtils.cs#L16)

<a id="Vercel_AI_AudioUtils_ResampleAudio_"></a>
<a id="Vercel_AI_AudioUtils_ResampleAudio_System_Single___System_Int32_System_Int32_"></a>

### ResampleAudio(float[], int, int)


```csharp
public static float[] ResampleAudio(float[] input, int inputRate, int outputRate)
```


Resamples audio by linear interpolation. Suitable for voice. Maps to `resampleAudio`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `input` | [float\[\]](https://learn.microsoft.com/dotnet/api/system.single) |  |
| `inputRate` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `outputRate` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |

**Returns:** [float\[\]](https://learn.microsoft.com/dotnet/api/system.single)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/AudioUtils.cs#L67)
