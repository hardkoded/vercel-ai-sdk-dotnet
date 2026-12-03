---
title: "WebFetchIncludeReplies"
description: "Which replies the extractor includes. Maps to the includeReplies option of defuddle (boolean | 'extractors')."
editUrl: false
prev: false
next: false
sidebar:
  label: "WebFetchIncludeReplies"
  hidden: true
---

<a id="Vercel_AI_WebFetch_WebFetchIncludeReplies"></a>

Namespace: [Vercel.AI.WebFetch](/api/Vercel.AI.WebFetch/)


```csharp
public enum WebFetchIncludeReplies
```


Which replies the extractor includes. Maps to the `includeReplies` option of defuddle (`boolean | 'extractors'`).

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/WebFetch/WebFetchHtml.cs#L16)

## Fields

<a id="Vercel_AI_WebFetch_WebFetchIncludeReplies_Extractors"></a>

### Extractors


```csharp
Extractors = 0
```


Include replies from site-specific extractors (such as Reddit, GitHub, Hacker News). This is the default.

**Value:** [WebFetchIncludeReplies](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/WebFetch/WebFetchHtml.cs#L19)

<a id="Vercel_AI_WebFetch_WebFetchIncludeReplies_False"></a>

### False


```csharp
False = 2
```


Exclude all replies. Maps to `false`.

**Value:** [WebFetchIncludeReplies](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/WebFetch/WebFetchHtml.cs#L25)

<a id="Vercel_AI_WebFetch_WebFetchIncludeReplies_True"></a>

### True


```csharp
True = 1
```


Include all replies, including page comment sections. Maps to `true`.

**Value:** [WebFetchIncludeReplies](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/WebFetch/WebFetchHtml.cs#L22)
