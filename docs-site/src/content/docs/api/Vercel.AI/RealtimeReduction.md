---
title: "RealtimeReduction"
description: "The result of ReduceServerEventAsync(RealtimeState, RealtimeModelV4ServerEvent)."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeReduction"
  hidden: true
---

<a id="Vercel_AI_RealtimeReduction"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeReduction
```


The result of [ReduceServerEventAsync(RealtimeState, RealtimeModelV4ServerEvent)](/api/Vercel.AI/RealtimeEventReducer/#Vercel_AI_RealtimeEventReducer_ReduceServerEventAsync_Vercel_AI_RealtimeState_Vercel_AI_Provider_RealtimeModelV4ServerEvent_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L110)

## Constructors

<a id="Vercel_AI_RealtimeReduction__ctor_"></a>
<a id="Vercel_AI_RealtimeReduction__ctor_Vercel_AI_RealtimeState_System_Collections_Generic_IReadOnlyList_Vercel_AI_RealtimeReducerEffect__"></a>

### `RealtimeReduction(RealtimeState, IReadOnlyList<RealtimeReducerEffect>)`


```csharp
public RealtimeReduction(RealtimeState state, IReadOnlyList<RealtimeReducerEffect> effects)
```


Creates a reduction.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `state` | [RealtimeState](/api/Vercel.AI/RealtimeState/) |  |
| `effects` | [IReadOnlyList&lt;RealtimeReducerEffect&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L113)

## Properties

<a id="Vercel_AI_RealtimeReduction_Effects_"></a>
<a id="Vercel_AI_RealtimeReduction_Effects"></a>

### Effects


```csharp
public IReadOnlyList<RealtimeReducerEffect> Effects { get; }
```


The effects to run.

**Value:** [IReadOnlyList&lt;RealtimeReducerEffect&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L123)

<a id="Vercel_AI_RealtimeReduction_State_"></a>
<a id="Vercel_AI_RealtimeReduction_State"></a>

### State


```csharp
public RealtimeState State { get; }
```


The next state.

**Value:** [RealtimeState](/api/Vercel.AI/RealtimeState/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L120)
