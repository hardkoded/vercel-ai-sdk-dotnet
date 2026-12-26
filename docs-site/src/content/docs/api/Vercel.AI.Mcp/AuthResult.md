---
title: "AuthResult"
description: "Outcome of AuthAsync(IOAuthClientProvider, string, string, string, string, string, Uri, DownloadFetch, CancellationToken). Maps to AuthResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "AuthResult"
  hidden: true
---

<a id="Vercel_AI_Mcp_AuthResult"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public enum AuthResult
```


Outcome of [AuthAsync(IOAuthClientProvider, string, string, string, string, string, Uri, DownloadFetch, CancellationToken)](/api/Vercel.AI.Mcp/OAuth/#Vercel_AI_Mcp_OAuth_AuthAsync_Vercel_AI_Mcp_IOAuthClientProvider_System_String_System_String_System_String_System_String_System_String_System_Uri_Vercel_AI_Util_DownloadFetch_System_Threading_CancellationToken_). Maps to `AuthResult`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L17)

## Fields

<a id="Vercel_AI_Mcp_AuthResult_Authorized"></a>

### Authorized


```csharp
Authorized = 0
```


The provider now holds valid tokens.

**Value:** [AuthResult](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L20)

<a id="Vercel_AI_Mcp_AuthResult_Redirect"></a>

### Redirect


```csharp
Redirect = 1
```


The user was sent to the authorization server.

**Value:** [AuthResult](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L23)
