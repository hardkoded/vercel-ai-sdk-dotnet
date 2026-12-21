---
title: "McpReadResourceResult"
description: "The result of resources/read. Maps to ReadResourceResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpReadResourceResult"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpReadResourceResult"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpReadResourceResult
```


The result of `resources/read`. Maps to `ReadResourceResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L477)

## Constructors

<a id="Vercel_AI_Mcp_McpReadResourceResult__ctor_"></a>
<a id="Vercel_AI_Mcp_McpReadResourceResult__ctor_System_Collections_Generic_IReadOnlyList_Vercel_AI_Mcp_McpResourceContents__"></a>

### `McpReadResourceResult(IReadOnlyList<McpResourceContents>)`


```csharp
public McpReadResourceResult(IReadOnlyList<McpResourceContents> contents)
```


Creates a result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `contents` | [IReadOnlyList&lt;McpResourceContents&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L480)

## Properties

<a id="Vercel_AI_Mcp_McpReadResourceResult_Contents_"></a>
<a id="Vercel_AI_Mcp_McpReadResourceResult_Contents"></a>

### Contents


```csharp
public IReadOnlyList<McpResourceContents> Contents { get; }
```


The contents.

**Value:** [IReadOnlyList&lt;McpResourceContents&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L486)
