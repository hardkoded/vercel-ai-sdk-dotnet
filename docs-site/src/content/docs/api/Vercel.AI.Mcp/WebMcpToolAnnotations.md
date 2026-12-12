---
title: "WebMcpToolAnnotations"
description: "Behavior hints of a WebMCP tool. Maps to the annotations of WebMCPTool."
editUrl: false
prev: false
next: false
sidebar:
  label: "WebMcpToolAnnotations"
  hidden: true
---

<a id="Vercel_AI_Mcp_WebMcpToolAnnotations"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class WebMcpToolAnnotations
```


Behavior hints of a WebMCP tool. Maps to the `annotations` of `WebMCPTool`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L15)

## Properties

<a id="Vercel_AI_Mcp_WebMcpToolAnnotations_ConsequentialHint_"></a>
<a id="Vercel_AI_Mcp_WebMcpToolAnnotations_ConsequentialHint"></a>

### ConsequentialHint


```csharp
public bool? ConsequentialHint { get; set; }
```


True when calling the tool has consequences.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L24)

<a id="Vercel_AI_Mcp_WebMcpToolAnnotations_Debugging_"></a>
<a id="Vercel_AI_Mcp_WebMcpToolAnnotations_Debugging"></a>

### Debugging


```csharp
public bool? Debugging { get; set; }
```


True when the tool is meant for debugging.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L27)

<a id="Vercel_AI_Mcp_WebMcpToolAnnotations_ReadOnlyHint_"></a>
<a id="Vercel_AI_Mcp_WebMcpToolAnnotations_ReadOnlyHint"></a>

### ReadOnlyHint


```csharp
public bool? ReadOnlyHint { get; set; }
```


True when the tool does not modify its environment.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L18)

<a id="Vercel_AI_Mcp_WebMcpToolAnnotations_UntrustedContentHint_"></a>
<a id="Vercel_AI_Mcp_WebMcpToolAnnotations_UntrustedContentHint"></a>

### UntrustedContentHint


```csharp
public bool? UntrustedContentHint { get; set; }
```


True when the tool returns content that an attacker can influence.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/WebMcpTransport.cs#L21)
