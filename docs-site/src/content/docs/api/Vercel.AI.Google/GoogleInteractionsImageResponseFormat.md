---
title: "GoogleInteractionsImageResponseFormat"
description: "An image output format. Maps to the { type: 'image' } entry of responseFormat."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsImageResponseFormat"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsImageResponseFormat"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsImageResponseFormat : GoogleInteractionsResponseFormat
```


An image output format. Maps to the `{ type: 'image' }` entry of `responseFormat`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [GoogleInteractionsResponseFormat](/api/Vercel.AI.Google/GoogleInteractionsResponseFormat/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L148)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsImageResponseFormat_AspectRatio_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsImageResponseFormat_AspectRatio"></a>

### AspectRatio


```csharp
public GoogleImageAspectRatio? AspectRatio { get; set; }
```


The aspect ratio.

**Value:** `GoogleImageAspectRatio?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L154)

<a id="Vercel_AI_Google_GoogleInteractionsImageResponseFormat_Background_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsImageResponseFormat_Background"></a>

### Background


```csharp
public GoogleImageBackground? Background { get; set; }
```


Alpha handling for generated images.

**Value:** `GoogleImageBackground?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L160)

<a id="Vercel_AI_Google_GoogleInteractionsImageResponseFormat_ImageSize_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsImageResponseFormat_ImageSize"></a>

### ImageSize


```csharp
public GoogleImageSize? ImageSize { get; set; }
```


The image size.

**Value:** `GoogleImageSize?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L157)

<a id="Vercel_AI_Google_GoogleInteractionsImageResponseFormat_MimeType_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsImageResponseFormat_MimeType"></a>

### MimeType


```csharp
public string? MimeType { get; set; }
```


The media type of the image.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L151)
