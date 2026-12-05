---
title: "McpListPromptsResult"
description: "The result of prompts/list. Maps to ListPromptsResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpListPromptsResult"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpListPromptsResult"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpListPromptsResult
```


The result of `prompts/list`. Maps to `ListPromptsResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L220)

## Constructors

<a id="Vercel_AI_Mcp_McpListPromptsResult__ctor_"></a>
<a id="Vercel_AI_Mcp_McpListPromptsResult__ctor_System_Collections_Generic_IReadOnlyList_Vercel_AI_Mcp_McpPrompt__System_String_"></a>

### `McpListPromptsResult(IReadOnlyList<McpPrompt>, string?)`


```csharp
public McpListPromptsResult(IReadOnlyList<McpPrompt> prompts, string? nextCursor = null)
```


Creates a result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `prompts` | [IReadOnlyList&lt;McpPrompt&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `nextCursor` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L223)

## Properties

<a id="Vercel_AI_Mcp_McpListPromptsResult_NextCursor_"></a>
<a id="Vercel_AI_Mcp_McpListPromptsResult_NextCursor"></a>

### NextCursor


```csharp
public string? NextCursor { get; }
```


The cursor of the next page, if any.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L233)

<a id="Vercel_AI_Mcp_McpListPromptsResult_Prompts_"></a>
<a id="Vercel_AI_Mcp_McpListPromptsResult_Prompts"></a>

### Prompts


```csharp
public IReadOnlyList<McpPrompt> Prompts { get; }
```


The prompts.

**Value:** [IReadOnlyList&lt;McpPrompt&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L230)
