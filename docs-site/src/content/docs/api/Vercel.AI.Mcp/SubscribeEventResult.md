---
title: "SubscribeEventResult"
description: "The result of events/subscribe. Maps to SubscribeEventResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "SubscribeEventResult"
  hidden: true
---

<a id="Vercel_AI_Mcp_SubscribeEventResult"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class SubscribeEventResult
```


The result of `events/subscribe`. Maps to `SubscribeEventResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L106)

## Properties

<a id="Vercel_AI_Mcp_SubscribeEventResult_Cursor_"></a>
<a id="Vercel_AI_Mcp_SubscribeEventResult_Cursor"></a>

### Cursor


```csharp
public string? Cursor { get; set; }
```


The replay cursor. Null when the server sent none.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L115)

<a id="Vercel_AI_Mcp_SubscribeEventResult_Id_"></a>
<a id="Vercel_AI_Mcp_SubscribeEventResult_Id"></a>

### Id


```csharp
public string Id { get; set; }
```


The subscription ID the server derived. Not empty.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L109)

<a id="Vercel_AI_Mcp_SubscribeEventResult_RefreshBefore_"></a>
<a id="Vercel_AI_Mcp_SubscribeEventResult_RefreshBefore"></a>

### RefreshBefore


```csharp
public string? RefreshBefore { get; set; }
```


When the subscription must be refreshed, as an ISO 8601 date time with offset. Null when it never expires.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L112)

<a id="Vercel_AI_Mcp_SubscribeEventResult_Truncated_"></a>
<a id="Vercel_AI_Mcp_SubscribeEventResult_Truncated"></a>

### Truncated


```csharp
public bool Truncated { get; set; }
```


Whether events were dropped before the cursor.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L118)
