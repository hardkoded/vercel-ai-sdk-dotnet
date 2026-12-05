---
title: "AuthorizationServerMismatchError"
description: "The authorization server does not match the one that issued the stored credentials."
editUrl: false
prev: false
next: false
sidebar:
  label: "AuthorizationServerMismatchError"
  hidden: true
---

<a id="Vercel_AI_Mcp_AuthorizationServerMismatchError"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class AuthorizationServerMismatchError : MCPClientOAuthError, ISerializable
```


The authorization server does not match the one that issued the stored credentials.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception) → [AiSdkException](/api/Vercel.AI.Provider/AiSdkException/) → [MCPClientOAuthError](/api/Vercel.AI.Mcp/MCPClientOAuthError/)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L82)

## Constructors

<a id="Vercel_AI_Mcp_AuthorizationServerMismatchError__ctor_"></a>
<a id="Vercel_AI_Mcp_AuthorizationServerMismatchError__ctor_System_String_System_Object_"></a>

### AuthorizationServerMismatchError(string, object?)


```csharp
public AuthorizationServerMismatchError(string message, object? cause = null)
```


Creates the error.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cause` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L88)

## Fields

<a id="Vercel_AI_Mcp_AuthorizationServerMismatchError_ErrorCode"></a>

### ErrorCode


```csharp
public const string ErrorCode = "authorization_server_mismatch"
```


Error code.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L85)

## Methods

<a id="Vercel_AI_Mcp_AuthorizationServerMismatchError_IsInstance_"></a>
<a id="Vercel_AI_Mcp_AuthorizationServerMismatchError_IsInstance_System_Exception_"></a>

### IsInstance(Exception?)


```csharp
public static bool IsInstance(Exception? error)
```


Returns whether &lt;code class="paramref"&gt;error&lt;/code&gt; is an [AuthorizationServerMismatchError](./).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `error` | [Exception](https://learn.microsoft.com/dotnet/api/system.exception) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L92)
