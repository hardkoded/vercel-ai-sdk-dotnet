---
title: "ServerError"
description: "OAuth server_error."
editUrl: false
prev: false
next: false
sidebar:
  label: "ServerError"
  hidden: true
---

<a id="Vercel_AI_Mcp_ServerError"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public class ServerError : MCPClientOAuthError, ISerializable
```


OAuth `server_error`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception) → [AiSdkException](/api/Vercel.AI.Provider/AiSdkException/) → [MCPClientOAuthError](/api/Vercel.AI.Mcp/MCPClientOAuthError/)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L38)

## Constructors

<a id="Vercel_AI_Mcp_ServerError__ctor_"></a>
<a id="Vercel_AI_Mcp_ServerError__ctor_System_String_System_Object_"></a>

### ServerError(string, object?)


```csharp
public ServerError(string message, object? cause = null)
```


Creates the error.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cause` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L44)

## Fields

<a id="Vercel_AI_Mcp_ServerError_ErrorCode"></a>

### ErrorCode


```csharp
public const string ErrorCode = "server_error"
```


OAuth error code.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L41)
