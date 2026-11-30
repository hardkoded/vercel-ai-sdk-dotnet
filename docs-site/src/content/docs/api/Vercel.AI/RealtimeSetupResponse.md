---
title: "RealtimeSetupResponse"
description: "Response shape for the realtime setup/token endpoint. Maps to RealtimeSetupResponse."
editUrl: false
prev: false
next: false
sidebar:
  label: "RealtimeSetupResponse"
  hidden: true
---

<a id="Vercel_AI_RealtimeSetupResponse"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class RealtimeSetupResponse
```


Response shape for the realtime setup/token endpoint. Maps to `RealtimeSetupResponse`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeTypes.cs#L12)

## Constructors

<a id="Vercel_AI_RealtimeSetupResponse__ctor_"></a>
<a id="Vercel_AI_RealtimeSetupResponse__ctor_System_String_System_String_"></a>

### RealtimeSetupResponse(string, string)


```csharp
public RealtimeSetupResponse(string token, string url)
```


Creates a setup response.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `token` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeTypes.cs#L15)

## Properties

<a id="Vercel_AI_RealtimeSetupResponse_ExpiresAt_"></a>
<a id="Vercel_AI_RealtimeSetupResponse_ExpiresAt"></a>

### ExpiresAt


```csharp
public double? ExpiresAt { get; init; }
```


Expiry, when the endpoint reports one.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeTypes.cs#L28)

<a id="Vercel_AI_RealtimeSetupResponse_Token_"></a>
<a id="Vercel_AI_RealtimeSetupResponse_Token"></a>

### Token


```csharp
public string Token { get; }
```


The client secret.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeTypes.cs#L22)

<a id="Vercel_AI_RealtimeSetupResponse_Tools_"></a>
<a id="Vercel_AI_RealtimeSetupResponse_Tools"></a>

### Tools


```csharp
public IReadOnlyList<RealtimeModelV4ToolDefinition>? Tools { get; init; }
```


Tool definitions to configure the session with.

**Value:** [IReadOnlyList&lt;RealtimeModelV4ToolDefinition&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeTypes.cs#L31)

<a id="Vercel_AI_RealtimeSetupResponse_Url_"></a>
<a id="Vercel_AI_RealtimeSetupResponse_Url"></a>

### Url


```csharp
public string Url { get; }
```


The WebSocket URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Realtime/RealtimeTypes.cs#L25)
