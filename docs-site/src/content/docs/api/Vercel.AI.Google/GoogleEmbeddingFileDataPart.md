---
title: "GoogleEmbeddingFileDataPart"
description: "A part that references a file. Maps to the { fileData } member of the content part union."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleEmbeddingFileDataPart"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleEmbeddingFileDataPart"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleEmbeddingFileDataPart : GoogleEmbeddingContentPart
```


A part that references a file. Maps to the `{ fileData }` member of the content part union.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [GoogleEmbeddingContentPart](/api/Vercel.AI.Google/GoogleEmbeddingContentPart/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L74)

## Properties

<a id="Vercel_AI_Google_GoogleEmbeddingFileDataPart_FileUri_"></a>
<a id="Vercel_AI_Google_GoogleEmbeddingFileDataPart_FileUri"></a>

### FileUri


```csharp
public string FileUri { get; set; }
```


The URI of the file.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L77)

<a id="Vercel_AI_Google_GoogleEmbeddingFileDataPart_MimeType_"></a>
<a id="Vercel_AI_Google_GoogleEmbeddingFileDataPart_MimeType"></a>

### MimeType


```csharp
public string MimeType { get; set; }
```


The media type of the file.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L80)
