---
title: "ElevenLabsSpeechStreamingOptions"
description: "Options for streaming speech over the WebSocket. Maps to streaming of ElevenLabsSpeechModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "ElevenLabsSpeechStreamingOptions"
  hidden: true
---

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechStreamingOptions"></a>

Namespace: [Vercel.AI.ElevenLabs](/api/Vercel.AI.ElevenLabs/)


```csharp
public sealed class ElevenLabsSpeechStreamingOptions
```


Options for streaming speech over the WebSocket. Maps to `streaming` of `ElevenLabsSpeechModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L53)

## Properties

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechStreamingOptions_AutoMode_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechStreamingOptions_AutoMode"></a>

### AutoMode


```csharp
public bool? AutoMode { get; set; }
```


Whether the server decides when to generate audio.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L56)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechStreamingOptions_ChunkLengthSchedule_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechStreamingOptions_ChunkLengthSchedule"></a>

### ChunkLengthSchedule


```csharp
public IReadOnlyList<double>? ChunkLengthSchedule { get; set; }
```


The number of characters to buffer before each audio chunk. Each value is between 50 and 500.

**Value:** [IReadOnlyList&lt;double&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L59)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechStreamingOptions_EnableSsmlParsing_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechStreamingOptions_EnableSsmlParsing"></a>

### EnableSsmlParsing


```csharp
public bool? EnableSsmlParsing { get; set; }
```


Whether SSML is parsed.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L62)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechStreamingOptions_InactivityTimeout_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechStreamingOptions_InactivityTimeout"></a>

### InactivityTimeout


```csharp
public int? InactivityTimeout { get; set; }
```


Seconds of inactivity (1 to 180) before the socket closes.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L65)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechStreamingOptions_OutputFormat_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechStreamingOptions_OutputFormat"></a>

### OutputFormat


```csharp
public string? OutputFormat { get; set; }
```


A native `output_format` such as `mp3_44100_192`, overriding the output format of the request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L68)

<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechStreamingOptions_SyncAlignment_"></a>
<a id="Vercel_AI_ElevenLabs_ElevenLabsSpeechStreamingOptions_SyncAlignment"></a>

### SyncAlignment


```csharp
public bool? SyncAlignment { get; set; }
```


Whether to sync the alignment with the audio.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ElevenLabs/ElevenLabsSpeechModelOptions.cs#L71)
