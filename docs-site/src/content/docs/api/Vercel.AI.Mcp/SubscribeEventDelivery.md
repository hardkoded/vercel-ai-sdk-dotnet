---
title: "SubscribeEventDelivery"
description: "The webhook delivery of SubscribeEventOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "SubscribeEventDelivery"
  hidden: true
---

<a id="Vercel_AI_Mcp_SubscribeEventDelivery"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class SubscribeEventDelivery
```


The webhook delivery of [SubscribeEventOptions](/api/Vercel.AI.Mcp/SubscribeEventOptions/).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L475)

## Properties

<a id="Vercel_AI_Mcp_SubscribeEventDelivery_AllowInsecureLocalhost_"></a>
<a id="Vercel_AI_Mcp_SubscribeEventDelivery_AllowInsecureLocalhost"></a>

### AllowInsecureLocalhost


```csharp
public bool AllowInsecureLocalhost { get; set; }
```


Development only: allow HTTP callbacks to literal loopback addresses.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L484)

<a id="Vercel_AI_Mcp_SubscribeEventDelivery_Mode_"></a>
<a id="Vercel_AI_Mcp_SubscribeEventDelivery_Mode"></a>

### Mode


```csharp
public string Mode { get; set; }
```


The delivery mode. Only `webhook` is supported.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L478)

<a id="Vercel_AI_Mcp_SubscribeEventDelivery_Secret_"></a>
<a id="Vercel_AI_Mcp_SubscribeEventDelivery_Secret"></a>

### Secret


```csharp
public string? Secret { get; set; }
```


Generated securely when omitted; persisted before the subscribe request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L487)

<a id="Vercel_AI_Mcp_SubscribeEventDelivery_Url_"></a>
<a id="Vercel_AI_Mcp_SubscribeEventDelivery_Url"></a>

### Url


```csharp
public string Url { get; set; }
```


HTTPS callback served by [Create(McpEventWebhookOptions)](/api/Vercel.AI.Mcp/McpEventWebhook/#Vercel_AI_Mcp_McpEventWebhook_Create_Vercel_AI_Mcp_McpEventWebhookOptions_) before subscribing.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L481)
