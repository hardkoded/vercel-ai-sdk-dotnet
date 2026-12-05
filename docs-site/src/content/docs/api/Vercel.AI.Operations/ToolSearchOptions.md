---
title: "ToolSearchOptions"
description: "The options of a custom search. Maps to { query, tools } of ToolSearchFunction."
editUrl: false
prev: false
next: false
sidebar:
  label: "ToolSearchOptions"
  hidden: true
---

<a id="Vercel_AI_Operations_ToolSearchOptions"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class ToolSearchOptions
```


The options of a custom search. Maps to `{ query, tools }` of `ToolSearchFunction`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/ToolSearch.cs#L27)

## Constructors

<a id="Vercel_AI_Operations_ToolSearchOptions__ctor_"></a>
<a id="Vercel_AI_Operations_ToolSearchOptions__ctor_System_String_System_Collections_Generic_IList_Vercel_AI_Operations_ToolSearchCandidate__"></a>

### `ToolSearchOptions(string, IList<ToolSearchCandidate>)`


```csharp
public ToolSearchOptions(string query, IList<ToolSearchCandidate> tools)
```


Creates the options.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `query` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `tools` | [IList&lt;ToolSearchCandidate&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/ToolSearch.cs#L30)

## Properties

<a id="Vercel_AI_Operations_ToolSearchOptions_Query_"></a>
<a id="Vercel_AI_Operations_ToolSearchOptions_Query"></a>

### Query


```csharp
public string Query { get; }
```


The query the model sent.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/ToolSearch.cs#L37)

<a id="Vercel_AI_Operations_ToolSearchOptions_Tools_"></a>
<a id="Vercel_AI_Operations_ToolSearchOptions_Tools"></a>

### Tools


```csharp
public IList<ToolSearchCandidate> Tools { get; }
```


The eligible deferred tools. A copy: changing it does not change the SDK metadata.

**Value:** [IList&lt;ToolSearchCandidate&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/ToolSearch.cs#L40)
