---
title: "RealtimeToolCallArgs"
description: "The argument of onToolCall. Maps to { toolCall }."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeToolCallArgs"
  hidden: true
---

<a id="Vercel_AI_RealtimeToolCallArgs"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeToolCallArgs
```


The argument of `onToolCall`. Maps to `{ toolCall }`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L55)

## Constructors

<a id="Vercel_AI_RealtimeToolCallArgs__ctor_"></a>
<a id="Vercel_AI_RealtimeToolCallArgs__ctor_Vercel_AI_RealtimeToolCall_"></a>

### RealtimeToolCallArgs(RealtimeToolCall)


```csharp
public RealtimeToolCallArgs(RealtimeToolCall toolCall)
```


Creates the argument.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `toolCall` | [RealtimeToolCall](/api/Vercel.AI/RealtimeToolCall/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L58)

## Properties

<a id="Vercel_AI_RealtimeToolCallArgs_ToolCall_"></a>
<a id="Vercel_AI_RealtimeToolCallArgs_ToolCall"></a>

### ToolCall


```csharp
public RealtimeToolCall ToolCall { get; }
```


The requested call. Maps to `toolCall`.

**Value:** [RealtimeToolCall](/api/Vercel.AI/RealtimeToolCall/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L64)
