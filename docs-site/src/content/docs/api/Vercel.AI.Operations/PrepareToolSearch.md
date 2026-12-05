---
title: "PrepareToolSearch"
description: "Per-generation tool discovery. Maps to prepare-tool-search.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "PrepareToolSearch"
  hidden: true
---

<a id="Vercel_AI_Operations_PrepareToolSearch"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public static class PrepareToolSearch
```


Per-generation tool discovery. Maps to `prepare-tool-search.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/PrepareToolSearch.cs#L20)

## Methods

<a id="Vercel_AI_Operations_PrepareToolSearch_CreateToolSearchState_"></a>
<a id="Vercel_AI_Operations_PrepareToolSearch_CreateToolSearchState_System_Collections_Generic_IReadOnlyList_Vercel_AI_Tool__System_Collections_Generic_IReadOnlyDictionary_System_String_System_Collections_Generic_IReadOnlyList_System_String___"></a>

### `CreateToolSearchState(IReadOnlyList<Tool>?, IReadOnlyDictionary<string, IReadOnlyList<string>>?)`


```csharp
public static PrepareToolSearchStep CreateToolSearchState(IReadOnlyList<Tool>? tools, IReadOnlyDictionary<string, IReadOnlyList<string>>? toolCallers)
```


Creates discovery state for one generation, never for a shared tool instance. Maps to `createToolSearchState`.
An omitted routing entry permits direct calls. An explicit empty list permits none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tools` | [IReadOnlyList&lt;Tool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `toolCallers` | [IReadOnlyDictionary&lt;string, IReadOnlyList&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |

**Returns:** [PrepareToolSearchStep](/api/Vercel.AI.Operations/PrepareToolSearchStep/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/PrepareToolSearch.cs#L46)
