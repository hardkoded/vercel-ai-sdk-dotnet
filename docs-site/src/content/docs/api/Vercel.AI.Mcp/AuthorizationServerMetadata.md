---
title: "AuthorizationServerMetadata"
description: "Authorization server metadata, either OAuthMetadata or OpenIdProviderDiscoveryMetadata. Maps to AuthorizationServerMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "AuthorizationServerMetadata"
  hidden: true
---

<a id="Vercel_AI_Mcp_AuthorizationServerMetadata"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public abstract class AuthorizationServerMetadata
```


Authorization server metadata, either [OAuthMetadata](/api/Vercel.AI.Mcp/OAuthMetadata/) or [OpenIdProviderDiscoveryMetadata](/api/Vercel.AI.Mcp/OpenIdProviderDiscoveryMetadata/).
Maps to `AuthorizationServerMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [OAuthMetadata](/api/Vercel.AI.Mcp/OAuthMetadata/), [OpenIdProviderDiscoveryMetadata](/api/Vercel.AI.Mcp/OpenIdProviderDiscoveryMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L360)

## Properties

<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_AuthorizationEndpoint_"></a>
<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_AuthorizationEndpoint"></a>

### AuthorizationEndpoint


```csharp
public string AuthorizationEndpoint { get; set; }
```


Authorization endpoint.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L366)

<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_AuthorizationResponseIssParameterSupported_"></a>
<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_AuthorizationResponseIssParameterSupported"></a>

### AuthorizationResponseIssParameterSupported


```csharp
public bool? AuthorizationResponseIssParameterSupported { get; set; }
```


Whether the server returns `iss` in authorization responses.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L375)

<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_ClientIdMetadataDocumentSupported_"></a>
<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_ClientIdMetadataDocumentSupported"></a>

### ClientIdMetadataDocumentSupported


```csharp
public bool? ClientIdMetadataDocumentSupported { get; set; }
```


Whether the server supports client ID metadata documents.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L378)

<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_CodeChallengeMethodsSupported_"></a>
<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_CodeChallengeMethodsSupported"></a>

### CodeChallengeMethodsSupported


```csharp
public IReadOnlyList<string>? CodeChallengeMethodsSupported { get; set; }
```


PKCE code challenge methods the server supports.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L390)

<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_GrantTypesSupported_"></a>
<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_GrantTypesSupported"></a>

### GrantTypesSupported


```csharp
public IReadOnlyList<string>? GrantTypesSupported { get; set; }
```


Grant types the server supports.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L387)

<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_Issuer_"></a>
<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_Issuer"></a>

### Issuer


```csharp
public string Issuer { get; set; }
```


Issuer identifier.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L363)

<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_RegistrationEndpoint_"></a>
<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_RegistrationEndpoint"></a>

### RegistrationEndpoint


```csharp
public string? RegistrationEndpoint { get; set; }
```


Dynamic client registration endpoint.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L372)

<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_ResponseTypesSupported_"></a>
<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_ResponseTypesSupported"></a>

### ResponseTypesSupported


```csharp
public IReadOnlyList<string> ResponseTypesSupported { get; set; }
```


Response types the server supports.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L384)

<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_ScopesSupported_"></a>
<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_ScopesSupported"></a>

### ScopesSupported


```csharp
public IReadOnlyList<string>? ScopesSupported { get; set; }
```


Scopes the server supports.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L381)

<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_TokenEndpoint_"></a>
<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_TokenEndpoint"></a>

### TokenEndpoint


```csharp
public string TokenEndpoint { get; set; }
```


Token endpoint.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L369)

<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_TokenEndpointAuthMethodsSupported_"></a>
<a id="Vercel_AI_Mcp_AuthorizationServerMetadata_TokenEndpointAuthMethodsSupported"></a>

### TokenEndpointAuthMethodsSupported


```csharp
public IReadOnlyList<string>? TokenEndpointAuthMethodsSupported { get; set; }
```


Client authentication methods of the token endpoint.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L393)
