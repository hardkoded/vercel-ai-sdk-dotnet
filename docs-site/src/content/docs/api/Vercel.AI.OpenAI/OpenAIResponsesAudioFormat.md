---
title: "OpenAIResponsesAudioFormat"
description: "Audio format metadata of an audio/ input in the Responses API. Maps to OpenAIResponsesAudioFormat. Optional for the container formats (audio/wav, audio/mpeg,..."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIResponsesAudioFormat"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIResponsesAudioFormat"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIResponsesAudioFormat
```


Audio format metadata of an `audio/*` input in the Responses API. Maps to `OpenAIResponsesAudioFormat`.
Optional for the container formats (`audio/wav`, `audio/mpeg`, `audio/mp4`, `audio/webm`,
`audio/ogg`). Required for raw mono signed 16-bit little-endian PCM (`audio/pcm`) with an integer
[SampleRate](#Vercel_AI_OpenAI_OpenAIResponsesAudioFormat_SampleRate) from 8,000 to 48,000 Hz.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesFilePartOptions.cs#L17)

## Constructors

<a id="Vercel_AI_OpenAI_OpenAIResponsesAudioFormat__ctor_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesAudioFormat__ctor_System_String_System_Nullable_System_Int32__"></a>

### OpenAIResponsesAudioFormat(string, int?)


```csharp
public OpenAIResponsesAudioFormat(string type, int? sampleRate = null)
```


Creates the format. Pass `sampleRate` for `audio/pcm`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `type` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `sampleRate` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesFilePartOptions.cs#L26)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIResponsesAudioFormat_SampleRate_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesAudioFormat_SampleRate"></a>

### SampleRate


```csharp
public int? SampleRate { get; }
```


The sample rate in Hz. Required, and only allowed, when [Type](#Vercel_AI_OpenAI_OpenAIResponsesAudioFormat_Type) is `audio/pcm`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesFilePartOptions.cs#L23)

<a id="Vercel_AI_OpenAI_OpenAIResponsesAudioFormat_Type_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesAudioFormat_Type"></a>

### Type


```csharp
public string Type { get; }
```


One of `audio/wav`, `audio/mpeg`, `audio/mp4`, `audio/webm`, `audio/ogg` or `audio/pcm`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesFilePartOptions.cs#L20)
