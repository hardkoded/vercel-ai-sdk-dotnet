---
title: "RealtimeModelV4ClientSecretOptions"
description: "Options of DoCreateClientSecretAsync(RealtimeModelV4ClientSecretOptions, CancellationToken). Maps to RealtimeModelV4ClientSecretOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeModelV4ClientSecretOptions"
  hidden: true
---

<a id="Vercel_AI_Provider_RealtimeModelV4ClientSecretOptions"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public sealed class RealtimeModelV4ClientSecretOptions
```


Options of [DoCreateClientSecretAsync(RealtimeModelV4ClientSecretOptions, CancellationToken)](/api/Vercel.AI.Provider/IClientSecretRealtimeModel/#Vercel_AI_Provider_IClientSecretRealtimeModel_DoCreateClientSecretAsync_Vercel_AI_Provider_RealtimeModelV4ClientSecretOptions_System_Threading_CancellationToken_). Maps to `RealtimeModelV4ClientSecretOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4ClientSecret.cs#L8)

## Properties

<a id="Vercel_AI_Provider_RealtimeModelV4ClientSecretOptions_ExpiresAfterSeconds_"></a>
<a id="Vercel_AI_Provider_RealtimeModelV4ClientSecretOptions_ExpiresAfterSeconds"></a>

### ExpiresAfterSeconds


```csharp
public int? ExpiresAfterSeconds { get; init; }
```


Number of seconds until the client secret expires. Maps to `expiresAfterSeconds`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4ClientSecret.cs#L11)

<a id="Vercel_AI_Provider_RealtimeModelV4ClientSecretOptions_SessionConfig_"></a>
<a id="Vercel_AI_Provider_RealtimeModelV4ClientSecretOptions_SessionConfig"></a>

### SessionConfig


```csharp
public RealtimeModelV4SessionConfig? SessionConfig { get; init; }
```


Optional session configuration to embed in the token request. Some providers (for example Google) need the
full session config at token creation time. Maps to `sessionConfig`.

**Value:** [RealtimeModelV4SessionConfig](/api/Vercel.AI.Provider/RealtimeModelV4SessionConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4ClientSecret.cs#L17)
