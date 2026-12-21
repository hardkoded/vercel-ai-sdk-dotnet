---
title: "McpSubscriptionCloseResult"
description: "How a subscription ended. Maps to upstream's MCPSubscriptionCloseResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpSubscriptionCloseResult"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpSubscriptionCloseResult"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpSubscriptionCloseResult
```


How a subscription ended. Maps to upstream's `MCPSubscriptionCloseResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L142)

## Constructors

<a id="Vercel_AI_Mcp_McpSubscriptionCloseResult__ctor_"></a>
<a id="Vercel_AI_Mcp_McpSubscriptionCloseResult__ctor_System_Boolean_System_String_System_Exception_"></a>

### McpSubscriptionCloseResult(bool, string?, Exception?)


```csharp
public McpSubscriptionCloseResult(bool graceful, string? reason = null, Exception? error = null)
```


Creates a result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `graceful` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `reason` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `error` | [Exception](https://learn.microsoft.com/dotnet/api/system.exception) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L145)

## Properties

<a id="Vercel_AI_Mcp_McpSubscriptionCloseResult_Error_"></a>
<a id="Vercel_AI_Mcp_McpSubscriptionCloseResult_Error"></a>

### Error


```csharp
public Exception? Error { get; }
```


The error that ended the subscription, for example a dropped connection.

**Value:** [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L163)

<a id="Vercel_AI_Mcp_McpSubscriptionCloseResult_Graceful_"></a>
<a id="Vercel_AI_Mcp_McpSubscriptionCloseResult_Graceful"></a>

### Graceful


```csharp
public bool Graceful { get; }
```


True when the server ended the subscription with a terminal result.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L157)

<a id="Vercel_AI_Mcp_McpSubscriptionCloseResult_Reason_"></a>
<a id="Vercel_AI_Mcp_McpSubscriptionCloseResult_Reason"></a>

### Reason


```csharp
public string? Reason { get; }
```


Why the subscription ended, when the server cancelled it or the client closed it.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L160)
