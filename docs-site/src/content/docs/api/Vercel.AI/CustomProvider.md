---
title: "CustomProvider"
description: "A provider backed by caller-supplied models. Maps to customProvider. A model id that is not registered goes to FallbackProvider, or throws NoSuchModelError w..."
editUrl: false
prev: false
next: false
sidebar:
  label: "CustomProvider"
  hidden: true
---

<a id="Vercel_AI_CustomProvider"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class CustomProvider : ProviderBase, IDecisionProvider, IExtractionProvider
```


A provider backed by caller-supplied models. Maps to `customProvider`. A model id that is not registered goes to
[FallbackProvider](#Vercel_AI_CustomProvider_FallbackProvider), or throws [NoSuchModelError](/api/Vercel.AI.Util/NoSuchModelError/) when there is none.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/)

**Implements:** [IDecisionProvider](/api/Vercel.AI.Operations/IDecisionProvider/), [IExtractionProvider](/api/Vercel.AI.Operations/IExtractionProvider/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1159)

## Constructors

<a id="Vercel_AI_CustomProvider__ctor_"></a>
<a id="Vercel_AI_CustomProvider__ctor_System_String_"></a>

### CustomProvider(string)


```csharp
public CustomProvider(string name = "custom")
```


Creates a custom provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1191)

## Properties

<a id="Vercel_AI_CustomProvider_FallbackProvider_"></a>
<a id="Vercel_AI_CustomProvider_FallbackProvider"></a>

### FallbackProvider


```csharp
public ProviderBase? FallbackProvider { get; set; }
```


Provider asked for model ids that are not registered here.

**Value:** [ProviderBase](/api/Vercel.AI.Provider/ProviderBase/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1195)

<a id="Vercel_AI_CustomProvider_Files_"></a>
<a id="Vercel_AI_CustomProvider_Files"></a>

### Files


```csharp
public IFileStore? Files { get; set; }
```


File store. When null, the fallback provider's file store is used.

**Value:** [IFileStore](/api/Vercel.AI.Provider/IFileStore/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1198)

<a id="Vercel_AI_CustomProvider_Skills_"></a>
<a id="Vercel_AI_CustomProvider_Skills"></a>

### Skills


```csharp
public ISkillStore? Skills { get; set; }
```


Skill store. When null, the fallback provider's skill store is used.

**Value:** [ISkillStore](/api/Vercel.AI.Provider/ISkillStore/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1201)

## Methods

<a id="Vercel_AI_CustomProvider_AddDecisionModel_"></a>
<a id="Vercel_AI_CustomProvider_AddDecisionModel_System_String_System_String_"></a>

### AddDecisionModel(string, string)


```csharp
public CustomProvider AddDecisionModel(string modelId, string providerModelId)
```


Registers a string alias for a decision model. The id is resolved through
[DefaultProvider](/api/Vercel.AI.Operations/DecisionModels/#Vercel_AI_Operations_DecisionModels_DefaultProvider), or Gateway when none is set, when [DecisionModel(string)](#Vercel_AI_CustomProvider_DecisionModel_System_String_) is called.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerModelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1436)

<a id="Vercel_AI_CustomProvider_AddDecisionModel_System_String_Vercel_AI_Operations_IDecisionCaller_"></a>

### AddDecisionModel(string, IDecisionCaller)


```csharp
public CustomProvider AddDecisionModel(string modelId, IDecisionCaller model)
```


Registers a decision model under &lt;code class="paramref"&gt;modelId&lt;/code&gt;. Maps to `decisionModels`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `model` | [IDecisionCaller](/api/Vercel.AI.Operations/IDecisionCaller/) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1422)

<a id="Vercel_AI_CustomProvider_AddEmbeddingModel_"></a>
<a id="Vercel_AI_CustomProvider_AddEmbeddingModel_System_String_System_String_"></a>

### AddEmbeddingModel(string, string)


```csharp
public CustomProvider AddEmbeddingModel(string modelId, string providerModelId)
```


Registers a string alias for an embedding model. The id is resolved through
[DefaultProvider](/api/Vercel.AI.Operations/DecisionModels/#Vercel_AI_Operations_DecisionModels_DefaultProvider), or Gateway when none is set, when [EmbeddingModel(string)](#Vercel_AI_CustomProvider_EmbeddingModel_System_String_) is called.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerModelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1322)

<a id="Vercel_AI_CustomProvider_AddEmbeddingModel_System_String_Vercel_AI_Provider_IEmbeddingModel_"></a>

### AddEmbeddingModel(string, IEmbeddingModel)


```csharp
public CustomProvider AddEmbeddingModel(string modelId, IEmbeddingModel model)
```


Registers an embedding model under &lt;code class="paramref"&gt;modelId&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `model` | [IEmbeddingModel](/api/Vercel.AI.Provider/IEmbeddingModel/) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1237)

<a id="Vercel_AI_CustomProvider_AddEmbeddingModel_Vercel_AI_Provider_IEmbeddingModel_"></a>

### AddEmbeddingModel(IEmbeddingModel)


```csharp
public CustomProvider AddEmbeddingModel(IEmbeddingModel model)
```


Registers an embedding model under its own model id.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [IEmbeddingModel](/api/Vercel.AI.Provider/IEmbeddingModel/) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1226)

<a id="Vercel_AI_CustomProvider_AddEvaluationModel_"></a>
<a id="Vercel_AI_CustomProvider_AddEvaluationModel_System_String_Vercel_AI_Operations_IEvaluationCaller_"></a>

### AddEvaluationModel(string, IEvaluationCaller)


```csharp
[Obsolete("Use AddDecisionModel instead.")]
public CustomProvider AddEvaluationModel(string modelId, IEvaluationCaller model)
```


Registers a deprecated decision model under &lt;code class="paramref"&gt;modelId&lt;/code&gt;. Maps to `evaluationModels`.
These models are ignored once any model is added with `AddDecisionModel`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `model` | [IEvaluationCaller](/api/Vercel.AI.Operations/IEvaluationCaller/) |  |

**Returns:** [CustomProvider](./)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1452)

<a id="Vercel_AI_CustomProvider_AddEvaluationModel_System_String_Vercel_AI_Provider_IEvaluationModel_"></a>

### AddEvaluationModel(string, IEvaluationModel)


```csharp
[Obsolete("Use AddRubricModel instead.")]
public CustomProvider AddEvaluationModel(string modelId, IEvaluationModel model)
```


Deprecated name of `IRubricModel)`. Registers a rubric model, not a decision model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `model` | [IEvaluationModel](/api/Vercel.AI.Provider/IEvaluationModel/) |  |

**Returns:** [CustomProvider](./)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1415)

<a id="Vercel_AI_CustomProvider_AddExtractionModel_"></a>
<a id="Vercel_AI_CustomProvider_AddExtractionModel_System_String_System_String_"></a>

### AddExtractionModel(string, string)


```csharp
public CustomProvider AddExtractionModel(string modelId, string providerModelId)
```


Registers a string alias for an extraction model. The id is resolved through
[DefaultProvider](/api/Vercel.AI.Operations/DecisionModels/#Vercel_AI_Operations_DecisionModels_DefaultProvider), or Gateway when none is set, when [ExtractionModel(string)](#Vercel_AI_CustomProvider_ExtractionModel_System_String_) is called.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerModelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1474)

<a id="Vercel_AI_CustomProvider_AddExtractionModel_System_String_Vercel_AI_Operations_IExtractionCaller_"></a>

### AddExtractionModel(string, IExtractionCaller)


```csharp
public CustomProvider AddExtractionModel(string modelId, IExtractionCaller model)
```


Registers an extraction model under &lt;code class="paramref"&gt;modelId&lt;/code&gt;. Maps to `extractionModels`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `model` | [IExtractionCaller](/api/Vercel.AI.Operations/IExtractionCaller/) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1460)

<a id="Vercel_AI_CustomProvider_AddImageModel_"></a>
<a id="Vercel_AI_CustomProvider_AddImageModel_System_String_System_String_"></a>

### AddImageModel(string, string)


```csharp
public CustomProvider AddImageModel(string modelId, string providerModelId)
```


Registers a string alias for an image model. The id is resolved through
[DefaultProvider](/api/Vercel.AI.Operations/DecisionModels/#Vercel_AI_Operations_DecisionModels_DefaultProvider), or Gateway when none is set, when [ImageModel(string)](#Vercel_AI_CustomProvider_ImageModel_System_String_) is called.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerModelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1338)

<a id="Vercel_AI_CustomProvider_AddImageModel_System_String_Vercel_AI_Provider_IImageModel_"></a>

### AddImageModel(string, IImageModel)


```csharp
public CustomProvider AddImageModel(string modelId, IImageModel model)
```


Registers an image model under &lt;code class="paramref"&gt;modelId&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `model` | [IImageModel](/api/Vercel.AI.Provider/IImageModel/) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1248)

<a id="Vercel_AI_CustomProvider_AddLanguageModel_"></a>
<a id="Vercel_AI_CustomProvider_AddLanguageModel_System_String_System_String_"></a>

### AddLanguageModel(string, string)


```csharp
public CustomProvider AddLanguageModel(string modelId, string providerModelId)
```


Registers a string alias for a language model. The id is resolved through
[DefaultProvider](/api/Vercel.AI.Operations/DecisionModels/#Vercel_AI_Operations_DecisionModels_DefaultProvider), or Gateway when none is set, when [LanguageModel(string)](#Vercel_AI_CustomProvider_LanguageModel_System_String_) is called.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerModelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1306)

<a id="Vercel_AI_CustomProvider_AddLanguageModel_System_String_Vercel_AI_Provider_ILanguageModel_"></a>

### AddLanguageModel(string, ILanguageModel)


```csharp
public CustomProvider AddLanguageModel(string modelId, ILanguageModel model)
```


Registers a language model under &lt;code class="paramref"&gt;modelId&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `model` | [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1215)

<a id="Vercel_AI_CustomProvider_AddLanguageModel_Vercel_AI_Provider_ILanguageModel_"></a>

### AddLanguageModel(ILanguageModel)


```csharp
public CustomProvider AddLanguageModel(ILanguageModel model)
```


Registers a language model under its own model id.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [ILanguageModel](/api/Vercel.AI.Provider/ILanguageModel/) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1204)

<a id="Vercel_AI_CustomProvider_AddRerankingModel_"></a>
<a id="Vercel_AI_CustomProvider_AddRerankingModel_System_String_System_String_"></a>

### AddRerankingModel(string, string)


```csharp
public CustomProvider AddRerankingModel(string modelId, string providerModelId)
```


Registers a string alias for a reranking model. The id is resolved through
[DefaultProvider](/api/Vercel.AI.Operations/DecisionModels/#Vercel_AI_Operations_DecisionModels_DefaultProvider), or Gateway when none is set, when [RerankingModel(string)](#Vercel_AI_CustomProvider_RerankingModel_System_String_) is called.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerModelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1382)

<a id="Vercel_AI_CustomProvider_AddRerankingModel_System_String_Vercel_AI_Provider_IRerankingModel_"></a>

### AddRerankingModel(string, IRerankingModel)


```csharp
public CustomProvider AddRerankingModel(string modelId, IRerankingModel model)
```


Registers a reranking model under &lt;code class="paramref"&gt;modelId&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `model` | [IRerankingModel](/api/Vercel.AI.Provider/IRerankingModel/) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1281)

<a id="Vercel_AI_CustomProvider_AddRubricModel_"></a>
<a id="Vercel_AI_CustomProvider_AddRubricModel_System_String_Vercel_AI_Provider_IRubricModel_"></a>

### AddRubricModel(string, IRubricModel)


```csharp
public CustomProvider AddRubricModel(string modelId, IRubricModel model)
```


Registers a model that scores a candidate against a rubric under &lt;code class="paramref"&gt;modelId&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `model` | [IRubricModel](/api/Vercel.AI.Provider/IRubricModel/) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1409)

<a id="Vercel_AI_CustomProvider_AddSpeechModel_"></a>
<a id="Vercel_AI_CustomProvider_AddSpeechModel_System_String_System_String_"></a>

### AddSpeechModel(string, string)


```csharp
public CustomProvider AddSpeechModel(string modelId, string providerModelId)
```


Registers a string alias for a speech model. The id is resolved through
[DefaultProvider](/api/Vercel.AI.Operations/DecisionModels/#Vercel_AI_Operations_DecisionModels_DefaultProvider), or Gateway when none is set, when [SpeechModel(string)](#Vercel_AI_CustomProvider_SpeechModel_System_String_) is called.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerModelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1368)

<a id="Vercel_AI_CustomProvider_AddSpeechModel_System_String_Vercel_AI_Provider_ISpeechModel_"></a>

### AddSpeechModel(string, ISpeechModel)


```csharp
public CustomProvider AddSpeechModel(string modelId, ISpeechModel model)
```


Registers a speech model under &lt;code class="paramref"&gt;modelId&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `model` | [ISpeechModel](/api/Vercel.AI.Provider/ISpeechModel/) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1270)

<a id="Vercel_AI_CustomProvider_AddTranscriptionModel_"></a>
<a id="Vercel_AI_CustomProvider_AddTranscriptionModel_System_String_System_String_"></a>

### AddTranscriptionModel(string, string)


```csharp
public CustomProvider AddTranscriptionModel(string modelId, string providerModelId)
```


Registers a string alias for a transcription model. The id is resolved through
[DefaultProvider](/api/Vercel.AI.Operations/DecisionModels/#Vercel_AI_Operations_DecisionModels_DefaultProvider), or Gateway when none is set, when [TranscriptionModel(string)](#Vercel_AI_CustomProvider_TranscriptionModel_System_String_) is called.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerModelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1352)

<a id="Vercel_AI_CustomProvider_AddTranscriptionModel_System_String_Vercel_AI_Provider_ITranscriptionModel_"></a>

### AddTranscriptionModel(string, ITranscriptionModel)


```csharp
public CustomProvider AddTranscriptionModel(string modelId, ITranscriptionModel model)
```


Registers a transcription model under &lt;code class="paramref"&gt;modelId&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `model` | [ITranscriptionModel](/api/Vercel.AI.Provider/ITranscriptionModel/) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1259)

<a id="Vercel_AI_CustomProvider_AddVideoModel_"></a>
<a id="Vercel_AI_CustomProvider_AddVideoModel_System_String_System_String_"></a>

### AddVideoModel(string, string)


```csharp
public CustomProvider AddVideoModel(string modelId, string providerModelId)
```


Registers a string alias for a video model. The id is resolved through
[DefaultProvider](/api/Vercel.AI.Operations/DecisionModels/#Vercel_AI_Operations_DecisionModels_DefaultProvider), or Gateway when none is set, when [VideoModel(string)](#Vercel_AI_CustomProvider_VideoModel_System_String_) is called.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `providerModelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1398)

