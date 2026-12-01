---
title: "RealtimeReducerEffect"
description: "An effect the caller must run after a reduction. Maps to RealtimeReducerEffect."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeReducerEffect"
  hidden: true
---

<a id="Vercel_AI_RealtimeReducerEffect"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeReducerEffect
```


An effect the caller must run after a reduction. Maps to `RealtimeReducerEffect`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L54)

## Constructors

<a id="Vercel_AI_RealtimeReducerEffect__ctor_"></a>
<a id="Vercel_AI_RealtimeReducerEffect__ctor_System_String_"></a>

### RealtimeReducerEffect(string)


```csharp
public RealtimeReducerEffect(string type)
```


Creates an effect with a union tag: `play-audio`, `speech-started`, `tool-call` or `error`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `type` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L57)

## Properties

<a id="Vercel_AI_RealtimeReducerEffect_Args_"></a>
<a id="Vercel_AI_RealtimeReducerEffect_Args"></a>

### Args


```csharp
public JsonElement? Args { get; init; }
```


Parsed arguments for `tool-call`.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L78)

<a id="Vercel_AI_RealtimeReducerEffect_CallId_"></a>
<a id="Vercel_AI_RealtimeReducerEffect_CallId"></a>

### CallId


```csharp
public string? CallId { get; init; }
```


Call id for `tool-call`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L72)

<a id="Vercel_AI_RealtimeReducerEffect_Delta_"></a>
<a id="Vercel_AI_RealtimeReducerEffect_Delta"></a>

### Delta


```csharp
public string? Delta { get; init; }
```


Base64 audio for `play-audio`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L69)

<a id="Vercel_AI_RealtimeReducerEffect_Error_"></a>
<a id="Vercel_AI_RealtimeReducerEffect_Error"></a>

### Error


```csharp
public Exception? Error { get; init; }
```


The error for `error`.

**Value:** [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L84)

<a id="Vercel_AI_RealtimeReducerEffect_ItemId_"></a>
<a id="Vercel_AI_RealtimeReducerEffect_ItemId"></a>

### ItemId


```csharp
public string? ItemId { get; init; }
```


Item id for `play-audio`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L66)

<a id="Vercel_AI_RealtimeReducerEffect_Name_"></a>
<a id="Vercel_AI_RealtimeReducerEffect_Name"></a>

### Name


```csharp
public string? Name { get; init; }
```


Tool name for `tool-call`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L75)

<a id="Vercel_AI_RealtimeReducerEffect_RawArguments_"></a>
<a id="Vercel_AI_RealtimeReducerEffect_RawArguments"></a>

### RawArguments


```csharp
public string? RawArguments { get; init; }
```


Unparsed arguments for `tool-call`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L81)

<a id="Vercel_AI_RealtimeReducerEffect_Type_"></a>
<a id="Vercel_AI_RealtimeReducerEffect_Type"></a>

### Type


```csharp
public string Type { get; }
```


The union tag.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L63)
