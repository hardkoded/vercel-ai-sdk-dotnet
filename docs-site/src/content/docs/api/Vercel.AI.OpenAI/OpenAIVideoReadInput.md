---
title: "OpenAIVideoReadInput"
description: "The input of a video_read call. Maps to OpenAIVideoReadInput: a metadata or a read call."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIVideoReadInput"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIVideoReadInput
```


The input of a `video_read` call. Maps to `OpenAIVideoReadInput`: a `metadata` or a `read` call.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L53)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_Compression_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_Compression"></a>

### Compression


```csharp
public double? Compression { get; set; }
```


Compression of a `read` call.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L83)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_EndSeconds_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_EndSeconds"></a>

### EndSeconds


```csharp
public double? EndSeconds { get; set; }
```


End of the requested segment, in seconds. Only for `read`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L74)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_Execution_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_Execution"></a>

### Execution


```csharp
public string Execution { get; set; }
```


`server` or `client`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L59)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_FileId_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_FileId"></a>

### FileId


```csharp
public string? FileId { get; set; }
```


The Files API id of a server video.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L65)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_Frames_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_Frames"></a>

### Frames


```csharp
public OpenAIVideoFrameOptions? Frames { get; set; }
```


Frame options of a `read` call.

**Value:** [OpenAIVideoFrameOptions](/api/Vercel.AI.OpenAI/OpenAIVideoFrameOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L80)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_Modalities_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_Modalities"></a>

### Modalities


```csharp
public IReadOnlyList<string>? Modalities { get; set; }
```


The requested modalities: `frames` and `audio`. Only for `read`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L77)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_StartSeconds_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_StartSeconds"></a>

### StartSeconds


```csharp
public double? StartSeconds { get; set; }
```


Start of the requested segment, in seconds. Only for `read`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L71)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_Status_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_Status"></a>

### Status


```csharp
public string? Status { get; set; }
```


Status of a `read` call. Always `completed`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L62)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_Type_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_Type"></a>

### Type


```csharp
public string Type { get; set; }
```


`metadata` or `read`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L56)

<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_VideoId_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoReadInput_VideoId"></a>

### VideoId


```csharp
public string? VideoId { get; set; }
```


The id of a client video.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L68)
