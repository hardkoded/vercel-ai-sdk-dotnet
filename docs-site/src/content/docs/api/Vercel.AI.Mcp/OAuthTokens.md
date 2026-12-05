---
title: "OAuthTokens"
description: "OAuth 2.1 token response. Maps to OAuthTokensSchema."
editUrl: false
prev: false
next: false
sidebar:
  label: "OAuthTokens"
  hidden: true
---

<a id="Vercel_AI_Mcp_OAuthTokens"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class OAuthTokens
```


OAuth 2.1 token response. Maps to `OAuthTokensSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L199)

## Properties

<a id="Vercel_AI_Mcp_OAuthTokens_AccessToken_"></a>
<a id="Vercel_AI_Mcp_OAuthTokens_AccessToken"></a>

### AccessToken


```csharp
public string AccessToken { get; set; }
```


Access token.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L202)

<a id="Vercel_AI_Mcp_OAuthTokens_AuthorizationServer_"></a>
<a id="Vercel_AI_Mcp_OAuthTokens_AuthorizationServer"></a>

### AuthorizationServer


```csharp
public string? AuthorizationServer { get; set; }
```


URL of the authorization server that issued the tokens.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L223)

<a id="Vercel_AI_Mcp_OAuthTokens_ExpiresIn_"></a>
<a id="Vercel_AI_Mcp_OAuthTokens_ExpiresIn"></a>

### ExpiresIn


```csharp
public double? ExpiresIn { get; set; }
```


Lifetime in seconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L211)

<a id="Vercel_AI_Mcp_OAuthTokens_IdToken_"></a>
<a id="Vercel_AI_Mcp_OAuthTokens_IdToken"></a>

### IdToken


```csharp
public string? IdToken { get; set; }
```


OpenID Connect ID token.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L205)

<a id="Vercel_AI_Mcp_OAuthTokens_Issuer_"></a>
<a id="Vercel_AI_Mcp_OAuthTokens_Issuer"></a>

### Issuer


```csharp
public string? Issuer { get; set; }
```


Issuer of the authorization server that issued the tokens.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L220)

<a id="Vercel_AI_Mcp_OAuthTokens_RefreshToken_"></a>
<a id="Vercel_AI_Mcp_OAuthTokens_RefreshToken"></a>

### RefreshToken


```csharp
public string? RefreshToken { get; set; }
```


Refresh token.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L217)

<a id="Vercel_AI_Mcp_OAuthTokens_Scope_"></a>
<a id="Vercel_AI_Mcp_OAuthTokens_Scope"></a>

### Scope


```csharp
public string? Scope { get; set; }
```


Granted scope.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L214)

<a id="Vercel_AI_Mcp_OAuthTokens_TokenEndpoint_"></a>
<a id="Vercel_AI_Mcp_OAuthTokens_TokenEndpoint"></a>

### TokenEndpoint


```csharp
public string? TokenEndpoint { get; set; }
```


Token endpoint that issued the tokens.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L226)

<a id="Vercel_AI_Mcp_OAuthTokens_TokenType_"></a>
<a id="Vercel_AI_Mcp_OAuthTokens_TokenType"></a>

### TokenType


```csharp
public string TokenType { get; set; }
```


Token type, such as `Bearer`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L208)

## Methods

<a id="Vercel_AI_Mcp_OAuthTokens_Clone_"></a>
<a id="Vercel_AI_Mcp_OAuthTokens_Clone"></a>

### Clone()


```csharp
public OAuthTokens Clone()
```


Returns a shallow copy, like `{ ...tokens }`.

**Returns:** [OAuthTokens](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L229)

<a id="Vercel_AI_Mcp_OAuthTokens_FromJson_"></a>
<a id="Vercel_AI_Mcp_OAuthTokens_FromJson_System_Text_Json_JsonElement_"></a>

### FromJson(JsonElement)


```csharp
public static OAuthTokens FromJson(JsonElement element)
```


Reads a token response. Unknown properties are dropped.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `element` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [OAuthTokens](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L232)

<a id="Vercel_AI_Mcp_OAuthTokens_ToJson_"></a>
<a id="Vercel_AI_Mcp_OAuthTokens_ToJson"></a>

### ToJson()


```csharp
public JsonObject ToJson()
```


Writes the token response as JSON.

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L250)
