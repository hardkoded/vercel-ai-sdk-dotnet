---
title: "GoogleEmbeddingInlineDataPart"
description: "A part with inline data, such as an image. Maps to the { inlineData } member of the content part union."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleEmbeddingInlineDataPart"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleEmbeddingInlineDataPart"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleEmbeddingInlineDataPart : GoogleEmbeddingContentPart
```


A part with inline data, such as an image. Maps to the `{ inlineData }` member of the content part union.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [GoogleEmbeddingContentPart](/api/Vercel.AI.Google/GoogleEmbeddingContentPart/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L58)

## Properties

<a id="Vercel_AI_Google_GoogleEmbeddingInlineDataPart_Data_"></a>
<a id="Vercel_AI_Google_GoogleEmbeddingInlineDataPart_Data"></a>

### Data


```csharp
public string Data { get; set; }
```


The data, base64-encoded.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L64)

<a id="Vercel_AI_Google_GoogleEmbeddingInlineDataPart_MimeType_"></a>
<a id="Vercel_AI_Google_GoogleEmbeddingInlineDataPart_MimeType"></a>

### MimeType


```csharp
public string MimeType { get; set; }
```


The media type of the data.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleEmbeddingModelOptions.cs#L61)
