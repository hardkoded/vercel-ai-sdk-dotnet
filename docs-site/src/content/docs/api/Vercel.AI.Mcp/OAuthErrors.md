---
title: "OAuthErrors"
description: "Maps an OAuth error code to its error type. Maps to OAUTHERRORS."
editUrl: false
prev: false
next: false
sidebar:
  label: "OAuthErrors"
  hidden: true
---

<a id="Vercel_AI_Mcp_OAuthErrors"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public static class OAuthErrors
```


Maps an OAuth `error` code to its error type. Maps to `OAUTH_ERRORS`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L97)

## Methods

<a id="Vercel_AI_Mcp_OAuthErrors_Create_"></a>
<a id="Vercel_AI_Mcp_OAuthErrors_Create_System_String_System_String_System_Object_"></a>

### Create(string, string, object?)


```csharp
public static MCPClientOAuthError Create(string code, string message, object? cause)
```


Creates the error for &lt;code class="paramref"&gt;code&lt;/code&gt;, or a [ServerError](/api/Vercel.AI.Mcp/ServerError/) for an unknown code.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `code` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cause` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

**Returns:** [MCPClientOAuthError](/api/Vercel.AI.Mcp/MCPClientOAuthError/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthError.cs#L100)
