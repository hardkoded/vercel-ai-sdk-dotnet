---
title: "ManagedSubscriptionCleanupStatus"
description: "The cleanup state of a stopped ManagedSubscription."
editUrl: false
prev: false
next: false
sidebar:
  label: "ManagedSubscriptionCleanupStatus"
  hidden: true
---

<a id="Vercel_AI_Mcp_ManagedSubscriptionCleanupStatus"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public enum ManagedSubscriptionCleanupStatus
```


The cleanup state of a stopped [ManagedSubscription](/api/Vercel.AI.Mcp/ManagedSubscription/).

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L32)

## Fields

<a id="Vercel_AI_Mcp_ManagedSubscriptionCleanupStatus_Complete"></a>

### Complete


```csharp
Complete = 1
```


Cleanup is complete.

**Value:** [ManagedSubscriptionCleanupStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L38)

<a id="Vercel_AI_Mcp_ManagedSubscriptionCleanupStatus_Exhausted"></a>

### Exhausted


```csharp
Exhausted = 2
```


Cleanup gave up.

**Value:** [ManagedSubscriptionCleanupStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L41)

<a id="Vercel_AI_Mcp_ManagedSubscriptionCleanupStatus_Pending"></a>

### Pending


```csharp
Pending = 0
```


Cleanup is pending.

**Value:** [ManagedSubscriptionCleanupStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L35)
