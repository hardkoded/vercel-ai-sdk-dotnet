---
title: "McpTool"
description: "A tool definition from tools/list. Maps to MCPTool."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpTool"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpTool"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpTool
```


A tool definition from `tools/list`. Maps to `MCPTool`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L22)

## Constructors

<a id="Vercel_AI_Mcp_McpTool__ctor_"></a>
<a id="Vercel_AI_Mcp_McpTool__ctor_System_String_"></a>

### McpTool(string)


```csharp
public McpTool(string name)
```


Creates a tool definition.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L25)

## Properties

<a id="Vercel_AI_Mcp_McpTool_Annotations_"></a>
<a id="Vercel_AI_Mcp_McpTool_Annotations"></a>

### Annotations


```csharp
public McpToolAnnotations? Annotations { get; set; }
```


The behavior hints of the tool. Maps to `annotations`.

**Value:** [McpToolAnnotations](/api/Vercel.AI.Mcp/McpToolAnnotations/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L46)

<a id="Vercel_AI_Mcp_McpTool_Description_"></a>
<a id="Vercel_AI_Mcp_McpTool_Description"></a>

### Description


```csharp
public string? Description { get; set; }
```


The tool description.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L37)

<a id="Vercel_AI_Mcp_McpTool_InputSchema_"></a>
<a id="Vercel_AI_Mcp_McpTool_InputSchema"></a>

### InputSchema


```csharp
public JsonElement InputSchema { get; set; }
```


The JSON Schema of the tool input. Maps to `inputSchema`. Default `{ "type": "object" }`.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L40)

<a id="Vercel_AI_Mcp_McpTool_Meta_"></a>
<a id="Vercel_AI_Mcp_McpTool_Meta"></a>

### Meta


```csharp
public IReadOnlyDictionary<string, JsonElement>? Meta { get; set; }
```


The `_meta` of the tool. Maps to `_meta`.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L49)

<a id="Vercel_AI_Mcp_McpTool_Name_"></a>
<a id="Vercel_AI_Mcp_McpTool_Name"></a>

### Name


```csharp
public string Name { get; }
```


The tool name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L31)

<a id="Vercel_AI_Mcp_McpTool_OutputSchema_"></a>
<a id="Vercel_AI_Mcp_McpTool_OutputSchema"></a>

### OutputSchema


```csharp
public JsonElement? OutputSchema { get; set; }
```


The JSON Schema of the tool output, if the server declares one. Maps to `outputSchema`.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L43)

<a id="Vercel_AI_Mcp_McpTool_Title_"></a>
<a id="Vercel_AI_Mcp_McpTool_Title"></a>

### Title


```csharp
public string? Title { get; set; }
```


The tool title.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L34)
