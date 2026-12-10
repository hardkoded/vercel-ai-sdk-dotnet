---
title: "AzureSpeechSpeechModel"
description: "Azure Speech text to speech with SSML. The model is appended to the voice name, for example en-US-Harper:MAI-Voice-2. Maps to AzureSpeechSpeechModel in azure..."
editUrl: false
prev: false
next: false
sidebar:
  label: "AzureSpeechSpeechModel"
  hidden: true
---

<a id="Vercel_AI_Azure_AzureSpeechSpeechModel"></a>

Namespace: [Vercel.AI.Azure](/api/Vercel.AI.Azure/)


```csharp
public sealed class AzureSpeechSpeechModel : ISpeechModel
```


Azure Speech text to speech with SSML. The model is appended to the voice name, for example
`en-US-Harper:MAI-Voice-2`. Maps to `AzureSpeechSpeechModel` in `azure-speech-speech-model.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [ISpeechModel](/api/Vercel.AI.Provider/ISpeechModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureSpeechSpeechModel.cs#L20)

## Constructors

<a id="Vercel_AI_Azure_AzureSpeechSpeechModel__ctor_"></a>
<a id="Vercel_AI_Azure_AzureSpeechSpeechModel__ctor_System_String_Vercel_AI_ProviderUtils_ProviderHttp_System_Func_System_Uri__System_Func_System_Threading_CancellationToken_System_Threading_Tasks_Task_System_Collections_Generic_Dictionary_System_String_System_String____System_Func_System_DateTimeOffset__"></a>

### `AzureSpeechSpeechModel(string, ProviderHttp, Func<Uri>, Func<CancellationToken, Task<Dictionary<string, string?>>>, Func<DateTimeOffset>?)`


```csharp
public AzureSpeechSpeechModel(string modelId, ProviderHttp http, Func<Uri> url, Func<CancellationToken, Task<Dictionary<string, string?>>> headers, Func<DateTimeOffset>? currentDate = null)
```


Creates an Azure Speech model. `url` and `headers` are read on every call.
`currentDate` sets the response timestamp. Maps to the config of `AzureSpeechSpeechModel`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `http` | [ProviderHttp](/api/Vercel.AI.ProviderUtils/ProviderHttp/) |  |
| `url` | [Func&lt;Uri&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |
| `headers` | [Func&lt;CancellationToken, Task&lt;Dictionary&lt;string, string&gt;&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.func-2) |  |
| `currentDate` | [Func&lt;DateTimeOffset&gt;](https://learn.microsoft.com/dotnet/api/system.func-1) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureSpeechSpeechModel.cs#L82)

## Properties

<a id="Vercel_AI_Azure_AzureSpeechSpeechModel_ModelId_"></a>
<a id="Vercel_AI_Azure_AzureSpeechSpeechModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureSpeechSpeechModel.cs#L101)

<a id="Vercel_AI_Azure_AzureSpeechSpeechModel_Provider_"></a>
<a id="Vercel_AI_Azure_AzureSpeechSpeechModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureSpeechSpeechModel.cs#L98)

## Methods

<a id="Vercel_AI_Azure_AzureSpeechSpeechModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_Azure_AzureSpeechSpeechModel_DoGenerateAsync_Vercel_AI_Operations_SpeechModelCall_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureSpeechSpeechModel.cs#L104)

<a id="Vercel_AI_Azure_AzureSpeechSpeechModel_DoGenerateAsync_Vercel_AI_Provider_SpeechCallOptions_System_Threading_CancellationToken_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureSpeechSpeechModel.cs#L110)

<a id="Vercel_AI_Azure_AzureSpeechSpeechModel_GenerateAsync_"></a>
<a id="Vercel_AI_Azure_AzureSpeechSpeechModel_GenerateAsync_Vercel_AI_OpenAI_OpenAISpeechCall_Vercel_AI_Azure_AzureSpeechSpeechModelOptions_System_Threading_CancellationToken_"></a>

### GenerateAsync(OpenAISpeechCall, AzureSpeechSpeechModelOptions?, CancellationToken)


```csharp
public Task<OpenAISpeechResult> GenerateAsync(OpenAISpeechCall call, AzureSpeechSpeechModelOptions? azureOptions, CancellationToken cancellationToken)
```


Synthesizes speech with SSML. Maps to `doGenerate(options, azureOptions)`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `call` | [OpenAISpeechCall](/api/Vercel.AI.OpenAI/OpenAISpeechCall/) |  |
| `azureOptions` | [AzureSpeechSpeechModelOptions](/api/Vercel.AI.Azure/AzureSpeechSpeechModelOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;OpenAISpeechResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Azure/AzureSpeechSpeechModel.cs#L130)
