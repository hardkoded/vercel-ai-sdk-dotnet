---
title: "GoogleImageOutputOptions"
description: "Image output format. Vertex AI only. Maps to the imageConfig.imageOutputOptions object."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleImageOutputOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleImageOutputOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleImageOutputOptions
```


Image output format. Vertex AI only. Maps to the `imageConfig.imageOutputOptions` object.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L317)

## Properties

<a id="Vercel_AI_Google_GoogleImageOutputOptions_CompressionQuality_"></a>
<a id="Vercel_AI_Google_GoogleImageOutputOptions_CompressionQuality"></a>

### CompressionQuality


```csharp
public double? CompressionQuality { get; set; }
```


The compression quality.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L323)

<a id="Vercel_AI_Google_GoogleImageOutputOptions_MimeType_"></a>
<a id="Vercel_AI_Google_GoogleImageOutputOptions_MimeType"></a>

### MimeType


```csharp
public GoogleImageOutputMimeType? MimeType { get; set; }
```


The image format.

**Value:** `GoogleImageOutputMimeType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L320)
