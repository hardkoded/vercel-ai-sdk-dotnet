---
title: "CartesiaRealtimeClientSecret"
description: "A realtime client secret. Maps to RealtimeModelV4ClientSecretResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "CartesiaRealtimeClientSecret"
  hidden: true
---

<a id="Vercel_AI_Cartesia_CartesiaRealtimeClientSecret"></a>

Namespace: [Vercel.AI.Cartesia](/api/Vercel.AI.Cartesia/)


```csharp
public sealed class CartesiaRealtimeClientSecret
```


A realtime client secret. Maps to `RealtimeModelV4ClientSecretResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L15)

## Constructors

<a id="Vercel_AI_Cartesia_CartesiaRealtimeClientSecret__ctor_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeClientSecret__ctor_System_String_System_String_System_Nullable_System_Int64__"></a>

### CartesiaRealtimeClientSecret(string, string, long?)


```csharp
public CartesiaRealtimeClientSecret(string token, string url, long? expiresAt)
```


Creates a client secret.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `token` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `expiresAt` | [long?](https://learn.microsoft.com/dotnet/api/system.int64) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L18)

## Properties

<a id="Vercel_AI_Cartesia_CartesiaRealtimeClientSecret_ExpiresAt_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeClientSecret_ExpiresAt"></a>

### ExpiresAt


```csharp
public long? ExpiresAt { get; }
```


Expiry as unix seconds, when the caller asked for one.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L32)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeClientSecret_Token_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeClientSecret_Token"></a>

### Token


```csharp
public string Token { get; }
```


Short-lived, STT-scoped access token.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L26)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeClientSecret_Url_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeClientSecret_Url"></a>

### Url


```csharp
public string Url { get; }
```


WebSocket URL, without the token.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaRealtimeModel.cs#L29)
