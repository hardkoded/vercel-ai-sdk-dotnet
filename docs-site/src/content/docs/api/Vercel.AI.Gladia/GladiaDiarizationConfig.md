---
title: "GladiaDiarizationConfig"
description: "Maps to the diarizationConfig option."
editUrl: false
prev: false
next: false
sidebar:
  label: "GladiaDiarizationConfig"
  hidden: true
---

<a id="Vercel_AI_Gladia_GladiaDiarizationConfig"></a>

Namespace: [Vercel.AI.Gladia](/api/Vercel.AI.Gladia/)


```csharp
public sealed class GladiaDiarizationConfig
```


Maps to the `diarizationConfig` option.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L372)

## Properties

<a id="Vercel_AI_Gladia_GladiaDiarizationConfig_Enhanced_"></a>
<a id="Vercel_AI_Gladia_GladiaDiarizationConfig_Enhanced"></a>

### Enhanced


```csharp
public bool? Enhanced { get; set; }
```


Whether to use enhanced diarization. Deprecated upstream: Gladia v2 ignores it, with an unsupported warning.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L384)

<a id="Vercel_AI_Gladia_GladiaDiarizationConfig_MaxSpeakers_"></a>
<a id="Vercel_AI_Gladia_GladiaDiarizationConfig_MaxSpeakers"></a>

### MaxSpeakers


```csharp
public double? MaxSpeakers { get; set; }
```


Maximum number of speakers in the audio.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L381)

<a id="Vercel_AI_Gladia_GladiaDiarizationConfig_MinSpeakers_"></a>
<a id="Vercel_AI_Gladia_GladiaDiarizationConfig_MinSpeakers"></a>

### MinSpeakers


```csharp
public double? MinSpeakers { get; set; }
```


Minimum number of speakers in the audio.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L378)

<a id="Vercel_AI_Gladia_GladiaDiarizationConfig_NumberOfSpeakers_"></a>
<a id="Vercel_AI_Gladia_GladiaDiarizationConfig_NumberOfSpeakers"></a>

### NumberOfSpeakers


```csharp
public double? NumberOfSpeakers { get; set; }
```


Exact number of speakers in the audio.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L375)
