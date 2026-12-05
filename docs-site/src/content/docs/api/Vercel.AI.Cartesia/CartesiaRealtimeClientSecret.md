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
public sealed class CartesiaRealtimeClientSecret : RealtimeModelV4ClientSecretResult
```


A realtime client secret. Maps to `RealtimeModelV4ClientSecretResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [RealtimeModelV4ClientSecretResult](/api/Vercel.AI.Provider/RealtimeModelV4ClientSecretResult/)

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
