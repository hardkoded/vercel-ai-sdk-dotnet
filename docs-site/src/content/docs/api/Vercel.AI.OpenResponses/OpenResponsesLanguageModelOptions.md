---
title: "OpenResponsesLanguageModelOptions"
description: "Open Responses options. Assign it to ProviderOptions as it is. Maps to OpenResponsesLanguageModelOptions of open-responses-language-model-options.ts. The opt..."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenResponsesLanguageModelOptions"
  hidden: true
---

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions"></a>

Namespace: [Vercel.AI.OpenResponses](/api/Vercel.AI.OpenResponses/)


```csharp
public sealed class OpenResponsesLanguageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Open Responses options. Assign it to `ProviderOptions` as it is. Maps to `OpenResponsesLanguageModelOptions` of
`open-responses-language-model-options.ts`. The options are sent under the name of the provider.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L99)

## Constructors

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions__ctor_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions__ctor_System_String_"></a>

### OpenResponsesLanguageModelOptions(string)


```csharp
public OpenResponsesLanguageModelOptions(string providerName = "open-responses")
```


Creates options for the provider named `providerName`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L104)

## Properties

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_Entries_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L112)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_Include_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_Include"></a>

### Include


```csharp
public IReadOnlyList<OpenResponsesInclude>? Include { get; set; }
```


Extra values to include in the response.

**Value:** [IReadOnlyList&lt;OpenResponsesInclude&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L132)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_MaxToolCalls_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_MaxToolCalls"></a>

### MaxToolCalls


```csharp
public int? MaxToolCalls { get; set; }
```


Maximum number of tool calls the model may make. At least 1.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L144)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_Metadata_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_Metadata"></a>

### Metadata


```csharp
public IReadOnlyDictionary<string, string>? Metadata { get; set; }
```


Developer-defined key-value pairs to associate with the response.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L138)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_ParallelToolCalls_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_ParallelToolCalls"></a>

### ParallelToolCalls


```csharp
public bool? ParallelToolCalls { get; set; }
```


Whether the model may call multiple tools in parallel.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L141)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_PreviousResponseId_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_PreviousResponseId"></a>

### PreviousResponseId


```csharp
public string? PreviousResponseId { get; set; }
```


The ID of the response to use as the prior turn for this request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L135)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_PromptCacheKey_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_PromptCacheKey"></a>

### PromptCacheKey


```csharp
public string? PromptCacheKey { get; set; }
```


A key to use when reading from or writing to the prompt cache.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L150)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_ReasoningEffort_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_ReasoningEffort"></a>

### ReasoningEffort


```csharp
public string? ReasoningEffort { get; set; }
```


Provider-native reasoning effort. It takes precedence over the call's `Reasoning` setting.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L118)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_ReasoningSummary_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_ReasoningSummary"></a>

### ReasoningSummary


```csharp
public OpenResponsesReasoningSummary? ReasoningSummary { get; set; }
```


Controls reasoning summary output.

**Value:** `OpenResponsesReasoningSummary?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L121)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_SafetyIdentifier_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_SafetyIdentifier"></a>

### SafetyIdentifier


```csharp
public string? SafetyIdentifier { get; set; }
```


A stable identifier used for safety monitoring and abuse detection.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L147)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_ServiceTier_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_ServiceTier"></a>

### ServiceTier


```csharp
public OpenResponsesServiceTier? ServiceTier { get; set; }
```


The service tier to use for this request.

**Value:** `OpenResponsesServiceTier?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L156)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_Store_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_Store"></a>

### Store


```csharp
public bool? Store { get; set; }
```


Whether to store the response so it can be retrieved later.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L129)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_StreamOptions_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_StreamOptions"></a>

### StreamOptions


```csharp
public OpenResponsesStreamOptions? StreamOptions { get; set; }
```


Options that control streamed response behavior.

**Value:** [OpenResponsesStreamOptions](/api/Vercel.AI.OpenResponses/OpenResponsesStreamOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L171)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_StrictJsonSchema_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_StrictJsonSchema"></a>

### StrictJsonSchema


```csharp
public bool? StrictJsonSchema { get; set; }
```


Whether to use strict JSON schema validation for structured outputs and function tools without an explicit
`Strict` flag. Structured outputs default to strict.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L168)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_SystemMessageMode_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_SystemMessageMode"></a>

### SystemMessageMode


```csharp
public OpenResponsesSystemMessageMode? SystemMessageMode { get; set; }
```


How system messages are sent. When null, system messages are joined into the top-level `instructions` field.

**Value:** `OpenResponsesSystemMessageMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L126)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_TextVerbosity_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_TextVerbosity"></a>

### TextVerbosity


```csharp
public OpenResponsesTextVerbosity? TextVerbosity { get; set; }
```


Verbosity of the generated text.

**Value:** `OpenResponsesTextVerbosity?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L162)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_TopLogprobs_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_TopLogprobs"></a>

### TopLogprobs


```csharp
public int? TopLogprobs { get; set; }
```


Number of most likely tokens to return at each position, from 0 to 20.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L159)

<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_Truncation_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesLanguageModelOptions_Truncation"></a>

### Truncation


```csharp
public OpenResponsesTruncation? Truncation { get; set; }
```


How the service truncates input when it exceeds the context window.

**Value:** `OpenResponsesTruncation?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesLanguageModelOptions.cs#L153)
