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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/RealtimeModelV4Client.cs#L15)
