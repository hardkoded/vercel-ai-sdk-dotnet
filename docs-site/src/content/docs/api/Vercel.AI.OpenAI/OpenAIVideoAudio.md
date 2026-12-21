---
title: "OpenAIVideoAudio"
description: "The audio of a read result. Maps to the inline audio object of videoReadOutputSchema; typed here because C# has no inline shapes."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIVideoAudio"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIVideoAudio"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIVideoAudio
```


The audio of a `read` result. Maps to the inline `audio` object of `videoReadOutputSchema`; typed here because C# has no inline shapes.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L116)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIVideoAudio_AudioUrl_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoAudio_AudioUrl"></a>

### AudioUrl


```csharp
public string? AudioUrl { get; set; }
```


URL of the audio.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L122)

<a id="Vercel_AI_OpenAI_OpenAIVideoAudio_StartSeconds_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoAudio_StartSeconds"></a>

### StartSeconds


```csharp
public double StartSeconds { get; set; }
```


Start of the audio in seconds.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L119)
