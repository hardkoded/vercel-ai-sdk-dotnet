---
title: "GoogleVertexEdge"
description: "Port of google-vertex-provider-edge.ts and the *-provider-edge.ts files of the Anthropic, MaaS and xAI partner providers: the providers that sign in with a s..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleVertexEdge"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleVertexEdge"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public static class GoogleVertexEdge
```


Port of `google-vertex-provider-edge.ts` and the `*-provider-edge.ts` files of the Anthropic, MaaS and xAI partner providers:
the providers that sign in with a service account through [GoogleVertexAuthEdge](/api/Vercel.AI.Google/GoogleVertexAuthEdge/), without Application Default Credentials.
A token generator that the options already hold is kept.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexEdge.cs#L12)

## Methods

<a id="Vercel_AI_Google_GoogleVertexEdge_CreateGoogleVertex_"></a>
<a id="Vercel_AI_Google_GoogleVertexEdge_CreateGoogleVertex_Vercel_AI_Google_VertexOptions_System_Net_Http_HttpMessageHandler_"></a>

### CreateGoogleVertex(VertexOptions?, HttpMessageHandler?)


```csharp
public static GoogleVertexProvider CreateGoogleVertex(VertexOptions? options = null, HttpMessageHandler? handler = null)
```


Creates a Vertex provider. With an API key (option or `GOOGLE_VERTEX_API_KEY`) the options pass through unchanged.
Otherwise each request gets a token for [GoogleCredentials](/api/Vercel.AI.Google/VertexOptions/#Vercel_AI_Google_VertexOptions_GoogleCredentials).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [VertexOptions](/api/Vercel.AI.Google/VertexOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [GoogleVertexProvider](/api/Vercel.AI.Google/GoogleVertexProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexEdge.cs#L18)

<a id="Vercel_AI_Google_GoogleVertexEdge_CreateGoogleVertexAnthropic_"></a>
<a id="Vercel_AI_Google_GoogleVertexEdge_CreateGoogleVertexAnthropic_Vercel_AI_Google_GoogleVertexAnthropicOptions_System_Net_Http_HttpMessageHandler_"></a>

### CreateGoogleVertexAnthropic(GoogleVertexAnthropicOptions?, HttpMessageHandler?)


```csharp
public static GoogleVertexAnthropicProvider CreateGoogleVertexAnthropic(GoogleVertexAnthropicOptions? options = null, HttpMessageHandler? handler = null)
```


Creates an Anthropic on Vertex provider. Unless [GenerateAuthToken](/api/Vercel.AI.Google/GoogleVertexAnthropicOptions/#Vercel_AI_Google_GoogleVertexAnthropicOptions_GenerateAuthToken) is set,
each request gets a token for [GoogleCredentials](/api/Vercel.AI.Google/GoogleVertexAnthropicOptions/#Vercel_AI_Google_GoogleVertexAnthropicOptions_GoogleCredentials).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GoogleVertexAnthropicOptions](/api/Vercel.AI.Google/GoogleVertexAnthropicOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [GoogleVertexAnthropicProvider](/api/Vercel.AI.Google/GoogleVertexAnthropicProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexEdge.cs#L44)

<a id="Vercel_AI_Google_GoogleVertexEdge_CreateGoogleVertexMaas_"></a>
<a id="Vercel_AI_Google_GoogleVertexEdge_CreateGoogleVertexMaas_Vercel_AI_Google_GoogleVertexPartnerOptions_System_Net_Http_HttpMessageHandler_"></a>

### CreateGoogleVertexMaas(GoogleVertexPartnerOptions, HttpMessageHandler?)


```csharp
public static GoogleVertexMaasProvider CreateGoogleVertexMaas(GoogleVertexPartnerOptions options, HttpMessageHandler? handler = null)
```


Creates a Vertex MaaS provider. Unless [GenerateAuthToken](/api/Vercel.AI.Google/GoogleVertexPartnerOptions/#Vercel_AI_Google_GoogleVertexPartnerOptions_GenerateAuthToken) is set,
each request gets a token for [GoogleCredentials](/api/Vercel.AI.Google/GoogleVertexPartnerOptions/#Vercel_AI_Google_GoogleVertexPartnerOptions_GoogleCredentials).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GoogleVertexPartnerOptions](/api/Vercel.AI.Google/GoogleVertexPartnerOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [GoogleVertexMaasProvider](/api/Vercel.AI.Google/GoogleVertexMaasProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexEdge.cs#L66)

<a id="Vercel_AI_Google_GoogleVertexEdge_CreateGoogleVertexXai_"></a>
<a id="Vercel_AI_Google_GoogleVertexEdge_CreateGoogleVertexXai_Vercel_AI_Google_GoogleVertexPartnerOptions_System_Net_Http_HttpMessageHandler_"></a>

### CreateGoogleVertexXai(GoogleVertexPartnerOptions, HttpMessageHandler?)


```csharp
public static GoogleVertexXaiProvider CreateGoogleVertexXai(GoogleVertexPartnerOptions options, HttpMessageHandler? handler = null)
```


Creates a Vertex xAI provider. Unless [GenerateAuthToken](/api/Vercel.AI.Google/GoogleVertexPartnerOptions/#Vercel_AI_Google_GoogleVertexPartnerOptions_GenerateAuthToken) is set,
each request gets a token for [GoogleCredentials](/api/Vercel.AI.Google/GoogleVertexPartnerOptions/#Vercel_AI_Google_GoogleVertexPartnerOptions_GoogleCredentials).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GoogleVertexPartnerOptions](/api/Vercel.AI.Google/GoogleVertexPartnerOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [GoogleVertexXaiProvider](/api/Vercel.AI.Google/GoogleVertexXaiProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexEdge.cs#L81)