<a id="Vercel_AI_CustomProvider_AddVideoModel_System_String_Vercel_AI_Provider_IVideoModel_"></a>

### AddVideoModel(string, IVideoModel)


```csharp
public CustomProvider AddVideoModel(string modelId, IVideoModel model)
```


Registers a video model under &lt;code class="paramref"&gt;modelId&lt;/code&gt;.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `model` | [IVideoModel](/api/Vercel.AI.Provider/IVideoModel/) |  |

**Returns:** [CustomProvider](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1292)

<a id="Vercel_AI_CustomProvider_DecisionModel_"></a>
<a id="Vercel_AI_CustomProvider_DecisionModel_System_String_"></a>

### DecisionModel(string)


```csharp
public IDecisionCaller DecisionModel(string modelId)
```


Returns the decision model registered under &lt;code class="paramref"&gt;modelId&lt;/code&gt;, or asks [FallbackProvider](#Vercel_AI_CustomProvider_FallbackProvider)
when it implements [IDecisionProvider](/api/Vercel.AI.Operations/IDecisionProvider/) or the deprecated [IEvaluationProvider](/api/Vercel.AI.Operations/IEvaluationProvider/).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IDecisionCaller](/api/Vercel.AI.Operations/IDecisionCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1573)

<a id="Vercel_AI_CustomProvider_EmbeddingModel_"></a>
<a id="Vercel_AI_CustomProvider_EmbeddingModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1498)

