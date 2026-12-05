---
title: "OAuth"
description: "The OAuth client of the MCP SDK. Maps to the functions exported by oauth.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "OAuth"
  hidden: true
---

<a id="Vercel_AI_Mcp_OAuth"></a>

Namespace: [Vercel.AI.Mcp](/api/Vercel.AI.Mcp/)


```csharp
public static class OAuth
```


The OAuth client of the MCP SDK. Maps to the functions exported by `oauth.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L349)

## Methods

<a id="Vercel_AI_Mcp_OAuth_AuthAsync_"></a>
<a id="Vercel_AI_Mcp_OAuth_AuthAsync_Vercel_AI_Mcp_IOAuthClientProvider_System_String_System_String_System_String_System_String_System_String_System_Uri_Vercel_AI_Util_DownloadFetch_System_Threading_CancellationToken_"></a>

### AuthAsync(IOAuthClientProvider, string, string?, string?, string?, string?, Uri?, DownloadFetch?, CancellationToken)


```csharp
public static Task<AuthResult> AuthAsync(IOAuthClientProvider provider, string serverUrl, string? authorizationCode = null, string? callbackState = null, string? callbackIssuer = null, string? scope = null, Uri? resourceMetadataUrl = null, DownloadFetch? fetchFn = null, CancellationToken cancellationToken = default)
```


Runs the OAuth flow for &lt;code class="paramref"&gt;serverUrl&lt;/code&gt;: discovers metadata, registers the client when needed, refreshes or
exchanges tokens, or redirects the user to the authorization server.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [IOAuthClientProvider](/api/Vercel.AI.Mcp/IOAuthClientProvider/) | Stores credentials and redirects the user. |
| `serverUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) | MCP server URL. |
| `authorizationCode` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The code from the authorization callback. |
| `callbackState` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The `state` from the authorization callback. |
| `callbackIssuer` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The `iss` parameter of the authorization response. |
| `scope` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Scope to request, such as the one from a `WWW-Authenticate` challenge. |
| `resourceMetadataUrl` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri) | Protected resource metadata URL from a `WWW-Authenticate` challenge. |
| `fetchFn` | [DownloadFetch](/api/Vercel.AI.Util/DownloadFetch/) | Fetch used for OAuth requests. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) | Cancellation token. |

**Returns:** [Task&lt;AuthResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L980)

<a id="Vercel_AI_Mcp_OAuth_BuildDiscoveryUrls_"></a>
<a id="Vercel_AI_Mcp_OAuth_BuildDiscoveryUrls_System_String_"></a>

### BuildDiscoveryUrls(string)


```csharp
public static IReadOnlyList<(Uri Url, string Type, string ExpectedIssuer)> BuildDiscoveryUrls(string authorizationServerUrl)
```


Builds the discovery URLs to try for authorization server metadata, in priority order: OAuth metadata at the given URL, OAuth
metadata at the root when the URL has a path, then the OIDC metadata endpoints.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `authorizationServerUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IReadOnlyList&lt;(Uri Url, string Type, string ExpectedIssuer)&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L488)

<a id="Vercel_AI_Mcp_OAuth_DiscoverAuthorizationServerMetadataAsync_"></a>
<a id="Vercel_AI_Mcp_OAuth_DiscoverAuthorizationServerMetadataAsync_System_String_Vercel_AI_Util_DownloadFetch_System_String_System_String_System_Threading_CancellationToken_"></a>

### DiscoverAuthorizationServerMetadataAsync(string, DownloadFetch?, string?, string?, CancellationToken)


```csharp
public static Task<AuthorizationServerMetadata?> DiscoverAuthorizationServerMetadataAsync(string authorizationServerUrl, DownloadFetch? fetchFn = null, string? protocolVersion = null, string? trustedOrigin = null, CancellationToken cancellationToken = default)
```


Discovers the metadata of an authorization server (RFC 8414, then OpenID Connect Discovery).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `authorizationServerUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `fetchFn` | [DownloadFetch](/api/Vercel.AI.Util/DownloadFetch/) |  |
| `protocolVersion` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `trustedOrigin` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;AuthorizationServerMetadata&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L535)

<a id="Vercel_AI_Mcp_OAuth_DiscoverOAuthProtectedResourceMetadataAsync_"></a>
<a id="Vercel_AI_Mcp_OAuth_DiscoverOAuthProtectedResourceMetadataAsync_System_String_System_String_System_Uri_Vercel_AI_Util_DownloadFetch_System_Threading_CancellationToken_"></a>

### DiscoverOAuthProtectedResourceMetadataAsync(string, string?, Uri?, DownloadFetch?, CancellationToken)


