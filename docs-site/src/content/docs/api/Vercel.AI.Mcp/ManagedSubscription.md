---
title: "ManagedSubscription"
description: "A durable watch owned by the adapter's backend, not an upstream MCP lease. Maps to ManagedSubscription."
editUrl: false
prev: false
next: false
sidebar:
  label: "ManagedSubscription"
  hidden: true
---

<a id="Vercel_AI_Mcp_ManagedSubscription"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class ManagedSubscription
```


A durable watch owned by the adapter's backend, not an upstream MCP lease. Maps to `ManagedSubscription`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L45)

## Properties

<a id="Vercel_AI_Mcp_ManagedSubscription_Arguments_"></a>
<a id="Vercel_AI_Mcp_ManagedSubscription_Arguments"></a>

### Arguments


```csharp
public JsonObject Arguments { get; set; }
```


The subscription arguments.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L54)

<a id="Vercel_AI_Mcp_ManagedSubscription_CleanupStatus_"></a>
<a id="Vercel_AI_Mcp_ManagedSubscription_CleanupStatus"></a>

### CleanupStatus


```csharp
public ManagedSubscriptionCleanupStatus? CleanupStatus { get; set; }
```


The cleanup status, if the backend reports one.

**Value:** `ManagedSubscriptionCleanupStatus?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L63)

<a id="Vercel_AI_Mcp_ManagedSubscription_ExpiresAt_"></a>
<a id="Vercel_AI_Mcp_ManagedSubscription_ExpiresAt"></a>

### ExpiresAt


```csharp
public string? ExpiresAt { get; set; }
```


Application monitoring deadline. Null means until explicitly stopped.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L60)

<a id="Vercel_AI_Mcp_ManagedSubscription_Id_"></a>
<a id="Vercel_AI_Mcp_ManagedSubscription_Id"></a>

### Id


```csharp
public string Id { get; set; }
```


Backend subscription ID; use it for managed lifecycle operations.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L48)

<a id="Vercel_AI_Mcp_ManagedSubscription_Name_"></a>
<a id="Vercel_AI_Mcp_ManagedSubscription_Name"></a>

### Name


```csharp
public string Name { get; set; }
```


The event name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L51)

<a id="Vercel_AI_Mcp_ManagedSubscription_Status_"></a>
<a id="Vercel_AI_Mcp_ManagedSubscription_Status"></a>

### Status


```csharp
public ManagedSubscriptionStatus Status { get; set; }
```


The status.

**Value:** [ManagedSubscriptionStatus](/api/Vercel.AI.Mcp/ManagedSubscriptionStatus/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L57)
