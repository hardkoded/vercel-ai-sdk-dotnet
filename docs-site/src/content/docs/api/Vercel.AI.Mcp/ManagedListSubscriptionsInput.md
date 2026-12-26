---
title: "ManagedListSubscriptionsInput"
description: "The input of ListSubscriptionsAsync(ManagedListSubscriptionsInput, CancellationToken)."
editUrl: false
prev: false
next: false
sidebar:
  label: "ManagedListSubscriptionsInput"
  hidden: true
---

<a id="Vercel_AI_Mcp_ManagedListSubscriptionsInput"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class ManagedListSubscriptionsInput
```


The input of [ListSubscriptionsAsync(ManagedListSubscriptionsInput, CancellationToken)](/api/Vercel.AI.Mcp/IMcpEventOperations/#Vercel_AI_Mcp_IMcpEventOperations_ListSubscriptionsAsync_Vercel_AI_Mcp_ManagedListSubscriptionsInput_System_Threading_CancellationToken_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L86)

## Properties

<a id="Vercel_AI_Mcp_ManagedListSubscriptionsInput_Cursor_"></a>
<a id="Vercel_AI_Mcp_ManagedListSubscriptionsInput_Cursor"></a>

### Cursor


```csharp
public string? Cursor { get; set; }
```


The page cursor.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L89)

<a id="Vercel_AI_Mcp_ManagedListSubscriptionsInput_Limit_"></a>
<a id="Vercel_AI_Mcp_ManagedListSubscriptionsInput_Limit"></a>

### Limit


```csharp
public int? Limit { get; set; }
```


The page size.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L92)

<a id="Vercel_AI_Mcp_ManagedListSubscriptionsInput_Status_"></a>
<a id="Vercel_AI_Mcp_ManagedListSubscriptionsInput_Status"></a>

### Status


```csharp
public ManagedSubscriptionStatus? Status { get; set; }
```


Only the subscriptions with this status.

**Value:** `ManagedSubscriptionStatus?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L95)
