---
title: "McpEventSubscription"
description: "Persisted privately by the application, including the signing secret. Maps to MCPEventSubscription."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventSubscription"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventSubscription"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class McpEventSubscription
```


Persisted privately by the application, including the signing secret. Maps to `MCPEventSubscription`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L258)

## Properties

<a id="Vercel_AI_Mcp_McpEventSubscription_Arguments_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscription_Arguments"></a>

### Arguments


```csharp
public JsonObject Arguments { get; set; }
```


The subscription arguments.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L270)

<a id="Vercel_AI_Mcp_McpEventSubscription_Cursor_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscription_Cursor"></a>

### Cursor


```csharp
public string? Cursor { get; set; }
```


The replay cursor.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L282)

<a id="Vercel_AI_Mcp_McpEventSubscription_Definition_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscription_Definition"></a>

### Definition


```csharp
public McpEventDefinition Definition { get; set; }
```


The definition the server listed for the event.

**Value:** [McpEventDefinition](/api/Vercel.AI.Mcp/McpEventDefinition/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L273)

<a id="Vercel_AI_Mcp_McpEventSubscription_Delivery_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscription_Delivery"></a>

### Delivery


```csharp
public McpEventDelivery Delivery { get; set; }
```


The webhook delivery, including the secret.

**Value:** [McpEventDelivery](/api/Vercel.AI.Mcp/McpEventDelivery/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L276)

<a id="Vercel_AI_Mcp_McpEventSubscription_Id_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscription_Id"></a>

### Id


```csharp
public string? Id { get; set; }
```


The server-derived subscription ID. Null while the subscription is pending.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L264)

<a id="Vercel_AI_Mcp_McpEventSubscription_Key_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscription_Key"></a>

### Key


```csharp
public string Key { get; set; }
```


The routing key, available before the server-derived ID.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L261)

<a id="Vercel_AI_Mcp_McpEventSubscription_MaxAgeMs_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscription_MaxAgeMs"></a>

### MaxAgeMs


```csharp
public long? MaxAgeMs { get; set; }
```


The maximum age of replayed events in milliseconds.

**Value:** [long?](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L291)

<a id="Vercel_AI_Mcp_McpEventSubscription_Name_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscription_Name"></a>

### Name


```csharp
public string Name { get; set; }
```


The event name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L267)

<a id="Vercel_AI_Mcp_McpEventSubscription_RefreshBefore_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscription_RefreshBefore"></a>

### RefreshBefore


```csharp
public string? RefreshBefore { get; set; }
```


When the subscription must be refreshed. Null when it never expires; unset before the server answered.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L279)

<a id="Vercel_AI_Mcp_McpEventSubscription_Status_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscription_Status"></a>

### Status


```csharp
public McpEventSubscriptionStatus Status { get; set; }
```


The status.

**Value:** [McpEventSubscriptionStatus](/api/Vercel.AI.Mcp/McpEventSubscriptionStatus/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L294)

<a id="Vercel_AI_Mcp_McpEventSubscription_Truncated_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscription_Truncated"></a>

### Truncated


```csharp
public bool Truncated { get; set; }
```


Whether the replay was truncated.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L285)

<a id="Vercel_AI_Mcp_McpEventSubscription_TtlMs_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscription_TtlMs"></a>

### TtlMs


```csharp
public McpOptional<long?> TtlMs { get; set; }
```


The requested lifetime in milliseconds. Set to null for no expiration.

**Value:** `McpOptional&lt;long?&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L288)

## Methods

<a id="Vercel_AI_Mcp_McpEventSubscription_Clone_"></a>
<a id="Vercel_AI_Mcp_McpEventSubscription_Clone"></a>

### Clone()


```csharp
public McpEventSubscription Clone()
```


Returns a deep copy.

**Returns:** [McpEventSubscription](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventTypes.cs#L297)
