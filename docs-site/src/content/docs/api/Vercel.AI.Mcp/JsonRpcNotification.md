---
title: "JsonRpcNotification"
description: "A JSON-RPC notification the server sent. Maps to upstream's JSONRPCNotification."
editUrl: false
prev: false
next: false
sidebar:
  label: "JsonRpcNotification"
  hidden: true
---

<a id="Vercel_AI_Mcp_JsonRpcNotification"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class JsonRpcNotification
```


A JSON-RPC notification the server sent. Maps to upstream's `JSONRPCNotification`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L185)

## Constructors

<a id="Vercel_AI_Mcp_JsonRpcNotification__ctor_"></a>
<a id="Vercel_AI_Mcp_JsonRpcNotification__ctor_System_String_Vercel_AI_Mcp_JsonRpcNotificationParams_"></a>

### JsonRpcNotification(string, JsonRpcNotificationParams?)


```csharp
public JsonRpcNotification(string method, JsonRpcNotificationParams? parameters = null)
```


Creates a notification.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `method` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `parameters` | [JsonRpcNotificationParams](/api/Vercel.AI.Mcp/JsonRpcNotificationParams/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L188)

## Properties

<a id="Vercel_AI_Mcp_JsonRpcNotification_Method_"></a>
<a id="Vercel_AI_Mcp_JsonRpcNotification_Method"></a>

### Method


```csharp
public string Method { get; }
```


The notification method, for example `notifications/message`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L195)

<a id="Vercel_AI_Mcp_JsonRpcNotification_Params_"></a>
<a id="Vercel_AI_Mcp_JsonRpcNotification_Params"></a>

### Params


```csharp
public JsonRpcNotificationParams? Params { get; }
```


The notification parameters, when the server sent them.

**Value:** [JsonRpcNotificationParams](/api/Vercel.AI.Mcp/JsonRpcNotificationParams/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L198)
