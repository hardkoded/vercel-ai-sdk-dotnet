---
title: "RealtimeCommand"
description: "The command a RealtimeCommandTracker completed."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeCommand"
  hidden: true
---

<a id="Vercel_AI_RealtimeCommand"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeCommand
```


The command a [RealtimeCommandTracker](/api/Vercel.AI/RealtimeCommandTracker/) completed.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeCommandTracker.cs#L11)

## Constructors

<a id="Vercel_AI_RealtimeCommand__ctor_"></a>
<a id="Vercel_AI_RealtimeCommand__ctor_System_Nullable_System_Boolean__"></a>

### RealtimeCommand(bool?)


```csharp
public RealtimeCommand(bool? muted)
```


Creates a completed command.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `muted` | [bool?](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeCommandTracker.cs#L14)

## Properties

<a id="Vercel_AI_RealtimeCommand_Muted_"></a>
<a id="Vercel_AI_RealtimeCommand_Muted"></a>

### Muted


```csharp
public bool? Muted { get; }
```


The mute state the command asked for, or null when it is not a mute command.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeCommandTracker.cs#L20)
