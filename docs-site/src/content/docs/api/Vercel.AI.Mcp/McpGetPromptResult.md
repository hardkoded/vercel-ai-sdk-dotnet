---
title: "McpGetPromptResult"
description: "The result of prompts/get. Maps to GetPromptResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpGetPromptResult"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpGetPromptResult"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpGetPromptResult
```


The result of `prompts/get`. Maps to `GetPromptResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L322)

## Constructors

<a id="Vercel_AI_Mcp_McpGetPromptResult__ctor_"></a>
<a id="Vercel_AI_Mcp_McpGetPromptResult__ctor_System_Collections_Generic_IReadOnlyList_Vercel_AI_Mcp_McpPromptMessage__System_String_"></a>

### `McpGetPromptResult(IReadOnlyList<McpPromptMessage>, string?)`


```csharp
public McpGetPromptResult(IReadOnlyList<McpPromptMessage> messages, string? description = null)
```


Creates a result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `messages` | [IReadOnlyList&lt;McpPromptMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L325)

## Properties

<a id="Vercel_AI_Mcp_McpGetPromptResult_Description_"></a>
<a id="Vercel_AI_Mcp_McpGetPromptResult_Description"></a>

### Description


```csharp
public string? Description { get; }
```


The description of the prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L335)

<a id="Vercel_AI_Mcp_McpGetPromptResult_Messages_"></a>
<a id="Vercel_AI_Mcp_McpGetPromptResult_Messages"></a>

### Messages


```csharp
public IReadOnlyList<McpPromptMessage> Messages { get; }
```


The messages.

**Value:** [IReadOnlyList&lt;McpPromptMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpResources.cs#L332)
