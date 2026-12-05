---
title: "OAuthClientInformation"
description: "OAuth client credentials. Maps to OAuthClientInformationSchema."
editUrl: false
prev: false
next: false
sidebar:
  label: "OAuthClientInformation"
  hidden: true
---

<a id="Vercel_AI_Mcp_OAuthClientInformation"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public class OAuthClientInformation
```


OAuth client credentials. Maps to `OAuthClientInformationSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [OAuthClientInformationFull](/api/Vercel.AI.Mcp/OAuthClientInformationFull/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L486)

## Properties

<a id="Vercel_AI_Mcp_OAuthClientInformation_AuthorizationServer_"></a>
<a id="Vercel_AI_Mcp_OAuthClientInformation_AuthorizationServer"></a>

### AuthorizationServer


```csharp
public string? AuthorizationServer { get; set; }
```


Authorization server URL the credentials are bound to.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L504)

<a id="Vercel_AI_Mcp_OAuthClientInformation_ClientId_"></a>
<a id="Vercel_AI_Mcp_OAuthClientInformation_ClientId"></a>

### ClientId


```csharp
public string ClientId { get; set; }
```


Client identifier.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L489)

<a id="Vercel_AI_Mcp_OAuthClientInformation_ClientIdIssuedAt_"></a>
<a id="Vercel_AI_Mcp_OAuthClientInformation_ClientIdIssuedAt"></a>

### ClientIdIssuedAt


```csharp
public double? ClientIdIssuedAt { get; set; }
```


When the client ID was issued, in seconds since the epoch.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L495)

<a id="Vercel_AI_Mcp_OAuthClientInformation_ClientSecret_"></a>
<a id="Vercel_AI_Mcp_OAuthClientInformation_ClientSecret"></a>

### ClientSecret


```csharp
public string? ClientSecret { get; set; }
```


Client secret.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L492)

<a id="Vercel_AI_Mcp_OAuthClientInformation_ClientSecretExpiresAt_"></a>
<a id="Vercel_AI_Mcp_OAuthClientInformation_ClientSecretExpiresAt"></a>

### ClientSecretExpiresAt


```csharp
public double? ClientSecretExpiresAt { get; set; }
```


When the client secret expires, in seconds since the epoch.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L498)

<a id="Vercel_AI_Mcp_OAuthClientInformation_Issuer_"></a>
<a id="Vercel_AI_Mcp_OAuthClientInformation_Issuer"></a>

### Issuer


```csharp
public string? Issuer { get; set; }
```


Issuer the credentials are bound to.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L501)

<a id="Vercel_AI_Mcp_OAuthClientInformation_TokenEndpoint_"></a>
<a id="Vercel_AI_Mcp_OAuthClientInformation_TokenEndpoint"></a>

### TokenEndpoint


```csharp
public string? TokenEndpoint { get; set; }
```


Token endpoint the credentials are bound to.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L507)

## Methods

<a id="Vercel_AI_Mcp_OAuthClientInformation_Clone_"></a>
<a id="Vercel_AI_Mcp_OAuthClientInformation_Clone"></a>

### Clone()


```csharp
public OAuthClientInformation Clone()
```


Returns a shallow copy, like `{ ...clientInformation }`.

**Returns:** [OAuthClientInformation](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L510)

<a id="Vercel_AI_Mcp_OAuthClientInformation_FromJson_"></a>
<a id="Vercel_AI_Mcp_OAuthClientInformation_FromJson_System_Text_Json_JsonElement_"></a>

### FromJson(JsonElement)


```csharp
public static OAuthClientInformation FromJson(JsonElement element)
```


Reads client information. Unknown properties are dropped.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `element` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [OAuthClientInformation](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L513)

<a id="Vercel_AI_Mcp_OAuthClientInformation_ToJson_"></a>
<a id="Vercel_AI_Mcp_OAuthClientInformation_ToJson"></a>

### ToJson()


```csharp
public virtual JsonObject ToJson()
```


Writes the client information as JSON.

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L521)
