---
title: "OpenAIVideoFrame"
description: "A frame of a read result. Maps to the inline frames element of videoReadOutputSchema; typed here because C# has no inline shapes."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIVideoFrame"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIVideoFrame"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIVideoFrame
```


A frame of a `read` result. Maps to the inline `frames` element of `videoReadOutputSchema`; typed here because C# has no inline shapes.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L106)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIVideoFrame_ImageUrl_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoFrame_ImageUrl"></a>

### ImageUrl


```csharp
public string? ImageUrl { get; set; }
```


URL of the frame image.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L112)

<a id="Vercel_AI_OpenAI_OpenAIVideoFrame_TimestampSeconds_"></a>
<a id="Vercel_AI_OpenAI_OpenAIVideoFrame_TimestampSeconds"></a>

### TimestampSeconds


```csharp
public double TimestampSeconds { get; set; }
```


Timestamp of the frame in seconds.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIVideoRead.cs#L109)
