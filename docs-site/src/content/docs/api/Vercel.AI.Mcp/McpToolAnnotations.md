---
title: "McpToolAnnotations"
description: "Behavior hints of an MCP tool. Maps to the annotations of MCPTool."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpToolAnnotations"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpToolAnnotations"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpToolAnnotations
```


Behavior hints of an MCP tool. Maps to the `annotations` of `MCPTool`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L133)

## Properties

<a id="Vercel_AI_Mcp_McpToolAnnotations_DestructiveHint_"></a>
<a id="Vercel_AI_Mcp_McpToolAnnotations_DestructiveHint"></a>

### DestructiveHint


```csharp
public bool? DestructiveHint { get; set; }
```


True when the tool may perform destructive updates.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L142)

<a id="Vercel_AI_Mcp_McpToolAnnotations_IdempotentHint_"></a>
<a id="Vercel_AI_Mcp_McpToolAnnotations_IdempotentHint"></a>

### IdempotentHint


```csharp
public bool? IdempotentHint { get; set; }
```


True when repeated calls with the same arguments have no additional effect.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L145)

<a id="Vercel_AI_Mcp_McpToolAnnotations_OpenWorldHint_"></a>
<a id="Vercel_AI_Mcp_McpToolAnnotations_OpenWorldHint"></a>

### OpenWorldHint


```csharp
public bool? OpenWorldHint { get; set; }
```


True when the tool may interact with an open world of external entities.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L148)

<a id="Vercel_AI_Mcp_McpToolAnnotations_ReadOnlyHint_"></a>
<a id="Vercel_AI_Mcp_McpToolAnnotations_ReadOnlyHint"></a>

### ReadOnlyHint


```csharp
public bool? ReadOnlyHint { get; set; }
```


True when the tool does not modify its environment.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L139)

<a id="Vercel_AI_Mcp_McpToolAnnotations_Title_"></a>
<a id="Vercel_AI_Mcp_McpToolAnnotations_Title"></a>

### Title


```csharp
public string? Title { get; set; }
```


A human-readable title.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L136)
