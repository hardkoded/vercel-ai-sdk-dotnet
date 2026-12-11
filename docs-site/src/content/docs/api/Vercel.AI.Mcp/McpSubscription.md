---
title: "McpSubscription"
description: "An acknowledged subscriptions/listen subscription. Maps to upstream's MCPSubscription."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpSubscription"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpSubscription"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpSubscription
```


An acknowledged `subscriptions/listen` subscription. Maps to upstream's `MCPSubscription`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L167)

## Properties

<a id="Vercel_AI_Mcp_McpSubscription_Closed_"></a>
<a id="Vercel_AI_Mcp_McpSubscription_Closed"></a>

### Closed


```csharp
public Task<McpSubscriptionCloseResult> Closed { get; }
```


Completes when the subscription ends, with how it ended. It never faults.

**Value:** [Task&lt;McpSubscriptionCloseResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L191)

<a id="Vercel_AI_Mcp_McpSubscription_Id_"></a>
<a id="Vercel_AI_Mcp_McpSubscription_Id"></a>

### Id


```csharp
public int Id { get; }
```


The JSON-RPC id of the `subscriptions/listen` request, which is the `subscriptionId` of its notifications.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L185)

<a id="Vercel_AI_Mcp_McpSubscription_Notifications_"></a>
<a id="Vercel_AI_Mcp_McpSubscription_Notifications"></a>

### Notifications


```csharp
public McpSubscriptionFilter Notifications { get; }
```


The subset of the requested notifications the server agreed to honor.

**Value:** [McpSubscriptionFilter](/api/Vercel.AI.Mcp/McpSubscriptionFilter/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L188)

## Methods

<a id="Vercel_AI_Mcp_McpSubscription_CloseAsync_"></a>
<a id="Vercel_AI_Mcp_McpSubscription_CloseAsync"></a>

### CloseAsync()


```csharp
public Task CloseAsync()
```


Closes the subscription. It closes the HTTP stream, or sends `notifications/cancelled` on a transport that does.
Calling it again is harmless. Maps to `close`.

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L197)
