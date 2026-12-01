---
title: "RealtimeToolOutputResult"
description: "The result of JsonElement)."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeToolOutputResult"
  hidden: true
---

<a id="Vercel_AI_RealtimeToolOutputResult"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeToolOutputResult
```


The result of `JsonElement)`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L126)

## Constructors

<a id="Vercel_AI_RealtimeToolOutputResult__ctor_"></a>
<a id="Vercel_AI_RealtimeToolOutputResult__ctor_Vercel_AI_RealtimeState_Vercel_AI_RealtimeToolOutput_"></a>

### RealtimeToolOutputResult(RealtimeState, RealtimeToolOutput)


```csharp
public RealtimeToolOutputResult(RealtimeState state, RealtimeToolOutput output)
```


Creates a result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `state` | [RealtimeState](/api/Vercel.AI/RealtimeState/) |  |
| `output` | [RealtimeToolOutput](/api/Vercel.AI/RealtimeToolOutput/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L129)

## Properties

<a id="Vercel_AI_RealtimeToolOutputResult_Output_"></a>
<a id="Vercel_AI_RealtimeToolOutputResult_Output"></a>

### Output


```csharp
public RealtimeToolOutput Output { get; }
```


The output to send to the model.

**Value:** [RealtimeToolOutput](/api/Vercel.AI/RealtimeToolOutput/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L139)

<a id="Vercel_AI_RealtimeToolOutputResult_State_"></a>
<a id="Vercel_AI_RealtimeToolOutputResult_State"></a>

### State


```csharp
public RealtimeState State { get; }
```


The next state.

**Value:** [RealtimeState](/api/Vercel.AI/RealtimeState/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L136)
