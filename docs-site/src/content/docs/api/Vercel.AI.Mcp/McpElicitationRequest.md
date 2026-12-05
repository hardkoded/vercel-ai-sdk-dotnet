---
title: "McpElicitationRequest"
description: "An elicitation/create request from the server. Maps to ElicitationRequest."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpElicitationRequest"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpElicitationRequest"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpElicitationRequest
```


An `elicitation/create` request from the server. Maps to `ElicitationRequest`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpElicitation.cs#L18)

## Properties

<a id="Vercel_AI_Mcp_McpElicitationRequest_Message_"></a>
<a id="Vercel_AI_Mcp_McpElicitationRequest_Message"></a>

### Message


```csharp
public string Message { get; init; }
```


The message shown to the user. Maps to `params.message`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpElicitation.cs#L24)

<a id="Vercel_AI_Mcp_McpElicitationRequest_Method_"></a>
<a id="Vercel_AI_Mcp_McpElicitationRequest_Method"></a>

### Method


```csharp
public string Method { get; }
```


The method, always `elicitation/create`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpElicitation.cs#L21)

<a id="Vercel_AI_Mcp_McpElicitationRequest_RequestedSchema_"></a>
<a id="Vercel_AI_Mcp_McpElicitationRequest_RequestedSchema"></a>

### RequestedSchema


```csharp
public JsonElement RequestedSchema { get; init; }
```


The JSON schema of the form to fill. Maps to `params.requestedSchema`.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpElicitation.cs#L27)
