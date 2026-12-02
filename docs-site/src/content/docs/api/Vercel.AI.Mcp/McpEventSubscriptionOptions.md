---
title: "McpEventSubscriptionOptions"
description: "Identifies a stored subscription by server Id or routing Key, not both."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventSubscriptionOptions"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventSubscriptionOptions"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventSubscriptionOptions
```


Identifies a stored subscription by server [Id](#Vercel_AI_Mcp_McpEventSubscriptionOptions_Id) or routing [Key](#Vercel_AI_Mcp_McpEventSubscriptionOptions_Key), not both.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L513)

## Properties

<a id="Vercel_AI_Mcp_McpEventSubscriptionOptions_Id_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscriptionOptions_Id"></a>

### Id


```csharp
public string? Id { get; set; }
```


The server-derived ID.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L516)

<a id="Vercel_AI_Mcp_McpEventSubscriptionOptions_Key_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscriptionOptions_Key"></a>

### Key


```csharp
public string? Key { get; set; }
```


The routing key.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L519)
