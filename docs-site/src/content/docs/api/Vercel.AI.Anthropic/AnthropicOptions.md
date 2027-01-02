---
title: "AnthropicOptions"
description: "Anthropic Messages API settings."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicOptions"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicOptions"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public class AnthropicOptions
```


Anthropic Messages API settings.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L15)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicOptions_AccessKeyId_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_AccessKeyId"></a>

### AccessKeyId


```csharp
public string? AccessKeyId { get; set; }
```


AWS access key. Used when no Anthropic API key is configured.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L79)

<a id="Vercel_AI_Anthropic_AnthropicOptions_ApiKey_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_ApiKey"></a>

### ApiKey


```csharp
public Resolvable<string>? ApiKey { get; set; }
```


Explicit API key. Mutually exclusive with [AuthToken](#Vercel_AI_Anthropic_AnthropicOptions_AuthToken). A callback is resolved before each request
(Anthropic AWS). Upstream types only the Anthropic AWS key as `Resolvable`; the shared options class accepts it for both.

**Value:** `Resolvable&lt;string&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L30)

<a id="Vercel_AI_Anthropic_AnthropicOptions_ApiKeyEnvironmentVariable_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_ApiKeyEnvironmentVariable"></a>

### ApiKeyEnvironmentVariable


```csharp
public string ApiKeyEnvironmentVariable { get; set; }
```


Environment variable. Defaults to `ANTHROPIC_API_KEY`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L39)

<a id="Vercel_AI_Anthropic_AnthropicOptions_AuthToken_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_AuthToken"></a>

### AuthToken


```csharp
public string? AuthToken { get; set; }
```


Bearer token. Mutually exclusive with [ApiKey](#Vercel_AI_Anthropic_AnthropicOptions_ApiKey).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L33)

<a id="Vercel_AI_Anthropic_AnthropicOptions_AuthTokenProvider_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_AuthTokenProvider"></a>

### AuthTokenProvider


```csharp
public Func<CancellationToken, Task<string>>? AuthTokenProvider { get; set; }
```


Resolves the bearer token on every request, for tokens that refresh. Mutually exclusive with [ApiKey](#Vercel_AI_Anthropic_AnthropicOptions_ApiKey). Takes precedence over [AuthToken](#Vercel_AI_Anthropic_AnthropicOptions_AuthToken).

**Value:** [Func&lt;CancellationToken, Task&lt;string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L36)

<a id="Vercel_AI_Anthropic_AnthropicOptions_BaseUrl_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_BaseUrl"></a>

### BaseUrl


```csharp
public string BaseUrl { get; set; }
```


API origin. The official host is normalized to `/v1`. Message calls append `/messages`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L24)

<a id="Vercel_AI_Anthropic_AnthropicOptions_BatchResultDownloads_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_BatchResultDownloads"></a>

### BatchResultDownloads


```csharp
public BatchResultDownloads? BatchResultDownloads { get; set; }
```


Settings for downloading JSON Lines batch results.

**Value:** [BatchResultDownloads](/api/Vercel.AI.ProviderUtils/BatchResultDownloads/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L18)

<a id="Vercel_AI_Anthropic_AnthropicOptions_CredentialProvider_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_CredentialProvider"></a>

### CredentialProvider


```csharp
public Func<CancellationToken, Task<AnthropicAwsCredentials>>? CredentialProvider { get; set; }
```


Supplies SigV4 credentials for one request. Their region is ignored: the request is signed with [Region](#Vercel_AI_Anthropic_AnthropicOptions_Region) or `AWS_REGION`.

**Value:** [Func&lt;CancellationToken, Task&lt;AnthropicAwsCredentials&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L88)

<a id="Vercel_AI_Anthropic_AnthropicOptions_GenerateId_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_GenerateId"></a>

### GenerateId


```csharp
public Func<string>? GenerateId { get; set; }
```


Creates the ids of citation and search-result sources. Maps to upstream `generateId`. Defaults to a random id.

**Value:** [Func&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.func-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L21)

<a id="Vercel_AI_Anthropic_AnthropicOptions_Headers_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_Headers"></a>

### Headers


```csharp
public Dictionary<string, string?> Headers { get; }
```


Headers merged into every request. They replace the `anthropic-version`, `x-api-key` and `Authorization`
headers the provider sets, and `user-agent` keeps its value with the SDK suffix appended.
Claude Platform on AWS differs: its API key or auth token wins. It appends its own suffix and the runtime user
agent to `user-agent` as each request is sent.

**Value:** [Dictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L53)

<a id="Vercel_AI_Anthropic_AnthropicOptions_Name_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_Name"></a>

### Name


```csharp
public string? Name { get; set; }
```


Model provider id. Defaults to `anthropic.messages`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L45)

<a id="Vercel_AI_Anthropic_AnthropicOptions_Region_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_Region"></a>

### Region


```csharp
public string? Region { get; set; }
```


AWS region of Claude Platform on AWS. Defaults to the `AWS_REGION` environment variable. Required to build
the default host and to sign with SigV4; there is no default region.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L70)

