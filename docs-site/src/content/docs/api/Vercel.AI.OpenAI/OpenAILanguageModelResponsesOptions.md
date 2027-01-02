---
title: "OpenAILanguageModelResponsesOptions"
description: "Provider options of the OpenAI Responses API. Assign it to ProviderOptions as it is. Maps to OpenAILanguageModelResponsesOptions of openai-responses-language..."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAILanguageModelResponsesOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAILanguageModelResponsesOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of the OpenAI Responses API. Assign it to `ProviderOptions` as it is. Maps to
`OpenAILanguageModelResponsesOptions` of `openai-responses-language-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L258)

## Properties

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_AllowedTools_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_AllowedTools"></a>

### AllowedTools


```csharp
public OpenAIResponsesAllowedTools? AllowedTools { get; set; }
```


Restricts the callable tools to a subset while the tools list stays intact, which preserves prompt caching.

**Value:** [OpenAIResponsesAllowedTools](/api/Vercel.AI.OpenAI/OpenAIResponsesAllowedTools/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L360)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_CompactionTrigger_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_CompactionTrigger"></a>

### CompactionTrigger


```csharp
public bool? CompactionTrigger { get; set; }
```


Requests explicit server-side compaction by appending a `compaction_trigger` item to the input.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L357)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ContextManagement_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ContextManagement"></a>

### ContextManagement


```csharp
public IReadOnlyList<OpenAIResponsesContextManagement>? ContextManagement { get; set; }
```


Enables server-side context management (compaction).

**Value:** [IReadOnlyList&lt;OpenAIResponsesContextManagement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L354)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_Conversation_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_Conversation"></a>

### Conversation


```csharp
public string? Conversation { get; set; }
```


The id of the OpenAI Conversation to continue. Cannot be used with [PreviousResponseId](#Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_PreviousResponseId).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L264)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_Entries_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L261)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ForceReasoning_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ForceReasoning"></a>

### ForceReasoning


```csharp
public bool? ForceReasoning { get; set; }
```


Forces treating the model as a reasoning model, for stealth reasoning models.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L351)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_Include_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_Include"></a>

### Include


```csharp
public IReadOnlyList<OpenAIResponsesInclude>? Include { get; set; }
```


Extra fields to include in the response.

**Value:** [IReadOnlyList&lt;OpenAIResponsesInclude&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L267)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_IncludeWebSearchSources_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_IncludeWebSearchSources"></a>

### IncludeWebSearchSources


```csharp
public bool? IncludeWebSearchSources { get; set; }
```


Whether to include web search action sources in the response. The default is true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L270)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_Instructions_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_Instructions"></a>

### Instructions


```csharp
public string? Instructions { get; set; }
```


Instructions for the model. They change the system or developer message when you continue a conversation with [PreviousResponseId](#Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_PreviousResponseId).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L273)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_Logprobs_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_Logprobs"></a>

### Logprobs


```csharp
public bool? Logprobs { get; set; }
```


Whether the response includes token log probabilities. Use [TopLogprobs](#Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_TopLogprobs) for the top n tokens.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L276)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_MaxToolCalls_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_MaxToolCalls"></a>

### MaxToolCalls


```csharp
public double? MaxToolCalls { get; set; }
```


The maximum number of calls to built-in tools in a response.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L282)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_Metadata_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_Metadata"></a>

### Metadata


```csharp
public IReadOnlyDictionary<string, string>? Metadata { get; set; }
```


Metadata to store with the generation.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L285)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ParallelToolCalls_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ParallelToolCalls"></a>

### ParallelToolCalls


```csharp
public bool? ParallelToolCalls { get; set; }
```


Whether to use parallel tool calls. The default is true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L288)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_PassThroughUnsupportedFiles_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_PassThroughUnsupportedFiles"></a>

### PassThroughUnsupportedFiles


```csharp
public bool? PassThroughUnsupportedFiles { get; set; }
```


Whether to pass through non-image file types as generic input files, such as `text/csv`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L330)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_PreviousResponseId_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_PreviousResponseId"></a>

### PreviousResponseId


```csharp
public string? PreviousResponseId { get; set; }
```


The id of the previous response, to continue a conversation.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L291)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_PromptCacheKey_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_PromptCacheKey"></a>

### PromptCacheKey


```csharp
public string? PromptCacheKey { get; set; }
```


A cache key that ties this prompt to cached prefixes.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L294)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_PromptCacheOptions_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_PromptCacheOptions"></a>

### PromptCacheOptions


```csharp
public OpenAIPromptCacheOptions? PromptCacheOptions { get; set; }
```


Prompt cache behavior for GPT-5.6 and later models.

**Value:** [OpenAIPromptCacheOptions](/api/Vercel.AI.OpenAI/OpenAIPromptCacheOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L297)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_PromptCacheRetention_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_PromptCacheRetention"></a>

### PromptCacheRetention


```csharp
public OpenAIPromptCacheRetention? PromptCacheRetention { get; set; }
```


The retention policy of the prompt cache. Deprecated upstream for GPT-5.6 and later models: use [PromptCacheOptions](#Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_PromptCacheOptions).

**Value:** `OpenAIPromptCacheRetention?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L300)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ReasoningContext_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ReasoningContext"></a>

