---
title: "OpenAIWebSearchAction"
description: "The action of a WebSearch(OpenAIWebSearchToolOptions) call: search, openPage, or findInPage. Maps to action of webSearchOutputSchema."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIWebSearchAction"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIWebSearchAction"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIWebSearchAction
```


The action of a [WebSearch(OpenAIWebSearchToolOptions)](/api/Vercel.AI.OpenAI/OpenAITools/#Vercel_AI_OpenAI_OpenAITools_WebSearch_Vercel_AI_OpenAI_OpenAIWebSearchToolOptions_) call: `search`, `openPage`, or `findInPage`. Maps to
`action` of `webSearchOutputSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L13)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIWebSearchAction_Pattern_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchAction_Pattern"></a>

### Pattern


```csharp
[JsonPropertyName("pattern")]
public string? Pattern { get; set; }
```


The pattern or text a `findInPage` action searched for.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L32)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchAction_Queries_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchAction_Queries"></a>

### Queries


```csharp
[JsonPropertyName("queries")]
public IReadOnlyList<string>? Queries { get; set; }
```


The search queries of a `search` action.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L24)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchAction_Query_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchAction_Query"></a>

### Query


```csharp
[JsonPropertyName("query")]
public string? Query { get; set; }
```


The search query of a `search` action. Upstream deprecates it in favor of [Queries](#Vercel_AI_OpenAI_OpenAIWebSearchAction_Queries).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L20)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchAction_Type_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchAction_Type"></a>

### Type


```csharp
[JsonPropertyName("type")]
public string Type { get; set; }
```


`search`, `openPage`, or `findInPage`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L16)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchAction_Url_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchAction_Url"></a>

### Url


```csharp
[JsonPropertyName("url")]
public string? Url { get; set; }
```


The URL of the page an `openPage` action opened or a `findInPage` action searched.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L28)
