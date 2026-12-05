---
title: "OpenIdProviderDiscoveryMetadata"
description: "OpenID Connect Discovery 1.0 provider metadata, which may include the OAuth 2.0 codechallengemethodssupported field. Maps to OpenIdProviderDiscoveryMetadataS..."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenIdProviderDiscoveryMetadata"
  hidden: true
---

<a id="Vercel_AI_Mcp_OpenIdProviderDiscoveryMetadata"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class OpenIdProviderDiscoveryMetadata : AuthorizationServerMetadata
```


OpenID Connect Discovery 1.0 provider metadata, which may include the OAuth 2.0 `code_challenge_methods_supported` field.
Maps to `OpenIdProviderDiscoveryMetadataSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [AuthorizationServerMetadata](/api/Vercel.AI.Mcp/AuthorizationServerMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L448)

## Properties

<a id="Vercel_AI_Mcp_OpenIdProviderDiscoveryMetadata_ClaimsSupported_"></a>
<a id="Vercel_AI_Mcp_OpenIdProviderDiscoveryMetadata_ClaimsSupported"></a>

### ClaimsSupported


```csharp
public IReadOnlyList<string>? ClaimsSupported { get; set; }
```


Claims the provider supports.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L463)

<a id="Vercel_AI_Mcp_OpenIdProviderDiscoveryMetadata_IdTokenSigningAlgValuesSupported_"></a>
<a id="Vercel_AI_Mcp_OpenIdProviderDiscoveryMetadata_IdTokenSigningAlgValuesSupported"></a>

### IdTokenSigningAlgValuesSupported


```csharp
public IReadOnlyList<string> IdTokenSigningAlgValuesSupported { get; set; }
```


ID token signing algorithms the provider supports.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L460)

<a id="Vercel_AI_Mcp_OpenIdProviderDiscoveryMetadata_JwksUri_"></a>
<a id="Vercel_AI_Mcp_OpenIdProviderDiscoveryMetadata_JwksUri"></a>

### JwksUri


```csharp
public string JwksUri { get; set; }
```


JSON Web Key Set URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L454)

<a id="Vercel_AI_Mcp_OpenIdProviderDiscoveryMetadata_SubjectTypesSupported_"></a>
<a id="Vercel_AI_Mcp_OpenIdProviderDiscoveryMetadata_SubjectTypesSupported"></a>

### SubjectTypesSupported


```csharp
public IReadOnlyList<string> SubjectTypesSupported { get; set; }
```


Subject identifier types the provider supports.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L457)

<a id="Vercel_AI_Mcp_OpenIdProviderDiscoveryMetadata_UserinfoEndpoint_"></a>
<a id="Vercel_AI_Mcp_OpenIdProviderDiscoveryMetadata_UserinfoEndpoint"></a>

### UserinfoEndpoint


```csharp
public string? UserinfoEndpoint { get; set; }
```


UserInfo endpoint.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L451)

## Methods

<a id="Vercel_AI_Mcp_OpenIdProviderDiscoveryMetadata_FromJson_"></a>
<a id="Vercel_AI_Mcp_OpenIdProviderDiscoveryMetadata_FromJson_System_Text_Json_JsonElement_"></a>

### FromJson(JsonElement)


```csharp
public static OpenIdProviderDiscoveryMetadata FromJson(JsonElement element)
```


Reads OpenID Connect provider metadata. Unknown properties are ignored.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `element` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [OpenIdProviderDiscoveryMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L466)
