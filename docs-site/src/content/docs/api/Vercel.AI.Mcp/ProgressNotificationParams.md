---
title: "ProgressNotificationParams"
description: "The params of a notifications/progress notification. Maps to ProgressNotificationParams."
editUrl: false
prev: false
next: false
sidebar:
  label: "ProgressNotificationParams"
  hidden: true
---

<a id="Vercel_AI_Mcp_ProgressNotificationParams"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class ProgressNotificationParams
```


The `params` of a `notifications/progress` notification. Maps to `ProgressNotificationParams`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L144)

## Constructors

<a id="Vercel_AI_Mcp_ProgressNotificationParams__ctor_"></a>
<a id="Vercel_AI_Mcp_ProgressNotificationParams__ctor_Vercel_AI_Mcp_ProgressToken_System_Double_System_Nullable_System_Double__System_String_System_Nullable_System_Text_Json_JsonElement__"></a>

### ProgressNotificationParams(ProgressToken, double, double?, string?, JsonElement?)


```csharp
public ProgressNotificationParams(ProgressToken progressToken, double progress, double? total = null, string? message = null, JsonElement? meta = null)
```


Creates the parameters from their properties.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `progressToken` | [ProgressToken](/api/Vercel.AI.Mcp/ProgressToken/) |  |
| `progress` | [double](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `total` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `meta` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L147)

## Properties

<a id="Vercel_AI_Mcp_ProgressNotificationParams_Message_"></a>
<a id="Vercel_AI_Mcp_ProgressNotificationParams_Message"></a>

### Message


```csharp
public string? Message { get; }
```


A human-readable status, when the server sent one.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L172)

<a id="Vercel_AI_Mcp_ProgressNotificationParams_Meta_"></a>
<a id="Vercel_AI_Mcp_ProgressNotificationParams_Meta"></a>

### Meta


```csharp
public JsonElement? Meta { get; }
```


The `_meta` object, when the server sent one.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L175)

<a id="Vercel_AI_Mcp_ProgressNotificationParams_Progress_"></a>
<a id="Vercel_AI_Mcp_ProgressNotificationParams_Progress"></a>

### Progress


```csharp
public double Progress { get; }
```


The progress so far.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L166)

<a id="Vercel_AI_Mcp_ProgressNotificationParams_ProgressToken_"></a>
<a id="Vercel_AI_Mcp_ProgressNotificationParams_ProgressToken"></a>

### ProgressToken


```csharp
public ProgressToken ProgressToken { get; }
```


The token of the request the notification belongs to.

**Value:** [ProgressToken](/api/Vercel.AI.Mcp/ProgressToken/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L163)

<a id="Vercel_AI_Mcp_ProgressNotificationParams_Total_"></a>
<a id="Vercel_AI_Mcp_ProgressNotificationParams_Total"></a>

### Total


```csharp
public double? Total { get; }
```


The total, when known.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpClient.cs#L169)
