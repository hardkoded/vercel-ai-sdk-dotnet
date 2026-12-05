---
title: "McpListResourceTemplatesResult"
description: "The result of resources/templates/list. Maps to ListResourceTemplatesResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpListResourceTemplatesResult"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpListResourceTemplatesResult"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpListResourceTemplatesResult
```


The result of `resources/templates/list`. Maps to `ListResourceTemplatesResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L118)

## Constructors

<a id="Vercel_AI_Mcp_McpListResourceTemplatesResult__ctor_"></a>
<a id="Vercel_AI_Mcp_McpListResourceTemplatesResult__ctor_System_Collections_Generic_IReadOnlyList_Vercel_AI_Mcp_McpResourceTemplate__System_String_"></a>

### `McpListResourceTemplatesResult(IReadOnlyList<McpResourceTemplate>, string?)`


```csharp
public McpListResourceTemplatesResult(IReadOnlyList<McpResourceTemplate> resourceTemplates, string? nextCursor = null)
```


Creates a result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `resourceTemplates` | [IReadOnlyList&lt;McpResourceTemplate&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `nextCursor` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L121)

## Properties

<a id="Vercel_AI_Mcp_McpListResourceTemplatesResult_NextCursor_"></a>
<a id="Vercel_AI_Mcp_McpListResourceTemplatesResult_NextCursor"></a>

### NextCursor


```csharp
public string? NextCursor { get; }
```


The cursor of the next page, if any.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L135)

<a id="Vercel_AI_Mcp_McpListResourceTemplatesResult_ResourceTemplates_"></a>
<a id="Vercel_AI_Mcp_McpListResourceTemplatesResult_ResourceTemplates"></a>

### ResourceTemplates


```csharp
public IReadOnlyList<McpResourceTemplate> ResourceTemplates { get; }
```


The templates.

**Value:** [IReadOnlyList&lt;McpResourceTemplate&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L132)
