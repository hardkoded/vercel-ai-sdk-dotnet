---
title: "McpEventDelivered"
description: "The arguments of OnEvent."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventDelivered"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventDelivered"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventDelivered
```


The arguments of [OnEvent](/api/Vercel.AI.Mcp/McpEventWebhookOptions/#Vercel_AI_Mcp_McpEventWebhookOptions_OnEvent).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L31)

## Constructors

<a id="Vercel_AI_Mcp_McpEventDelivered__ctor_"></a>
<a id="Vercel_AI_Mcp_McpEventDelivered__ctor_Vercel_AI_Mcp_McpEventSubscriptionInfo_Vercel_AI_Mcp_McpEvent_"></a>

### McpEventDelivered(McpEventSubscriptionInfo, McpEvent)


```csharp
public McpEventDelivered(McpEventSubscriptionInfo subscription, McpEvent @event)
```


Creates the arguments.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `subscription` | [McpEventSubscriptionInfo](/api/Vercel.AI.Mcp/McpEventSubscriptionInfo/) |  |
| `event` | [McpEvent](/api/Vercel.AI.Mcp/McpEvent/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L34)

## Properties

<a id="Vercel_AI_Mcp_McpEventDelivered_Event_"></a>
<a id="Vercel_AI_Mcp_McpEventDelivered_Event"></a>

### Event


```csharp
public McpEvent Event { get; }
```


The event.

**Value:** [McpEvent](/api/Vercel.AI.Mcp/McpEvent/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L44)

<a id="Vercel_AI_Mcp_McpEventDelivered_Subscription_"></a>
<a id="Vercel_AI_Mcp_McpEventDelivered_Subscription"></a>

### Subscription


```csharp
public McpEventSubscriptionInfo Subscription { get; }
```


The subscription.

**Value:** [McpEventSubscriptionInfo](/api/Vercel.AI.Mcp/McpEventSubscriptionInfo/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L41)
