---
title: "McpEventDeliveryInfo"
description: "How a delivery appears in McpEventSubscriptionInfo: no secret."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventDeliveryInfo"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventDeliveryInfo"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventDeliveryInfo
```


How a delivery appears in [McpEventSubscriptionInfo](/api/Vercel.AI.Mcp/McpEventSubscriptionInfo/): no secret.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L232)

## Constructors

<a id="Vercel_AI_Mcp_McpEventDeliveryInfo__ctor_"></a>
<a id="Vercel_AI_Mcp_McpEventDeliveryInfo__ctor_System_String_"></a>

### McpEventDeliveryInfo(string)


```csharp
public McpEventDeliveryInfo(string url)
```


Creates a delivery info.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L235)

## Properties

<a id="Vercel_AI_Mcp_McpEventDeliveryInfo_Mode_"></a>
<a id="Vercel_AI_Mcp_McpEventDeliveryInfo_Mode"></a>

### Mode


```csharp
public string Mode { get; }
```


The delivery mode. Always `webhook`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L241)

<a id="Vercel_AI_Mcp_McpEventDeliveryInfo_Url_"></a>
<a id="Vercel_AI_Mcp_McpEventDeliveryInfo_Url"></a>

### Url


```csharp
public string Url { get; }
```


The callback URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L244)
