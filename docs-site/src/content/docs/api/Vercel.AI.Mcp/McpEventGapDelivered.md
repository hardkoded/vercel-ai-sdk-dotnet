---
title: "McpEventGapDelivered"
description: "The arguments of OnGap."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventGapDelivered"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventGapDelivered"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventGapDelivered
```


The arguments of [OnGap](/api/Vercel.AI.Mcp/McpEventWebhookOptions/#Vercel_AI_Mcp_McpEventWebhookOptions_OnGap).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L48)

## Constructors

<a id="Vercel_AI_Mcp_McpEventGapDelivered__ctor_"></a>
<a id="Vercel_AI_Mcp_McpEventGapDelivered__ctor_Vercel_AI_Mcp_McpEventSubscriptionInfo_System_String_Vercel_AI_Mcp_McpEventGap_"></a>

### McpEventGapDelivered(McpEventSubscriptionInfo, string, McpEventGap)


```csharp
public McpEventGapDelivered(McpEventSubscriptionInfo subscription, string messageId, McpEventGap gap)
```


Creates the arguments.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `subscription` | [McpEventSubscriptionInfo](/api/Vercel.AI.Mcp/McpEventSubscriptionInfo/) |  |
| `messageId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `gap` | [McpEventGap](/api/Vercel.AI.Mcp/McpEventGap/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L51)

## Properties

<a id="Vercel_AI_Mcp_McpEventGapDelivered_Gap_"></a>
<a id="Vercel_AI_Mcp_McpEventGapDelivered_Gap"></a>

### Gap


```csharp
public McpEventGap Gap { get; }
```


The gap.

**Value:** [McpEventGap](/api/Vercel.AI.Mcp/McpEventGap/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L69)

<a id="Vercel_AI_Mcp_McpEventGapDelivered_MessageId_"></a>
<a id="Vercel_AI_Mcp_McpEventGapDelivered_MessageId"></a>

### MessageId


```csharp
public string MessageId { get; }
```


The `webhook-id` of the delivery.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L66)

<a id="Vercel_AI_Mcp_McpEventGapDelivered_Subscription_"></a>
<a id="Vercel_AI_Mcp_McpEventGapDelivered_Subscription"></a>

### Subscription


```csharp
public McpEventSubscriptionInfo Subscription { get; }
```


The subscription.

**Value:** [McpEventSubscriptionInfo](/api/Vercel.AI.Mcp/McpEventSubscriptionInfo/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L63)
