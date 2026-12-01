---
title: "McpEventTerminated"
description: "The server ended the subscription. Maps to the terminated control."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventTerminated"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventTerminated"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventTerminated : McpEventControl
```


The server ended the subscription. Maps to the `terminated` control.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [McpEventControl](/api/Vercel.AI.Mcp/McpEventControl/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L175)

## Constructors

<a id="Vercel_AI_Mcp_McpEventTerminated__ctor_"></a>
<a id="Vercel_AI_Mcp_McpEventTerminated__ctor_Vercel_AI_Mcp_McpEventTerminationError_"></a>

### McpEventTerminated(McpEventTerminationError)


```csharp
public McpEventTerminated(McpEventTerminationError error)
```


Creates a terminated control.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `error` | [McpEventTerminationError](/api/Vercel.AI.Mcp/McpEventTerminationError/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L178)

## Properties

<a id="Vercel_AI_Mcp_McpEventTerminated_Error_"></a>
<a id="Vercel_AI_Mcp_McpEventTerminated_Error"></a>

### Error


```csharp
public McpEventTerminationError Error { get; }
```


Why the subscription ended.

**Value:** [McpEventTerminationError](/api/Vercel.AI.Mcp/McpEventTerminationError/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L187)

<a id="Vercel_AI_Mcp_McpEventTerminated_Type_"></a>
<a id="Vercel_AI_Mcp_McpEventTerminated_Type"></a>

### Type


```csharp
public override string Type { get; }
```


The control type: `gap` or `terminated`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L184)
