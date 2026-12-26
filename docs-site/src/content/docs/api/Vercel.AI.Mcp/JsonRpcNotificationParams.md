---
title: "JsonRpcNotificationParams"
description: "The params of a JSON-RPC notification. Maps to upstream's NotificationParams: an extensible object with an optional object-valued _meta."
editUrl: false
prev: false
next: false
sidebar:
  label: "JsonRpcNotificationParams"
  hidden: true
---

<a id="Vercel_AI_Mcp_JsonRpcNotificationParams"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class JsonRpcNotificationParams
```


The `params` of a JSON-RPC notification. Maps to upstream's `NotificationParams`: an extensible object with an optional
object-valued `_meta`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L360)

## Constructors

<a id="Vercel_AI_Mcp_JsonRpcNotificationParams__ctor_"></a>
<a id="Vercel_AI_Mcp_JsonRpcNotificationParams__ctor_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Text_Json_JsonElement__"></a>

### `JsonRpcNotificationParams(IReadOnlyDictionary<string, JsonElement>)`


```csharp
public JsonRpcNotificationParams(IReadOnlyDictionary<string, JsonElement> fields)
```


Creates the parameters from their properties.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `fields` | [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L363)

## Properties

<a id="Vercel_AI_Mcp_JsonRpcNotificationParams_Fields_"></a>
<a id="Vercel_AI_Mcp_JsonRpcNotificationParams_Fields"></a>

### Fields


```csharp
public IReadOnlyDictionary<string, JsonElement> Fields { get; }
```


Every property of the parameters, `_meta` and extension fields included.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L376)

<a id="Vercel_AI_Mcp_JsonRpcNotificationParams_Meta_"></a>
<a id="Vercel_AI_Mcp_JsonRpcNotificationParams_Meta"></a>

### Meta


```csharp
public JsonElement? Meta { get; }
```


The `_meta` object, when the server sent one. Maps to `_meta`.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L373)