```csharp
public static Task<OAuthProtectedResourceMetadata> DiscoverOAuthProtectedResourceMetadataAsync(string serverUrl, string? protocolVersion = null, Uri? resourceMetadataUrl = null, DownloadFetch? fetchFn = null, CancellationToken cancellationToken = default)
```


Discovers the protected resource metadata of &lt;code class="paramref"&gt;serverUrl&lt;/code&gt; (RFC 9728).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `serverUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `protocolVersion` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `resourceMetadataUrl` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri) |  |
| `fetchFn` | [DownloadFetch](/api/Vercel.AI.Util/DownloadFetch/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;OAuthProtectedResourceMetadata&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L444)

<a id="Vercel_AI_Mcp_OAuth_ExchangeAuthorizationAsync_"></a>
<a id="Vercel_AI_Mcp_OAuth_ExchangeAuthorizationAsync_System_String_Vercel_AI_Mcp_OAuthClientInformation_System_String_System_String_System_String_Vercel_AI_Mcp_AuthorizationServerMetadata_System_Uri_System_Func_Vercel_AI_Util_HeaderCollection_Vercel_AI_Mcp_UrlSearchParams_System_String_Vercel_AI_Mcp_AuthorizationServerMetadata_System_Threading_Tasks_Task__Vercel_AI_Util_DownloadFetch_System_String_System_Threading_CancellationToken_"></a>

### `ExchangeAuthorizationAsync(string, OAuthClientInformation, string, string, string, AuthorizationServerMetadata?, Uri?, Func<HeaderCollection, UrlSearchParams, string, AuthorizationServerMetadata?, Task>?, DownloadFetch?, string?, CancellationToken)`


```csharp
public static Task<OAuthTokens> ExchangeAuthorizationAsync(string authorizationServerUrl, OAuthClientInformation clientInformation, string authorizationCode, string codeVerifier, string redirectUri, AuthorizationServerMetadata? metadata = null, Uri? resource = null, Func<HeaderCollection, UrlSearchParams, string, AuthorizationServerMetadata?, Task>? addClientAuthentication = null, DownloadFetch? fetchFn = null, string? trustedOrigin = null, CancellationToken cancellationToken = default)
```


Exchanges an authorization code for tokens. Picks the best client authentication method the server supports, or falls back
to a default when the metadata is missing.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `authorizationServerUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `clientInformation` | [OAuthClientInformation](/api/Vercel.AI.Mcp/OAuthClientInformation/) |  |
| `authorizationCode` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `codeVerifier` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `redirectUri` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `metadata` | [AuthorizationServerMetadata](/api/Vercel.AI.Mcp/AuthorizationServerMetadata/) |  |
| `resource` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri) |  |
| `addClientAuthentication` | [Func&lt;HeaderCollection, UrlSearchParams, string, AuthorizationServerMetadata, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-5) |  |
| `fetchFn` | [DownloadFetch](/api/Vercel.AI.Util/DownloadFetch/) |  |
| `trustedOrigin` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;OAuthTokens&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L698)

<a id="Vercel_AI_Mcp_OAuth_ExtractResourceMetadataUrl_"></a>
<a id="Vercel_AI_Mcp_OAuth_ExtractResourceMetadataUrl_System_Net_Http_HttpResponseMessage_"></a>

### ExtractResourceMetadataUrl(HttpResponseMessage)


```csharp
public static Uri? ExtractResourceMetadataUrl(HttpResponseMessage response)
```


