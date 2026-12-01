---
title: "McpEventDefinition"
description: "The definition of one MCP event as listed by events/list. Maps to MCPEventDefinition."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventDefinition"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventDefinition"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventDefinition
```


The definition of one MCP event as listed by `events/list`. Maps to `MCPEventDefinition`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L56)

## Properties

<a id="Vercel_AI_Mcp_McpEventDefinition_AdditionalProperties_"></a>
<a id="Vercel_AI_Mcp_McpEventDefinition_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public JsonObject AdditionalProperties { get; set; }
```


The members the server sent that this type does not model.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L74)

<a id="Vercel_AI_Mcp_McpEventDefinition_Delivery_"></a>
<a id="Vercel_AI_Mcp_McpEventDefinition_Delivery"></a>

### Delivery


```csharp
public IReadOnlyList<string> Delivery { get; set; }
```


The delivery modes: `webhook`, `poll` or `push`. At least one.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L65)

<a id="Vercel_AI_Mcp_McpEventDefinition_Description_"></a>
<a id="Vercel_AI_Mcp_McpEventDefinition_Description"></a>

### Description


```csharp
public string? Description { get; set; }
```


The description, if the server sent one.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L62)

<a id="Vercel_AI_Mcp_McpEventDefinition_InputSchema_"></a>
<a id="Vercel_AI_Mcp_McpEventDefinition_InputSchema"></a>

### InputSchema


```csharp
public JsonElement InputSchema { get; set; }
```


JSON Schema (an object or a boolean) of the subscription arguments.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L68)

<a id="Vercel_AI_Mcp_McpEventDefinition_Name_"></a>
<a id="Vercel_AI_Mcp_McpEventDefinition_Name"></a>

### Name


```csharp
public string Name { get; set; }
```


The event name. Not empty.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L59)

<a id="Vercel_AI_Mcp_McpEventDefinition_PayloadSchema_"></a>
<a id="Vercel_AI_Mcp_McpEventDefinition_PayloadSchema"></a>

### PayloadSchema


```csharp
public JsonElement PayloadSchema { get; set; }
```


JSON Schema (an object or a boolean) of the event data.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L71)

## Methods

<a id="Vercel_AI_Mcp_McpEventDefinition_ToJson_"></a>
<a id="Vercel_AI_Mcp_McpEventDefinition_ToJson"></a>

### ToJson()


```csharp
public JsonObject ToJson()
```


Converts the definition to the JSON the server sent.

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L77)