<a id="Vercel_AI_CustomProvider_EvaluationModel_"></a>
<a id="Vercel_AI_CustomProvider_EvaluationModel_System_String_"></a>

### EvaluationModel(string)


```csharp
[Obsolete("Use DecisionModel instead.")]
public IEvaluationDecisionCaller EvaluationModel(string modelId)
```


Deprecated alias of [DecisionModel(string)](#Vercel_AI_CustomProvider_DecisionModel_System_String_). Returns the same model, which also has the deprecated
`CancellationToken)`. Maps to `evaluationModel`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IEvaluationDecisionCaller](/api/Vercel.AI.Operations/IEvaluationDecisionCaller/)

:::caution[Obsolete]
This API is obsolete.
:::

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1588)

<a id="Vercel_AI_CustomProvider_ExtractionModel_"></a>
<a id="Vercel_AI_CustomProvider_ExtractionModel_System_String_"></a>

### ExtractionModel(string)


```csharp
public IExtractionCaller ExtractionModel(string modelId)
```


Returns the extraction model registered under &lt;code class="paramref"&gt;modelId&lt;/code&gt;, or asks [FallbackProvider](#Vercel_AI_CustomProvider_FallbackProvider)
when it implements [IExtractionProvider](/api/Vercel.AI.Operations/IExtractionProvider/).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IExtractionCaller](/api/Vercel.AI.Operations/IExtractionCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1598)