### ReasoningContext


```csharp
public OpenAIReasoningContext? ReasoningContext { get; set; }
```


Which available reasoning items GPT-5.6 can use.

**Value:** `OpenAIReasoningContext?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L315)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ReasoningEffort_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ReasoningEffort"></a>

### ReasoningEffort


```csharp
public string? ReasoningEffort { get; set; }
```


The reasoning effort of reasoning models, such as `low`, `medium` or `xhigh`. The supported values vary by model.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L303)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ReasoningEffortUpdate_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ReasoningEffortUpdate"></a>

### ReasoningEffortUpdate


```csharp
public OpenAIReasoningEffort? ReasoningEffortUpdate { get; set; }
```


Updates the reasoning effort of GPT-6 and later models from this response on, without changing the request-level
effort, which preserves the request prefix for prompt caching.

**Value:** `OpenAIReasoningEffort?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L309)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ReasoningMode_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ReasoningMode"></a>

### ReasoningMode


```csharp
public OpenAIReasoningMode? ReasoningMode { get; set; }
```


How much model work GPT-5.6 performs before it returns a final answer.

**Value:** `OpenAIReasoningMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L312)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ReasoningSummary_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ReasoningSummary"></a>

### ReasoningSummary


```csharp
public string? ReasoningSummary { get; set; }
```


The reasoning summary output: `auto` or `detailed`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L318)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_SafetyIdentifier_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_SafetyIdentifier"></a>

### SafetyIdentifier


```csharp
public string? SafetyIdentifier { get; set; }
```


The identifier for safety monitoring and tracking.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L321)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ServiceTier_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ServiceTier"></a>

### ServiceTier


```csharp
public OpenAIServiceTier? ServiceTier { get; set; }
```


The service tier of the request.

**Value:** `OpenAIServiceTier?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L324)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_Store_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_Store"></a>

### Store


```csharp
public bool? Store { get; set; }
```


Whether to store the generation. The default is true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L327)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_StrictJsonSchema_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_StrictJsonSchema"></a>

### StrictJsonSchema


```csharp
public bool? StrictJsonSchema { get; set; }
```


Whether to use strict JSON schema validation. The default is true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L333)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_SystemMessageMode_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_SystemMessageMode"></a>

### SystemMessageMode


```csharp
public OpenAISystemMessageMode? SystemMessageMode { get; set; }
```


Overrides the system message mode of the model.

**Value:** `OpenAISystemMessageMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L348)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_TextFormat_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_TextFormat"></a>

### TextFormat


```csharp
public OpenAIResponsesTextFormat? TextFormat { get; set; }
```


Overrides the request-level text format without changing output parsing.

**Value:** [OpenAIResponsesTextFormat](/api/Vercel.AI.OpenAI/OpenAIResponsesTextFormat/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L339)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_TextVerbosity_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_TextVerbosity"></a>

### TextVerbosity


```csharp
public OpenAITextVerbosity? TextVerbosity { get; set; }
```


The verbosity of the responses.

**Value:** `OpenAITextVerbosity?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L336)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_TopLogprobs_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_TopLogprobs"></a>

### TopLogprobs


```csharp
public int? TopLogprobs { get; set; }
```


The number of most likely tokens to return log probabilities for, from 1 to 20. It takes precedence over [Logprobs](#Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_Logprobs).

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L279)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_Truncation_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_Truncation"></a>

### Truncation


```csharp
public OpenAITruncation? Truncation { get; set; }
```


Controls output truncation.

**Value:** `OpenAITruncation?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L342)

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_User_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


A unique identifier of your end-user, which helps OpenAI to detect abuse.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L345)

## Methods

<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAI_OpenAILanguageModelResponsesOptions_ToProviderOptions_System_String_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L367)
