---
title: "McpAppResource"
description: "HTML and metadata needed by a host to render an MCP App. Maps to MCPAppResource."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpAppResource"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpAppResource"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpAppResource
```


HTML and metadata needed by a host to render an MCP App. Maps to `MCPAppResource`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L428)

## Constructors

<a id="Vercel_AI_Mcp_McpAppResource__ctor_"></a>
<a id="Vercel_AI_Mcp_McpAppResource__ctor_System_String_System_String_Vercel_AI_Mcp_McpAppResourceMeta_"></a>

### McpAppResource(string, string, McpAppResourceMeta?)


```csharp
public McpAppResource(string uri, string html, McpAppResourceMeta? meta = null)
```


Creates a resource.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `uri` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `html` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `meta` | [McpAppResourceMeta](/api/Vercel.AI.Mcp/McpAppResourceMeta/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L431)

## Properties

<a id="Vercel_AI_Mcp_McpAppResource_Html_"></a>
<a id="Vercel_AI_Mcp_McpAppResource_Html"></a>

### Html


```csharp
public string Html { get; }
```


The HTML of the app.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L445)

<a id="Vercel_AI_Mcp_McpAppResource_Meta_"></a>
<a id="Vercel_AI_Mcp_McpAppResource_Meta"></a>

### Meta


```csharp
public McpAppResourceMeta? Meta { get; }
```


The rendering metadata.

**Value:** [McpAppResourceMeta](/api/Vercel.AI.Mcp/McpAppResourceMeta/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L448)

<a id="Vercel_AI_Mcp_McpAppResource_MimeType_"></a>
<a id="Vercel_AI_Mcp_McpAppResource_MimeType"></a>

### MimeType


```csharp
public string MimeType { get; }
```


The MIME type, always [MimeType](/api/Vercel.AI.Mcp/McpApps/#Vercel_AI_Mcp_McpApps_MimeType).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L442)

<a id="Vercel_AI_Mcp_McpAppResource_Uri_"></a>
<a id="Vercel_AI_Mcp_McpAppResource_Uri"></a>

### Uri


```csharp
public string Uri { get; }
```


The resource URI.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L439)
