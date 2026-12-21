---
title: "ICapableRealtimeModel"
description: "A realtime model that declares capabilities. Maps to the optional RealtimeModelV4.capabilities. It is a separate interface because netstandard2.0 has no defa..."
editUrl: false
prev: false
next: false
sidebar:
  label: "ICapableRealtimeModel"
  hidden: true
---

<a id="Vercel_AI_Provider_ICapableRealtimeModel"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public interface ICapableRealtimeModel : IRealtimeModel
```


A realtime model that declares capabilities. Maps to the optional `RealtimeModelV4.capabilities`. It is a
separate interface because `netstandard2.0` has no default interface members.

**Derived:** [GatewayRealtimeModel](/api/Vercel.AI.Gateway/GatewayRealtimeModel/), [GatewayRealtimeModelLive](/api/Vercel.AI.Gateway/GatewayRealtimeModelLive/), [GoogleInteractionsRealtimeModel](/api/Vercel.AI.Google/GoogleInteractionsRealtimeModel/), [GoogleRealtimeModel](/api/Vercel.AI.Google/GoogleRealtimeModel/), [MetaRealtimeModel](/api/Vercel.AI.Meta/MetaRealtimeModel/), [MistralRealtimeModel](/api/Vercel.AI.Mistral/MistralRealtimeModel/), [OpenAIRealtimeModel](/api/Vercel.AI.OpenAI/OpenAIRealtimeModel/), [OpenAIRealtimeModelLive](/api/Vercel.AI.OpenAI/OpenAIRealtimeModelLive/), [XaiRealtimeModel](/api/Vercel.AI.Xai/XaiRealtimeModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4Capabilities.cs#L33)
