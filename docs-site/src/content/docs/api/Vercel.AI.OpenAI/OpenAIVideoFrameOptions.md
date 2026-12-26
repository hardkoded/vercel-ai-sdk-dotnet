---
title: "OpenAIVideoFrameOptions"
description: "The frame options of a video_read call. Maps to frames."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIVideoFrameOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIVideoFrameOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIVideoFrameOptions
```


The frame options of a `video_read` call. Maps to `frames`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L40)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIVideoFrameOptions_Crop_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoFrameOptions_Crop"></a>

### Crop


```csharp
public OpenAIVideoFrameCrop? Crop { get; set; }
```


Optional crop.

**Value:** [OpenAIVideoFrameCrop](/api/Vercel.AI.OpenAI/OpenAIVideoFrameCrop/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L46)

<a id="Vercel_AI_OpenAI_OpenAIVideoFrameOptions_Fps_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoFrameOptions_Fps"></a>

### Fps


```csharp
public double Fps { get; set; }
```


Frames per second.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L43)

<a id="Vercel_AI_OpenAI_OpenAIVideoFrameOptions_Size_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoFrameOptions_Size"></a>

### Size


```csharp
public OpenAIVideoFrameSize? Size { get; set; }
```


Optional frame size.

**Value:** [OpenAIVideoFrameSize](/api/Vercel.AI.OpenAI/OpenAIVideoFrameSize/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L49)
