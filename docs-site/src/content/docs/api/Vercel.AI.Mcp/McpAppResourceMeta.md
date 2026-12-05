---
title: "McpAppResourceMeta"
description: "Host rendering metadata from an MCP App resource. Maps to MCPAppResourceMeta."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpAppResourceMeta"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpAppResourceMeta"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpAppResourceMeta
```


Host rendering metadata from an MCP App resource. Maps to `MCPAppResourceMeta`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L412)

## Properties

<a id="Vercel_AI_Mcp_McpAppResourceMeta_AdditionalProperties_"></a>
<a id="Vercel_AI_Mcp_McpAppResourceMeta_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


The unknown keys, which pass through.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L424)

<a id="Vercel_AI_Mcp_McpAppResourceMeta_Csp_"></a>
<a id="Vercel_AI_Mcp_McpAppResourceMeta_Csp"></a>

### Csp


```csharp
public McpAppResourceCsp? Csp { get; set; }
```


The content security policy.

**Value:** [McpAppResourceCsp](/api/Vercel.AI.Mcp/McpAppResourceCsp/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L418)

<a id="Vercel_AI_Mcp_McpAppResourceMeta_Permissions_"></a>
<a id="Vercel_AI_Mcp_McpAppResourceMeta_Permissions"></a>

### Permissions


```csharp
public IReadOnlyDictionary<string, JsonElement>? Permissions { get; set; }
```


The requested permissions.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L421)

<a id="Vercel_AI_Mcp_McpAppResourceMeta_PrefersBorder_"></a>
<a id="Vercel_AI_Mcp_McpAppResourceMeta_PrefersBorder"></a>

### PrefersBorder


```csharp
public bool? PrefersBorder { get; set; }
```


Whether the host should draw a border.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L415)
