---
title: "OpenAIVideoReadOutputValue"
description: "The output of a video_read result: a text, the metadata of a video, or the frames and audio of a read. Set Text, Metadata, or Frames and Audio."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIVideoReadOutputValue"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutputValue"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
[JsonConverter(typeof(OpenAIVideoReadOutputValueConverter))]
public sealed class OpenAIVideoReadOutputValue
```


The `output` of a `video_read` result: a text, the metadata of a video, or the frames and audio of a read.
Set [Text](#Vercel_AI_OpenAI_OpenAIVideoReadOutputValue_Text), [Metadata](#Vercel_AI_OpenAI_OpenAIVideoReadOutputValue_Metadata), or [Frames](#Vercel_AI_OpenAI_OpenAIVideoReadOutputValue_Frames) and [Audio](#Vercel_AI_OpenAI_OpenAIVideoReadOutputValue_Audio).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L129)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutputValue_Audio_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutputValue_Audio"></a>

### Audio


```csharp
public OpenAIVideoAudio? Audio { get; set; }
```


The audio of a `read` result.

**Value:** [OpenAIVideoAudio](/api/Vercel.AI.OpenAI/OpenAIVideoAudio/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L142)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutputValue_Frames_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutputValue_Frames"></a>

### Frames


```csharp
public IReadOnlyList<OpenAIVideoFrame>? Frames { get; set; }
```


The frames of a `read` result.

**Value:** [IReadOnlyList&lt;OpenAIVideoFrame&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L139)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutputValue_Metadata_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutputValue_Metadata"></a>

### Metadata


```csharp
public OpenAIVideoMetadata? Metadata { get; set; }
```


The metadata output of a `metadata` result.

**Value:** [OpenAIVideoMetadata](/api/Vercel.AI.OpenAI/OpenAIVideoMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L136)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutputValue_Text_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadOutputValue_Text"></a>

### Text


```csharp
public string? Text { get; set; }
```


A text output.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L133)
