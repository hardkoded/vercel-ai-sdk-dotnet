---
title: "McpEventsConfig"
description: "Experimental events: choose a private durable Store or a managed Adapter, not both. Maps to MCPEventsConfig."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventsConfig"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventsConfig"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventsConfig
```


Experimental events: choose a private durable [Store](#Vercel_AI_Mcp_McpEventsConfig_Store) or a managed [Adapter](#Vercel_AI_Mcp_McpEventsConfig_Adapter), not both.
Maps to `MCPEventsConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L455)

## Properties

<a id="Vercel_AI_Mcp_McpEventsConfig_Adapter_"></a>
<a id="Vercel_AI_Mcp_McpEventsConfig_Adapter"></a>

### Adapter


```csharp
public IMcpEventAdapter? Adapter { get; set; }
```


A managed adapter that owns subscriptions.

**Value:** [IMcpEventAdapter](/api/Vercel.AI.Mcp/IMcpEventAdapter/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L471)

<a id="Vercel_AI_Mcp_McpEventsConfig_Store_"></a>
<a id="Vercel_AI_Mcp_McpEventsConfig_Store"></a>

### Store


```csharp
public IMcpEventStore? Store { get; set; }
```


A private durable store for direct event subscriptions.

**Value:** [IMcpEventStore](/api/Vercel.AI.Mcp/IMcpEventStore/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L458)

<a id="Vercel_AI_Mcp_McpEventsConfig_ValidateArguments_"></a>
<a id="Vercel_AI_Mcp_McpEventsConfig_ValidateArguments"></a>

### ValidateArguments


```csharp
public Func<McpEventArgumentsValidation, CancellationToken, Task>? ValidateArguments { get; set; }
```


Optionally validate subscription arguments using an application schema or the server's `inputSchema`.
Throw to reject before persisting or subscribing. Only with [Store](#Vercel_AI_Mcp_McpEventsConfig_Store).

**Value:** [Func&lt;McpEventArgumentsValidation, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L464)
