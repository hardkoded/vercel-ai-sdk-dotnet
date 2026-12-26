---
title: "ManagedSubscribeInput"
description: "The input of SubscribeAsync(ManagedSubscribeInput, CancellationToken). Maps to ManagedSubscribeInput."
editUrl: false
prev: false
next: false
sidebar:
  label: "ManagedSubscribeInput"
  hidden: true
---

<a id="Vercel_AI_Mcp_ManagedSubscribeInput"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class ManagedSubscribeInput
```


The input of [SubscribeAsync(ManagedSubscribeInput, CancellationToken)](/api/Vercel.AI.Mcp/IMcpEventOperations/#Vercel_AI_Mcp_IMcpEventOperations_SubscribeAsync_Vercel_AI_Mcp_ManagedSubscribeInput_System_Threading_CancellationToken_). Maps to `ManagedSubscribeInput`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L67)

## Properties

<a id="Vercel_AI_Mcp_ManagedSubscribeInput_Arguments_"></a>
<a id="Vercel_AI_Mcp_ManagedSubscribeInput_Arguments"></a>

### Arguments


```csharp
public JsonObject Arguments { get; set; }
```


The subscription arguments.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L73)

<a id="Vercel_AI_Mcp_ManagedSubscribeInput_Context_"></a>
<a id="Vercel_AI_Mcp_ManagedSubscribeInput_Context"></a>

### Context


```csharp
public JsonObject? Context { get; set; }
```


Application metadata, not an authorization grant.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L76)

<a id="Vercel_AI_Mcp_ManagedSubscribeInput_IdempotencyKey_"></a>
<a id="Vercel_AI_Mcp_ManagedSubscribeInput_IdempotencyKey"></a>

### IdempotencyKey


```csharp
public string IdempotencyKey { get; set; }
```


Reuse the original key when recovering an uncertain create result.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L79)

<a id="Vercel_AI_Mcp_ManagedSubscribeInput_Name_"></a>
<a id="Vercel_AI_Mcp_ManagedSubscribeInput_Name"></a>

### Name


```csharp
public string Name { get; set; }
```


The event name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L70)

<a id="Vercel_AI_Mcp_ManagedSubscribeInput_TtlMs_"></a>
<a id="Vercel_AI_Mcp_ManagedSubscribeInput_TtlMs"></a>

### TtlMs


```csharp
public long? TtlMs { get; set; }
```


Application lifetime in milliseconds, or null until explicitly stopped.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L82)
