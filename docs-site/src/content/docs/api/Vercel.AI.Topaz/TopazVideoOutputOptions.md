---
title: "TopazVideoOutputOptions"
description: "Output settings for the enhanced video."
editUrl: false
prev: false
next: false
sidebar:
  label: "TopazVideoOutputOptions"
  hidden: true
---

<a id="Vercel_AI_Topaz_TopazVideoOutputOptions"></a>

Namespace: [Vercel.AI.Topaz](/api/Vercel.AI.Topaz/)


```csharp
public sealed class TopazVideoOutputOptions
```


Output settings for the enhanced video.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L42)

## Properties

<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_AudioBitrate_"></a>
<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_AudioBitrate"></a>

### AudioBitrate


```csharp
public string? AudioBitrate { get; set; }
```


Audio bitrate, e.g. `192k`. Topaz uses the codec default when omitted.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L60)

<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_AudioCodec_"></a>
<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_AudioCodec"></a>

### AudioCodec


```csharp
public string? AudioCodec { get; set; }
```


Audio codec of the output video. Defaults to `AAC`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L57)

<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_AudioTransfer_"></a>
<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_AudioTransfer"></a>

### AudioTransfer


```csharp
public string? AudioTransfer { get; set; }
```


How to handle the input audio track. Defaults to `Copy`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L63)

<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_Container_"></a>
<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_Container"></a>

### Container


```csharp
public string? Container { get; set; }
```


Container of the output video. Defaults to the input container when Topaz can produce it, otherwise `mp4`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L89)

<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_CropToFit_"></a>
<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_CropToFit"></a>

### CropToFit


```csharp
public bool? CropToFit { get; set; }
```


Center-crop to fit the output dimensions.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L84)

<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_DynamicCompressionLevel_"></a>
<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_DynamicCompressionLevel"></a>

### DynamicCompressionLevel


```csharp
public string? DynamicCompressionLevel { get; set; }
```


Automatic constant-quality compression level. Topaz defaults to `High` unless `videoBitrate` is set.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L81)

<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_FrameRate_"></a>
<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_FrameRate"></a>

### FrameRate


```csharp
public double? FrameRate { get; set; }
```


Frame rate of the output video. Takes precedence over the `fps` call option. Topaz only changes the frame
rate when a frame-interpolation filter is present.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L54)

<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_Height_"></a>
<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_Height"></a>

### Height


```csharp
public int? Height { get; set; }
```


Height of the output video in pixels. Takes precedence over the `resolution` call option.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L48)

<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_VideoBitrate_"></a>
<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_VideoBitrate"></a>

### VideoBitrate


```csharp
public string? VideoBitrate { get; set; }
```


Constant bitrate, e.g. `20m`. Required for `VP9`. Mutually exclusive with `dynamicCompressionLevel`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L78)

<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_VideoEncoder_"></a>
<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_VideoEncoder"></a>

### VideoEncoder


```csharp
public string? VideoEncoder { get; set; }
```


Video encoder. Topaz defaults to `H265`. `ProRes` forces a `mov` container, `AV1` and
`VP9` force `mp4`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L69)

<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_VideoProfile_"></a>
<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_VideoProfile"></a>

### VideoProfile


```csharp
public string? VideoProfile { get; set; }
```


Encoder profile, e.g. `Main10` for H265 or `422 HQ` for ProRes. Topaz uses the encoder's default
profile when omitted.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L75)

<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_Width_"></a>
<a id="Vercel_AI_Topaz_TopazVideoOutputOptions_Width"></a>

### Width


```csharp
public int? Width { get; set; }
```


Width of the output video in pixels. Takes precedence over the `resolution` call option.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L45)