<a id="Vercel_AI_CustomProvider_FileStore_"></a>
<a id="Vercel_AI_CustomProvider_FileStore"></a>

### FileStore()


```csharp
public override IFileStore? FileStore()
```


Returns a file store, or &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt; when the provider has none (upstream's optional `files`).

**Returns:** [IFileStore](/api/Vercel.AI.Provider/IFileStore/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1614)

<a id="Vercel_AI_CustomProvider_ImageModel_"></a>
<a id="Vercel_AI_CustomProvider_ImageModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1509)

<a id="Vercel_AI_CustomProvider_LanguageModel_"></a>
<a id="Vercel_AI_CustomProvider_LanguageModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1487)

<a id="Vercel_AI_CustomProvider_RerankingModel_"></a>
<a id="Vercel_AI_CustomProvider_RerankingModel_System_String_"></a>

### RerankingModel(string)


```csharp
public override IRerankingModel RerankingModel(string modelId)
```


Returns a reranking model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IRerankingModel](/api/Vercel.AI.Provider/IRerankingModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1542)

<a id="Vercel_AI_CustomProvider_RubricModel_"></a>
<a id="Vercel_AI_CustomProvider_RubricModel_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1564)

<a id="Vercel_AI_CustomProvider_SkillStore_"></a>
<a id="Vercel_AI_CustomProvider_SkillStore"></a>

