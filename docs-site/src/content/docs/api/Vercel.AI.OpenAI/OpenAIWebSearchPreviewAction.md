---
title: "OpenAIWebSearchPreviewAction"
description: "The action of a web_search_preview call: search, openPage, or findInPage. Maps to action of webSearchPreviewOutputSchema."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIWebSearchPreviewAction"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIWebSearchPreviewAction"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIWebSearchPreviewAction
```


The action of a `web_search_preview` call: `search`, `openPage`, or `findInPage`. Maps to
`action` of `webSearchPreviewOutputSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearchPreview.cs#L13)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIWebSearchPreviewAction_Pattern_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchPreviewAction_Pattern"></a>

### Pattern


```csharp
[JsonPropertyName("pattern")]
public string? Pattern { get; set; }
```


The pattern or text a `findInPage` action searched for.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearchPreview.cs#L28)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchPreviewAction_Query_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchPreviewAction_Query"></a>

### Query


```csharp
[JsonPropertyName("query")]
public string? Query { get; set; }
```


The search query of a `search` action.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearchPreview.cs#L20)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchPreviewAction_Type_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchPreviewAction_Type"></a>

### Type


```csharp
[JsonPropertyName("type")]
public string Type { get; set; }
```


`search`, `openPage`, or `findInPage`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearchPreview.cs#L16)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchPreviewAction_Url_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchPreviewAction_Url"></a>

### Url


```csharp
[JsonPropertyName("url")]
public string? Url { get; set; }
```


The URL of the page an `openPage` action opened or a `findInPage` action searched.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearchPreview.cs#L24)
