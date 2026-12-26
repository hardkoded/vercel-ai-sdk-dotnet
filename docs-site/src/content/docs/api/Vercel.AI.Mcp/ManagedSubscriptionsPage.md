---
title: "ManagedSubscriptionsPage"
description: "A page of ListSubscriptionsAsync(ManagedListSubscriptionsInput, CancellationToken)."
editUrl: false
prev: false
next: false
sidebar:
  label: "ManagedSubscriptionsPage"
  hidden: true
---

<a id="Vercel_AI_Mcp_ManagedSubscriptionsPage"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class ManagedSubscriptionsPage
```


A page of [ListSubscriptionsAsync(ManagedListSubscriptionsInput, CancellationToken)](/api/Vercel.AI.Mcp/IMcpEventOperations/#Vercel_AI_Mcp_IMcpEventOperations_ListSubscriptionsAsync_Vercel_AI_Mcp_ManagedListSubscriptionsInput_System_Threading_CancellationToken_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L99)

## Properties

<a id="Vercel_AI_Mcp_ManagedSubscriptionsPage_NextCursor_"></a>
<a id="Vercel_AI_Mcp_ManagedSubscriptionsPage_NextCursor"></a>

### NextCursor


```csharp
public string? NextCursor { get; set; }
```


The cursor of the next page, if there is one.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L105)

<a id="Vercel_AI_Mcp_ManagedSubscriptionsPage_Subscriptions_"></a>
<a id="Vercel_AI_Mcp_ManagedSubscriptionsPage_Subscriptions"></a>

### Subscriptions


```csharp
public IReadOnlyList<ManagedSubscription> Subscriptions { get; set; }
```


The subscriptions of the page.

**Value:** [IReadOnlyList&lt;ManagedSubscription&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L102)
