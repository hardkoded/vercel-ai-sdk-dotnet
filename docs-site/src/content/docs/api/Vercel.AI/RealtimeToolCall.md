---
title: "RealtimeToolCall"
description: "A tool call the model requested. Maps to toolCall of onToolCall."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeToolCall"
  hidden: true
---

<a id="Vercel_AI_RealtimeToolCall"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeToolCall
```


A tool call the model requested. Maps to `toolCall` of `onToolCall`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L36)

## Constructors

<a id="Vercel_AI_RealtimeToolCall__ctor_"></a>
<a id="Vercel_AI_RealtimeToolCall__ctor_System_String_System_String_System_Nullable_System_Text_Json_JsonElement__"></a>

### RealtimeToolCall(string, string, JsonElement?)


```csharp
public RealtimeToolCall(string toolCallId, string toolName, JsonElement? args)
```


Creates a tool call.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `toolCallId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `toolName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `args` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L39)

## Properties

<a id="Vercel_AI_RealtimeToolCall_Args_"></a>
<a id="Vercel_AI_RealtimeToolCall_Args"></a>

### Args


```csharp
public JsonElement? Args { get; }
```


The parsed arguments. Maps to `args`.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L53)

<a id="Vercel_AI_RealtimeToolCall_ToolCallId_"></a>
<a id="Vercel_AI_RealtimeToolCall_ToolCallId"></a>

### ToolCallId


```csharp
public string ToolCallId { get; }
```


The call id. Maps to `toolCallId`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L47)

<a id="Vercel_AI_RealtimeToolCall_ToolName_"></a>
<a id="Vercel_AI_RealtimeToolCall_ToolName"></a>

### ToolName


```csharp
public string ToolName { get; }
```


The tool name. Maps to `toolName`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeSession.cs#L50)
