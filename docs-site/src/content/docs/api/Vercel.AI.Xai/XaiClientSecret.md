---
title: "XaiClientSecret"
description: "Client secret returned by /realtime/client_secrets."
editUrl: false
prev: false
next: false
sidebar:
  label: "XaiClientSecret"
  hidden: true
---

<a id="Vercel_AI_Xai_XaiClientSecret"></a>

Namespace: [Vercel.AI.Xai](/api/Vercel.AI.Xai/)


```csharp
public sealed class XaiClientSecret : RealtimeModelV4ClientSecretResult
```


Client secret returned by `/realtime/client_secrets`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [RealtimeModelV4ClientSecretResult](/api/Vercel.AI.Provider/RealtimeModelV4ClientSecretResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiRealtimeModel.cs#L13)

## Constructors

<a id="Vercel_AI_Xai_XaiClientSecret__ctor_"></a>
<a id="Vercel_AI_Xai_XaiClientSecret__ctor_System_String_System_String_System_Nullable_System_Int64__"></a>

### XaiClientSecret(string, string, long?)


```csharp
public XaiClientSecret(string token, string url, long? expiresAt)
```


Creates a client secret.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `token` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `expiresAt` | [long?](https://learn.microsoft.com/dotnet/api/system.int64) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiRealtimeModel.cs#L16)
