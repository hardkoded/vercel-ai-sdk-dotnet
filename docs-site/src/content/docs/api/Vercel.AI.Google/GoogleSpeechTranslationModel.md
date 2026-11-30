---
title: "GoogleSpeechTranslationModel"
description: "Google speech translation model over the Gemini Live API WebSocket. Maps to GoogleSpeechTranslationModel."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleSpeechTranslationModel"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleSpeechTranslationModel"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleSpeechTranslationModel : ISpeechTranslationModel, ISpeechTranslationCaller
```


Google speech translation model over the Gemini Live API WebSocket. Maps to `GoogleSpeechTranslationModel`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [ISpeechTranslationModel](/api/Vercel.AI.Provider/ISpeechTranslationModel/), [ISpeechTranslationCaller](/api/Vercel.AI.Operations/ISpeechTranslationCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModel.cs#L50)

## Constructors

<a id="Vercel_AI_Google_GoogleSpeechTranslationModel__ctor_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTranslationModel__ctor_System_String_Vercel_AI_Google_GoogleSpeechTranslationModelConfig_"></a>

### GoogleSpeechTranslationModel(string, GoogleSpeechTranslationModelConfig)


```csharp
public GoogleSpeechTranslationModel(string modelId, GoogleSpeechTranslationModelConfig config)
```


Creates a speech translation model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `config` | [GoogleSpeechTranslationModelConfig](/api/Vercel.AI.Google/GoogleSpeechTranslationModelConfig/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModel.cs#L63)

<a id="Vercel_AI_Google_GoogleSpeechTranslationModel__ctor_Vercel_AI_Google_GoogleProvider_System_String_"></a>

### GoogleSpeechTranslationModel(GoogleProvider, string)


```csharp
public GoogleSpeechTranslationModel(GoogleProvider provider, string modelId)
```


Creates a speech translation model that takes its base URL, headers and WebSocket from &lt;code class="paramref"&gt;provider&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [GoogleProvider](/api/Vercel.AI.Google/GoogleProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModel.cs#L70)

## Properties

<a id="Vercel_AI_Google_GoogleSpeechTranslationModel_ModelId_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTranslationModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModel.cs#L90)

<a id="Vercel_AI_Google_GoogleSpeechTranslationModel_Provider_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTranslationModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModel.cs#L87)

<a id="Vercel_AI_Google_GoogleSpeechTranslationModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTranslationModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Specification version. String ids are resolved before this is checked.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModel.cs#L93)

## Methods

<a id="Vercel_AI_Google_GoogleSpeechTranslationModel_DoStreamAsync_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTranslationModel_DoStreamAsync_Vercel_AI_Operations_TranslationStreamCall_System_Threading_CancellationToken_"></a>

### DoStreamAsync(TranslationStreamCall, CancellationToken)


```csharp
public Task<TranslationStreamStart> DoStreamAsync(TranslationStreamCall call, CancellationToken cancellationToken)
```


Starts a streaming translation over the Gemini Live API WebSocket. Maps to `doStream`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [TranslationStreamCall](/api/Vercel.AI.Operations/TranslationStreamCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;TranslationStreamStart&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModel.cs#L108)

<a id="Vercel_AI_Google_GoogleSpeechTranslationModel_DoTranslateAsync_"></a>
<a id="Vercel_AI_Google_GoogleSpeechTranslationModel_DoTranslateAsync_Vercel_AI_Provider_AudioInput_System_Threading_CancellationToken_"></a>

### DoTranslateAsync(AudioInput, CancellationToken)


```csharp
public Task<TranscriptionResult> DoTranslateAsync(AudioInput audio, CancellationToken cancellationToken)
```


The Gemini Live API only supports streaming translation.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `audio` | [AudioInput](/api/Vercel.AI.Provider/AudioInput/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;TranscriptionResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleSpeechTranslationModel.cs#L96)
