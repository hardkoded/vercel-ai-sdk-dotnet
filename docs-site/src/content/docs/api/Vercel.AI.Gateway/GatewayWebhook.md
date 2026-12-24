---
title: "GatewayWebhook"
description: "Verifies AI Gateway webhook deliveries. Maps to gateway-webhook.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayWebhook"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayWebhook"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public static class GatewayWebhook
```


Verifies AI Gateway webhook deliveries. Maps to `gateway-webhook.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L139)

## Methods

<a id="Vercel_AI_Gateway_GatewayWebhook_VerifyGatewayWebhookAsync_"></a>
<a id="Vercel_AI_Gateway_GatewayWebhook_VerifyGatewayWebhookAsync_Vercel_AI_Gateway_VerifyGatewayWebhookOptions_System_Threading_CancellationToken_"></a>

### VerifyGatewayWebhookAsync(VerifyGatewayWebhookOptions, CancellationToken)


```csharp
public static Task<GatewayWebhookEvent> VerifyGatewayWebhookAsync(VerifyGatewayWebhookOptions options, CancellationToken cancellationToken = default)
```


Checks the `x-ai-gateway-signature` header (`t=<unix seconds>,v1=<hex>`) against a
size-bounded raw request body with HMAC-SHA256, enforces the timestamp tolerance, and parses the payload.
Maps to `verifyGatewayWebhook`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [VerifyGatewayWebhookOptions](/api/Vercel.AI.Gateway/VerifyGatewayWebhookOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;GatewayWebhookEvent&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

**Exceptions**

| Type | Condition |
| --- | --- |
| [GatewayWebhookVerificationError](/api/Vercel.AI.Gateway/GatewayWebhookVerificationError/) | Verification failed. [StatusCode](/api/Vercel.AI.Gateway/GatewayError/#Vercel_AI_Gateway_GatewayError_StatusCode) is 401 for a signature or timestamp failure, 413 for an oversized body, and 400 for a body that was already read or is malformed. A consumed forward-only body without `Content-Length` reads as empty, so it fails with 401. |
| [InvalidArgumentError](/api/Vercel.AI.Util/InvalidArgumentError/) | An option is invalid. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L156)
