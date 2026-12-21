---
title: "OpenAIVideoMetadata"
description: "The metadata of a video."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIVideoMetadata"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIVideoMetadata"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIVideoMetadata
```


The metadata of a video.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L87)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIVideoMetadata_DurationSeconds_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoMetadata_DurationSeconds"></a>

### DurationSeconds


```csharp
public double DurationSeconds { get; set; }
```


Duration in seconds.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L90)

<a id="Vercel_AI_OpenAI_OpenAIVideoMetadata_HasAudio_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoMetadata_HasAudio"></a>

### HasAudio


```csharp
public bool HasAudio { get; set; }
```


Whether the video has an audio track.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L102)

<a id="Vercel_AI_OpenAI_OpenAIVideoMetadata_Height_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoMetadata_Height"></a>

### Height


```csharp
public double Height { get; set; }
```


Height in pixels.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L96)

<a id="Vercel_AI_OpenAI_OpenAIVideoMetadata_SourceFps_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoMetadata_SourceFps"></a>

### SourceFps


```csharp
public double? SourceFps { get; set; }
```


Source frames per second. Required in a client `metadata` result, as upstream requires it. A hosted result can omit it.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L99)

<a id="Vercel_AI_OpenAI_OpenAIVideoMetadata_Width_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoMetadata_Width"></a>

### Width


```csharp
public double Width { get; set; }
```


Width in pixels.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L93)
