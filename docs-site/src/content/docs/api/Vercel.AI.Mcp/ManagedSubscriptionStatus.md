---
title: "ManagedSubscriptionStatus"
description: "The state of a ManagedSubscription."
editUrl: false
prev: false
next: false
sidebar:
  label: "ManagedSubscriptionStatus"
  hidden: true
---

<a id="Vercel_AI_Mcp_ManagedSubscriptionStatus"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public enum ManagedSubscriptionStatus
```


The state of a [ManagedSubscription](/api/Vercel.AI.Mcp/ManagedSubscription/).

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L10)

## Fields

<a id="Vercel_AI_Mcp_ManagedSubscriptionStatus_Active"></a>

### Active


```csharp
Active = 1
```


The watch is active.

**Value:** [ManagedSubscriptionStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L16)

<a id="Vercel_AI_Mcp_ManagedSubscriptionStatus_Expired"></a>

### Expired


```csharp
Expired = 4
```


The watch expired.

**Value:** [ManagedSubscriptionStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L25)

<a id="Vercel_AI_Mcp_ManagedSubscriptionStatus_Failed"></a>

### Failed


```csharp
Failed = 5
```


The watch failed.

**Value:** [ManagedSubscriptionStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L28)

<a id="Vercel_AI_Mcp_ManagedSubscriptionStatus_NeedsAuth"></a>

### NeedsAuth


```csharp
NeedsAuth = 2
```


The watch needs new authorization.

**Value:** [ManagedSubscriptionStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L19)

<a id="Vercel_AI_Mcp_ManagedSubscriptionStatus_Pending"></a>

### Pending


```csharp
Pending = 0
```


The backend is still provisioning the watch.

**Value:** [ManagedSubscriptionStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L13)

<a id="Vercel_AI_Mcp_ManagedSubscriptionStatus_Stopped"></a>

### Stopped


```csharp
Stopped = 3
```


The watch was stopped.

**Value:** [ManagedSubscriptionStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L22)
