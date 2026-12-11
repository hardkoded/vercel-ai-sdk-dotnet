---
title: "McpSubscriptionNotification"
description: "A change notification routed to a subscription: notifications/tools/listchanged, notifications/prompts/listchanged, notifications/resources/listchanged or no..."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpSubscriptionNotification"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpSubscriptionNotification"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpSubscriptionNotification
```


A change notification routed to a subscription: `notifications/tools/list_changed`, `notifications/prompts/list_changed`,
`notifications/resources/list_changed` or `notifications/resources/updated` (which carries `uri` in its parameters).
Maps to upstream's `MCPSubscriptionNotification`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L125)

## Constructors

<a id="Vercel_AI_Mcp_McpSubscriptionNotification__ctor_"></a>
<a id="Vercel_AI_Mcp_McpSubscriptionNotification__ctor_System_String_Vercel_AI_Mcp_JsonRpcNotificationParams_"></a>

### McpSubscriptionNotification(string, JsonRpcNotificationParams?)


```csharp
public McpSubscriptionNotification(string method, JsonRpcNotificationParams? parameters = null)
```


Creates a notification.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `method` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `parameters` | [JsonRpcNotificationParams](/api/Vercel.AI.Mcp/JsonRpcNotificationParams/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L128)

## Properties

<a id="Vercel_AI_Mcp_McpSubscriptionNotification_Method_"></a>
<a id="Vercel_AI_Mcp_McpSubscriptionNotification_Method"></a>

### Method


```csharp
public string Method { get; }
```


The notification method.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L135)

<a id="Vercel_AI_Mcp_McpSubscriptionNotification_Params_"></a>
<a id="Vercel_AI_Mcp_McpSubscriptionNotification_Params"></a>

### Params


```csharp
public JsonRpcNotificationParams? Params { get; }
```


The notification parameters, when the server sent them.

**Value:** [JsonRpcNotificationParams](/api/Vercel.AI.Mcp/JsonRpcNotificationParams/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L138)
