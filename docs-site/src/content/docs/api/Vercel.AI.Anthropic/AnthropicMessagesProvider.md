---
title: "AnthropicMessagesProvider"
description: "A provider that speaks the Anthropic Messages API, such as AnthropicProvider or a host that serves Anthropic models. It has no Files or Skills API of its own."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicMessagesProvider"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public abstract class AnthropicMessagesProvider : ProviderBase, IFileStoreProvider, ISkillStoreProvider, IBatchProvider, IDecisionProvider, IExtractionProvider
```


A provider that speaks the Anthropic Messages API, such as [AnthropicProvider](/api/Vercel.AI.Anthropic/AnthropicProvider/) or a host that serves
Anthropic models. It has no Files or Skills API of its own.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/)

**Implements:** [IFileStoreProvider](/api/Vercel.AI.Operations/IFileStoreProvider/), [ISkillStoreProvider](/api/Vercel.AI.Operations/ISkillStoreProvider/), [IBatchProvider](/api/Vercel.AI.Operations/IBatchProvider/), [IDecisionProvider](/api/Vercel.AI.Operations/IDecisionProvider/), [IExtractionProvider](/api/Vercel.AI.Operations/IExtractionProvider/)

**Derived:** [AnthropicProvider](/api/Vercel.AI.Anthropic/AnthropicProvider/), [GoogleVertexAnthropicProvider](/api/Vercel.AI.Google/GoogleVertexAnthropicProvider/)

Specific to .NET, with no upstream counterpart: it keeps `Files()` and `Skills()` off the hosts that
lack them, which a subclass of [AnthropicProvider](/api/Vercel.AI.Anthropic/AnthropicProvider/) could not do.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L110)

## Fields

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_ProviderName"></a>

### ProviderName


```csharp
public const string ProviderName = "anthropic"
```


Provider id used for dependency injection.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L117)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_UserAgent"></a>

### UserAgent


```csharp
public static readonly string UserAgent
```


User agent suffix for the Messages API.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L150)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_Aws_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_Aws"></a>

### Aws


```csharp
protected bool Aws { get; set; }
```


True for Claude Platform on AWS.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L189)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_ExplicitBaseUrl_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_ExplicitBaseUrl"></a>

### ExplicitBaseUrl


```csharp
protected bool ExplicitBaseUrl { get; set; }
```


True when the caller supplied a base URL other than the public Anthropic host.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L192)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_Http_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_Http"></a>

### Http


```csharp
public ProviderHttp Http { get; }
```


HTTP helper.

**Value:** [ProviderHttp](/api/Vercel.AI.ProviderUtils/ProviderHttp/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L186)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_ModelProvider_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_ModelProvider"></a>

### ModelProvider


```csharp
public string ModelProvider { get; }
```


Provider id reported by language models.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L195)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_Options_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_Options"></a>

### Options


```csharp
public AnthropicOptions Options { get; }
```


Options.

**Value:** [AnthropicOptions](/api/Vercel.AI.Anthropic/AnthropicOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L180)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_SupportedUrls_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_SupportedUrls"></a>

### SupportedUrls


```csharp
protected virtual IReadOnlyDictionary<string, string> SupportedUrls { get; }
```


URL patterns that models of this provider accept for images and PDFs.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L328)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_SupportsNativeStructuredOutput_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_SupportsNativeStructuredOutput"></a>

### SupportsNativeStructuredOutput


```csharp
protected virtual bool SupportsNativeStructuredOutput { get; }
```


False when the host does not accept the native output format. Structured output then uses the JSON tool.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L318)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_SupportsStrictTools_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_SupportsStrictTools"></a>

### SupportsStrictTools


```csharp
protected virtual bool SupportsStrictTools { get; }
```


False when the host does not accept `strict` on tool definitions.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L325)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_Tools_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_Tools"></a>

### Tools


```csharp
public static IReadOnlyList<string> Tools { get; }
```


Provider tool ids, such as `anthropic.web_search_20250305`. Pass one as a provider tool id.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L120)

## Methods

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_CreateHeaders_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_CreateHeaders_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__"></a>

### `CreateHeaders(IReadOnlyList<string>, IReadOnlyDictionary<string, string?>?)`


```csharp
public Dictionary<string, string?> CreateHeaders(IReadOnlyList<string> betas, IReadOnlyDictionary<string, string?>? callHeaders)
```


Headers for a Messages call that already has an API key or auth token.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `betas` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `callHeaders` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |

**Returns:** [Dictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L367)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_CreateHeadersAsync_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_CreateHeadersAsync_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_String_System_Threading_CancellationToken_"></a>

### `CreateHeadersAsync(IReadOnlyList<string>, IReadOnlyDictionary<string, string?>?, string?, CancellationToken)`


```csharp
public virtual Task<Dictionary<string, string?>> CreateHeadersAsync(IReadOnlyList<string> betas, IReadOnlyDictionary<string, string?>? callHeaders, string? body, CancellationToken cancellationToken)
```


Headers for a Messages call. They carry no SigV4 signature: [AnthropicAwsProvider](/api/Vercel.AI.Anthropic/AnthropicAwsProvider/) signs each POST with a
body as [Http](#Vercel_AI_Anthropic_AnthropicMessagesProvider_Http) sends it. `body` is for providers that override this method.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `betas` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |
| `callHeaders` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |
| `body` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task&lt;Dictionary&lt;string, string&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L381)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_DecisionModel_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_DecisionModel_System_String_"></a>

### DecisionModel(string)


```csharp
public DecisionLanguageModel DecisionModel(string modelId)
```


Decision model. Wraps the Messages language model with structured output. The provider id is `anthropic.decision`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [DecisionLanguageModel](/api/Vercel.AI.Operations/DecisionLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L251)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_EmbeddingModel_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_EmbeddingModel_System_String_"></a>

### EmbeddingModel(string)


```csharp
public override IEmbeddingModel EmbeddingModel(string modelId)
```


Returns an embedding model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IEmbeddingModel](/api/Vercel.AI.Provider/IEmbeddingModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L233)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_ExperimentalBatch_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_ExperimentalBatch"></a>

### ExperimentalBatch()


```csharp
public IBatchApi? ExperimentalBatch()
```


Message Batches API. Starts a batch and downloads batch results.

**Returns:** [IBatchApi](/api/Vercel.AI.Operations/IBatchApi/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L280)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_ExtractionModel_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_ExtractionModel_System_String_"></a>

### ExtractionModel(string)


```csharp
public ExtractionLanguageModel ExtractionModel(string modelId)
```


Experimental typed field extraction model that uses Messages. Anthropic caps structured output at 16 union parameters, so
field maps larger than 16 are sent as parallel calls of up to 16 fields. The provider id is `anthropic.extraction`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ExtractionLanguageModel](/api/Vercel.AI.Operations/ExtractionLanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L260)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_ImageModel_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_ImageModel_System_String_"></a>

### ImageModel(string)


```csharp
public override IImageModel ImageModel(string modelId)
```


Returns an image model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IImageModel](/api/Vercel.AI.Provider/IImageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L239)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_LanguageModel_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_LanguageModel_System_String_"></a>

### LanguageModel(string)


```csharp
public override ILanguageModel LanguageModel(string modelId)
```


Returns a language model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L209)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_MessagesUri_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_MessagesUri"></a>

### MessagesUri()


```csharp
public Uri MessagesUri()
```


Messages URL for the resolved base.

**Returns:** [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L286)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_New_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_New_System_String_"></a>

### New(string)


```csharp
public ILanguageModel New(string modelId)
```


Throws because the JavaScript provider function rejects `new`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L225)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_NormalizedBase_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_NormalizedBase"></a>

### NormalizedBase()


```csharp
public string NormalizedBase()
```


Resolved API origin, including `/v1` when the host is the public Anthropic API or a regional AWS host.

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L336)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_RequestUri_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_RequestUri_System_String_System_Boolean_"></a>

### RequestUri(string, bool)


```csharp
protected virtual Uri RequestUri(string modelId, bool streaming)
```


URL for one model call. Defaults to [MessagesUri()](#Vercel_AI_Anthropic_AnthropicMessagesProvider_MessagesUri).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `streaming` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

**Returns:** [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L298)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_RubricModel_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_RubricModel_System_String_"></a>

### RubricModel(string)


```csharp
public override IRubricModel RubricModel(string modelId)
```


Returns a model that scores a candidate against a rubric.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IRubricModel](/api/Vercel.AI.Provider/IRubricModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L245)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_SupportsNativeStructuredOutputFor_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_SupportsNativeStructuredOutputFor_System_String_"></a>

### SupportsNativeStructuredOutputFor(string)


```csharp
protected virtual bool SupportsNativeStructuredOutputFor(string modelId)
```


Per-model form of [SupportsNativeStructuredOutput](#Vercel_AI_Anthropic_AnthropicMessagesProvider_SupportsNativeStructuredOutput). Hosts that decide by model id override it.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L321)

<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_TransformRequestBody_"></a>
<a id="Vercel_AI_Anthropic_AnthropicMessagesProvider_TransformRequestBody_System_Text_Json_Nodes_JsonObject_System_Collections_Generic_IReadOnlyList_System_String__"></a>

### `TransformRequestBody(JsonObject, IReadOnlyList<string>)`


```csharp
protected virtual JsonObject TransformRequestBody(JsonObject body, IReadOnlyList<string> betas)
```


Rewrites the Messages body just before it is sent. Defaults to [TransformRequestBody](/api/Vercel.AI.Anthropic/AnthropicOptions/#Vercel_AI_Anthropic_AnthropicOptions_TransformRequestBody).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `body` | [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject) |  |
| `betas` | [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1) |  |

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicProvider.cs#L304)
