---
title: "BlackForestLabsVideoKeyframe"
description: "A keyframe of an image-to-video call. Maps to an item of keyframes: an image, or a [seconds, image] pair when Seconds is set. A call uses either only plain o..."
editUrl: false
prev: false
next: false
sidebar:
  label: "BlackForestLabsVideoKeyframe"
  hidden: true
---

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoKeyframe"></a>

Namespace: [Vercel.AI.BlackForestLabs](/api/Vercel.AI.BlackForestLabs/)


```csharp
public sealed class BlackForestLabsVideoKeyframe
```


A keyframe of an image-to-video call. Maps to an item of `keyframes`: an image, or a `[seconds, image]` pair
when [Seconds](#Vercel_AI_BlackForestLabs_BlackForestLabsVideoKeyframe_Seconds) is set. A call uses either only plain or only timed keyframes.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsVideoModelOptions.cs#L86)

## Properties

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoKeyframe_Image_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoKeyframe_Image"></a>

### Image


```csharp
public string Image { get; set; }
```


The image: a URL or base64 data.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsVideoModelOptions.cs#L89)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoKeyframe_Seconds_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoKeyframe_Seconds"></a>

### Seconds


```csharp
public double? Seconds { get; set; }
```


The second of the clip that the image is pinned to, from 0 to 20. Timed keyframes must be in chronological order.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsVideoModelOptions.cs#L92)
