---
title: "McpEventControl"
description: "A signed control message of a webhook. Maps to MCPEventControl."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventControl"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventControl"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public abstract class McpEventControl
```


A signed control message of a webhook. Maps to `MCPEventControl`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [McpEventGap](/api/Vercel.AI.Mcp/McpEventGap/), [McpEventTerminated](/api/Vercel.AI.Mcp/McpEventTerminated/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L147)

## Properties

<a id="Vercel_AI_Mcp_McpEventControl_Type_"></a>
<a id="Vercel_AI_Mcp_McpEventControl_Type"></a>

### Type


```csharp
public abstract string Type { get; }
```


The control type: `gap` or `terminated`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L152)
