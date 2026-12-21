---
title: "McpClientCapabilities"
description: "Client capabilities to advertise to the server. Maps to ClientCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpClientCapabilities"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpClientCapabilities"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpClientCapabilities
```


Client capabilities to advertise to the server. Maps to `ClientCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L278)

## Properties

<a id="Vercel_AI_Mcp_McpClientCapabilities_Elicitation_"></a>
<a id="Vercel_AI_Mcp_McpClientCapabilities_Elicitation"></a>

### Elicitation


```csharp
public McpElicitationCapability? Elicitation { get; set; }
```


Advertises that the client handles `elicitation/create` requests. Maps to `elicitation`.

**Value:** [McpElicitationCapability](/api/Vercel.AI.Mcp/McpElicitationCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L284)

<a id="Vercel_AI_Mcp_McpClientCapabilities_Extensions_"></a>
<a id="Vercel_AI_Mcp_McpClientCapabilities_Extensions"></a>

### Extensions


```csharp
public IReadOnlyDictionary<string, JsonElement>? Extensions { get; set; }
```


The capability extensions, keyed by extension name.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpApps.cs#L281)
