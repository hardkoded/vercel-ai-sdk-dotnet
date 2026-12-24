---
title: "GatewayAsyncJobWebhookDataBase"
description: "Job fields of an AI Gateway webhook event. Maps to GatewayAsyncJobWebhookDataBase."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayAsyncJobWebhookDataBase"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayAsyncJobWebhookDataBase"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayAsyncJobWebhookDataBase
```


Job fields of an AI Gateway webhook event. Maps to `GatewayAsyncJobWebhookDataBase`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L36)

## Properties

<a id="Vercel_AI_Gateway_GatewayAsyncJobWebhookDataBase_CompletedAt_"></a>
<a id="Vercel_AI_Gateway_GatewayAsyncJobWebhookDataBase_CompletedAt"></a>

### CompletedAt


```csharp
public long? CompletedAt { get; }
```


Completion time in Unix milliseconds.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L56)

<a id="Vercel_AI_Gateway_GatewayAsyncJobWebhookDataBase_CreatedAt_"></a>
<a id="Vercel_AI_Gateway_GatewayAsyncJobWebhookDataBase_CreatedAt"></a>

### CreatedAt


```csharp
public long? CreatedAt { get; }
```


Creation time in Unix milliseconds.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L53)

<a id="Vercel_AI_Gateway_GatewayAsyncJobWebhookDataBase_Error_"></a>
<a id="Vercel_AI_Gateway_GatewayAsyncJobWebhookDataBase_Error"></a>

### Error


```csharp
public GatewayWebhookError? Error { get; }
```


Failure details of a `failed` job.

**Value:** [GatewayWebhookError](/api/Vercel.AI.Gateway/GatewayWebhookError/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L59)

<a id="Vercel_AI_Gateway_GatewayAsyncJobWebhookDataBase_JobId_"></a>
<a id="Vercel_AI_Gateway_GatewayAsyncJobWebhookDataBase_JobId"></a>

### JobId


```csharp
public string JobId { get; }
```


Job id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L44)

<a id="Vercel_AI_Gateway_GatewayAsyncJobWebhookDataBase_ModelId_"></a>
<a id="Vercel_AI_Gateway_GatewayAsyncJobWebhookDataBase_ModelId"></a>

### ModelId


```csharp
public string? ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L50)

<a id="Vercel_AI_Gateway_GatewayAsyncJobWebhookDataBase_Raw_"></a>
<a id="Vercel_AI_Gateway_GatewayAsyncJobWebhookDataBase_Raw"></a>

### Raw


```csharp
public JsonElement Raw { get; }
```


The whole JSON object, including fields this type does not name. [Undefined](https://learn.microsoft.com/dotnet/api/system.text.json.jsonvaluekind#system-text-json-jsonvaluekind-undefined) when the event has no `data`.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L41)

<a id="Vercel_AI_Gateway_GatewayAsyncJobWebhookDataBase_Status_"></a>
<a id="Vercel_AI_Gateway_GatewayAsyncJobWebhookDataBase_Status"></a>

### Status


```csharp
public string Status { get; }
```


Terminal job status: `completed`, `failed`, or `cancelled`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L47)
