---
title: "GatewayWebhookEvent"
description: "Verified AI Gateway webhook event. Maps to GatewayWebhookEvent. A batch event is a GatewayBatchWebhookEvent and a video event is a GatewayVideoWebhookEvent...."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayWebhookEvent"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayWebhookEvent"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public class GatewayWebhookEvent
```


Verified AI Gateway webhook event. Maps to `GatewayWebhookEvent`. A batch event is a
[GatewayBatchWebhookEvent](/api/Vercel.AI.Gateway/GatewayBatchWebhookEvent/) and a video event is a [GatewayVideoWebhookEvent](/api/Vercel.AI.Gateway/GatewayVideoWebhookEvent/).
An event type this version does not know is a plain [GatewayWebhookEvent](./).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [GatewayBatchWebhookEvent](/api/Vercel.AI.Gateway/GatewayBatchWebhookEvent/), [GatewayVideoWebhookEvent](/api/Vercel.AI.Gateway/GatewayVideoWebhookEvent/)

The payload shape is not validated: a missing string is empty and a missing optional field is null.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L71)

## Properties

<a id="Vercel_AI_Gateway_GatewayWebhookEvent_CreatedAt_"></a>
<a id="Vercel_AI_Gateway_GatewayWebhookEvent_CreatedAt"></a>

### CreatedAt


```csharp
public string? CreatedAt { get; }
```


Event creation time as sent by the Gateway.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L82)

<a id="Vercel_AI_Gateway_GatewayWebhookEvent_Data_"></a>
<a id="Vercel_AI_Gateway_GatewayWebhookEvent_Data"></a>

### Data


```csharp
public GatewayAsyncJobWebhookDataBase Data { get; }
```


Job the event is about.

**Value:** [GatewayAsyncJobWebhookDataBase](/api/Vercel.AI.Gateway/GatewayAsyncJobWebhookDataBase/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L85)

<a id="Vercel_AI_Gateway_GatewayWebhookEvent_Raw_"></a>
<a id="Vercel_AI_Gateway_GatewayWebhookEvent_Raw"></a>

### Raw


```csharp
public JsonElement Raw { get; }
```


The whole verified JSON payload.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L76)

<a id="Vercel_AI_Gateway_GatewayWebhookEvent_Type_"></a>
<a id="Vercel_AI_Gateway_GatewayWebhookEvent_Type"></a>

### Type


```csharp
public string Type { get; }
```


Event type, such as `batch.completed`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L79)
