---
title: "TopazVideoSourceOptions"
description: "Metadata about the input video. Starlight models require width, height, duration and frameRate (Topaz prices them from these values), and for other models th..."
editUrl: false
prev: false
next: false
sidebar:
  label: "TopazVideoSourceOptions"
  hidden: true
---

<a id="Vercel_AI_Topaz_TopazVideoSourceOptions"></a>

Namespace: [Vercel.AI.Topaz](/api/Vercel.AI.Topaz/)


```csharp
public sealed class TopazVideoSourceOptions
```


Metadata about the input video. Starlight models require `width`, `height`, `duration` and
`frameRate` (Topaz prices them from these values), and for other models they let Topaz estimate the cost
before it has the video. Setting any of them requires all four.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L15)

## Properties

<a id="Vercel_AI_Topaz_TopazVideoSourceOptions_Container_"></a>
<a id="Vercel_AI_Topaz_TopazVideoSourceOptions_Container"></a>

### Container


```csharp
public string? Container { get; set; }
```


Container of the input video. Detected from the input file's media type or URL extension when omitted.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L38)

<a id="Vercel_AI_Topaz_TopazVideoSourceOptions_Duration_"></a>
<a id="Vercel_AI_Topaz_TopazVideoSourceOptions_Duration"></a>

### Duration


```csharp
public double? Duration { get; set; }
```


Duration of the input video in seconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L24)

<a id="Vercel_AI_Topaz_TopazVideoSourceOptions_FrameCount_"></a>
<a id="Vercel_AI_Topaz_TopazVideoSourceOptions_FrameCount"></a>

### FrameCount


```csharp
public int? FrameCount { get; set; }
```


Total number of frames in the input video. Derived from `duration * frameRate` when omitted, which is
only correct for constant-frame-rate input, so set it explicitly for variable-frame-rate sources.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L33)

<a id="Vercel_AI_Topaz_TopazVideoSourceOptions_FrameRate_"></a>
<a id="Vercel_AI_Topaz_TopazVideoSourceOptions_FrameRate"></a>

### FrameRate


```csharp
public double? FrameRate { get; set; }
```


Frame rate of the input video.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L27)

<a id="Vercel_AI_Topaz_TopazVideoSourceOptions_Height_"></a>
<a id="Vercel_AI_Topaz_TopazVideoSourceOptions_Height"></a>

### Height


```csharp
public int? Height { get; set; }
```


Height of the input video in pixels.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L21)

<a id="Vercel_AI_Topaz_TopazVideoSourceOptions_Width_"></a>
<a id="Vercel_AI_Topaz_TopazVideoSourceOptions_Width"></a>

### Width


```csharp
public int? Width { get; set; }
```


Width of the input video in pixels.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazVideoModelOptions.cs#L18)
