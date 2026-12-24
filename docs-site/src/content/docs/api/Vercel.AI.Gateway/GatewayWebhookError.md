---
title: "GatewayWebhookError"
description: "Error details of a failed AI Gateway webhook event. Maps to GatewayWebhookError."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayWebhookError"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayWebhookError"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayWebhookError
```


Error details of a failed AI Gateway webhook event. Maps to `GatewayWebhookError`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L18)

## Properties

<a id="Vercel_AI_Gateway_GatewayWebhookError_Code_"></a>
<a id="Vercel_AI_Gateway_GatewayWebhookError_Code"></a>

### Code


```csharp
public string? Code { get; }
```


Error code.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L32)

<a id="Vercel_AI_Gateway_GatewayWebhookError_Message_"></a>
<a id="Vercel_AI_Gateway_GatewayWebhookError_Message"></a>

### Message


```csharp
public string Message { get; }
```


Error message.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L26)

<a id="Vercel_AI_Gateway_GatewayWebhookError_Raw_"></a>
<a id="Vercel_AI_Gateway_GatewayWebhookError_Raw"></a>

### Raw


```csharp
public JsonElement Raw { get; }
```


The whole JSON object, including fields this type does not name.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L23)

<a id="Vercel_AI_Gateway_GatewayWebhookError_Type_"></a>
<a id="Vercel_AI_Gateway_GatewayWebhookError_Type"></a>

### Type


```csharp
public string? Type { get; }
```


Error type.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L29)
