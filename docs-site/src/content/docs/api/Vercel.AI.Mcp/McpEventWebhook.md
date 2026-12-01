---
title: "McpEventWebhook"
description: "An HTTP handler for MCP webhook deliveries. Maps to mcp-event-webhook.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpEventWebhook"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpEventWebhook"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public static class McpEventWebhook
```


An HTTP handler for MCP webhook deliveries. Maps to `mcp-event-webhook.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L137)

## Methods

<a id="Vercel_AI_Mcp_McpEventWebhook_Create_"></a>
<a id="Vercel_AI_Mcp_McpEventWebhook_Create_Vercel_AI_Mcp_McpEventWebhookOptions_"></a>

### Create(McpEventWebhookOptions)


```csharp
public static Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> Create(McpEventWebhookOptions options)
```


Creates an [HttpRequestMessage](https://learn.microsoft.com/dotnet/api/system.net.http.httprequestmessage) to [HttpResponseMessage](https://learn.microsoft.com/dotnet/api/system.net.http.httpresponsemessage) handler for MCP webhook deliveries.
Mount it at the callback URL before subscribing. Verification is enabled automatically using the pending delivery
secret saved by the client's subscribe method. Maps to `createMCPEventWebhook`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [McpEventWebhookOptions](/api/Vercel.AI.Mcp/McpEventWebhookOptions/) |  |

**Returns:** [Func&lt;HttpRequestMessage, CancellationToken, Task&lt;HttpResponseMessage&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpEventWebhook.cs#L146)
