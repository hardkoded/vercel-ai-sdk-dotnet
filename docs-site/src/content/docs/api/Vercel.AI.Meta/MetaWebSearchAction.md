---
title: "MetaWebSearchAction"
description: "What the model did in a web search call. Maps to action of MetaWebSearchOutput."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaWebSearchAction"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaWebSearchAction"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaWebSearchAction
```


What the model did in a web search call. Maps to `action` of `MetaWebSearchOutput`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L42)

## Properties

<a id="Vercel_AI_Meta_MetaWebSearchAction_Pattern_"></a>
<a id="Vercel_AI_Meta_MetaWebSearchAction_Pattern"></a>

### Pattern


```csharp
[JsonPropertyName("pattern")]
public string? Pattern { get; set; }
```


The pattern of a `findInPage` action.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L61)

<a id="Vercel_AI_Meta_MetaWebSearchAction_Queries_"></a>
<a id="Vercel_AI_Meta_MetaWebSearchAction_Queries"></a>

### Queries


```csharp
[JsonPropertyName("queries")]
public IReadOnlyList<string>? Queries { get; set; }
```


The queries of a `search` action.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L53)

<a id="Vercel_AI_Meta_MetaWebSearchAction_Query_"></a>
<a id="Vercel_AI_Meta_MetaWebSearchAction_Query"></a>

### Query


```csharp
[JsonPropertyName("query")]
public string? Query { get; set; }
```


The query of a `search` action.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L49)

<a id="Vercel_AI_Meta_MetaWebSearchAction_Type_"></a>
<a id="Vercel_AI_Meta_MetaWebSearchAction_Type"></a>

### Type


```csharp
[JsonPropertyName("type")]
public string Type { get; set; }
```


`search`, `openPage` or `findInPage`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L45)

<a id="Vercel_AI_Meta_MetaWebSearchAction_Url_"></a>
<a id="Vercel_AI_Meta_MetaWebSearchAction_Url"></a>

### Url


```csharp
[JsonPropertyName("url")]
public string? Url { get; set; }
```


The URL of an `openPage` or `findInPage` action.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L57)
