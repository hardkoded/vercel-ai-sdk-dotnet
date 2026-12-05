---
title: "McpCompleteResult"
description: "The result of completion/complete. Maps to CompleteResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpCompleteResult"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpCompleteResult"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpCompleteResult
```


The result of `completion/complete`. Maps to `CompleteResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L446)

## Constructors

<a id="Vercel_AI_Mcp_McpCompleteResult__ctor_"></a>
<a id="Vercel_AI_Mcp_McpCompleteResult__ctor_System_Collections_Generic_IReadOnlyList_System_String__System_Nullable_System_Int32__System_Nullable_System_Boolean__"></a>

### `McpCompleteResult(IReadOnlyList<string>, int?, bool?)`


```csharp
public McpCompleteResult(IReadOnlyList<string> values, int? total = null, bool? hasMore = null)
```


Creates a result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `values` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `total` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `hasMore` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L449)

## Properties

<a id="Vercel_AI_Mcp_McpCompleteResult_HasMore_"></a>
<a id="Vercel_AI_Mcp_McpCompleteResult_HasMore"></a>

### HasMore


```csharp
public bool? HasMore { get; }
```


Whether more options exist. Maps to `completion.hasMore`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L463)

<a id="Vercel_AI_Mcp_McpCompleteResult_Total_"></a>
<a id="Vercel_AI_Mcp_McpCompleteResult_Total"></a>

### Total


```csharp
public int? Total { get; }
```


The total number of options. Maps to `completion.total`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L460)

<a id="Vercel_AI_Mcp_McpCompleteResult_Values_"></a>
<a id="Vercel_AI_Mcp_McpCompleteResult_Values"></a>

### Values


```csharp
public IReadOnlyList<string> Values { get; }
```


The completion values. Maps to `completion.values`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L457)
