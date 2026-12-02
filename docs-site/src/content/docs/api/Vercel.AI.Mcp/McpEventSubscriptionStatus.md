---
title: "McpEventSubscriptionStatus"
description: "The state of a stored subscription."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventSubscriptionStatus"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventSubscriptionStatus"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public enum McpEventSubscriptionStatus
```


The state of a stored subscription.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L248)

## Fields

<a id="Vercel_AI_Mcp_McpEventSubscriptionStatus_Active"></a>

### Active


```csharp
Active = 1
```


The server confirmed the subscription.

**Value:** [McpEventSubscriptionStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L254)

<a id="Vercel_AI_Mcp_McpEventSubscriptionStatus_Pending"></a>

### Pending


```csharp
Pending = 0
```


The server has not confirmed the subscription yet.

**Value:** [McpEventSubscriptionStatus](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L251)
