---
title: "GoogleCredentials"
description: "A Google Cloud service account. Maps to GoogleCredentials."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleCredentials"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleCredentials"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleCredentials
```


A Google Cloud service account. Maps to `GoogleCredentials`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexAuthEdge.cs#L17)

## Constructors

<a id="Vercel_AI_Google_GoogleCredentials__ctor_"></a>
<a id="Vercel_AI_Google_GoogleCredentials__ctor_System_String_System_String_System_String_"></a>

### GoogleCredentials(string, string, string?)


```csharp
public GoogleCredentials(string clientEmail, string privateKey, string? privateKeyId = null)
```


Creates credentials.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `clientEmail` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The client email of the service account. |
| `privateKey` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The PKCS#8 PEM private key of the service account. |
| `privateKeyId` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The private key id, sent as the `kid` of the JWT. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexAuthEdge.cs#L23)

## Properties

<a id="Vercel_AI_Google_GoogleCredentials_ClientEmail_"></a>
<a id="Vercel_AI_Google_GoogleCredentials_ClientEmail"></a>

### ClientEmail


```csharp
public string ClientEmail { get; }
```


The client email of the service account.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexAuthEdge.cs#L31)

<a id="Vercel_AI_Google_GoogleCredentials_PrivateKey_"></a>
<a id="Vercel_AI_Google_GoogleCredentials_PrivateKey"></a>

### PrivateKey


```csharp
public string PrivateKey { get; }
```


The PKCS#8 PEM private key of the service account.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexAuthEdge.cs#L34)

<a id="Vercel_AI_Google_GoogleCredentials_PrivateKeyId_"></a>
<a id="Vercel_AI_Google_GoogleCredentials_PrivateKeyId"></a>

### PrivateKeyId


```csharp
public string? PrivateKeyId { get; }
```


The private key id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleVertexAuthEdge.cs#L37)
