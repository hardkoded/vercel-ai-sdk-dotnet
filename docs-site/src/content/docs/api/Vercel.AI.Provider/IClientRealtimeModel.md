---
title: "IClientRealtimeModel"
description: "The client-side codec of a realtime model. Maps to parseServerEvent, createServerEventParser, serializeClientEvent and getHealthCheckResponse of RealtimeMode..."
editUrl: false
prev: false
next: false
sidebar:
  label: "IClientRealtimeModel"
  hidden: true
---

<a id="Vercel_AI_Provider_IClientRealtimeModel"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public interface IClientRealtimeModel : IRealtimeModel
```


The client-side codec of a realtime model. Maps to `parseServerEvent`, `createServerEventParser`,
`serializeClientEvent` and `getHealthCheckResponse` of `RealtimeModelV4`. It is a separate
interface because `netstandard2.0` has no default interface members.

**Derived:** [CartesiaRealtimeModel](/api/Vercel.AI.Cartesia/CartesiaRealtimeModel/), [GatewayRealtimeModel](/api/Vercel.AI.Gateway/GatewayRealtimeModel/), [GatewayRealtimeModelLive](/api/Vercel.AI.Gateway/GatewayRealtimeModelLive/), [GoogleInteractionsRealtimeModel](/api/Vercel.AI.Google/GoogleInteractionsRealtimeModel/), [GoogleRealtimeModel](/api/Vercel.AI.Google/GoogleRealtimeModel/), [MetaRealtimeModel](/api/Vercel.AI.Meta/MetaRealtimeModel/), [MistralRealtimeModel](/api/Vercel.AI.Mistral/MistralRealtimeModel/), [OpenAIRealtimeModel](/api/Vercel.AI.OpenAI/OpenAIRealtimeModel/), [OpenAIRealtimeModelLive](/api/Vercel.AI.OpenAI/OpenAIRealtimeModelLive/), [XaiRealtimeModel](/api/Vercel.AI.Xai/XaiRealtimeModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4Client.cs#L15)
