---
title: "GatewayRealtimeClientSecret"
description: "A client secret together with the WebSocket URL to open. Maps to RealtimeModelV4ClientSecretResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayRealtimeClientSecret"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayRealtimeClientSecret"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayRealtimeClientSecret : RealtimeModelV4ClientSecretResult
```


A client secret together with the WebSocket URL to open. Maps to `RealtimeModelV4ClientSecretResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [RealtimeModelV4ClientSecretResult](/api/Vercel.AI.Provider/RealtimeModelV4ClientSecretResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayRealtimeModel.cs#L31)

## Constructors

<a id="Vercel_AI_Gateway_GatewayRealtimeClientSecret__ctor_"></a>
<a id="Vercel_AI_Gateway_GatewayRealtimeClientSecret__ctor_System_String_System_String_System_Nullable_System_Int64__"></a>

### GatewayRealtimeClientSecret(string, string, long?)


```csharp
public GatewayRealtimeClientSecret(string token, string url, long? expiresAt = null)
```


Creates a client secret result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `token` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `expiresAt` | [long?](https://learn.microsoft.com/dotnet/api/system.int64) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayRealtimeModel.cs#L34)
