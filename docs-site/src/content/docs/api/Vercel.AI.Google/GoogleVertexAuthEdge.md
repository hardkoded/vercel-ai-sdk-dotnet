---
title: "GoogleVertexAuthEdge"
description: "Port of google-vertex-auth-edge.ts: signs a service account JWT and exchanges it for an access token, without Application Default Credentials."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleVertexAuthEdge"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleVertexAuthEdge"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public static class GoogleVertexAuthEdge
```


Port of `google-vertex-auth-edge.ts`: signs a service account JWT and exchanges it for an access token,
without Application Default Credentials.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexAuthEdge.cs#L44)

## Methods

<a id="Vercel_AI_Google_GoogleVertexAuthEdge_GenerateAuthTokenAsync_"></a>
<a id="Vercel_AI_Google_GoogleVertexAuthEdge_GenerateAuthTokenAsync_Vercel_AI_Google_GoogleCredentials_System_Threading_CancellationToken_"></a>

### GenerateAuthTokenAsync(GoogleCredentials?, CancellationToken)


```csharp
public static Task<string> GenerateAuthTokenAsync(GoogleCredentials? credentials = null, CancellationToken cancellationToken = default)
```


Returns an access token for `credentials`, or for the service account of the
`GOOGLE_CLIENT_EMAIL`, `GOOGLE_PRIVATE_KEY` and `GOOGLE_PRIVATE_KEY_ID` environment variables.
Each call requests a new token. Maps to `generateAuthToken`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `credentials` | [GoogleCredentials](/api/Vercel.AI.Google/GoogleCredentials/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception) | The environment does not hold the credentials, or the token request failed. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexAuthEdge.cs#L58)
