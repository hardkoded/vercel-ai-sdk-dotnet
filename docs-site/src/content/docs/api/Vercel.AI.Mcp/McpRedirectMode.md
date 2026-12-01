---
title: "McpRedirectMode"
description: "How SseMcpTransport treats an HTTP redirect (upstream's redirect: 'follow' | 'error')."
editUrl: false
prev: false
next: false
sidebar:
  label: "McpRedirectMode"
  hidden: true
---

<a id="Vercel_AI_Mcp_McpRedirectMode"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public enum McpRedirectMode
```


How [SseMcpTransport](/api/Vercel.AI.Mcp/SseMcpTransport/) treats an HTTP redirect (upstream's `redirect: 'follow' | 'error'`).

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpRedirectMode.cs#L8)

## Fields

<a id="Vercel_AI_Mcp_McpRedirectMode_Error"></a>

### Error


```csharp
Error = 0
```


Reject a redirect with an [MCPClientError](/api/Vercel.AI.Mcp/MCPClientError/). This is the default, like upstream.

**Value:** [McpRedirectMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpRedirectMode.cs#L11)

<a id="Vercel_AI_Mcp_McpRedirectMode_Follow"></a>

### Follow


```csharp
Follow = 1
```


Accept whatever the [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) does with a redirect.

**Value:** [McpRedirectMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/McpRedirectMode.cs#L14)
