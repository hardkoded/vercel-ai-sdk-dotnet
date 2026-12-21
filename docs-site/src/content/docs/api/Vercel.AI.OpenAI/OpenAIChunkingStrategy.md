---
title: "OpenAIChunkingStrategy"
description: "Controls how the audio is split into chunks before transcription. Leave the properties unset to send auto; set any of them to send a servervad object. Maps t..."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIChunkingStrategy"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIChunkingStrategy"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIChunkingStrategy
```


Controls how the audio is split into chunks before transcription. Leave the properties unset to send `auto`;
set any of them to send a `server_vad` object. Maps to `chunkingStrategy`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L40)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIChunkingStrategy_Auto_"></a>
<a id="Vercel_AI_OpenAI_OpenAIChunkingStrategy_Auto"></a>

### Auto


```csharp
public static OpenAIChunkingStrategy Auto { get; }
```


Automatic chunking: sends `auto`.

**Value:** [OpenAIChunkingStrategy](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L43)

<a id="Vercel_AI_OpenAI_OpenAIChunkingStrategy_PrefixPaddingMs_"></a>
<a id="Vercel_AI_OpenAI_OpenAIChunkingStrategy_PrefixPaddingMs"></a>

### PrefixPaddingMs


```csharp
public int? PrefixPaddingMs { get; set; }
```


Milliseconds of audio to keep before detected speech.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L55)

<a id="Vercel_AI_OpenAI_OpenAIChunkingStrategy_ServerVad_"></a>
<a id="Vercel_AI_OpenAI_OpenAIChunkingStrategy_ServerVad"></a>

### ServerVad


```csharp
public static OpenAIChunkingStrategy ServerVad { get; }
```


Server-side voice activity detection chunking with the default settings.

**Value:** [OpenAIChunkingStrategy](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L46)

<a id="Vercel_AI_OpenAI_OpenAIChunkingStrategy_SilenceDurationMs_"></a>
<a id="Vercel_AI_OpenAI_OpenAIChunkingStrategy_SilenceDurationMs"></a>

### SilenceDurationMs


```csharp
public int? SilenceDurationMs { get; set; }
```


Milliseconds of silence that end a chunk.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L58)

<a id="Vercel_AI_OpenAI_OpenAIChunkingStrategy_Threshold_"></a>
<a id="Vercel_AI_OpenAI_OpenAIChunkingStrategy_Threshold"></a>

### Threshold


```csharp
public double? Threshold { get; set; }
```


The activation threshold of voice activity detection, between 0 and 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L52)

<a id="Vercel_AI_OpenAI_OpenAIChunkingStrategy_UseServerVad_"></a>
<a id="Vercel_AI_OpenAI_OpenAIChunkingStrategy_UseServerVad"></a>

### UseServerVad


```csharp
public bool UseServerVad { get; set; }
```


Sends `{ "type": "server_vad" }` even when no other option is set.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Transcription/OpenAITranscriptionModelOptions.cs#L49)
