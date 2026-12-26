---
title: "CohereEmbeddingContentPart"
description: "A part of the content of one embedding value: an image or text."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereEmbeddingContentPart"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereEmbeddingContentPart"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed class CohereEmbeddingContentPart
```


A part of the content of one embedding value: an image or text.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereEmbeddingModelOptions.cs#L64)

## Methods

<a id="Vercel_AI_Cohere_CohereEmbeddingContentPart_FromImageUrl_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingContentPart_FromImageUrl_System_String_"></a>

### FromImageUrl(string)


```csharp
public static CohereEmbeddingContentPart FromImageUrl(string url)
```


An image given as a base64 data URI in `image/jpeg`, `image/png`, `image/webp` or `image/gif` format.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [CohereEmbeddingContentPart](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereEmbeddingModelOptions.cs#L71)

<a id="Vercel_AI_Cohere_CohereEmbeddingContentPart_FromText_"></a>
<a id="Vercel_AI_Cohere_CohereEmbeddingContentPart_FromText_System_String_"></a>

### FromText(string)


```csharp
public static CohereEmbeddingContentPart FromText(string text)
```


A text part.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [CohereEmbeddingContentPart](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereEmbeddingModelOptions.cs#L81)