Extracts the OAuth 2.0 Protected Resource Metadata URL from a `WWW-Authenticate` header (RFC 9728).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `response` | [HttpResponseMessage](https://learn.microsoft.com/dotnet/api/system.net.http.httpresponsemessage) |  |

**Returns:** [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L432)

<a id="Vercel_AI_Mcp_OAuth_ExtractResourceMetadataUrl_Vercel_AI_Util_DownloadResponse_"></a>

### ExtractResourceMetadataUrl(DownloadResponse)


```csharp
public static Uri? ExtractResourceMetadataUrl(DownloadResponse response)
```


Extracts the OAuth 2.0 Protected Resource Metadata URL from a `WWW-Authenticate` header (RFC 9728).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `response` | [DownloadResponse](/api/Vercel.AI.Util/DownloadResponse/) |  |

**Returns:** [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L438)

<a id="Vercel_AI_Mcp_OAuth_ExtractWWWAuthenticateParams_"></a>
<a id="Vercel_AI_Mcp_OAuth_ExtractWWWAuthenticateParams_System_Net_Http_HttpResponseMessage_"></a>

### ExtractWWWAuthenticateParams(HttpResponseMessage)


```csharp
public static WWWAuthenticateParams ExtractWWWAuthenticateParams(HttpResponseMessage response)
```


Reads the parameters of a `Bearer` challenge in the `WWW-Authenticate` header of &lt;code class="paramref"&gt;response&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `response` | [HttpResponseMessage](https://learn.microsoft.com/dotnet/api/system.net.http.httpresponsemessage) |  |

**Returns:** [WWWAuthenticateParams](/api/Vercel.AI.Mcp/WWWAuthenticateParams/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L371)

<a id="Vercel_AI_Mcp_OAuth_ExtractWWWAuthenticateParams_System_String_"></a>

### ExtractWWWAuthenticateParams(string?)


```csharp
public static WWWAuthenticateParams ExtractWWWAuthenticateParams(string? header)
```


Reads the parameters of a `Bearer` challenge from the value of a `WWW-Authenticate` header.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `header` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [WWWAuthenticateParams](/api/Vercel.AI.Mcp/WWWAuthenticateParams/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L397)

<a id="Vercel_AI_Mcp_OAuth_ExtractWWWAuthenticateParams_Vercel_AI_Util_DownloadResponse_"></a>

### ExtractWWWAuthenticateParams(DownloadResponse)


```csharp
public static WWWAuthenticateParams ExtractWWWAuthenticateParams(DownloadResponse response)
```


Reads the parameters of a `Bearer` challenge in the `WWW-Authenticate` header of &lt;code class="paramref"&gt;response&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `response` | [DownloadResponse](/api/Vercel.AI.Util/DownloadResponse/) |  |

**Returns:** [WWWAuthenticateParams](/api/Vercel.AI.Mcp/WWWAuthenticateParams/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L386)

<a id="Vercel_AI_Mcp_OAuth_ParseErrorResponse_"></a>
<a id="Vercel_AI_Mcp_OAuth_ParseErrorResponse_System_String_System_Nullable_System_Int32__"></a>

### ParseErrorResponse(string, int?)


```csharp
public static MCPClientOAuthError ParseErrorResponse(string body, int? statusCode = null)
```


Parses an OAuth error response. A standard OAuth 2.0 error becomes the matching error type. Anything else becomes a
[ServerError](/api/Vercel.AI.Mcp/ServerError/) that includes the status and the raw body.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `body` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `statusCode` | [int?](https://learn.microsoft.com/dotnet/api/system.int32) |  |

**Returns:** [MCPClientOAuthError](/api/Vercel.AI.Mcp/MCPClientOAuthError/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L938)

<a id="Vercel_AI_Mcp_OAuth_ParseErrorResponse_Vercel_AI_Util_DownloadResponse_"></a>

### ParseErrorResponse(DownloadResponse)


```csharp
public static MCPClientOAuthError ParseErrorResponse(DownloadResponse response)
```


Parses an OAuth error response. A standard OAuth 2.0 error becomes the matching error type. Anything else becomes a
[ServerError](/api/Vercel.AI.Mcp/ServerError/) that includes the status and the raw body.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `response` | [DownloadResponse](/api/Vercel.AI.Util/DownloadResponse/) |  |

**Returns:** [MCPClientOAuthError](/api/Vercel.AI.Mcp/MCPClientOAuthError/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L924)

<a id="Vercel_AI_Mcp_OAuth_RefreshAuthorizationAsync_"></a>
<a id="Vercel_AI_Mcp_OAuth_RefreshAuthorizationAsync_System_String_Vercel_AI_Mcp_OAuthClientInformation_System_String_Vercel_AI_Mcp_AuthorizationServerMetadata_System_Uri_System_Func_Vercel_AI_Util_HeaderCollection_Vercel_AI_Mcp_UrlSearchParams_System_String_Vercel_AI_Mcp_AuthorizationServerMetadata_System_Threading_Tasks_Task__Vercel_AI_Util_DownloadFetch_System_String_System_Threading_CancellationToken_"></a>

### `RefreshAuthorizationAsync(string, OAuthClientInformation, string, AuthorizationServerMetadata?, Uri?, Func<HeaderCollection, UrlSearchParams, string, AuthorizationServerMetadata?, Task>?, DownloadFetch?, string?, CancellationToken)`


```csharp
public static Task<OAuthTokens> RefreshAuthorizationAsync(string authorizationServerUrl, OAuthClientInformation clientInformation, string refreshToken, AuthorizationServerMetadata? metadata = null, Uri? resource = null, Func<HeaderCollection, UrlSearchParams, string, AuthorizationServerMetadata?, Task>? addClientAuthentication = null, DownloadFetch? fetchFn = null, string? trustedOrigin = null, CancellationToken cancellationToken = default)
```


Exchanges a refresh token for new tokens. Keeps the original refresh token when the response has none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `authorizationServerUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `clientInformation` | [OAuthClientInformation](/api/Vercel.AI.Mcp/OAuthClientInformation/) |  |
| `refreshToken` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `metadata` | [AuthorizationServerMetadata](/api/Vercel.AI.Mcp/AuthorizationServerMetadata/) |  |
| `resource` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri) |  |
| `addClientAuthentication` | [Func&lt;HeaderCollection, UrlSearchParams, string, AuthorizationServerMetadata, Task&gt;](https://learn.microsoft.com/dotnet/api/system.func-5) |  |
| `fetchFn` | [DownloadFetch](/api/Vercel.AI.Util/DownloadFetch/) |  |
| `trustedOrigin` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;OAuthTokens&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L781)

<a id="Vercel_AI_Mcp_OAuth_RegisterClientAsync_"></a>
<a id="Vercel_AI_Mcp_OAuth_RegisterClientAsync_System_String_Vercel_AI_Mcp_OAuthClientMetadata_Vercel_AI_Mcp_AuthorizationServerMetadata_Vercel_AI_Util_DownloadFetch_System_String_System_Threading_CancellationToken_"></a>

### RegisterClientAsync(string, OAuthClientMetadata, AuthorizationServerMetadata?, DownloadFetch?, string?, CancellationToken)


```csharp
public static Task<OAuthClientInformationFull> RegisterClientAsync(string authorizationServerUrl, OAuthClientMetadata clientMetadata, AuthorizationServerMetadata? metadata = null, DownloadFetch? fetchFn = null, string? trustedOrigin = null, CancellationToken cancellationToken = default)
```


Performs OAuth 2.0 Dynamic Client Registration (RFC 7591).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `authorizationServerUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `clientMetadata` | [OAuthClientMetadata](/api/Vercel.AI.Mcp/OAuthClientMetadata/) |  |
| `metadata` | [AuthorizationServerMetadata](/api/Vercel.AI.Mcp/AuthorizationServerMetadata/) |  |
| `fetchFn` | [DownloadFetch](/api/Vercel.AI.Util/DownloadFetch/) |  |
| `trustedOrigin` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;OAuthClientInformationFull&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L867)

<a id="Vercel_AI_Mcp_OAuth_SelectResourceURLAsync_"></a>
<a id="Vercel_AI_Mcp_OAuth_SelectResourceURLAsync_System_String_Vercel_AI_Mcp_IOAuthClientProvider_Vercel_AI_Mcp_OAuthProtectedResourceMetadata_"></a>

### SelectResourceURLAsync(string, IOAuthClientProvider, OAuthProtectedResourceMetadata?)


```csharp
public static Task<Uri> SelectResourceURLAsync(string serverUrl, IOAuthClientProvider provider, OAuthProtectedResourceMetadata? resourceMetadata = null)
```


Validates and selects the resource value sent to the authorization server.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `serverUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `provider` | [IOAuthClientProvider](/api/Vercel.AI.Mcp/IOAuthClientProvider/) |  |
| `resourceMetadata` | [OAuthProtectedResourceMetadata](/api/Vercel.AI.Mcp/OAuthProtectedResourceMetadata/) |  |

**Returns:** [Task&lt;Uri&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L1078)

<a id="Vercel_AI_Mcp_OAuth_StartAuthorizationAsync_"></a>
<a id="Vercel_AI_Mcp_OAuth_StartAuthorizationAsync_System_String_Vercel_AI_Mcp_OAuthClientInformation_System_String_Vercel_AI_Mcp_AuthorizationServerMetadata_System_String_System_String_System_Uri_"></a>

### StartAuthorizationAsync(string, OAuthClientInformation, string, AuthorizationServerMetadata?, string?, string?, Uri?)


```csharp
public static Task<(Uri AuthorizationUrl, string CodeVerifier)> StartAuthorizationAsync(string authorizationServerUrl, OAuthClientInformation clientInformation, string redirectUrl, AuthorizationServerMetadata? metadata = null, string? scope = null, string? state = null, Uri? resource = null)
```


Starts the authorization code flow with PKCE. Returns the authorization URL and the code verifier to save.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `authorizationServerUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `clientInformation` | [OAuthClientInformation](/api/Vercel.AI.Mcp/OAuthClientInformation/) |  |
| `redirectUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `metadata` | [AuthorizationServerMetadata](/api/Vercel.AI.Mcp/AuthorizationServerMetadata/) |  |
| `scope` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `state` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `resource` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri) |  |

**Returns:** [Task&lt;(Uri AuthorizationUrl, string CodeVerifier)&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mcp/OAuth.cs#L622)
