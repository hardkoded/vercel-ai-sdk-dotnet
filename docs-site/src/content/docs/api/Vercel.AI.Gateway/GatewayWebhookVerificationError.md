---
title: "GatewayWebhookVerificationError"
description: "A webhook delivery failed verification: a missing or invalid signature, a stale timestamp, an oversized body, or a malformed payload. It is never retryable."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayWebhookVerificationError"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayWebhookVerificationError"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayWebhookVerificationError : GatewayError, ISerializable
```


A webhook delivery failed verification: a missing or invalid signature, a stale timestamp, an oversized body, or a
malformed payload. It is never retryable.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception) → [AiSdkException](/api/Vercel.AI.Provider/AiSdkException/) → [GatewayError](/api/Vercel.AI.Gateway/GatewayError/)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayErrors.cs#L364)

## Constructors

<a id="Vercel_AI_Gateway_GatewayWebhookVerificationError__ctor_"></a>
<a id="Vercel_AI_Gateway_GatewayWebhookVerificationError__ctor_System_String_System_Int32_System_Exception_"></a>

### GatewayWebhookVerificationError(string?, int, Exception?)


```csharp
public GatewayWebhookVerificationError(string? message = null, int statusCode = 401, Exception? cause = null)
```


Creates a webhook verification error.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `statusCode` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `cause` | [Exception](https://learn.microsoft.com/dotnet/api/system.exception) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayErrors.cs#L367)

## Properties

<a id="Vercel_AI_Gateway_GatewayWebhookVerificationError_Type_"></a>
<a id="Vercel_AI_Gateway_GatewayWebhookVerificationError_Type"></a>

### Type


```csharp
public override string Type { get; }
```


Gateway error type.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayErrors.cs#L375)

## Methods

<a id="Vercel_AI_Gateway_GatewayWebhookVerificationError_IsInstance_"></a>
<a id="Vercel_AI_Gateway_GatewayWebhookVerificationError_IsInstance_System_Exception_"></a>

### IsInstance(Exception?)


```csharp
public static bool IsInstance(Exception? error)
```


True when `error` is this error.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `error` | [Exception](https://learn.microsoft.com/dotnet/api/system.exception) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayErrors.cs#L378)
