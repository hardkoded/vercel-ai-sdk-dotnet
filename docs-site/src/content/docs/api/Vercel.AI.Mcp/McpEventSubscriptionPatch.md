---
title: "McpEventSubscriptionPatch"
description: "The fields CancellationToken) merges into a subscription. A field that is not set is left alone. Maps to Partial<MCPEventSubscription>."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventSubscriptionPatch"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventSubscriptionPatch"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventSubscriptionPatch
```


The fields `CancellationToken)` merges into a subscription. A field that is not set is left alone.
Maps to `Partial<MCPEventSubscription>`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L333)

## Properties

<a id="Vercel_AI_Mcp_McpEventSubscriptionPatch_Cursor_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscriptionPatch_Cursor"></a>

### Cursor


```csharp
public McpOptional<string?> Cursor { get; set; }
```


The new cursor.

**Value:** `McpOptional&lt;string&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L342)

<a id="Vercel_AI_Mcp_McpEventSubscriptionPatch_Id_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscriptionPatch_Id"></a>

### Id


```csharp
public McpOptional<string?> Id { get; set; }
```


The new ID.

**Value:** `McpOptional&lt;string&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L336)

<a id="Vercel_AI_Mcp_McpEventSubscriptionPatch_RefreshBefore_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscriptionPatch_RefreshBefore"></a>

### RefreshBefore


```csharp
public McpOptional<string?> RefreshBefore { get; set; }
```


The new refresh deadline.

**Value:** `McpOptional&lt;string&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L339)

<a id="Vercel_AI_Mcp_McpEventSubscriptionPatch_Status_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscriptionPatch_Status"></a>

### Status


```csharp
public McpOptional<McpEventSubscriptionStatus> Status { get; set; }
```


The new status.

**Value:** `McpOptional&lt;McpEventSubscriptionStatus&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L348)

<a id="Vercel_AI_Mcp_McpEventSubscriptionPatch_Truncated_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscriptionPatch_Truncated"></a>

### Truncated


```csharp
public McpOptional<bool> Truncated { get; set; }
```


The new truncated flag.

**Value:** `McpOptional&lt;bool&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L345)

## Methods

<a id="Vercel_AI_Mcp_McpEventSubscriptionPatch_ApplyTo_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscriptionPatch_ApplyTo_Vercel_AI_Mcp_McpEventSubscription_"></a>

### ApplyTo(McpEventSubscription)


```csharp
public void ApplyTo(McpEventSubscription subscription)
```


Merges the fields that are set into &lt;code class="paramref"&gt;subscription&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `subscription` | [McpEventSubscription](/api/Vercel.AI.Mcp/McpEventSubscription/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L351)
