---
title: "OpenAIWebSearchResult"
description: "One result of a WebSearch(OpenAIWebSearchToolOptions) call: an imageResult or a textResult. Maps to an entry of results in webSearchOutputSchema."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIWebSearchResult"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIWebSearchResult
```


One result of a [WebSearch(OpenAIWebSearchToolOptions)](/api/Vercel.AI.OpenAI/OpenAITools/#Vercel_AI_OpenAI_OpenAITools_WebSearch_Vercel_AI_OpenAI_OpenAIWebSearchToolOptions_) call: an `imageResult` or a `textResult`. Maps to an entry
of `results` in `webSearchOutputSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L40)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_Caption_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_Caption"></a>

### Caption


```csharp
[JsonPropertyName("caption")]
public string? Caption { get; set; }
```


A short caption or description of an `imageResult`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L59)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_ImageHeight_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_ImageHeight"></a>

### ImageHeight


```csharp
[JsonPropertyName("imageHeight")]
public double? ImageHeight { get; set; }
```


The indexed original height of an `imageResult`, in pixels.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L67)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_ImageUrl_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_ImageUrl"></a>

### ImageUrl


```csharp
[JsonPropertyName("imageUrl")]
public string? ImageUrl { get; set; }
```


The canonical image URL of an `imageResult`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L47)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_ImageWidth_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_ImageWidth"></a>

### ImageWidth


```csharp
[JsonPropertyName("imageWidth")]
public double? ImageWidth { get; set; }
```


The indexed original width of an `imageResult`, in pixels.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L63)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_Snippet_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_Snippet"></a>

### Snippet


```csharp
[JsonPropertyName("snippet")]
public string? Snippet { get; set; }
```


The snippet of the webpage of a `textResult`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L87)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_SourceWebsiteUrl_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_SourceWebsiteUrl"></a>

### SourceWebsiteUrl


```csharp
[JsonPropertyName("sourceWebsiteUrl")]
public string? SourceWebsiteUrl { get; set; }
```


The website where the image of an `imageResult` was found.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L51)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_ThumbnailHeight_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_ThumbnailHeight"></a>

### ThumbnailHeight


```csharp
[JsonPropertyName("thumbnailHeight")]
public double? ThumbnailHeight { get; set; }
```


The indexed thumbnail height of an `imageResult`, in pixels.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L75)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_ThumbnailUrl_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_ThumbnailUrl"></a>

### ThumbnailUrl


```csharp
[JsonPropertyName("thumbnailUrl")]
public string? ThumbnailUrl { get; set; }
```


The thumbnail URL of an `imageResult`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L55)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_ThumbnailWidth_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_ThumbnailWidth"></a>

### ThumbnailWidth


```csharp
[JsonPropertyName("thumbnailWidth")]
public double? ThumbnailWidth { get; set; }
```


The indexed thumbnail width of an `imageResult`, in pixels.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L71)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_Title_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_Title"></a>

### Title


```csharp
[JsonPropertyName("title")]
public string? Title { get; set; }
```


The title of the webpage of a `textResult`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L83)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_Type_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_Type"></a>

### Type


```csharp
[JsonPropertyName("type")]
public string Type { get; set; }
```


`imageResult` or `textResult`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L43)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_Url_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchResult_Url"></a>

### Url


```csharp
[JsonPropertyName("url")]
public string? Url { get; set; }
```


The URL of the webpage of a `textResult`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L79)
