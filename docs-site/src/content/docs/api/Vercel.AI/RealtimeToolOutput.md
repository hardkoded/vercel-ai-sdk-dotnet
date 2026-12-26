---
title: "RealtimeToolOutput"
description: "The output of a tool call. Maps to RealtimeToolOutput."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeToolOutput"
  hidden: true
---

<a id="Vercel_AI_RealtimeToolOutput"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeToolOutput
```


The output of a tool call. Maps to `RealtimeToolOutput`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L89)

## Constructors

<a id="Vercel_AI_RealtimeToolOutput__ctor_"></a>
<a id="Vercel_AI_RealtimeToolOutput__ctor_System_String_System_String_System_String_"></a>

### RealtimeToolOutput(string, string?, string)


```csharp
public RealtimeToolOutput(string callId, string? name, string output)
```


Creates a tool output.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `callId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `output` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L92)

## Properties

<a id="Vercel_AI_RealtimeToolOutput_CallId_"></a>
<a id="Vercel_AI_RealtimeToolOutput_CallId"></a>

### CallId


```csharp
public string CallId { get; }
```


The call id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L100)

<a id="Vercel_AI_RealtimeToolOutput_Name_"></a>
<a id="Vercel_AI_RealtimeToolOutput_Name"></a>

### Name


```csharp
public string? Name { get; }
```


The tool name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L103)

<a id="Vercel_AI_RealtimeToolOutput_Output_"></a>
<a id="Vercel_AI_RealtimeToolOutput_Output"></a>

### Output


```csharp
public string Output { get; }
```


The JSON text of the output.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeEventReducer.cs#L106)
