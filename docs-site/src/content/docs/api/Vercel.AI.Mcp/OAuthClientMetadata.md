---
title: "OAuthClientMetadata"
description: "OAuth client metadata for dynamic registration (RFC 7591). Maps to OAuthClientMetadataSchema."
editUrl: false
prev: false
next: false
sidebar:
  label: "OAuthClientMetadata"
  hidden: true
---

<a id="Vercel_AI_Mcp_OAuthClientMetadata"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public class OAuthClientMetadata
```


OAuth client metadata for dynamic registration (RFC 7591). Maps to `OAuthClientMetadataSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L546)

## Properties

<a id="Vercel_AI_Mcp_OAuthClientMetadata_ApplicationType_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_ApplicationType"></a>

### ApplicationType


```csharp
public string? ApplicationType { get; set; }
```


`native` or `web`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L552)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_ClientName_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_ClientName"></a>

### ClientName


```csharp
public string? ClientName { get; set; }
```


Client name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L564)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_ClientUri_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_ClientUri"></a>

### ClientUri


```csharp
public string? ClientUri { get; set; }
```


Client home page URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L567)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_Contacts_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_Contacts"></a>

### Contacts


```csharp
public IReadOnlyList<string>? Contacts { get; set; }
```


Contact addresses.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L576)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_GrantTypes_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_GrantTypes"></a>

### GrantTypes


```csharp
public IReadOnlyList<string>? GrantTypes { get; set; }
```


Grant types the client uses.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L558)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_Jwks_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_Jwks"></a>

### Jwks


```csharp
public JsonElement? Jwks { get; set; }
```


Inline JSON Web Key Set.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L588)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_JwksUri_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_JwksUri"></a>

### JwksUri


```csharp
public string? JwksUri { get; set; }
```


JSON Web Key Set URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L585)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_LogoUri_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_LogoUri"></a>

### LogoUri


```csharp
public string? LogoUri { get; set; }
```


Client logo URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L570)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_PolicyUri_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_PolicyUri"></a>

### PolicyUri


```csharp
public string? PolicyUri { get; set; }
```


Privacy policy URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L582)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_RedirectUris_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_RedirectUris"></a>

### RedirectUris


```csharp
public IReadOnlyList<string> RedirectUris { get; set; }
```


Redirect URIs.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L549)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_ResponseTypes_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_ResponseTypes"></a>

### ResponseTypes


```csharp
public IReadOnlyList<string>? ResponseTypes { get; set; }
```


Response types the client uses.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L561)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_Scope_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_Scope"></a>

### Scope


```csharp
public string? Scope { get; set; }
```


Space-separated scopes.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L573)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_SoftwareId_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_SoftwareId"></a>

### SoftwareId


```csharp
public string? SoftwareId { get; set; }
```


Software identifier.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L591)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_SoftwareStatement_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_SoftwareStatement"></a>

### SoftwareStatement


```csharp
public string? SoftwareStatement { get; set; }
```


Software statement.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L597)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_SoftwareVersion_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_SoftwareVersion"></a>

### SoftwareVersion


```csharp
public string? SoftwareVersion { get; set; }
```


Software version.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L594)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_TokenEndpointAuthMethod_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_TokenEndpointAuthMethod"></a>

### TokenEndpointAuthMethod


```csharp
public string? TokenEndpointAuthMethod { get; set; }
```


Client authentication method of the token endpoint.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L555)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_TosUri_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_TosUri"></a>

### TosUri


```csharp
public string? TosUri { get; set; }
```


Terms of service URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L579)

## Methods

<a id="Vercel_AI_Mcp_OAuthClientMetadata_Clone_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_Clone"></a>

### Clone()


```csharp
public OAuthClientMetadata Clone()
```


Returns a shallow copy, like `{ ...clientMetadata }`.

**Returns:** [OAuthClientMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L600)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_FromJson_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_FromJson_System_Text_Json_JsonElement_"></a>

### FromJson(JsonElement)


```csharp
public static OAuthClientMetadata FromJson(JsonElement element)
```


Reads client metadata. Unknown properties are dropped.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `element` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [OAuthClientMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L603)

<a id="Vercel_AI_Mcp_OAuthClientMetadata_ToJson_"></a>
<a id="Vercel_AI_Mcp_OAuthClientMetadata_ToJson"></a>

### ToJson()


```csharp
public virtual JsonObject ToJson()
```


Writes the client metadata as JSON.

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuthTypes.cs#L611)
