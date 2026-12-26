---
title: "GoogleInteractionsVideoResponseFormat"
description: "A video output format. Maps to the { type: 'video' } entry of responseFormat."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsVideoResponseFormat"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsVideoResponseFormat"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsVideoResponseFormat : GoogleInteractionsResponseFormat
```


A video output format. Maps to the `{ type: 'video' }` entry of `responseFormat`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [GoogleInteractionsResponseFormat](/api/Vercel.AI.Google/GoogleInteractionsResponseFormat/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L200)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsVideoResponseFormat_AspectRatio_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsVideoResponseFormat_AspectRatio"></a>

### AspectRatio


```csharp
public GoogleInteractionsVideoAspectRatio? AspectRatio { get; set; }
```


The aspect ratio.

**Value:** `GoogleInteractionsVideoAspectRatio?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L203)

<a id="Vercel_AI_Google_GoogleInteractionsVideoResponseFormat_Delivery_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsVideoResponseFormat_Delivery"></a>

### Delivery


```csharp
public GoogleInteractionsVideoDelivery? Delivery { get; set; }
```


How the video is delivered.

**Value:** `GoogleInteractionsVideoDelivery?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L212)

<a id="Vercel_AI_Google_GoogleInteractionsVideoResponseFormat_Duration_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsVideoResponseFormat_Duration"></a>

### Duration


```csharp
public string? Duration { get; set; }
```


The duration of the video.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L209)

<a id="Vercel_AI_Google_GoogleInteractionsVideoResponseFormat_GcsUri_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsVideoResponseFormat_GcsUri"></a>

### GcsUri


```csharp
public string? GcsUri { get; set; }
```


The Cloud Storage URI the video is written to.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L215)

<a id="Vercel_AI_Google_GoogleInteractionsVideoResponseFormat_Resolution_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsVideoResponseFormat_Resolution"></a>

### Resolution


```csharp
public GoogleInteractionsVideoResolution? Resolution { get; set; }
```


The resolution.

**Value:** `GoogleInteractionsVideoResolution?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L206)
