---
title: "GoogleVertexNode"
description: "Port of google-vertex-provider.ts and the -provider-node.ts files of the Anthropic, MaaS and xAI partner providers: the providers that authenticate with Appl..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleVertexNode"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleVertexNode"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public static class GoogleVertexNode
```


Port of `google-vertex-provider.ts` and the `*-provider-node.ts` files of the Anthropic, MaaS and xAI partner providers:
the providers that authenticate with Application Default Credentials.
[GoogleVertexProvider](/api/Vercel.AI.Google/GoogleVertexProvider/) is the port of `google-vertex-provider-base.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexNode.cs#L12)

## Methods

<a id="Vercel_AI_Google_GoogleVertexNode_CreateGoogleVertex_"></a>
<a id="Vercel_AI_Google_GoogleVertexNode_CreateGoogleVertex_Vercel_AI_Google_VertexOptions_System_Net_Http_HttpMessageHandler_"></a>

### CreateGoogleVertex(VertexOptions?, HttpMessageHandler?)


```csharp
public static GoogleVertexProvider CreateGoogleVertex(VertexOptions? options = null, HttpMessageHandler? handler = null)
```


Creates a Vertex provider. With an API key (option or `GOOGLE_VERTEX_API_KEY`) the options pass through unchanged.
Otherwise one token generator is created for the provider from [GoogleAuthOptions](/api/Vercel.AI.Google/VertexOptions/#Vercel_AI_Google_VertexOptions_GoogleAuthOptions),
with [Project](/api/Vercel.AI.Google/VertexOptions/#Vercel_AI_Google_VertexOptions_Project) as the project id unless the auth options set one.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [VertexOptions](/api/Vercel.AI.Google/VertexOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [GoogleVertexProvider](/api/Vercel.AI.Google/GoogleVertexProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexNode.cs#L19)

<a id="Vercel_AI_Google_GoogleVertexNode_CreateGoogleVertexAnthropic_"></a>
<a id="Vercel_AI_Google_GoogleVertexNode_CreateGoogleVertexAnthropic_Vercel_AI_Google_GoogleVertexAnthropicOptions_System_Net_Http_HttpMessageHandler_"></a>

### CreateGoogleVertexAnthropic(GoogleVertexAnthropicOptions?, HttpMessageHandler?)


```csharp
public static GoogleVertexAnthropicProvider CreateGoogleVertexAnthropic(GoogleVertexAnthropicOptions? options = null, HttpMessageHandler? handler = null)
```


Port of `createGoogleVertexAnthropic` of `google-vertex-anthropic-provider-node.ts`.
Unless [GenerateAuthToken](/api/Vercel.AI.Google/GoogleVertexAnthropicOptions/#Vercel_AI_Google_GoogleVertexAnthropicOptions_GenerateAuthToken) is set, one token generator is created for the provider
from [GoogleAuthOptions](/api/Vercel.AI.Google/GoogleVertexAnthropicOptions/#Vercel_AI_Google_GoogleVertexAnthropicOptions_GoogleAuthOptions).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GoogleVertexAnthropicOptions](/api/Vercel.AI.Google/GoogleVertexAnthropicOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [GoogleVertexAnthropicProvider](/api/Vercel.AI.Google/GoogleVertexAnthropicProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexNode.cs#L70)

<a id="Vercel_AI_Google_GoogleVertexNode_CreateGoogleVertexMaas_"></a>
<a id="Vercel_AI_Google_GoogleVertexNode_CreateGoogleVertexMaas_Vercel_AI_Google_GoogleVertexPartnerOptions_System_Net_Http_HttpMessageHandler_"></a>

### CreateGoogleVertexMaas(GoogleVertexPartnerOptions, HttpMessageHandler?)


```csharp
public static GoogleVertexMaasProvider CreateGoogleVertexMaas(GoogleVertexPartnerOptions options, HttpMessageHandler? handler = null)
```


Port of `createGoogleVertexMaas` of `google-vertex-maas-provider-node.ts`.
One token generator is created for the provider from [GoogleAuthOptions](/api/Vercel.AI.Google/GoogleVertexPartnerOptions/#Vercel_AI_Google_GoogleVertexPartnerOptions_GoogleAuthOptions).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GoogleVertexPartnerOptions](/api/Vercel.AI.Google/GoogleVertexPartnerOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [GoogleVertexMaasProvider](/api/Vercel.AI.Google/GoogleVertexMaasProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexNode.cs#L92)

<a id="Vercel_AI_Google_GoogleVertexNode_CreateGoogleVertexXai_"></a>
<a id="Vercel_AI_Google_GoogleVertexNode_CreateGoogleVertexXai_Vercel_AI_Google_GoogleVertexPartnerOptions_System_Net_Http_HttpMessageHandler_"></a>

### CreateGoogleVertexXai(GoogleVertexPartnerOptions, HttpMessageHandler?)


```csharp
public static GoogleVertexXaiProvider CreateGoogleVertexXai(GoogleVertexPartnerOptions options, HttpMessageHandler? handler = null)
```


Port of `createGoogleVertexXai` of `google-vertex-xai-provider-node.ts`.
One token generator is created for the provider from [GoogleAuthOptions](/api/Vercel.AI.Google/GoogleVertexPartnerOptions/#Vercel_AI_Google_GoogleVertexPartnerOptions_GoogleAuthOptions).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GoogleVertexPartnerOptions](/api/Vercel.AI.Google/GoogleVertexPartnerOptions/) |  |
| `handler` | [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) |  |

**Returns:** [GoogleVertexXaiProvider](/api/Vercel.AI.Google/GoogleVertexXaiProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexNode.cs#L107)
