---
title: "GoogleAudioMetadata"
description: "Clip selection for audio file parts. Maps to audioMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleAudioMetadata"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleAudioMetadata"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleAudioMetadata
```


Clip selection for audio file parts. Maps to `audioMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L125)

## Properties

<a id="Vercel_AI_Google_GoogleAudioMetadata_EndOffset_"></a>
<a id="Vercel_AI_Google_GoogleAudioMetadata_EndOffset"></a>

### EndOffset


```csharp
[JsonPropertyName("endOffset")]
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public string? EndOffset { get; set; }
```


End offset as a duration in seconds.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L133)

<a id="Vercel_AI_Google_GoogleAudioMetadata_StartOffset_"></a>
<a id="Vercel_AI_Google_GoogleAudioMetadata_StartOffset"></a>

### StartOffset


```csharp
[JsonPropertyName("startOffset")]
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public string? StartOffset { get; set; }
```


Start offset as a duration in seconds.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L128)
