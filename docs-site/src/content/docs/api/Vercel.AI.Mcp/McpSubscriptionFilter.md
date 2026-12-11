---
title: "McpSubscriptionFilter"
description: "The change notifications a subscriptions/listen request asks for, or the subset the server agreed to honor. Maps to upstream's SubscriptionFilter."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpSubscriptionFilter"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpSubscriptionFilter"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpSubscriptionFilter
```


The change notifications a `subscriptions/listen` request asks for, or the subset the server agreed to honor.
Maps to upstream's `SubscriptionFilter`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L14)

## Properties

<a id="Vercel_AI_Mcp_McpSubscriptionFilter_PromptsListChanged_"></a>
<a id="Vercel_AI_Mcp_McpSubscriptionFilter_PromptsListChanged"></a>

### PromptsListChanged


```csharp
public bool? PromptsListChanged { get; set; }
```


Asks for `notifications/prompts/list_changed`. Maps to `promptsListChanged`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L20)

<a id="Vercel_AI_Mcp_McpSubscriptionFilter_ResourceSubscriptions_"></a>
<a id="Vercel_AI_Mcp_McpSubscriptionFilter_ResourceSubscriptions"></a>

### ResourceSubscriptions


```csharp
public IReadOnlyList<string>? ResourceSubscriptions { get; set; }
```


The URIs to receive `notifications/resources/updated` for. Maps to `resourceSubscriptions`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L26)

<a id="Vercel_AI_Mcp_McpSubscriptionFilter_ResourcesListChanged_"></a>
<a id="Vercel_AI_Mcp_McpSubscriptionFilter_ResourcesListChanged"></a>

### ResourcesListChanged


```csharp
public bool? ResourcesListChanged { get; set; }
```


Asks for `notifications/resources/list_changed`. Maps to `resourcesListChanged`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L23)

<a id="Vercel_AI_Mcp_McpSubscriptionFilter_ToolsListChanged_"></a>
<a id="Vercel_AI_Mcp_McpSubscriptionFilter_ToolsListChanged"></a>

### ToolsListChanged


```csharp
public bool? ToolsListChanged { get; set; }
```


Asks for `notifications/tools/list_changed`. Maps to `toolsListChanged`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpSubscriptions.cs#L17)
