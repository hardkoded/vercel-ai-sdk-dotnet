---
title: "McpEventArgumentsValidation"
description: "The arguments of ValidateArguments."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventArgumentsValidation"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventArgumentsValidation"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventArgumentsValidation
```


The arguments of [ValidateArguments](/api/Vercel.AI.Mcp/McpEventsConfig/#Vercel_AI_Mcp_McpEventsConfig_ValidateArguments).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L435)

## Constructors

<a id="Vercel_AI_Mcp_McpEventArgumentsValidation__ctor_"></a>
<a id="Vercel_AI_Mcp_McpEventArgumentsValidation__ctor_Vercel_AI_Mcp_McpEventDefinition_System_Text_Json_Nodes_JsonObject_"></a>

### McpEventArgumentsValidation(McpEventDefinition, JsonObject)


```csharp
public McpEventArgumentsValidation(McpEventDefinition definition, JsonObject arguments)
```


Creates the arguments.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `definition` | [McpEventDefinition](/api/Vercel.AI.Mcp/McpEventDefinition/) |  |
| `arguments` | [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L438)

## Properties

<a id="Vercel_AI_Mcp_McpEventArgumentsValidation_Arguments_"></a>
<a id="Vercel_AI_Mcp_McpEventArgumentsValidation_Arguments"></a>

### Arguments


```csharp
public JsonObject Arguments { get; }
```


The subscription arguments.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L448)

<a id="Vercel_AI_Mcp_McpEventArgumentsValidation_Definition_"></a>
<a id="Vercel_AI_Mcp_McpEventArgumentsValidation_Definition"></a>

### Definition


```csharp
public McpEventDefinition Definition { get; }
```


The definition of the event.

**Value:** [McpEventDefinition](/api/Vercel.AI.Mcp/McpEventDefinition/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L445)
