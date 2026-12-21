---
title: "MetaLanguageModelResponsesOptions"
description: "Options for Meta language models on the Responses API, set under providerOptions.meta. Meta's Responses API follows the OpenAI Responses API, so these are th..."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaLanguageModelResponsesOptions"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaLanguageModelResponsesOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Options for Meta language models on the Responses API, set under `providerOptions.meta`. Meta's Responses API
follows the OpenAI Responses API, so these are the OpenAI Responses options that the Meta Model API documents. Maps
to `MetaLanguageModelResponsesOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaLanguageModelResponsesOptions.cs#L16)

## Properties

<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_Entries_"></a>
<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaLanguageModelResponsesOptions.cs#L19)

<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_Include_"></a>
<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_Include"></a>

### Include


```csharp
public IReadOnlyList<string>? Include { get; set; }
```


Additional output to include in the response. `reasoning.encrypted_content` returns the encrypted reasoning
of stored responses (`store: true`). Requests with `store: false` include it automatically. Meta
rejects it together with [PreviousResponseId](#Vercel_AI_Meta_MetaLanguageModelResponsesOptions_PreviousResponseId).

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaLanguageModelResponsesOptions.cs#L26)

<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_Instructions_"></a>
<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_Instructions"></a>

### Instructions


```csharp
public string? Instructions { get; set; }
```


Developer-level instructions for the request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaLanguageModelResponsesOptions.cs#L29)

<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_MaxToolCalls_"></a>
<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_MaxToolCalls"></a>

### MaxToolCalls


```csharp
public int? MaxToolCalls { get; set; }
```


Maximum number of built-in tool calls.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaLanguageModelResponsesOptions.cs#L32)

<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_Metadata_"></a>
<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_Metadata"></a>

### Metadata


```csharp
public IReadOnlyDictionary<string, string>? Metadata { get; set; }
```


Metadata to store with the response.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaLanguageModelResponsesOptions.cs#L35)

<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_ParallelToolCalls_"></a>
<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_ParallelToolCalls"></a>

### ParallelToolCalls


```csharp
public bool? ParallelToolCalls { get; set; }
```


Allow multiple tool calls in a single turn.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaLanguageModelResponsesOptions.cs#L38)

<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_PreviousResponseId_"></a>
<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_PreviousResponseId"></a>

### PreviousResponseId


```csharp
public string? PreviousResponseId { get; set; }
```


Previous response ID to continue from.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaLanguageModelResponsesOptions.cs#L41)

<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_PromptCacheKey_"></a>
<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_PromptCacheKey"></a>

### PromptCacheKey


```csharp
public string? PromptCacheKey { get; set; }
```


Groups similar requests to improve cache hit rates.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaLanguageModelResponsesOptions.cs#L44)

<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_PromptCacheRetention_"></a>
<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_PromptCacheRetention"></a>

### PromptCacheRetention


```csharp
public string? PromptCacheRetention { get; set; }
```


Prompt cache retention policy: `in_memory` or `24h`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaLanguageModelResponsesOptions.cs#L47)

<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_ReasoningEffort_"></a>
<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_ReasoningEffort"></a>

### ReasoningEffort


```csharp
public string? ReasoningEffort { get; set; }
```


Reasoning effort. Reasoning cannot be disabled; `none` is sent as `minimal`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaLanguageModelResponsesOptions.cs#L50)

<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_ReasoningSummary_"></a>
<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_ReasoningSummary"></a>

### ReasoningSummary


```csharp
public string? ReasoningSummary { get; set; }
```


Reasoning summary level. Defaults to `detailed`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaLanguageModelResponsesOptions.cs#L53)

<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_SafetyIdentifier_"></a>
<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_SafetyIdentifier"></a>

### SafetyIdentifier


```csharp
public string? SafetyIdentifier { get; set; }
```


Stable end-user identifier for abuse detection.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaLanguageModelResponsesOptions.cs#L56)

<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_Store_"></a>
<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_Store"></a>

### Store


```csharp
public bool? Store { get; set; }
```


Store the response for later retrieval. Defaults to `false`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaLanguageModelResponsesOptions.cs#L59)

<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_StrictJsonSchema_"></a>
<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_StrictJsonSchema"></a>

### StrictJsonSchema


```csharp
public bool? StrictJsonSchema { get; set; }
```


Use strict JSON schema validation.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaLanguageModelResponsesOptions.cs#L62)

<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_SystemMessageMode_"></a>
<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_SystemMessageMode"></a>

### SystemMessageMode


```csharp
public string? SystemMessageMode { get; set; }
```


Role used for system messages: `system`, `developer` or `remove`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaLanguageModelResponsesOptions.cs#L65)

## Methods

<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Meta_MetaLanguageModelResponsesOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options as call provider options under `meta`, ready for `LanguageModelCallOptions.ProviderOptions`.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaLanguageModelResponsesOptions.cs#L68)
