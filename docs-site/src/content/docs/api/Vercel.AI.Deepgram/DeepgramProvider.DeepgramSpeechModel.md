---
title: "DeepgramProvider.DeepgramSpeechModel"
description: "Deepgram Aura text-to-speech model."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepgramProvider.DeepgramSpeechModel"
  hidden: true
---

<a id="Vercel_AI_Deepgram_DeepgramProvider_DeepgramSpeechModel"></a>

Namespace: [Vercel.AI.Deepgram](/api/Vercel.AI.Deepgram/)


```csharp
public sealed class DeepgramProvider.DeepgramSpeechModel : IStreamingSpeechCaller, ISpeechModel
```


Deepgram Aura text-to-speech model.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IStreamingSpeechCaller](/api/Vercel.AI.Operations/IStreamingSpeechCaller/), [ISpeechModel](/api/Vercel.AI.Provider/ISpeechModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramProvider.cs#L425)

## Constructors

<a id="Vercel_AI_Deepgram_DeepgramProvider_DeepgramSpeechModel__ctor_"></a>
<a id="Vercel_AI_Deepgram_DeepgramProvider_DeepgramSpeechModel__ctor_Vercel_AI_Deepgram_DeepgramProvider_System_String_"></a>

### DeepgramSpeechModel(DeepgramProvider, string)


```csharp
public DeepgramSpeechModel(DeepgramProvider provider, string modelId)
```


Creates a speech model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [DeepgramProvider](/api/Vercel.AI.Deepgram/DeepgramProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramProvider.cs#L435)

## Properties

<a id="Vercel_AI_Deepgram_DeepgramProvider_DeepgramSpeechModel_ModelId_"></a>
<a id="Vercel_AI_Deepgram_DeepgramProvider_DeepgramSpeechModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramProvider.cs#L445)

<a id="Vercel_AI_Deepgram_DeepgramProvider_DeepgramSpeechModel_Provider_"></a>
<a id="Vercel_AI_Deepgram_DeepgramProvider_DeepgramSpeechModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramProvider.cs#L442)

## Methods

<a id="Vercel_AI_Deepgram_DeepgramProvider_DeepgramSpeechModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_Deepgram_DeepgramProvider_DeepgramSpeechModel_DoGenerateAsync_Vercel_AI_Operations_SpeechModelCall_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(SpeechModelCall, CancellationToken)


```csharp
public Task<SpeechModelResult> DoGenerateAsync(SpeechModelCall call, CancellationToken cancellationToken)
```


Synthesizes speech. [GenerateSpeech](/api/Vercel.AI.Operations/GenerateSpeech/) calls the [SpeechModelCall](/api/Vercel.AI.Operations/SpeechModelCall/) overload.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [SpeechModelCall](/api/Vercel.AI.Operations/SpeechModelCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;SpeechModelResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramProvider.cs#L460)

<a id="Vercel_AI_Deepgram_DeepgramProvider_DeepgramSpeechModel_DoGenerateAsync_Vercel_AI_Provider_SpeechCallOptions_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(SpeechCallOptions, CancellationToken)


```csharp
public Task<SpeechResult> DoGenerateAsync(SpeechCallOptions options, CancellationToken cancellationToken)
```


Synthesizes speech with the provider-level call settings.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [SpeechCallOptions](/api/Vercel.AI.Provider/SpeechCallOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;SpeechResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramProvider.cs#L448)

<a id="Vercel_AI_Deepgram_DeepgramProvider_DeepgramSpeechModel_DoStreamAsync_"></a>
<a id="Vercel_AI_Deepgram_DeepgramProvider_DeepgramSpeechModel_DoStreamAsync_Vercel_AI_Operations_SpeechModelStreamCall_System_Threading_CancellationToken_"></a>

### DoStreamAsync(SpeechModelStreamCall, CancellationToken)


```csharp
public Task<SpeechModelStreamResult> DoStreamAsync(SpeechModelStreamCall call, CancellationToken cancellationToken)
```


Streams speech audio for streamed text input.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [SpeechModelStreamCall](/api/Vercel.AI.Operations/SpeechModelStreamCall/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;SpeechModelStreamResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramProvider.cs#L505)

<a id="Vercel_AI_Deepgram_DeepgramProvider_DeepgramSpeechModel_GenerateAsync_"></a>
<a id="Vercel_AI_Deepgram_DeepgramProvider_DeepgramSpeechModel_GenerateAsync_Vercel_AI_Deepgram_DeepgramSpeechRequest_System_Threading_CancellationToken_"></a>

### GenerateAsync(DeepgramSpeechRequest, CancellationToken)


```csharp
public Task<DeepgramSpeechResult> GenerateAsync(DeepgramSpeechRequest request, CancellationToken cancellationToken)
```


Synthesizes speech with `/v1/speak` (Aura) or `/v2/speak` (Flux).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `request` | [DeepgramSpeechRequest](/api/Vercel.AI.Deepgram/DeepgramSpeechRequest/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;DeepgramSpeechResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

`providerOptions.deepgram.callback` is rejected with an [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/): with a callback URL
Deepgram answers with a JSON acknowledgement instead of audio. `callbackMethod` is ignored with an unsupported warning.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Deepgram/DeepgramProvider.cs#L574)
