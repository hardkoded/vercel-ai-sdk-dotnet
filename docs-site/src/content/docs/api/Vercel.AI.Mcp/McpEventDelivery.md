---
title: "McpEventDelivery"
description: "How a webhook subscription is delivered."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventDelivery"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventDelivery"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventDelivery
```


How a webhook subscription is delivered.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L212)

## Constructors

<a id="Vercel_AI_Mcp_McpEventDelivery__ctor_"></a>
<a id="Vercel_AI_Mcp_McpEventDelivery__ctor_System_String_System_String_"></a>

### McpEventDelivery(string, string)


```csharp
public McpEventDelivery(string url, string secret)
```


Creates a webhook delivery.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `secret` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L215)

## Properties

<a id="Vercel_AI_Mcp_McpEventDelivery_Mode_"></a>
<a id="Vercel_AI_Mcp_McpEventDelivery_Mode"></a>

### Mode


```csharp
public string Mode { get; }
```


The delivery mode. Always `webhook`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L222)

<a id="Vercel_AI_Mcp_McpEventDelivery_Secret_"></a>
<a id="Vercel_AI_Mcp_McpEventDelivery_Secret"></a>

### Secret


```csharp
public string Secret { get; }
```


The signing secret. Never expose it.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L228)

<a id="Vercel_AI_Mcp_McpEventDelivery_Url_"></a>
<a id="Vercel_AI_Mcp_McpEventDelivery_Url"></a>

### Url


```csharp
public string Url { get; }
```


The callback URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L225)
