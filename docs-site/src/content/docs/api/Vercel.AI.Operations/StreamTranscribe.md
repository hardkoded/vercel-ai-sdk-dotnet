---
title: "StreamTranscribe"
description: "Deprecated alias of StreamTranscription. Maps to experimentalstreamTranscribe."
editUrl: false
prev: false
next: false
sidebar:
  label: "StreamTranscribe"
  hidden: true
---

<a id="Vercel_AI_Operations_StreamTranscribe"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
[Obsolete("Use StreamTranscription instead.")]
public static class StreamTranscribe
```


Deprecated alias of [StreamTranscription](/api/Vercel.AI.Operations/StreamTranscription/). Maps to `experimental_streamTranscribe`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L1663)

## Methods

<a id="Vercel_AI_Operations_StreamTranscribe_Start_"></a>
<a id="Vercel_AI_Operations_StreamTranscribe_Start_Vercel_AI_Operations_StreamTranscribeRequest_System_Threading_CancellationToken_"></a>

### Start(StreamTranscribeRequest, CancellationToken)


```csharp
public static StreamTranscribeResult Start(StreamTranscribeRequest request, CancellationToken cancellationToken = default)
```


Logs a deprecation warning, then starts a transcription stream the way [StreamTranscription](/api/Vercel.AI.Operations/StreamTranscription/) does.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `request` | [StreamTranscribeRequest](/api/Vercel.AI.Operations/StreamTranscribeRequest/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [StreamTranscribeResult](/api/Vercel.AI.Operations/StreamTranscribeResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/Transcribe.cs#L1667)