### SkillStore()


```csharp
public override ISkillStore? SkillStore()
```


Returns a skill store, or &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt; when the provider has none (upstream's optional `skills`).

**Returns:** [ISkillStore](/api/Vercel.AI.Provider/ISkillStore/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1620)

<a id="Vercel_AI_CustomProvider_SpeechModel_"></a>
<a id="Vercel_AI_CustomProvider_SpeechModel_System_String_"></a>

### SpeechModel(string)


```csharp
public override ISpeechModel SpeechModel(string modelId)
```


Returns a speech model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ISpeechModel](/api/Vercel.AI.Provider/ISpeechModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1531)

<a id="Vercel_AI_CustomProvider_TranscriptionModel_"></a>
<a id="Vercel_AI_CustomProvider_TranscriptionModel_System_String_"></a>

### TranscriptionModel(string)


```csharp
public override ITranscriptionModel TranscriptionModel(string modelId)
```


Returns a transcription model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ITranscriptionModel](/api/Vercel.AI.Provider/ITranscriptionModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1520)

<a id="Vercel_AI_CustomProvider_VideoModel_"></a>
<a id="Vercel_AI_CustomProvider_VideoModel_System_String_"></a>

### VideoModel(string)


```csharp
public override IVideoModel VideoModel(string modelId)
```


Returns a video model.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IVideoModel](/api/Vercel.AI.Provider/IVideoModel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Agent.cs#L1553)
