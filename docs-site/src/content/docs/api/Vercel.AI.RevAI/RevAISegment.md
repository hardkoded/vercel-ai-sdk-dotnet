---
title: "RevAISegment"
description: "A segment of the audio to transcribe."
editUrl: false
prev: false
next: false
sidebar:
  label: "RevAISegment"
  hidden: true
---

<a id="Vercel_AI_RevAI_RevAISegment"></a>

Namespace: [Vercel.AI.RevAI](/api/Vercel.AI.RevAI/)


```csharp
public sealed class RevAISegment
```


A segment of the audio to transcribe.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L87)

## Properties

<a id="Vercel_AI_RevAI_RevAISegment_End_"></a>
<a id="Vercel_AI_RevAI_RevAISegment_End"></a>

### End


```csharp
public double? End { get; set; }
```


End in seconds. Required.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L93)

<a id="Vercel_AI_RevAI_RevAISegment_Start_"></a>
<a id="Vercel_AI_RevAI_RevAISegment_Start"></a>

### Start


```csharp
public double? Start { get; set; }
```


Start in seconds. Required.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L90)
