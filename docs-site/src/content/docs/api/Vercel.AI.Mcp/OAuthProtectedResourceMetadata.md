---
title: "OAuthProtectedResourceMetadata"
description: "OAuth 2.0 Protected Resource Metadata (RFC 9728). Maps to OAuthProtectedResourceMetadataSchema."
editUrl: false
prev: false
next: false
sidebar:
  label: "OAuthProtectedResourceMetadata"
  hidden: true
---

<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public sealed class OAuthProtectedResourceMetadata
```


OAuth 2.0 Protected Resource Metadata (RFC 9728). Maps to `OAuthProtectedResourceMetadataSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L265)

## Properties

<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_AuthorizationDetailsTypesSupported_"></a>
<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_AuthorizationDetailsTypesSupported"></a>

### AuthorizationDetailsTypesSupported


```csharp
public IReadOnlyList<string>? AuthorizationDetailsTypesSupported { get; set; }
```


Authorization details types the resource supports.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L301)

<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_AuthorizationServers_"></a>
<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_AuthorizationServers"></a>

### AuthorizationServers


```csharp
public IReadOnlyList<string>? AuthorizationServers { get; set; }
```


Authorization servers that can issue tokens for the resource.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L271)

<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_BearerMethodsSupported_"></a>
<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_BearerMethodsSupported"></a>

### BearerMethodsSupported


```csharp
public IReadOnlyList<string>? BearerMethodsSupported { get; set; }
```


Bearer token methods the resource supports.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L280)

<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_DpopBoundAccessTokensRequired_"></a>
<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_DpopBoundAccessTokensRequired"></a>

### DpopBoundAccessTokensRequired


```csharp
public bool? DpopBoundAccessTokensRequired { get; set; }
```


Whether DPoP-bound tokens are required.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L307)

<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_DpopSigningAlgValuesSupported_"></a>
<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_DpopSigningAlgValuesSupported"></a>

### DpopSigningAlgValuesSupported


```csharp
public IReadOnlyList<string>? DpopSigningAlgValuesSupported { get; set; }
```


DPoP signing algorithms the resource supports.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L304)

<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_JwksUri_"></a>
<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_JwksUri"></a>

### JwksUri


```csharp
public string? JwksUri { get; set; }
```


URL of the resource's JSON Web Key Set.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L274)

<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_Resource_"></a>
<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_Resource"></a>

### Resource


```csharp
public string Resource { get; set; }
```


Resource identifier.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L268)

<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_ResourceDocumentation_"></a>
<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_ResourceDocumentation"></a>

### ResourceDocumentation


```csharp
public string? ResourceDocumentation { get; set; }
```


Resource documentation URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L289)

<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_ResourceName_"></a>
<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_ResourceName"></a>

### ResourceName


```csharp
public string? ResourceName { get; set; }
```


Human-readable resource name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L286)

<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_ResourcePolicyUri_"></a>
<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_ResourcePolicyUri"></a>

### ResourcePolicyUri


```csharp
public string? ResourcePolicyUri { get; set; }
```


Resource policy URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L292)

<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_ResourceSigningAlgValuesSupported_"></a>
<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_ResourceSigningAlgValuesSupported"></a>

### ResourceSigningAlgValuesSupported


```csharp
public IReadOnlyList<string>? ResourceSigningAlgValuesSupported { get; set; }
```


Signing algorithms the resource supports.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L283)

<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_ResourceTosUri_"></a>
<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_ResourceTosUri"></a>

### ResourceTosUri


```csharp
public string? ResourceTosUri { get; set; }
```


Resource terms of service URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L295)

<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_ScopesSupported_"></a>
<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_ScopesSupported"></a>

### ScopesSupported


```csharp
public IReadOnlyList<string>? ScopesSupported { get; set; }
```


Scopes the resource supports.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L277)

<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_TlsClientCertificateBoundAccessTokens_"></a>
<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_TlsClientCertificateBoundAccessTokens"></a>

### TlsClientCertificateBoundAccessTokens


```csharp
public bool? TlsClientCertificateBoundAccessTokens { get; set; }
```


Whether tokens are bound to client certificates.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L298)

## Methods

<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_FromJson_"></a>
<a id="Vercel_AI_Mcp_OAuthProtectedResourceMetadata_FromJson_System_Text_Json_JsonElement_"></a>

### FromJson(JsonElement)


```csharp
public static OAuthProtectedResourceMetadata FromJson(JsonElement element)
```


Reads protected resource metadata. Unknown properties are ignored.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `element` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [OAuthProtectedResourceMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L310)
