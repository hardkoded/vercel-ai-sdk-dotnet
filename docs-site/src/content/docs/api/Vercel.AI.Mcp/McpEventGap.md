---
title: "McpEventGap"
description: "Some events are no longer available. Maps to the gap control."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventGap"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventGap"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventGap : McpEventControl
```


Some events are no longer available. Maps to the `gap` control.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [McpEventControl](/api/Vercel.AI.Mcp/McpEventControl/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L156)

## Constructors

<a id="Vercel_AI_Mcp_McpEventGap__ctor_"></a>
<a id="Vercel_AI_Mcp_McpEventGap__ctor_System_String_"></a>

### McpEventGap(string)


```csharp
public McpEventGap(string cursor)
```


Creates a gap control.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cursor` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L159)

## Properties

<a id="Vercel_AI_Mcp_McpEventGap_Cursor_"></a>
<a id="Vercel_AI_Mcp_McpEventGap_Cursor"></a>

### Cursor


```csharp
public string Cursor { get; }
```


The fresh cursor.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L168)

<a id="Vercel_AI_Mcp_McpEventGap_Truncated_"></a>
<a id="Vercel_AI_Mcp_McpEventGap_Truncated"></a>

### Truncated


```csharp
public bool Truncated { get; }
```


Always true: the replay was truncated.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L171)

<a id="Vercel_AI_Mcp_McpEventGap_Type_"></a>
<a id="Vercel_AI_Mcp_McpEventGap_Type"></a>

### Type


```csharp
public override string Type { get; }
```


The control type: `gap` or `terminated`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L165)
