---
title: "McpEventPayloadValidation"
description: "The arguments of ValidatePayload."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventPayloadValidation"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventPayloadValidation"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventPayloadValidation
```


The arguments of [ValidatePayload](/api/Vercel.AI.Mcp/McpEventWebhookOptions/#Vercel_AI_Mcp_McpEventWebhookOptions_ValidatePayload).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L14)

## Constructors

<a id="Vercel_AI_Mcp_McpEventPayloadValidation__ctor_"></a>
<a id="Vercel_AI_Mcp_McpEventPayloadValidation__ctor_Vercel_AI_Mcp_McpEventDefinition_System_Text_Json_Nodes_JsonObject_"></a>

### McpEventPayloadValidation(McpEventDefinition, JsonObject)


```csharp
public McpEventPayloadValidation(McpEventDefinition definition, JsonObject data)
```


Creates the arguments.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `definition` | [McpEventDefinition](/api/Vercel.AI.Mcp/McpEventDefinition/) |  |
| `data` | [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L17)

## Properties

<a id="Vercel_AI_Mcp_McpEventPayloadValidation_Data_"></a>
<a id="Vercel_AI_Mcp_McpEventPayloadValidation_Data"></a>

### Data


```csharp
public JsonObject Data { get; }
```


The event data.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L27)

<a id="Vercel_AI_Mcp_McpEventPayloadValidation_Definition_"></a>
<a id="Vercel_AI_Mcp_McpEventPayloadValidation_Definition"></a>

### Definition


```csharp
public McpEventDefinition Definition { get; }
```


The definition of the event.

**Value:** [McpEventDefinition](/api/Vercel.AI.Mcp/McpEventDefinition/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L24)
