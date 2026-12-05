---
title: "MCPClientOAuthError"
description: "An error occurred with the MCP client within the OAuth flow. Maps to MCPClientOAuthError."
editUrl: false
prev: false
next: false
sidebar:
  label: "MCPClientOAuthError"
  hidden: true
---

<a id="Vercel_AI_Mcp_MCPClientOAuthError"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public class MCPClientOAuthError : AiSdkException, ISerializable
```


An error occurred with the MCP client within the OAuth flow. Maps to `MCPClientOAuthError`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception) → [AiSdkException](/api/Vercel.AI.Provider/AiSdkException/)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

**Derived:** [AuthorizationServerMismatchError](/api/Vercel.AI.Mcp/AuthorizationServerMismatchError/), [InvalidClientError](/api/Vercel.AI.Mcp/InvalidClientError/), [InvalidGrantError](/api/Vercel.AI.Mcp/InvalidGrantError/), [ServerError](/api/Vercel.AI.Mcp/ServerError/), [UnauthorizedClientError](/api/Vercel.AI.Mcp/UnauthorizedClientError/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L10)

## Constructors

<a id="Vercel_AI_Mcp_MCPClientOAuthError__ctor_"></a>
<a id="Vercel_AI_Mcp_MCPClientOAuthError__ctor_System_String_System_Object_System_String_"></a>

### MCPClientOAuthError(string, object?, string)


```csharp
public MCPClientOAuthError(string message, object? cause = null, string name = "MCPClientOAuthError")
```


Creates the error.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Error message. |
| `cause` | [object](https://learn.microsoft.com/dotnet/api/system.object) | The cause. An [Exception](https://learn.microsoft.com/dotnet/api/system.exception) becomes the inner exception. An OAuth `error_uri` is kept as text. |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Error name. Defaults to `MCPClientOAuthError`. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L16)

## Properties

<a id="Vercel_AI_Mcp_MCPClientOAuthError_Cause_"></a>
<a id="Vercel_AI_Mcp_MCPClientOAuthError_Cause"></a>

### Cause


```csharp
public object? Cause { get; }
```


The cause as given, such as an inner exception or an OAuth `error_uri`.

**Value:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L31)

<a id="Vercel_AI_Mcp_MCPClientOAuthError_Name_"></a>
<a id="Vercel_AI_Mcp_MCPClientOAuthError_Name"></a>

### Name


```csharp
public string Name { get; }
```


Error name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L28)

## Methods

<a id="Vercel_AI_Mcp_MCPClientOAuthError_IsInstance_"></a>
<a id="Vercel_AI_Mcp_MCPClientOAuthError_IsInstance_System_Exception_"></a>

### IsInstance(Exception?)


```csharp
public static bool IsInstance(Exception? error)
```


Returns whether &lt;code class="paramref"&gt;error&lt;/code&gt; is an [MCPClientOAuthError](./).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `error` | [Exception](https://learn.microsoft.com/dotnet/api/system.exception) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L34)
