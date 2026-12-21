---
title: "McpAppResourceCsp"
description: "Content security policy metadata requested by an MCP App resource. Maps to MCPAppResourceCSP."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpAppResourceCsp"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpAppResourceCsp"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpAppResourceCsp
```


Content security policy metadata requested by an MCP App resource. Maps to `MCPAppResourceCSP`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L359)

## Properties

<a id="Vercel_AI_Mcp_McpAppResourceCsp_AdditionalProperties_"></a>
<a id="Vercel_AI_Mcp_McpAppResourceCsp_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


The unknown keys, which pass through.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L374)

<a id="Vercel_AI_Mcp_McpAppResourceCsp_BaseUriDomains_"></a>
<a id="Vercel_AI_Mcp_McpAppResourceCsp_BaseUriDomains"></a>

### BaseUriDomains


```csharp
public IReadOnlyList<string>? BaseUriDomains { get; set; }
```


Domains allowed as the base URI.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L371)

<a id="Vercel_AI_Mcp_McpAppResourceCsp_ConnectDomains_"></a>
<a id="Vercel_AI_Mcp_McpAppResourceCsp_ConnectDomains"></a>

### ConnectDomains


```csharp
public IReadOnlyList<string>? ConnectDomains { get; set; }
```


Domains the app may connect to.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L362)

<a id="Vercel_AI_Mcp_McpAppResourceCsp_FrameDomains_"></a>
<a id="Vercel_AI_Mcp_McpAppResourceCsp_FrameDomains"></a>

### FrameDomains


```csharp
public IReadOnlyList<string>? FrameDomains { get; set; }
```


Domains the app may embed frames from.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L368)

<a id="Vercel_AI_Mcp_McpAppResourceCsp_ResourceDomains_"></a>
<a id="Vercel_AI_Mcp_McpAppResourceCsp_ResourceDomains"></a>

### ResourceDomains


```csharp
public IReadOnlyList<string>? ResourceDomains { get; set; }
```


Domains the app may load resources from.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L365)
