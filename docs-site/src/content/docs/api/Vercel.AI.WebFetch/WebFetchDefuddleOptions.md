---
title: "WebFetchDefuddleOptions"
description: "Options for the HTML content extractor. Options that control the output format, logging, or network access are set by the tool. Maps to WebFetchDefuddleOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "WebFetchDefuddleOptions"
  hidden: true
---

<a id="Vercel_AI_WebFetch_WebFetchDefuddleOptions"></a>

Namespace: [Vercel.AI.WebFetch](/api/Vercel.AI.WebFetch/)


```csharp
public sealed class WebFetchDefuddleOptions
```


Options for the HTML content extractor. Options that control the output format, logging, or network access are set by the tool.
Maps to `WebFetchDefuddleOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/WebFetch/WebFetchHtml.cs#L17)

## Properties

<a id="Vercel_AI_WebFetch_WebFetchDefuddleOptions_ContentSelector_"></a>
<a id="Vercel_AI_WebFetch_WebFetchDefuddleOptions_ContentSelector"></a>

### ContentSelector


```csharp
public string? ContentSelector { get; set; }
```


CSS selector of the element that holds the main content. By default the extractor picks it.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/WebFetch/WebFetchHtml.cs#L20)

<a id="Vercel_AI_WebFetch_WebFetchDefuddleOptions_RemoveContentPatterns_"></a>
<a id="Vercel_AI_WebFetch_WebFetchDefuddleOptions_RemoveContentPatterns"></a>

### RemoveContentPatterns


```csharp
public bool RemoveContentPatterns { get; set; }
```


Remove elements by content patterns (read time, boilerplate, article cards, metadata). Defaults to `true`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

<a id="Vercel_AI_WebFetch_WebFetchDefuddleOptions_RemoveLowScoring_"></a>
<a id="Vercel_AI_WebFetch_WebFetchDefuddleOptions_RemoveLowScoring"></a>

### RemoveLowScoring


```csharp
public bool RemoveLowScoring { get; set; }
```


Remove non-content blocks by scoring (link density, text ratios, navigation indicators). Defaults to `true`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

<a id="Vercel_AI_WebFetch_WebFetchDefuddleOptions_RemoveSmallImages_"></a>
<a id="Vercel_AI_WebFetch_WebFetchDefuddleOptions_RemoveSmallImages"></a>

### RemoveSmallImages


```csharp
public bool RemoveSmallImages { get; set; }
```


Remove small images (icons, tracking pixels) and images without a usable source. Defaults to `true`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

<a id="Vercel_AI_WebFetch_WebFetchDefuddleOptions_RemoveExactSelectors_"></a>
<a id="Vercel_AI_WebFetch_WebFetchDefuddleOptions_RemoveExactSelectors"></a>

### RemoveExactSelectors


```csharp
public bool RemoveExactSelectors { get; set; }
```


Remove elements that match the exact clutter selectors (ads, social widgets, ...). Defaults to `true`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/WebFetch/WebFetchHtml.cs#L29)

<a id="Vercel_AI_WebFetch_WebFetchDefuddleOptions_RemoveHiddenElements_"></a>
<a id="Vercel_AI_WebFetch_WebFetchDefuddleOptions_RemoveHiddenElements"></a>

### RemoveHiddenElements


```csharp
public bool RemoveHiddenElements { get; set; }
```


Remove elements that are hidden from view. Defaults to `true`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/WebFetch/WebFetchHtml.cs#L26)

<a id="Vercel_AI_WebFetch_WebFetchDefuddleOptions_RemoveImages_"></a>
<a id="Vercel_AI_WebFetch_WebFetchDefuddleOptions_RemoveImages"></a>

### RemoveImages


```csharp
public bool RemoveImages { get; set; }
```


Remove images from the result. Defaults to `false`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/WebFetch/WebFetchHtml.cs#L23)

<a id="Vercel_AI_WebFetch_WebFetchDefuddleOptions_RemovePartialSelectors_"></a>
<a id="Vercel_AI_WebFetch_WebFetchDefuddleOptions_RemovePartialSelectors"></a>

### RemovePartialSelectors


```csharp
public bool RemovePartialSelectors { get; set; }
```


Remove elements whose class, id or test attributes contain a clutter pattern. Defaults to `true`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/WebFetch/WebFetchHtml.cs#L32)
