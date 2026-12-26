---
title: "UnauthorizedClientError"
description: "OAuth unauthorized_client."
editUrl: false
prev: false
next: false
sidebar:
  label: "UnauthorizedClientError"
  hidden: true
---

<a id="Vercel_AI_Mcp_UnauthorizedClientError"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public class UnauthorizedClientError : MCPClientOAuthError, ISerializable
```


OAuth `unauthorized_client`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception) → [AiSdkException](/api/Vercel.AI.Provider/AiSdkException/) → [MCPClientOAuthError](/api/Vercel.AI.Mcp/MCPClientOAuthError/)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L71)

## Constructors

<a id="Vercel_AI_Mcp_UnauthorizedClientError__ctor_"></a>
<a id="Vercel_AI_Mcp_UnauthorizedClientError__ctor_System_String_System_Object_"></a>

### UnauthorizedClientError(string, object?)


```csharp
public UnauthorizedClientError(string message, object? cause = null)
```


Creates the error.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cause` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L77)

## Fields

<a id="Vercel_AI_Mcp_UnauthorizedClientError_ErrorCode"></a>

### ErrorCode


```csharp
public const string ErrorCode = "unauthorized_client"
```


OAuth error code.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L74)
