---
title: "GoogleSpeechTranslationModelConfig"
description: "Settings of GoogleSpeechTranslationModel. Maps to GoogleSpeechTranslationModelConfig."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleSpeechTranslationModelConfig"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleSpeechTranslationModelConfig"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleSpeechTranslationModelConfig
```


Settings of [GoogleSpeechTranslationModel](/api/Vercel.AI.Google/GoogleSpeechTranslationModel/). Maps to `GoogleSpeechTranslationModelConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModel.cs#L14)

## Constructors

<a id="Vercel_AI_Google_GoogleSpeechTranslationModelConfig__ctor_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTranslationModelConfig__ctor_System_String_System_String_System_Func_System_Threading_CancellationToken_System_Threading_Tasks_Task_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String____"></a>

### `GoogleSpeechTranslationModelConfig(string, string, Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>>)`


```csharp
public GoogleSpeechTranslationModelConfig(string provider, string baseUrl, Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> headers)
```


Creates a config.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `baseUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `headers` | [Func&lt;CancellationToken, Task&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModel.cs#L17)

## Properties

<a id="Vercel_AI_Google_GoogleSpeechTranslationModelConfig_BaseUrl_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTranslationModelConfig_BaseUrl"></a>

### BaseUrl


```csharp
public string BaseUrl { get; }
```


API base URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModel.cs#L32)

<a id="Vercel_AI_Google_GoogleSpeechTranslationModelConfig_CurrentDate_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTranslationModelConfig_CurrentDate"></a>

### CurrentDate


```csharp
public Func<DateTimeOffset>? CurrentDate { get; set; }
```


Clock used for the response timestamp. Maps to `_internal.currentDate`.

**Value:** [Func&lt;DateTimeOffset&gt;](https://learn.microsoft.com/dotnet/api/system.func-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModel.cs#L41)

<a id="Vercel_AI_Google_GoogleSpeechTranslationModelConfig_FinishGraceMs_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTranslationModelConfig_FinishGraceMs"></a>

### FinishGraceMs


```csharp
public int? FinishGraceMs { get; set; }
```


Trailing output silence, in milliseconds, after which the stream finishes. Maps to `_internal.finishGraceMs`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModel.cs#L44)

<a id="Vercel_AI_Google_GoogleSpeechTranslationModelConfig_Headers_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTranslationModelConfig_Headers"></a>

### Headers


```csharp
public Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> Headers { get; }
```


Resolves the request headers, including the credential.

**Value:** [Func&lt;CancellationToken, Task&lt;IReadOnlyDictionary&lt;string, string&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModel.cs#L35)

<a id="Vercel_AI_Google_GoogleSpeechTranslationModelConfig_Provider_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTranslationModelConfig_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModel.cs#L29)

<a id="Vercel_AI_Google_GoogleSpeechTranslationModelConfig_WebSocket_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTranslationModelConfig_WebSocket"></a>

### WebSocket


```csharp
public WebSocketFactory? WebSocket { get; set; }
```


Custom WebSocket implementation. Maps to `webSocket`.

**Value:** [WebSocketFactory](/api/Vercel.AI.ProviderUtils/WebSocketFactory/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModel.cs#L38)
