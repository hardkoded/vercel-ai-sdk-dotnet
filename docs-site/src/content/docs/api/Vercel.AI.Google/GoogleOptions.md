---
title: "GoogleOptions"
description: "Gemini settings."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public class GoogleOptions
```


Gemini settings.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [VertexOptions](/api/Vercel.AI.Google/VertexOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L16)

## Properties

<a id="Vercel_AI_Google_GoogleOptions_ApiKey_"></a>
<a id="Vercel_AI_Google_GoogleOptions_ApiKey"></a>

### ApiKey


```csharp
public Resolvable<string>? ApiKey { get; set; }
```


Explicit key. A callback is resolved before each request and must return a non-empty key.

**Value:** `Resolvable&lt;string&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L25)

<a id="Vercel_AI_Google_GoogleOptions_ApiKeyEnvironmentVariable_"></a>
<a id="Vercel_AI_Google_GoogleOptions_ApiKeyEnvironmentVariable"></a>

### ApiKeyEnvironmentVariable


```csharp
public string ApiKeyEnvironmentVariable { get; set; }
```


Environment variable.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L28)

<a id="Vercel_AI_Google_GoogleOptions_BaseUrl_"></a>
<a id="Vercel_AI_Google_GoogleOptions_BaseUrl"></a>

### BaseUrl


```csharp
public string BaseUrl { get; set; }
```


API origin.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L22)

<a id="Vercel_AI_Google_GoogleOptions_BatchResultDownloads_"></a>
<a id="Vercel_AI_Google_GoogleOptions_BatchResultDownloads"></a>

### BatchResultDownloads


```csharp
public BatchResultDownloads? BatchResultDownloads { get; set; }
```


Settings for downloading JSON Lines batch results.

**Value:** [BatchResultDownloads](/api/Vercel.AI.ProviderUtils/BatchResultDownloads/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L19)

<a id="Vercel_AI_Google_GoogleOptions_EmbeddingProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleOptions_EmbeddingProviderOptions"></a>

### EmbeddingProviderOptions


```csharp
public GoogleEmbeddingModelOptions? EmbeddingProviderOptions { get; set; }
```


Embedding options [GoogleEmbeddingModel](/api/Vercel.AI.Google/GoogleEmbeddingModel/) uses when a call has no `google` options.

**Value:** [GoogleEmbeddingModelOptions](/api/Vercel.AI.Google/GoogleEmbeddingModelOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L54)

<a id="Vercel_AI_Google_GoogleOptions_GenerateId_"></a>
<a id="Vercel_AI_Google_GoogleOptions_GenerateId"></a>

### GenerateId


```csharp
public Func<string>? GenerateId { get; set; }
```


Id factory used for tool calls that the response does not identify.

**Value:** [Func&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.func-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L40)

<a id="Vercel_AI_Google_GoogleOptions_Headers_"></a>
<a id="Vercel_AI_Google_GoogleOptions_Headers"></a>

### Headers


```csharp
public Dictionary<string, string?> Headers { get; }
```


Extra headers merged into every request.

**Value:** [Dictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L34)

<a id="Vercel_AI_Google_GoogleOptions_Name_"></a>
<a id="Vercel_AI_Google_GoogleOptions_Name"></a>

### Name


```csharp
public string? Name { get; set; }
```


Provider id recorded on models. Defaults to `google.generative-ai`. Maps to `name`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L43)

<a id="Vercel_AI_Google_GoogleOptions_UseBearerToken_"></a>
<a id="Vercel_AI_Google_GoogleOptions_UseBearerToken"></a>

### UseBearerToken


```csharp
public bool UseBearerToken { get; set; }
```


When set, requests use `Authorization: Bearer` instead of `x-goog-api-key`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L31)

<a id="Vercel_AI_Google_GoogleOptions_UserAgent_"></a>
<a id="Vercel_AI_Google_GoogleOptions_UserAgent"></a>

### UserAgent


```csharp
public string UserAgent { get; set; }
```


User-Agent suffix. Defaults to `ai-sdk-google/<version>`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L37)

<a id="Vercel_AI_Google_GoogleOptions_WebSocket_"></a>
<a id="Vercel_AI_Google_GoogleOptions_WebSocket"></a>

### WebSocket


```csharp
public WebSocketFactory? WebSocket { get; set; }
```


Custom WebSocket implementation for Gemini Live transcription and speech translation streaming. Defaults to `ClientWebSocket`. Maps to `webSocket`.

**Value:** [WebSocketFactory](/api/Vercel.AI.ProviderUtils/WebSocketFactory/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleProvider.cs#L46)
