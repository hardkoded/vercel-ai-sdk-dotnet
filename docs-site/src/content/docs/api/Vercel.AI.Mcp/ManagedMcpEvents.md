---
title: "ManagedMcpEvents"
description: "Catalog discovery uses MCP; all subscription operations use the adapter. Maps to ManagedMCPEvents."
editUrl: false
prev: false
next: false
sidebar:
  label: "ManagedMcpEvents"
  hidden: true
---

<a id="Vercel_AI_Mcp_ManagedMcpEvents"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class ManagedMcpEvents : IMcpEventOperations
```


Catalog discovery uses MCP; all subscription operations use the adapter. Maps to `ManagedMCPEvents`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IMcpEventOperations](/api/Vercel.AI.Mcp/IMcpEventOperations/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L183)

## Methods

<a id="Vercel_AI_Mcp_ManagedMcpEvents_GetSubscriptionAsync_"></a>
<a id="Vercel_AI_Mcp_ManagedMcpEvents_GetSubscriptionAsync_System_String_System_Threading_CancellationToken_"></a>

### GetSubscriptionAsync(string, CancellationToken)


```csharp
public Task<ManagedSubscription> GetSubscriptionAsync(string id, CancellationToken cancellationToken = default)
```


Returns the managed subscription with &lt;code class="paramref"&gt;id&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `id` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ManagedSubscription&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L210)

<a id="Vercel_AI_Mcp_ManagedMcpEvents_ListAsync_"></a>
<a id="Vercel_AI_Mcp_ManagedMcpEvents_ListAsync_System_String_System_Threading_CancellationToken_"></a>

### ListAsync(string?, CancellationToken)


```csharp
public Task<ListEventsResult> ListAsync(string? cursor = null, CancellationToken cancellationToken = default)
```


Lists the events of the server (`events/list`).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `cursor` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ListEventsResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L198)

<a id="Vercel_AI_Mcp_ManagedMcpEvents_ListSubscriptionsAsync_"></a>
<a id="Vercel_AI_Mcp_ManagedMcpEvents_ListSubscriptionsAsync_Vercel_AI_Mcp_ManagedListSubscriptionsInput_System_Threading_CancellationToken_"></a>

### ListSubscriptionsAsync(ManagedListSubscriptionsInput?, CancellationToken)


```csharp
public Task<ManagedSubscriptionsPage> ListSubscriptionsAsync(ManagedListSubscriptionsInput? input = null, CancellationToken cancellationToken = default)
```


Lists the managed subscriptions. &lt;code class="paramref"&gt;input&lt;/code&gt; is null when the caller passed none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `input` | [ManagedListSubscriptionsInput](/api/Vercel.AI.Mcp/ManagedListSubscriptionsInput/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ManagedSubscriptionsPage&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L216)

<a id="Vercel_AI_Mcp_ManagedMcpEvents_SubscribeAsync_"></a>
<a id="Vercel_AI_Mcp_ManagedMcpEvents_SubscribeAsync_Vercel_AI_Mcp_ManagedSubscribeInput_System_Threading_CancellationToken_"></a>

### SubscribeAsync(ManagedSubscribeInput, CancellationToken)


```csharp
public Task<ManagedSubscription> SubscribeAsync(ManagedSubscribeInput input, CancellationToken cancellationToken = default)
```


Creates a managed subscription.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `input` | [ManagedSubscribeInput](/api/Vercel.AI.Mcp/ManagedSubscribeInput/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ManagedSubscription&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L204)

<a id="Vercel_AI_Mcp_ManagedMcpEvents_UnsubscribeAsync_"></a>
<a id="Vercel_AI_Mcp_ManagedMcpEvents_UnsubscribeAsync_System_String_System_Threading_CancellationToken_"></a>

### UnsubscribeAsync(string, CancellationToken)


```csharp
public Task<ManagedSubscription> UnsubscribeAsync(string id, CancellationToken cancellationToken = default)
```


Stops the managed subscription with &lt;code class="paramref"&gt;id&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `id` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;ManagedSubscription&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventsAdapter.cs#L222)
