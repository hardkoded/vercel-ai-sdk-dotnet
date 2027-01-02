---
title: "OpenAILanguageModelChatOptions"
description: "Provider options of the OpenAI Chat Completions API. Assign it to ProviderOptions as it is. Maps to OpenAILanguageModelChatOptions of openai-chat-language-mo..."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAILanguageModelChatOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAILanguageModelChatOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of the OpenAI Chat Completions API. Assign it to `ProviderOptions` as it is. Maps to
`OpenAILanguageModelChatOptions` of `openai-chat-language-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L557)

## Properties

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_Entries_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L560)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_ForceReasoning_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_ForceReasoning"></a>

### ForceReasoning


```csharp
public bool? ForceReasoning { get; set; }
```


Forces treating the model as a reasoning model, for stealth reasoning models.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L617)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_LogitBias_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_LogitBias"></a>

### LogitBias


```csharp
public IReadOnlyDictionary<int, double>? LogitBias { get; set; }
```


Modifies the likelihood of tokens, keyed by token id, with a bias from -100 to 100.

**Value:** [IReadOnlyDictionary&lt;int, double&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L563)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_Logprobs_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_Logprobs"></a>

### Logprobs


```csharp
public bool? Logprobs { get; set; }
```


Whether the response includes token log probabilities. Use [TopLogprobs](#Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_TopLogprobs) for the top n tokens.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L566)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_MaxCompletionTokens_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_MaxCompletionTokens"></a>

### MaxCompletionTokens


```csharp
public double? MaxCompletionTokens { get; set; }
```


The maximum number of completion tokens to generate. Useful for reasoning models.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L581)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_Metadata_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_Metadata"></a>

### Metadata


```csharp
public IReadOnlyDictionary<string, string>? Metadata { get; set; }
```


Metadata to associate with the request. Keys have at most 64 characters, values at most 512.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L587)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_ParallelToolCalls_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_ParallelToolCalls"></a>

### ParallelToolCalls


```csharp
public bool? ParallelToolCalls { get; set; }
```


Whether to enable parallel function calling during tool use. The default is true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L572)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_Prediction_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_Prediction"></a>

### Prediction


```csharp
public OpenAIChatPrediction? Prediction { get; set; }
```


The predicted output, for prediction mode.

**Value:** [OpenAIChatPrediction](/api/Vercel.AI.OpenAI/OpenAIChatPrediction/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L590)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_PromptCacheKey_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_PromptCacheKey"></a>

### PromptCacheKey


```csharp
public string? PromptCacheKey { get; set; }
```


A cache key for prompt caching.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L602)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_PromptCacheOptions_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_PromptCacheOptions"></a>

### PromptCacheOptions


```csharp
public OpenAIPromptCacheOptions? PromptCacheOptions { get; set; }
```


Prompt cache behavior for GPT-5.6 and later models.

**Value:** [OpenAIPromptCacheOptions](/api/Vercel.AI.OpenAI/OpenAIPromptCacheOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L605)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_PromptCacheRetention_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_PromptCacheRetention"></a>

### PromptCacheRetention


```csharp
public OpenAIPromptCacheRetention? PromptCacheRetention { get; set; }
```


The retention policy of the prompt cache. Deprecated upstream for GPT-5.6 and later models: use [PromptCacheOptions](#Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_PromptCacheOptions).

**Value:** `OpenAIPromptCacheRetention?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L608)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_ReasoningEffort_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_ReasoningEffort"></a>

### ReasoningEffort


```csharp
public OpenAIReasoningEffort? ReasoningEffort { get; set; }
```


The reasoning effort of reasoning models. The default is `medium`.

**Value:** `OpenAIReasoningEffort?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L578)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_SafetyIdentifier_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_SafetyIdentifier"></a>

### SafetyIdentifier


```csharp
public string? SafetyIdentifier { get; set; }
```


A stable identifier that helps detect users who violate OpenAI's usage policies.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L611)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_ServiceTier_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_ServiceTier"></a>

### ServiceTier


```csharp
public OpenAIServiceTier? ServiceTier { get; set; }
```


The service tier of the request.

**Value:** `OpenAIServiceTier?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L593)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_Store_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_Store"></a>

### Store


```csharp
public bool? Store { get; set; }
```


Whether to enable persistence in the Responses API.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L584)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_StrictJsonSchema_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_StrictJsonSchema"></a>

### StrictJsonSchema


```csharp
public bool? StrictJsonSchema { get; set; }
```


Whether to use strict JSON schema validation. The default is true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L596)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_SystemMessageMode_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_SystemMessageMode"></a>

### SystemMessageMode


```csharp
public OpenAISystemMessageMode? SystemMessageMode { get; set; }
```


Overrides the system message mode of the model.

**Value:** `OpenAISystemMessageMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L614)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_TextVerbosity_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_TextVerbosity"></a>

### TextVerbosity


```csharp
public OpenAITextVerbosity? TextVerbosity { get; set; }
```


The verbosity of the responses.

**Value:** `OpenAITextVerbosity?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L599)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_TopLogprobs_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_TopLogprobs"></a>

### TopLogprobs


```csharp
public int? TopLogprobs { get; set; }
```


The number of most likely tokens to return log probabilities for. It takes precedence over [Logprobs](#Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_Logprobs).

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L569)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_User_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


A unique identifier of your end-user, which helps OpenAI to detect abuse.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L575)

## Methods

<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelChatOptions_ToProviderOptions_System_String_"></a>

### ToProviderOptions(string)


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(string providerOptionsName = "openai")
```


Validates the options and builds the provider options entry under `providerOptionsName`
(`openai` by default). Options that are not set are omitted.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptionsName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value OpenAI does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L624)
