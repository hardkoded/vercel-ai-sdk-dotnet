---
title: "OpenAIWebSearchOutput"
description: "The output of the WebSearch(OpenAIWebSearchToolOptions) tool. Read it with GetOutput<OpenAIWebSearchOutput>() on a tool result that is not an error. Maps to..."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIWebSearchOutput"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIWebSearchOutput"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIWebSearchOutput
```


The output of the [WebSearch(OpenAIWebSearchToolOptions)](/api/Vercel.AI.OpenAI/OpenAITools/#Vercel_AI_OpenAI_OpenAITools_WebSearch_Vercel_AI_OpenAI_OpenAIWebSearchToolOptions_) tool. Read it with `GetOutput<OpenAIWebSearchOutput>()`
on a tool result that is not an error. Maps to `webSearchOutputSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L114)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIWebSearchOutput_Action_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchOutput_Action"></a>

### Action


```csharp
[JsonPropertyName("action")]
public OpenAIWebSearchAction? Action { get; set; }
```


What the model did in this call.

**Value:** [OpenAIWebSearchAction](/api/Vercel.AI.OpenAI/OpenAIWebSearchAction/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L117)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchOutput_Results_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchOutput_Results"></a>

### Results


```csharp
[JsonPropertyName("results")]
public IReadOnlyList<OpenAIWebSearchResult>? Results { get; set; }
```


The results of the search. Present when `web_search_call.results` is included in the response, as it is when
[SearchContentTypes](/api/Vercel.AI.OpenAI/OpenAIWebSearchToolOptions/#Vercel_AI_OpenAI_OpenAIWebSearchToolOptions_SearchContentTypes) contains `image`.

**Value:** [IReadOnlyList&lt;OpenAIWebSearchResult&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L124)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchOutput_Sources_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchOutput_Sources"></a>

### Sources


```csharp
[JsonPropertyName("sources")]
public IReadOnlyList<OpenAIWebSearchSource>? Sources { get; set; }
```


The sources the model cites for this call.

**Value:** [IReadOnlyList&lt;OpenAIWebSearchSource&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L128)
