---
title: "McpEvent"
description: "An event delivered to a webhook. Maps to MCPEvent."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEvent"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEvent"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEvent
```


An event delivered to a webhook. Maps to `MCPEvent`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L122)

## Properties

<a id="Vercel_AI_Mcp_McpEvent_AdditionalProperties_"></a>
<a id="Vercel_AI_Mcp_McpEvent_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public JsonObject AdditionalProperties { get; set; }
```


The members the server sent that this type does not model.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L143)

<a id="Vercel_AI_Mcp_McpEvent_Cursor_"></a>
<a id="Vercel_AI_Mcp_McpEvent_Cursor"></a>

### Cursor


```csharp
public string? Cursor { get; set; }
```


The cursor after this event. Null when the server sent `null`; see [HasCursor](#Vercel_AI_Mcp_McpEvent_HasCursor).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L137)

<a id="Vercel_AI_Mcp_McpEvent_Data_"></a>
<a id="Vercel_AI_Mcp_McpEvent_Data"></a>

### Data


```csharp
public JsonObject Data { get; set; }
```


The event data.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L134)

<a id="Vercel_AI_Mcp_McpEvent_EventId_"></a>
<a id="Vercel_AI_Mcp_McpEvent_EventId"></a>

### EventId


```csharp
public string EventId { get; set; }
```


The event ID. Not empty.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L125)

<a id="Vercel_AI_Mcp_McpEvent_HasCursor_"></a>
<a id="Vercel_AI_Mcp_McpEvent_HasCursor"></a>

### HasCursor


```csharp
public bool HasCursor { get; set; }
```


Whether the delivery carried a `cursor` member, even a null one. Maps to `cursor !== undefined`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L140)

<a id="Vercel_AI_Mcp_McpEvent_Name_"></a>
<a id="Vercel_AI_Mcp_McpEvent_Name"></a>

### Name


```csharp
public string Name { get; set; }
```


The event name. Not empty.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L128)

<a id="Vercel_AI_Mcp_McpEvent_Timestamp_"></a>
<a id="Vercel_AI_Mcp_McpEvent_Timestamp"></a>

### Timestamp


```csharp
public string Timestamp { get; set; }
```


The event time, as an ISO 8601 date time with offset.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L131)
