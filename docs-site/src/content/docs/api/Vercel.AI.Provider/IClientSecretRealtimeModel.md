---
title: "IClientSecretRealtimeModel"
description: "A realtime model that can create an ephemeral client secret for browser-side WebSocket connections. Maps to the optional RealtimeModelV4.doCreateClientSecret..."
editUrl: false
prev: false
next: false
sidebar:
  label: "IClientSecretRealtimeModel"
  hidden: true
---

<a id="Vercel_AI_Provider_IClientSecretRealtimeModel"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public interface IClientSecretRealtimeModel : IRealtimeModel
```


A realtime model that can create an ephemeral client secret for browser-side WebSocket connections. Maps to the
optional `RealtimeModelV4.doCreateClientSecret`. It is a separate interface because `netstandard2.0`
has no default interface members.

**Derived:** [CartesiaRealtimeModel](/api/Vercel.AI.Cartesia/CartesiaRealtimeModel/), [GatewayRealtimeModel](/api/Vercel.AI.Gateway/GatewayRealtimeModel/), [GatewayRealtimeModelLive](/api/Vercel.AI.Gateway/GatewayRealtimeModelLive/), [GoogleRealtimeModel](/api/Vercel.AI.Google/GoogleRealtimeModel/), [OpenAIRealtimeModel](/api/Vercel.AI.OpenAI/OpenAIRealtimeModel/), [XaiRealtimeModel](/api/Vercel.AI.Xai/XaiRealtimeModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4ClientSecret.cs#L46)
