---
title: "OAuthInvalidationScope"
description: "What InvalidateCredentials deletes."
editUrl: false
prev: false
next: false
sidebar:
  label: "OAuthInvalidationScope"
  hidden: true
---

<a id="Vercel_AI_Mcp_OAuthInvalidationScope"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public enum OAuthInvalidationScope
```


What [InvalidateCredentials](/api/Vercel.AI.Mcp/IOAuthClientProvider/#Vercel_AI_Mcp_IOAuthClientProvider_InvalidateCredentials) deletes.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L27)

## Fields

<a id="Vercel_AI_Mcp_OAuthInvalidationScope_All"></a>

### All


```csharp
All = 0
```


Everything.

**Value:** [OAuthInvalidationScope](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L30)

<a id="Vercel_AI_Mcp_OAuthInvalidationScope_Client"></a>

### Client


```csharp
Client = 1
```


Client information.

**Value:** [OAuthInvalidationScope](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L33)

<a id="Vercel_AI_Mcp_OAuthInvalidationScope_Tokens"></a>

### Tokens


```csharp
Tokens = 2
```


Tokens.

**Value:** [OAuthInvalidationScope](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L36)

<a id="Vercel_AI_Mcp_OAuthInvalidationScope_Verifier"></a>

### Verifier


```csharp
Verifier = 3
```


The PKCE verifier.

**Value:** [OAuthInvalidationScope](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L39)
