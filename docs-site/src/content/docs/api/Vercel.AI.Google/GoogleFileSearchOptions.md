---
title: "GoogleFileSearchOptions"
description: "Arguments of FileSearch(GoogleFileSearchOptions, string). Maps to GoogleFileSearchToolArgs."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleFileSearchOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleFileSearchOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleFileSearchOptions
```


Arguments of [FileSearch(GoogleFileSearchOptions, string)](/api/Vercel.AI.Google/GoogleTools/#Vercel_AI_Google_GoogleTools_FileSearch_Vercel_AI_Google_GoogleFileSearchOptions_System_String_). Maps to `GoogleFileSearchToolArgs`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L22)

## Constructors

<a id="Vercel_AI_Google_GoogleFileSearchOptions__ctor_"></a>
<a id="Vercel_AI_Google_GoogleFileSearchOptions__ctor_System_Collections_Generic_IReadOnlyList_System_String__"></a>

### `GoogleFileSearchOptions(IReadOnlyList<string>)`


```csharp
public GoogleFileSearchOptions(IReadOnlyList<string> fileSearchStoreNames)
```


Creates the arguments.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `fileSearchStoreNames` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L25)

## Properties

<a id="Vercel_AI_Google_GoogleFileSearchOptions_FileSearchStoreNames_"></a>
<a id="Vercel_AI_Google_GoogleFileSearchOptions_FileSearchStoreNames"></a>

### FileSearchStoreNames


```csharp
public IReadOnlyList<string> FileSearchStoreNames { get; }
```


Names of the file search stores to retrieve from, such as `fileSearchStores/my-store-123`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L32)

<a id="Vercel_AI_Google_GoogleFileSearchOptions_MetadataFilter_"></a>
<a id="Vercel_AI_Google_GoogleFileSearchOptions_MetadataFilter"></a>

### MetadataFilter


```csharp
public string? MetadataFilter { get; init; }
```


Filter expression for the retrieved documents. See https://google.aip.dev/160.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L38)

<a id="Vercel_AI_Google_GoogleFileSearchOptions_TopK_"></a>
<a id="Vercel_AI_Google_GoogleFileSearchOptions_TopK"></a>

### TopK


```csharp
public int? TopK { get; init; }
```


Number of retrieval chunks to return.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L35)
