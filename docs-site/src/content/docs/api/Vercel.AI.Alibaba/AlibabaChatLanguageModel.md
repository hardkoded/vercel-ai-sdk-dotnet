---
title: "AlibabaChatLanguageModel"
description: "Alibaba language model for Qwen models on the OpenAI-compatible Chat Completions API, with Alibaba reasoning (enablethinking, reasoningcontent), thinking bud..."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaChatLanguageModel"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaChatLanguageModel"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public sealed class AlibabaChatLanguageModel : ILanguageModel
```


Alibaba language model for Qwen models on the OpenAI-compatible Chat Completions API, with Alibaba reasoning
(`enable_thinking`, `reasoning_content`), thinking budget and prompt caching.
Maps to `AlibabaChatLanguageModel` in `alibaba-chat-language-model.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaChatLanguageModel.cs#L21)

## Constructors

<a id="Vercel_AI_Alibaba_AlibabaChatLanguageModel__ctor_"></a>
<a id="Vercel_AI_Alibaba_AlibabaChatLanguageModel__ctor_Vercel_AI_Alibaba_AlibabaProvider_System_String_"></a>

### AlibabaChatLanguageModel(AlibabaProvider, string)


```csharp
public AlibabaChatLanguageModel(AlibabaProvider provider, string modelId)
```


Creates a model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [AlibabaProvider](/api/Vercel.AI.Alibaba/AlibabaProvider/) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaChatLanguageModel.cs#L44)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaChatLanguageModel_ModelId_"></a>
<a id="Vercel_AI_Alibaba_AlibabaChatLanguageModel_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


Model id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaChatLanguageModel.cs#L61)

<a id="Vercel_AI_Alibaba_AlibabaChatLanguageModel_Provider_"></a>
<a id="Vercel_AI_Alibaba_AlibabaChatLanguageModel_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id, such as `openai`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaChatLanguageModel.cs#L58)

<a id="Vercel_AI_Alibaba_AlibabaChatLanguageModel_SpecificationVersion_"></a>
<a id="Vercel_AI_Alibaba_AlibabaChatLanguageModel_SpecificationVersion"></a>

### SpecificationVersion


```csharp
public string SpecificationVersion { get; }
```


Always `V4`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaChatLanguageModel.cs#L55)

<a id="Vercel_AI_Alibaba_AlibabaChatLanguageModel_SupportedUrls_"></a>
<a id="Vercel_AI_Alibaba_AlibabaChatLanguageModel_SupportedUrls"></a>

### SupportedUrls


```csharp
public IReadOnlyDictionary<string, string> SupportedUrls { get; }
```


URLs the model can read itself, keyed by media type pattern (such as `image/*`). Each value is a regular expression that a URL
must match. Prompt file URLs that match are passed through. All others are downloaded before the call. Maps to `supportedUrls`.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaChatLanguageModel.cs#L64)

## Methods

<a id="Vercel_AI_Alibaba_AlibabaChatLanguageModel_DoGenerateAsync_"></a>
<a id="Vercel_AI_Alibaba_AlibabaChatLanguageModel_DoGenerateAsync_Vercel_AI_Provider_LanguageModelCallOptions_System_Threading_CancellationToken_"></a>

### DoGenerateAsync(LanguageModelCallOptions, CancellationToken)


```csharp
public Task<LanguageModelGenerateResult> DoGenerateAsync(LanguageModelCallOptions options, CancellationToken cancellationToken)
```


Generates a complete result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [LanguageModelCallOptions](/api/Vercel.AI.Provider/LanguageModelCallOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;LanguageModelGenerateResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaChatLanguageModel.cs#L69)

<a id="Vercel_AI_Alibaba_AlibabaChatLanguageModel_DoStreamAsync_"></a>
<a id="Vercel_AI_Alibaba_AlibabaChatLanguageModel_DoStreamAsync_Vercel_AI_Provider_LanguageModelCallOptions_System_Threading_CancellationToken_"></a>

### DoStreamAsync(LanguageModelCallOptions, CancellationToken)


```csharp
public Task<LanguageModelStreamResult> DoStreamAsync(LanguageModelCallOptions options, CancellationToken cancellationToken)
```


Streams partial results. The result carries the stream with the request and response info.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [LanguageModelCallOptions](/api/Vercel.AI.Provider/LanguageModelCallOptions/) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;LanguageModelStreamResult&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaChatLanguageModel.cs#L152)
