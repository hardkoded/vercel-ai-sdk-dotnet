---
title: "WebMcpTool"
description: "A tool returned by WebMCP's ModelContext.getTools(). Maps to WebMCPTool."
editUrl: false
prev: false
next: false
sidebar:
  label: "WebMcpTool"
  hidden: true
---

<a id="Vercel_AI_Mcp_WebMcpTool"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class WebMcpTool
```


A tool returned by WebMCP's `ModelContext.getTools()`. Maps to `WebMCPTool`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L57)

## Properties

<a id="Vercel_AI_Mcp_WebMcpTool_Annotations_"></a>
<a id="Vercel_AI_Mcp_WebMcpTool_Annotations"></a>

### Annotations


```csharp
public WebMcpToolAnnotations? Annotations { get; set; }
```


The behavior hints of the tool. Maps to `annotations`.

**Value:** [WebMcpToolAnnotations](/api/Vercel.AI.Mcp/WebMcpToolAnnotations/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L87)

<a id="Vercel_AI_Mcp_WebMcpTool_Description_"></a>
<a id="Vercel_AI_Mcp_WebMcpTool_Description"></a>

### Description


```csharp
public string Description { get; set; }
```


The tool description.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L66)

<a id="Vercel_AI_Mcp_WebMcpTool_InputSchema_"></a>
<a id="Vercel_AI_Mcp_WebMcpTool_InputSchema"></a>

### InputSchema


```csharp
public JsonElement? InputSchema { get; set; }
```


The JSON Schema of the tool input. Maps to `inputSchema`.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L69)

<a id="Vercel_AI_Mcp_WebMcpTool_Name_"></a>
<a id="Vercel_AI_Mcp_WebMcpTool_Name"></a>

### Name


```csharp
public string Name { get; set; }
```


The tool name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L60)

<a id="Vercel_AI_Mcp_WebMcpTool_Origin_"></a>
<a id="Vercel_AI_Mcp_WebMcpTool_Origin"></a>

### Origin


```csharp
public string Origin { get; set; }
```


The origin that registered the tool.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L75)

<a id="Vercel_AI_Mcp_WebMcpTool_OutputSchema_"></a>
<a id="Vercel_AI_Mcp_WebMcpTool_OutputSchema"></a>

### OutputSchema


```csharp
public JsonElement? OutputSchema { get; set; }
```


The JSON Schema of the tool output. Maps to `outputSchema`.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L72)

<a id="Vercel_AI_Mcp_WebMcpTool_Source_"></a>
<a id="Vercel_AI_Mcp_WebMcpTool_Source"></a>

### Source


```csharp
public object? Source { get; set; }
```


Opaque owner handle. It is passed back to the model context without inspecting it. Compared by reference.

**Value:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L78)

<a id="Vercel_AI_Mcp_WebMcpTool_Title_"></a>
<a id="Vercel_AI_Mcp_WebMcpTool_Title"></a>

### Title


```csharp
public string? Title { get; set; }
```


The tool title.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L63)

<a id="Vercel_AI_Mcp_WebMcpTool_Window_"></a>
<a id="Vercel_AI_Mcp_WebMcpTool_Window"></a>

### Window


```csharp
public object? Window { get; set; }
```


Legacy owner handle used by older browser implementations. Compared by reference.
TODO: Remove this property and its fallback once Chrome 160 is out of Canary.

**Value:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L84)
