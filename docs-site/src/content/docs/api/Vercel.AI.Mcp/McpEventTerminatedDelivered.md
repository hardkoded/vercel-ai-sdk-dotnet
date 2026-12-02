---
title: "McpEventTerminatedDelivered"
description: "The arguments of OnTerminated."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventTerminatedDelivered"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventTerminatedDelivered"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventTerminatedDelivered
```


The arguments of [OnTerminated](/api/Vercel.AI.Mcp/McpEventWebhookOptions/#Vercel_AI_Mcp_McpEventWebhookOptions_OnTerminated).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L73)

## Constructors

<a id="Vercel_AI_Mcp_McpEventTerminatedDelivered__ctor_"></a>
<a id="Vercel_AI_Mcp_McpEventTerminatedDelivered__ctor_Vercel_AI_Mcp_McpEventSubscriptionInfo_System_String_Vercel_AI_Mcp_McpEventTerminated_"></a>

### McpEventTerminatedDelivered(McpEventSubscriptionInfo, string, McpEventTerminated)


```csharp
public McpEventTerminatedDelivered(McpEventSubscriptionInfo subscription, string messageId, McpEventTerminated termination)
```


Creates the arguments.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `subscription` | [McpEventSubscriptionInfo](/api/Vercel.AI.Mcp/McpEventSubscriptionInfo/) |  |
| `messageId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `termination` | [McpEventTerminated](/api/Vercel.AI.Mcp/McpEventTerminated/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L76)

## Properties

<a id="Vercel_AI_Mcp_McpEventTerminatedDelivered_MessageId_"></a>
<a id="Vercel_AI_Mcp_McpEventTerminatedDelivered_MessageId"></a>

### MessageId


```csharp
public string MessageId { get; }
```


The `webhook-id` of the delivery.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L91)

<a id="Vercel_AI_Mcp_McpEventTerminatedDelivered_Subscription_"></a>
<a id="Vercel_AI_Mcp_McpEventTerminatedDelivered_Subscription"></a>

### Subscription


```csharp
public McpEventSubscriptionInfo Subscription { get; }
```


The subscription.

**Value:** [McpEventSubscriptionInfo](/api/Vercel.AI.Mcp/McpEventSubscriptionInfo/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L88)

<a id="Vercel_AI_Mcp_McpEventTerminatedDelivered_Termination_"></a>
<a id="Vercel_AI_Mcp_McpEventTerminatedDelivered_Termination"></a>

### Termination


```csharp
public McpEventTerminated Termination { get; }
```


The termination.

**Value:** [McpEventTerminated](/api/Vercel.AI.Mcp/McpEventTerminated/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L94)
