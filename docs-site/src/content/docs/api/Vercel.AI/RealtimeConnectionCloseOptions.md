---
title: "RealtimeConnectionCloseOptions"
description: "The options of CloseAsync(RealtimeConnectionCloseOptions). Maps to close({ timeoutMs })."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeConnectionCloseOptions"
  hidden: true
---

<a id="Vercel_AI_RealtimeConnectionCloseOptions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeConnectionCloseOptions
```


The options of [CloseAsync(RealtimeConnectionCloseOptions)](/api/Vercel.AI/RealtimeConnection/#Vercel_AI_RealtimeConnection_CloseAsync_Vercel_AI_RealtimeConnectionCloseOptions_). Maps to `close({ timeoutMs })`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ConnectRealtime.cs#L52)

## Properties

<a id="Vercel_AI_RealtimeConnectionCloseOptions_TimeoutMs_"></a>
<a id="Vercel_AI_RealtimeConnectionCloseOptions_TimeoutMs"></a>

### TimeoutMs


```csharp
public int TimeoutMs { get; init; }
```


The time to wait, including queued sends. Defaults to 15 seconds. Maps to `timeoutMs`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/ConnectRealtime.cs#L55)
