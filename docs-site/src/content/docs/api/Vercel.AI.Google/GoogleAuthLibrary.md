---
title: "GoogleAuthLibrary"
description: "Port of google-vertex-auth-google-auth-library.ts (createAuthTokenGenerator)."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleAuthLibrary"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleAuthLibrary"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public static class GoogleAuthLibrary
```


Port of `google-vertex-auth-google-auth-library.ts` (`createAuthTokenGenerator`).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexAuthGoogleAuthLibrary.cs#L41)

## Methods

<a id="Vercel_AI_Google_GoogleAuthLibrary_CreateAuthTokenGenerator_"></a>
<a id="Vercel_AI_Google_GoogleAuthLibrary_CreateAuthTokenGenerator_Vercel_AI_Google_GoogleAuthOptions_"></a>

### CreateAuthTokenGenerator(GoogleAuthOptions?)


```csharp
public static Func<CancellationToken, Task<string?>> CreateAuthTokenGenerator(GoogleAuthOptions? options = null)
```


Creates one token generator for &lt;code class="paramref"&gt;options&lt;/code&gt;. The credential is resolved once and reused.
The generator returns null when no token is received.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [GoogleAuthOptions](/api/Vercel.AI.Google/GoogleAuthOptions/) |  |

**Returns:** [Func&lt;CancellationToken, Task&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexAuthGoogleAuthLibrary.cs#L49)
