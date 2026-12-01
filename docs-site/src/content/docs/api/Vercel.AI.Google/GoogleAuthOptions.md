---
title: "GoogleAuthOptions"
description: "Authentication options for Application Default Credentials. Maps to GoogleAuthOptions of google-auth-library."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleAuthOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleAuthOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleAuthOptions
```


Authentication options for Application Default Credentials. Maps to `GoogleAuthOptions` of `google-auth-library`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexAuthGoogleAuthLibrary.cs#L13)

## Properties

<a id="Vercel_AI_Google_GoogleAuthOptions_KeyFile_"></a>
<a id="Vercel_AI_Google_GoogleAuthOptions_KeyFile"></a>

### KeyFile


```csharp
public string? KeyFile { get; set; }
```


Path of a service account or authorized user JSON key file. Maps to `keyFile`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexAuthGoogleAuthLibrary.cs#L19)

<a id="Vercel_AI_Google_GoogleAuthOptions_ProjectId_"></a>
<a id="Vercel_AI_Google_GoogleAuthOptions_ProjectId"></a>

### ProjectId


```csharp
public string? ProjectId { get; set; }
```


Project id. Maps to `projectId`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexAuthGoogleAuthLibrary.cs#L22)

<a id="Vercel_AI_Google_GoogleAuthOptions_Scopes_"></a>
<a id="Vercel_AI_Google_GoogleAuthOptions_Scopes"></a>

### Scopes


```csharp
public IReadOnlyList<string>? Scopes { get; set; }
```


OAuth scopes. Defaults to `https://www.googleapis.com/auth/cloud-platform`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexAuthGoogleAuthLibrary.cs#L16)
