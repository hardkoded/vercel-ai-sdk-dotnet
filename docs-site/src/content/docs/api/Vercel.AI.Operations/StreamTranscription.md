---
title: "StreamTranscription"
description: "Streams a transcript. Maps to streamTranscription."
editUrl: false
prev: false
next: false
sidebar:
  label: "StreamTranscription"
  hidden: true
---

<a id="Vercel_AI_Operations_StreamTranscription"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public static class StreamTranscription
```


Streams a transcript. Maps to `streamTranscription`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L1570)

## Methods

<a id="Vercel_AI_Operations_StreamTranscription_Start_"></a>
<a id="Vercel_AI_Operations_StreamTranscription_Start_Vercel_AI_Operations_StreamTranscriptionRequest_System_Threading_CancellationToken_"></a>

### Start(StreamTranscriptionRequest, CancellationToken)


```csharp
public static StreamTranscriptionResult Start(StreamTranscriptionRequest request, CancellationToken cancellationToken = default)
```


Starts a transcription stream. `doStream` is invoked immediately.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `request` | [StreamTranscriptionRequest](/api/Vercel.AI.Operations/StreamTranscriptionRequest/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [StreamTranscriptionResult](/api/Vercel.AI.Operations/StreamTranscriptionResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L1573)
