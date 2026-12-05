---
title: "McpListResourcesResult"
description: "The result of resources/list. Maps to ListResourcesResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpListResourcesResult"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpListResourcesResult"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpListResourcesResult
```


The result of `resources/list`. Maps to `ListResourcesResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L55)

## Constructors

<a id="Vercel_AI_Mcp_McpListResourcesResult__ctor_"></a>
<a id="Vercel_AI_Mcp_McpListResourcesResult__ctor_System_Collections_Generic_IReadOnlyList_Vercel_AI_Mcp_McpResource__System_String_"></a>

### `McpListResourcesResult(IReadOnlyList<McpResource>, string?)`


```csharp
public McpListResourcesResult(IReadOnlyList<McpResource> resources, string? nextCursor = null)
```


Creates a result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `resources` | [IReadOnlyList&lt;McpResource&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `nextCursor` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L58)

## Properties

<a id="Vercel_AI_Mcp_McpListResourcesResult_NextCursor_"></a>
<a id="Vercel_AI_Mcp_McpListResourcesResult_NextCursor"></a>

### NextCursor


```csharp
public string? NextCursor { get; }
```


The cursor of the next page, if any.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L68)

<a id="Vercel_AI_Mcp_McpListResourcesResult_Resources_"></a>
<a id="Vercel_AI_Mcp_McpListResourcesResult_Resources"></a>

### Resources


```csharp
public IReadOnlyList<McpResource> Resources { get; }
```


The resources.

**Value:** [IReadOnlyList&lt;McpResource&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L65)
