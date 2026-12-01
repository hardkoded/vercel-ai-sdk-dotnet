---
title: "McpEventSubscriptionInfo"
description: "Subscription metadata safe to pass to event handlers; excludes the secret. Maps to MCPEventSubscriptionInfo."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventSubscriptionInfo"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventSubscriptionInfo"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventSubscriptionInfo
```


Subscription metadata safe to pass to event handlers; excludes the secret. Maps to `MCPEventSubscriptionInfo`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L386)

## Properties

<a id="Vercel_AI_Mcp_McpEventSubscriptionInfo_Arguments_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscriptionInfo_Arguments"></a>

### Arguments


```csharp
public JsonObject Arguments { get; set; }
```


The subscription arguments.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L395)

<a id="Vercel_AI_Mcp_McpEventSubscriptionInfo_Delivery_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscriptionInfo_Delivery"></a>

### Delivery


```csharp
public McpEventDeliveryInfo Delivery { get; set; }
```


The delivery, without the secret.

**Value:** [McpEventDeliveryInfo](/api/Vercel.AI.Mcp/McpEventDeliveryInfo/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L398)

<a id="Vercel_AI_Mcp_McpEventSubscriptionInfo_Id_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscriptionInfo_Id"></a>

### Id


```csharp
public string Id { get; set; }
```


The subscription ID.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L389)

<a id="Vercel_AI_Mcp_McpEventSubscriptionInfo_Name_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscriptionInfo_Name"></a>

### Name


```csharp
public string Name { get; set; }
```


The event name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L392)

<a id="Vercel_AI_Mcp_McpEventSubscriptionInfo_RefreshBefore_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscriptionInfo_RefreshBefore"></a>

### RefreshBefore


```csharp
public string? RefreshBefore { get; set; }
```


When the subscription must be refreshed. Null when it never expires.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L401)
