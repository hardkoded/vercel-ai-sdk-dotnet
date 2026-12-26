---
title: "ListEventsResult"
description: "The result of events/list. Maps to ListEventsResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "ListEventsResult"
  hidden: true
---

<a id="Vercel_AI_Mcp_ListEventsResult"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class ListEventsResult
```


The result of `events/list`. Maps to `ListEventsResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L97)

## Properties

<a id="Vercel_AI_Mcp_ListEventsResult_Events_"></a>
<a id="Vercel_AI_Mcp_ListEventsResult_Events"></a>

### Events


```csharp
public IReadOnlyList<McpEventDefinition> Events { get; set; }
```


The events of this page.

**Value:** [IReadOnlyList&lt;McpEventDefinition&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L100)

<a id="Vercel_AI_Mcp_ListEventsResult_NextCursor_"></a>
<a id="Vercel_AI_Mcp_ListEventsResult_NextCursor"></a>

### NextCursor


```csharp
public string? NextCursor { get; set; }
```


The cursor of the next page, if there is one.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L103)
