---
title: "RealtimeConnectOptions"
description: "Arguments of Connect(RealtimeConnectOptions). Maps to connect options."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeConnectOptions"
  hidden: true
---

<a id="Vercel_AI_RealtimeConnectOptions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeConnectOptions
```


Arguments of [Connect(RealtimeConnectOptions)](/api/Vercel.AI/AbstractRealtimeSession/#Vercel_AI_AbstractRealtimeSession_Connect_Vercel_AI_RealtimeConnectOptions_). Maps to `connect` options.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L70)

## Properties

<a id="Vercel_AI_RealtimeConnectOptions_Capture_"></a>
<a id="Vercel_AI_RealtimeConnectOptions_Capture"></a>

### Capture


```csharp
public bool? Capture { get; init; }
```


Whether to capture. Maps to `capture`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L76)

<a id="Vercel_AI_RealtimeConnectOptions_Stream_"></a>
<a id="Vercel_AI_RealtimeConnectOptions_Stream"></a>

### Stream


```csharp
public RealtimeModelV4MediaStream? Stream { get; init; }
```


A caller-owned media stream. Maps to `stream`.

**Value:** [RealtimeModelV4MediaStream](/api/Vercel.AI.Provider/RealtimeModelV4MediaStream/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L73)
