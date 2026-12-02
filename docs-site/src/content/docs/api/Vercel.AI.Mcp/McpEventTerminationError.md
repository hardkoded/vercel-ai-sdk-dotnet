---
title: "McpEventTerminationError"
description: "The error of a McpEventTerminated control."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventTerminationError"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventTerminationError"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventTerminationError
```


The error of a [McpEventTerminated](/api/Vercel.AI.Mcp/McpEventTerminated/) control.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L191)

## Constructors

<a id="Vercel_AI_Mcp_McpEventTerminationError__ctor_"></a>
<a id="Vercel_AI_Mcp_McpEventTerminationError__ctor_System_Int32_System_String_System_Nullable_System_Text_Json_JsonElement__"></a>

### McpEventTerminationError(int, string, JsonElement?)


```csharp
public McpEventTerminationError(int code, string message, JsonElement? data = null)
```


Creates an error.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `code` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `data` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L194)

## Properties

<a id="Vercel_AI_Mcp_McpEventTerminationError_Code_"></a>
<a id="Vercel_AI_Mcp_McpEventTerminationError_Code"></a>

### Code


```csharp
public int Code { get; }
```


The code.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L202)

<a id="Vercel_AI_Mcp_McpEventTerminationError_Data_"></a>
<a id="Vercel_AI_Mcp_McpEventTerminationError_Data"></a>

### Data


```csharp
public JsonElement? Data { get; }
```


The data, if the server sent some.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L208)

<a id="Vercel_AI_Mcp_McpEventTerminationError_Message_"></a>
<a id="Vercel_AI_Mcp_McpEventTerminationError_Message"></a>

### Message


```csharp
public string Message { get; }
```


The message.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L205)
