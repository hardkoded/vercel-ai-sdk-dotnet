---
title: "OpenAIWebSearchSource"
description: "A source the model cites for a WebSearch(OpenAIWebSearchToolOptions) call: a url or an api. Maps to an entry of sources in webSearchOutputSchema."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIWebSearchSource"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIWebSearchSource"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIWebSearchSource
```


A source the model cites for a [WebSearch(OpenAIWebSearchToolOptions)](/api/Vercel.AI.OpenAI/OpenAITools/#Vercel_AI_OpenAI_OpenAITools_WebSearch_Vercel_AI_OpenAI_OpenAIWebSearchToolOptions_) call: a `url` or an `api`. Maps to an entry
of `sources` in `webSearchOutputSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L95)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIWebSearchSource_Name_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchSource_Name"></a>

### Name


```csharp
[JsonPropertyName("name")]
public string? Name { get; set; }
```


The name of an `api` source.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L106)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchSource_Type_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchSource_Type"></a>

### Type


```csharp
[JsonPropertyName("type")]
public string Type { get; set; }
```


`url` or `api`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L98)

<a id="Vercel_AI_OpenAI_OpenAIWebSearchSource_Url_"></a>
<a id="Vercel_AI_OpenAI_OpenAIWebSearchSource_Url"></a>

### Url


```csharp
[JsonPropertyName("url")]
public string? Url { get; set; }
```


The URL of a `url` source.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIWebSearch.cs#L102)
