---
title: "InvalidClientError"
description: "OAuth invalid_client."
editUrl: false
prev: false
next: false
sidebar:
  label: "InvalidClientError"
  hidden: true
---

<a id="Vercel_AI_Mcp_InvalidClientError"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public class InvalidClientError : MCPClientOAuthError, ISerializable
```


OAuth `invalid_client`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception) → [AiSdkException](/api/Vercel.AI.Provider/AiSdkException/) → [MCPClientOAuthError](/api/Vercel.AI.Mcp/MCPClientOAuthError/)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L49)

## Constructors

<a id="Vercel_AI_Mcp_InvalidClientError__ctor_"></a>
<a id="Vercel_AI_Mcp_InvalidClientError__ctor_System_String_System_Object_"></a>

### InvalidClientError(string, object?)


```csharp
public InvalidClientError(string message, object? cause = null)
```


Creates the error.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cause` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L55)

## Fields

<a id="Vercel_AI_Mcp_InvalidClientError_ErrorCode"></a>

### ErrorCode


```csharp
public const string ErrorCode = "invalid_client"
```


OAuth error code.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L52)
