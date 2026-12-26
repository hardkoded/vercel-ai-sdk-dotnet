---
title: "GoogleDocumentMetadata"
description: "Page selection for document file parts. Maps to documentMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleDocumentMetadata"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleDocumentMetadata"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleDocumentMetadata
```


Page selection for document file parts. Maps to `documentMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L86)

## Properties

<a id="Vercel_AI_Google_GoogleDocumentMetadata_ContentLayers_"></a>
<a id="Vercel_AI_Google_GoogleDocumentMetadata_ContentLayers"></a>

### ContentLayers


```csharp
[JsonPropertyName("contentLayers")]
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
[JsonConverter(typeof(GoogleUpperSnakeListConverter<GoogleDocumentContentLayer>))]
public IReadOnlyList<GoogleDocumentContentLayer>? ContentLayers { get; set; }
```


The layers to include.

**Value:** [IReadOnlyList&lt;GoogleDocumentContentLayer&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L99)

<a id="Vercel_AI_Google_GoogleDocumentMetadata_EndPage_"></a>
<a id="Vercel_AI_Google_GoogleDocumentMetadata_EndPage"></a>

### EndPage


```csharp
[JsonPropertyName("endPage")]
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public int? EndPage { get; set; }
```


1-based last page, inclusive.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L94)

<a id="Vercel_AI_Google_GoogleDocumentMetadata_StartPage_"></a>
<a id="Vercel_AI_Google_GoogleDocumentMetadata_StartPage"></a>

### StartPage


```csharp
[JsonPropertyName("startPage")]
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public int? StartPage { get; set; }
```


1-based first page, inclusive.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L89)
