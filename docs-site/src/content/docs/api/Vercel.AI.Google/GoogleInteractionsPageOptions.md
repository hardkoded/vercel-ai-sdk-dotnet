---
title: "GoogleInteractionsPageOptions"
description: "Page selection of a document. Maps to pageOptions of the static processing object."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsPageOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsPageOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsPageOptions
```


Page selection of a document. Maps to `pageOptions` of the static processing object.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L85)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsPageOptions_ContentLayers_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsPageOptions_ContentLayers"></a>

### ContentLayers


```csharp
public IReadOnlyList<GoogleInteractionsPageLayer>? ContentLayers { get; set; }
```


The content layers.

**Value:** [IReadOnlyList&lt;GoogleInteractionsPageLayer&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L94)

<a id="Vercel_AI_Google_GoogleInteractionsPageOptions_EndPage_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsPageOptions_EndPage"></a>

### EndPage


```csharp
public int? EndPage { get; set; }
```


The 1-based last page, inclusive.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L91)

<a id="Vercel_AI_Google_GoogleInteractionsPageOptions_StartPage_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsPageOptions_StartPage"></a>

### StartPage


```csharp
public int? StartPage { get; set; }
```


The 1-based first page, inclusive.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L88)
