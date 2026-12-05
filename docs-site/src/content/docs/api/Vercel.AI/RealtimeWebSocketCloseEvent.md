---
title: "RealtimeWebSocketCloseEvent"
description: "How a socket closed. Maps to CloseEvent."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeWebSocketCloseEvent"
  hidden: true
---

<a id="Vercel_AI_RealtimeWebSocketCloseEvent"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeWebSocketCloseEvent
```


How a socket closed. Maps to `CloseEvent`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebSocket.cs#L55)

## Constructors

<a id="Vercel_AI_RealtimeWebSocketCloseEvent__ctor_"></a>
<a id="Vercel_AI_RealtimeWebSocketCloseEvent__ctor_System_Int32_System_String_System_Boolean_"></a>

### RealtimeWebSocketCloseEvent(int, string, bool)


```csharp
public RealtimeWebSocketCloseEvent(int code, string reason = "", bool wasClean = true)
```


Creates a close event.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `code` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `reason` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `wasClean` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebSocket.cs#L58)

## Properties

<a id="Vercel_AI_RealtimeWebSocketCloseEvent_Code_"></a>
<a id="Vercel_AI_RealtimeWebSocketCloseEvent_Code"></a>

### Code


```csharp
public int Code { get; }
```


The close code.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebSocket.cs#L66)

<a id="Vercel_AI_RealtimeWebSocketCloseEvent_Reason_"></a>
<a id="Vercel_AI_RealtimeWebSocketCloseEvent_Reason"></a>

### Reason


```csharp
public string Reason { get; }
```


The close reason.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebSocket.cs#L69)

<a id="Vercel_AI_RealtimeWebSocketCloseEvent_WasClean_"></a>
<a id="Vercel_AI_RealtimeWebSocketCloseEvent_WasClean"></a>

### WasClean


```csharp
public bool WasClean { get; }
```


Whether the close handshake completed.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeWebSocket.cs#L72)
