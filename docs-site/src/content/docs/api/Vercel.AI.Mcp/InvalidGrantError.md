---
title: "InvalidGrantError"
description: "OAuth invalid_grant."
editUrl: false
prev: false
next: false
sidebar:
  label: "InvalidGrantError"
  hidden: true
---

<a id="Vercel_AI_Mcp_InvalidGrantError"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public class InvalidGrantError : MCPClientOAuthError, ISerializable
```


OAuth `invalid_grant`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception) → [AiSdkException](/api/Vercel.AI.Provider/AiSdkException/) → [MCPClientOAuthError](/api/Vercel.AI.Mcp/MCPClientOAuthError/)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L60)

## Constructors

<a id="Vercel_AI_Mcp_InvalidGrantError__ctor_"></a>
<a id="Vercel_AI_Mcp_InvalidGrantError__ctor_System_String_System_Object_"></a>

### InvalidGrantError(string, object?)


```csharp
public InvalidGrantError(string message, object? cause = null)
```


Creates the error.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cause` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L66)

## Fields

<a id="Vercel_AI_Mcp_InvalidGrantError_ErrorCode"></a>

### ErrorCode


```csharp
public const string ErrorCode = "invalid_grant"
```


OAuth error code.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L63)
