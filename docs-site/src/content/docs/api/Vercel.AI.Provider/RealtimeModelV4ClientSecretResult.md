---
title: "RealtimeModelV4ClientSecretResult"
description: "A client secret and the WebSocket URL to open with it. Maps to RealtimeModelV4ClientSecretResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeModelV4ClientSecretResult"
  hidden: true
---

<a id="Vercel_AI_Provider_RealtimeModelV4ClientSecretResult"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public class RealtimeModelV4ClientSecretResult
```


A client secret and the WebSocket URL to open with it. Maps to `RealtimeModelV4ClientSecretResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [CartesiaRealtimeClientSecret](/api/Vercel.AI.Cartesia/CartesiaRealtimeClientSecret/), [GatewayRealtimeClientSecret](/api/Vercel.AI.Gateway/GatewayRealtimeClientSecret/), [GoogleRealtimeClientSecret](/api/Vercel.AI.Google/GoogleRealtimeClientSecret/), [OpenAIRealtimeClientSecret](/api/Vercel.AI.OpenAI/OpenAIRealtimeClientSecret/), [XaiClientSecret](/api/Vercel.AI.Xai/XaiClientSecret/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4ClientSecret.cs#L21)

## Constructors

<a id="Vercel_AI_Provider_RealtimeModelV4ClientSecretResult__ctor_"></a>
<a id="Vercel_AI_Provider_RealtimeModelV4ClientSecretResult__ctor_System_String_System_String_System_Nullable_System_Int64__"></a>

### RealtimeModelV4ClientSecretResult(string, string, long?)


```csharp
public RealtimeModelV4ClientSecretResult(string token, string url, long? expiresAt = null)
```


Creates a client secret result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `token` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `expiresAt` | [long?](https://learn.microsoft.com/dotnet/api/system.int64) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4ClientSecret.cs#L24)

## Properties

<a id="Vercel_AI_Provider_RealtimeModelV4ClientSecretResult_ExpiresAt_"></a>
<a id="Vercel_AI_Provider_RealtimeModelV4ClientSecretResult_ExpiresAt"></a>

### ExpiresAt


```csharp
public long? ExpiresAt { get; }
```


Expiry as unix seconds, when known. Maps to `expiresAt`.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4ClientSecret.cs#L38)

<a id="Vercel_AI_Provider_RealtimeModelV4ClientSecretResult_Token_"></a>
<a id="Vercel_AI_Provider_RealtimeModelV4ClientSecretResult_Token"></a>

### Token


```csharp
public string Token { get; }
```


The short-lived client secret, safe to expose to client code.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4ClientSecret.cs#L32)

<a id="Vercel_AI_Provider_RealtimeModelV4ClientSecretResult_Url_"></a>
<a id="Vercel_AI_Provider_RealtimeModelV4ClientSecretResult_Url"></a>

### Url


```csharp
public string Url { get; }
```


The WebSocket URL to connect to.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4ClientSecret.cs#L35)