<a id="Vercel_AI_Anthropic_AnthropicOptions_SecretAccessKey_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_SecretAccessKey"></a>

### SecretAccessKey


```csharp
public string? SecretAccessKey { get; set; }
```


AWS secret key.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L82)

<a id="Vercel_AI_Anthropic_AnthropicOptions_SessionToken_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_SessionToken"></a>

### SessionToken


```csharp
public string? SessionToken { get; set; }
```


AWS session token.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L85)

<a id="Vercel_AI_Anthropic_AnthropicOptions_TransformRequestBody_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_TransformRequestBody"></a>

### TransformRequestBody


```csharp
public Func<JsonObject, ISet<string>, JsonObject>? TransformRequestBody { get; set; }
```


Optional rewrite of the JSON body before it is sent. Receives the body and the betas of the request.

**Value:** [Func&lt;JsonObject, ISet&lt;string&gt;, JsonObject&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L57)

<a id="Vercel_AI_Anthropic_AnthropicOptions_TransformRequestHeaders_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_TransformRequestHeaders"></a>

### TransformRequestHeaders


```csharp
public Func<Dictionary<string, string?>, IReadOnlyDictionary<string, JsonElement>?, Dictionary<string, string?>>? TransformRequestHeaders { get; set; }
```


Optional rewrite of the combined request headers. Receives the call's provider options and returns the headers to send.

**Value:** [Func&lt;Dictionary&lt;string, string&gt;, IReadOnlyDictionary&lt;string, JsonElement&gt;, Dictionary&lt;string, string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-3)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L60)

<a id="Vercel_AI_Anthropic_AnthropicOptions_UtcNow_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_UtcNow"></a>

### UtcNow


```csharp
public Func<DateTimeOffset>? UtcNow { get; set; }
```


Clock used when signing. Tests pin this.

**Value:** [Func&lt;DateTimeOffset&gt;](https://learn.microsoft.com/dotnet/api/system.func-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L91)

<a id="Vercel_AI_Anthropic_AnthropicOptions_Version_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_Version"></a>

### Version


```csharp
public string Version { get; set; }
```


`anthropic-version` header.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L42)

<a id="Vercel_AI_Anthropic_AnthropicOptions_WorkspaceId_"></a>
<a id="Vercel_AI_Anthropic_AnthropicOptions_WorkspaceId"></a>

### WorkspaceId


```csharp
public string? WorkspaceId { get; set; }
```


Claude Platform on AWS workspace id, sent as `anthropic-workspace-id`. Defaults to `ANTHROPIC_AWS_WORKSPACE_ID`.
Required for every request, also with a custom [BaseUrl](#Vercel_AI_Anthropic_AnthropicOptions_BaseUrl).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L76)
