---
title: "GladiaSubtitlesConfig"
description: "Maps to the subtitlesConfig option."
editUrl: false
prev: false
next: false
sidebar:
  label: "GladiaSubtitlesConfig"
  hidden: true
---

<a id="Vercel_AI_Gladia_GladiaSubtitlesConfig"></a>

Namespace: [Vercel.AI.Gladia](/api/Vercel.AI.Gladia/)


```csharp
public sealed class GladiaSubtitlesConfig
```


Maps to the `subtitlesConfig` option.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L350)

## Properties

<a id="Vercel_AI_Gladia_GladiaSubtitlesConfig_Formats_"></a>
<a id="Vercel_AI_Gladia_GladiaSubtitlesConfig_Formats"></a>

### Formats


```csharp
public IReadOnlyList<GladiaSubtitleFormat>? Formats { get; set; }
```


The subtitle formats to generate.

**Value:** [IReadOnlyList&lt;GladiaSubtitleFormat&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L353)

<a id="Vercel_AI_Gladia_GladiaSubtitlesConfig_MaximumCharactersPerRow_"></a>
<a id="Vercel_AI_Gladia_GladiaSubtitlesConfig_MaximumCharactersPerRow"></a>

### MaximumCharactersPerRow


```csharp
public double? MaximumCharactersPerRow { get; set; }
```


Maximum characters per row.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L362)

<a id="Vercel_AI_Gladia_GladiaSubtitlesConfig_MaximumDuration_"></a>
<a id="Vercel_AI_Gladia_GladiaSubtitlesConfig_MaximumDuration"></a>

### MaximumDuration


```csharp
public double? MaximumDuration { get; set; }
```


Maximum duration of a caption, in seconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L359)

<a id="Vercel_AI_Gladia_GladiaSubtitlesConfig_MaximumRowsPerCaption_"></a>
<a id="Vercel_AI_Gladia_GladiaSubtitlesConfig_MaximumRowsPerCaption"></a>

### MaximumRowsPerCaption


```csharp
public double? MaximumRowsPerCaption { get; set; }
```


Maximum rows per caption.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L365)

<a id="Vercel_AI_Gladia_GladiaSubtitlesConfig_MinimumDuration_"></a>
<a id="Vercel_AI_Gladia_GladiaSubtitlesConfig_MinimumDuration"></a>

### MinimumDuration


```csharp
public double? MinimumDuration { get; set; }
```


Minimum duration of a caption, in seconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L356)

<a id="Vercel_AI_Gladia_GladiaSubtitlesConfig_Style_"></a>
<a id="Vercel_AI_Gladia_GladiaSubtitlesConfig_Style"></a>

### Style


```csharp
public GladiaSubtitleStyle? Style { get; set; }
```


The subtitle style.

**Value:** `GladiaSubtitleStyle?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L368)
