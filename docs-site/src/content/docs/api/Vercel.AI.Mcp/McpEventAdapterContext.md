---
title: "McpEventAdapterContext"
description: "The context of CreateAdapter(McpEventAdapterContext)."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventAdapterContext"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventAdapterContext"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventAdapterContext
```


The context of [CreateAdapter(McpEventAdapterContext)](/api/Vercel.AI.Mcp/IMcpEventAdapter/#Vercel_AI_Mcp_IMcpEventAdapter_CreateAdapter_Vercel_AI_Mcp_McpEventAdapterContext_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L159)

## Constructors

<a id="Vercel_AI_Mcp_McpEventAdapterContext__ctor_"></a>
<a id="Vercel_AI_Mcp_McpEventAdapterContext__ctor_Vercel_AI_Mcp_McpEventAdapterTransport_"></a>

### McpEventAdapterContext(McpEventAdapterTransport)


```csharp
public McpEventAdapterContext(McpEventAdapterTransport transport)
```


Creates a context.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `transport` | [McpEventAdapterTransport](/api/Vercel.AI.Mcp/McpEventAdapterTransport/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L162)

## Properties

<a id="Vercel_AI_Mcp_McpEventAdapterContext_Transport_"></a>
<a id="Vercel_AI_Mcp_McpEventAdapterContext_Transport"></a>

### Transport


```csharp
public McpEventAdapterTransport Transport { get; }
```


The transport metadata.

**Value:** [McpEventAdapterTransport](/api/Vercel.AI.Mcp/McpEventAdapterTransport/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L168)
