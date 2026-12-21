---
title: "ProgressNotification"
description: "A notifications/progress notification. Maps to ProgressNotification."
editUrl: false
prev: false
next: false
sidebar:
  label: "ProgressNotification"
  hidden: true
---

<a id="Vercel_AI_Mcp_ProgressNotification"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class ProgressNotification
```


A `notifications/progress` notification. Maps to `ProgressNotification`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L250)

## Constructors

<a id="Vercel_AI_Mcp_ProgressNotification__ctor_"></a>
<a id="Vercel_AI_Mcp_ProgressNotification__ctor_Vercel_AI_Mcp_ProgressNotificationParams_"></a>

### ProgressNotification(ProgressNotificationParams)


```csharp
public ProgressNotification(ProgressNotificationParams parameters)
```


Creates a notification.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `parameters` | [ProgressNotificationParams](/api/Vercel.AI.Mcp/ProgressNotificationParams/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L253)

## Properties

<a id="Vercel_AI_Mcp_ProgressNotification_Method_"></a>
<a id="Vercel_AI_Mcp_ProgressNotification_Method"></a>

### Method


```csharp
public string Method { get; }
```


The method, always `notifications/progress`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L257)

<a id="Vercel_AI_Mcp_ProgressNotification_Params_"></a>
<a id="Vercel_AI_Mcp_ProgressNotification_Params"></a>

### Params


```csharp
public ProgressNotificationParams Params { get; }
```


The notification parameters.

**Value:** [ProgressNotificationParams](/api/Vercel.AI.Mcp/ProgressNotificationParams/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L260)
