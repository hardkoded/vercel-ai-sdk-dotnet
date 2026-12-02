---
title: "McpEventAdapterTransport"
description: "Transport metadata passed to CreateAdapter(McpEventAdapterContext)."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventAdapterTransport"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventAdapterTransport"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventAdapterTransport
```


Transport metadata passed to [CreateAdapter(McpEventAdapterContext)](/api/Vercel.AI.Mcp/IMcpEventAdapter/#Vercel_AI_Mcp_IMcpEventAdapter_CreateAdapter_Vercel_AI_Mcp_McpEventAdapterContext_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L142)

## Constructors

<a id="Vercel_AI_Mcp_McpEventAdapterTransport__ctor_"></a>
<a id="Vercel_AI_Mcp_McpEventAdapterTransport__ctor_System_String_System_String_"></a>

### McpEventAdapterTransport(string, string?)


```csharp
public McpEventAdapterTransport(string type, string? url = null)
```


Creates the metadata.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `type` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L145)

## Properties

<a id="Vercel_AI_Mcp_McpEventAdapterTransport_Type_"></a>
<a id="Vercel_AI_Mcp_McpEventAdapterTransport_Type"></a>

### Type


```csharp
public string Type { get; }
```


The transport type: `http`, `sse` or `custom`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L152)

<a id="Vercel_AI_Mcp_McpEventAdapterTransport_Url_"></a>
<a id="Vercel_AI_Mcp_McpEventAdapterTransport_Url"></a>

### Url


```csharp
public string? Url { get; }
```


The configured endpoint. Null for a custom transport, which has no standard URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L155)
