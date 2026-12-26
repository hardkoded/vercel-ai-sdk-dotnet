---
title: "McpAppToolMeta"
description: "Normalized _meta.ui metadata from an MCP tool definition. Maps to MCPAppToolMeta."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpAppToolMeta"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpAppToolMeta"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpAppToolMeta
```


Normalized `_meta.ui` metadata from an MCP tool definition. Maps to `MCPAppToolMeta`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L338)

## Properties

<a id="Vercel_AI_Mcp_McpAppToolMeta_AdditionalProperties_"></a>
<a id="Vercel_AI_Mcp_McpAppToolMeta_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


The other keys of `_meta.ui`.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L347)

<a id="Vercel_AI_Mcp_McpAppToolMeta_ResourceUri_"></a>
<a id="Vercel_AI_Mcp_McpAppToolMeta_ResourceUri"></a>

### ResourceUri


```csharp
public string? ResourceUri { get; set; }
```


The `ui://` URI of the app resource.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L341)

<a id="Vercel_AI_Mcp_McpAppToolMeta_Visibility_"></a>
<a id="Vercel_AI_Mcp_McpAppToolMeta_Visibility"></a>

### Visibility


```csharp
public IReadOnlyList<McpAppToolVisibility>? Visibility { get; set; }
```


Where the tool is visible.

**Value:** [IReadOnlyList&lt;McpAppToolVisibility&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L344)
