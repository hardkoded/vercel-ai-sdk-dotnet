---
title: "GoogleVertexNode"
description: "Port of google-vertex-provider.ts: the Vertex provider that authenticates with Application Default Credentials. GoogleVertexProvider is the port of google-ve..."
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


Port of `google-vertex-provider.ts`: the Vertex provider that authenticates with Application Default Credentials.
[GoogleVertexProvider](/api/Vercel.AI.Google/GoogleVertexProvider/) is the port of `google-vertex-provider-base.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexNode.cs#L11)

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexNode.cs#L18)
