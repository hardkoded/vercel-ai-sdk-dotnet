---
title: "OAuthInvalidationContext"
description: "The token generation a credential invalidation targets. Maps to the context argument of invalidateCredentials."
editUrl: false
prev: false
next: false
sidebar:
  label: "OAuthInvalidationContext"
  hidden: true
---

<a id="Vercel_AI_Mcp_OAuthInvalidationContext"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class OAuthInvalidationContext
```


The token generation a credential invalidation targets. Maps to the `context` argument of `invalidateCredentials`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L56)

## Constructors

<a id="Vercel_AI_Mcp_OAuthInvalidationContext__ctor_"></a>
<a id="Vercel_AI_Mcp_OAuthInvalidationContext__ctor_Vercel_AI_Mcp_OAuthTokens_"></a>

### OAuthInvalidationContext(OAuthTokens)


```csharp
public OAuthInvalidationContext(OAuthTokens tokens)
```


Creates the context.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tokens` | [OAuthTokens](/api/Vercel.AI.Mcp/OAuthTokens/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L59)

## Properties

<a id="Vercel_AI_Mcp_OAuthInvalidationContext_Tokens_"></a>
<a id="Vercel_AI_Mcp_OAuthInvalidationContext_Tokens"></a>

### Tokens


```csharp
public OAuthTokens Tokens { get; }
```


The tokens being invalidated.

**Value:** [OAuthTokens](/api/Vercel.AI.Mcp/OAuthTokens/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L65)
