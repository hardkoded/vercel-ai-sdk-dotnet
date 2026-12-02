---
title: "McpEventWebhookOptions"
description: "The options of Create(McpEventWebhookOptions). Maps to MCPEventWebhookOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventWebhookOptions"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventWebhookOptions"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventWebhookOptions
```


The options of [Create(McpEventWebhookOptions)](/api/Vercel.AI.Mcp/McpEventWebhook/#Vercel_AI_Mcp_McpEventWebhook_Create_Vercel_AI_Mcp_McpEventWebhookOptions_). Maps to `MCPEventWebhookOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L98)

## Properties

<a id="Vercel_AI_Mcp_McpEventWebhookOptions_OnError_"></a>
<a id="Vercel_AI_Mcp_McpEventWebhookOptions_OnError"></a>

### OnError


```csharp
public Action<Exception>? OnError { get; set; }
```


Called with each error the handler turns into a 400 or 503.

**Value:** [Action&lt;Exception&gt;](https://learn.microsoft.com/dotnet/api/system.action-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L130)

<a id="Vercel_AI_Mcp_McpEventWebhookOptions_OnEvent_"></a>
<a id="Vercel_AI_Mcp_McpEventWebhookOptions_OnEvent"></a>

### OnEvent


```csharp
public Func<McpEventDelivered, CancellationToken, Task> OnEvent { get; set; }
```


Resolve only after durable acceptance or successful processing. Deliveries may be duplicated or reordered;
deduplicate by subscription ID + event ID. Throw to return 503 so the server can retry. The helper does not run agents.

**Value:** [Func&lt;McpEventDelivered, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L113)

<a id="Vercel_AI_Mcp_McpEventWebhookOptions_OnGap_"></a>
<a id="Vercel_AI_Mcp_McpEventWebhookOptions_OnGap"></a>

### OnGap


```csharp
public Func<McpEventGapDelivered, CancellationToken, Task>? OnGap { get; set; }
```


Handles a signed replay gap: some events are no longer available. Reconcile application state or notify the agent,
then resolve after durable acceptance. The helper saves the fresh cursor and truncated flag; delivery continues.
Throw to return 503 without changing saved state. Deduplicate by subscription ID + message ID.

**Value:** [Func&lt;McpEventGapDelivered, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L120)

<a id="Vercel_AI_Mcp_McpEventWebhookOptions_OnTerminated_"></a>
<a id="Vercel_AI_Mcp_McpEventWebhookOptions_OnTerminated"></a>

### OnTerminated


```csharp
public Func<McpEventTerminatedDelivered, CancellationToken, Task>? OnTerminated { get; set; }
```


Handles signed termination: the server has ended the subscription. Inspect the termination error and notify the
agent, then resolve after durable acceptance. The helper removes the saved subscription after this callback
succeeds. Throw to return 503 without changing saved state. Deduplicate by subscription ID + message ID.

**Value:** [Func&lt;McpEventTerminatedDelivered, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L127)

<a id="Vercel_AI_Mcp_McpEventWebhookOptions_Store_"></a>
<a id="Vercel_AI_Mcp_McpEventWebhookOptions_Store"></a>

### Store


```csharp
public IMcpEventStore Store { get; set; }
```


The store that holds the subscriptions, including the signing secrets.

**Value:** [IMcpEventStore](/api/Vercel.AI.Mcp/IMcpEventStore/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L101)

<a id="Vercel_AI_Mcp_McpEventWebhookOptions_ValidatePayload_"></a>
<a id="Vercel_AI_Mcp_McpEventWebhookOptions_ValidatePayload"></a>

### ValidatePayload


```csharp
public Func<McpEventPayloadValidation, CancellationToken, Task>? ValidatePayload { get; set; }
```


Optionally validate event data using an application schema or the server's `payloadSchema`. Throw to reject
the payload with 400 before [OnEvent](#Vercel_AI_Mcp_McpEventWebhookOptions_OnEvent) runs. The event envelope and signature are always checked.

**Value:** [Func&lt;McpEventPayloadValidation, CancellationToken, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L107)
