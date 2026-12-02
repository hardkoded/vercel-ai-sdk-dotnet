---
title: "SubscribeEventOptions"
description: "The options of CancellationToken). Maps to SubscribeEventOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "SubscribeEventOptions"
  hidden: true
---

<a id="Vercel_AI_Mcp_SubscribeEventOptions"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class SubscribeEventOptions
```


The options of `CancellationToken)`. Maps to `SubscribeEventOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L491)

## Properties

<a id="Vercel_AI_Mcp_SubscribeEventOptions_Arguments_"></a>
<a id="Vercel_AI_Mcp_SubscribeEventOptions_Arguments"></a>

### Arguments


```csharp
public JsonObject? Arguments { get; set; }
```


The subscription arguments. Default empty.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L497)

<a id="Vercel_AI_Mcp_SubscribeEventOptions_Cursor_"></a>
<a id="Vercel_AI_Mcp_SubscribeEventOptions_Cursor"></a>

### Cursor


```csharp
public string? Cursor { get; set; }
```


The cursor to resume from. Default null.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L503)

<a id="Vercel_AI_Mcp_SubscribeEventOptions_Delivery_"></a>
<a id="Vercel_AI_Mcp_SubscribeEventOptions_Delivery"></a>

### Delivery


```csharp
public SubscribeEventDelivery Delivery { get; set; }
```


The webhook delivery.

**Value:** [SubscribeEventDelivery](/api/Vercel.AI.Mcp/SubscribeEventDelivery/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L500)

<a id="Vercel_AI_Mcp_SubscribeEventOptions_MaxAgeMs_"></a>
<a id="Vercel_AI_Mcp_SubscribeEventOptions_MaxAgeMs"></a>

### MaxAgeMs


```csharp
public long? MaxAgeMs { get; set; }
```


The maximum age of replayed events in milliseconds.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L509)

<a id="Vercel_AI_Mcp_SubscribeEventOptions_Name_"></a>
<a id="Vercel_AI_Mcp_SubscribeEventOptions_Name"></a>

### Name


```csharp
public string Name { get; set; }
```


The event name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L494)

<a id="Vercel_AI_Mcp_SubscribeEventOptions_TtlMs_"></a>
<a id="Vercel_AI_Mcp_SubscribeEventOptions_TtlMs"></a>

### TtlMs


```csharp
public McpOptional<long?> TtlMs { get; set; }
```


The subscription lifetime in milliseconds. Set to null for no expiration. Omitted when not set.

**Value:** `McpOptional&lt;long?&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L506)
