---
title: "MetaWebSearchOutput"
description: "The output of the meta.web_search tool. Maps to MetaWebSearchOutput."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaWebSearchOutput"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaWebSearchOutput"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaWebSearchOutput
```


The output of the `meta.web_search` tool. Maps to `MetaWebSearchOutput`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L82)

## Properties

<a id="Vercel_AI_Meta_MetaWebSearchOutput_Action_"></a>
<a id="Vercel_AI_Meta_MetaWebSearchOutput_Action"></a>

### Action


```csharp
[JsonPropertyName("action")]
public MetaWebSearchAction? Action { get; set; }
```


What the model did in this call.

**Value:** [MetaWebSearchAction](/api/Vercel.AI.Meta/MetaWebSearchAction/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L85)

<a id="Vercel_AI_Meta_MetaWebSearchOutput_Sources_"></a>
<a id="Vercel_AI_Meta_MetaWebSearchOutput_Sources"></a>

### Sources


```csharp
[JsonPropertyName("sources")]
public IReadOnlyList<MetaWebSearchSource>? Sources { get; set; }
```


The retrieved sources.

**Value:** [IReadOnlyList&lt;MetaWebSearchSource&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L89)
