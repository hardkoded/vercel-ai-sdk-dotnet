---
title: "GoogleInteractionsProcessing"
description: "How Gemini processes a file of an interaction. Maps to processing of GoogleInteractionsFileOptions. Setting any of the details below implies Static."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsProcessing"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsProcessing"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsProcessing
```


How Gemini processes a file of an interaction. Maps to `processing` of `GoogleInteractionsFileOptions`.
Setting any of the details below implies [Static](/api/Vercel.AI.Google/GoogleInteractionsProcessingMode/#Vercel_AI_Google_GoogleInteractionsProcessingMode_Static).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L114)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsProcessing_ContentLayers_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsProcessing_ContentLayers"></a>

### ContentLayers


```csharp
public IReadOnlyList<GoogleInteractionsVideoLayer>? ContentLayers { get; set; }
```


The content layers of a video.

**Value:** [IReadOnlyList&lt;GoogleInteractionsVideoLayer&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L135)

<a id="Vercel_AI_Google_GoogleInteractionsProcessing_EndOffset_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsProcessing_EndOffset"></a>

### EndOffset


```csharp
public double? EndOffset { get; set; }
```


The end of a video clip, in seconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L129)

<a id="Vercel_AI_Google_GoogleInteractionsProcessing_Fps_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsProcessing_Fps"></a>

### Fps


```csharp
public double? Fps { get; set; }
```


The frame rate of a video, greater than 0 and at most 24.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L132)

<a id="Vercel_AI_Google_GoogleInteractionsProcessing_Mode_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsProcessing_Mode"></a>

### Mode


```csharp
public GoogleInteractionsProcessingMode Mode { get; set; }
```


The processing mode.

**Value:** [GoogleInteractionsProcessingMode](/api/Vercel.AI.Google/GoogleInteractionsProcessingMode/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L117)

<a id="Vercel_AI_Google_GoogleInteractionsProcessing_PageOptions_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsProcessing_PageOptions"></a>

### PageOptions


```csharp
public GoogleInteractionsPageOptions? PageOptions { get; set; }
```


Page selection of a document.

**Value:** [GoogleInteractionsPageOptions](/api/Vercel.AI.Google/GoogleInteractionsPageOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L120)

<a id="Vercel_AI_Google_GoogleInteractionsProcessing_SpreadsheetOptions_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsProcessing_SpreadsheetOptions"></a>

### SpreadsheetOptions


```csharp
public GoogleInteractionsSpreadsheetOptions? SpreadsheetOptions { get; set; }
```


Sheet selection of a spreadsheet.

**Value:** [GoogleInteractionsSpreadsheetOptions](/api/Vercel.AI.Google/GoogleInteractionsSpreadsheetOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L123)

<a id="Vercel_AI_Google_GoogleInteractionsProcessing_StartOffset_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsProcessing_StartOffset"></a>

### StartOffset


```csharp
public double? StartOffset { get; set; }
```


The start of a video clip, in seconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L126)
