---
title: "XaiLanguageModelResponsesOptions"
description: "xAI Responses options. Assign it to ProviderOptions as it is. Maps to XaiLanguageModelResponsesOptions and the xaiLanguageModelResponsesOptions schema."
editUrl: false
prev: false
next: false
sidebar:
  label: "XaiLanguageModelResponsesOptions"
  hidden: true
---

<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions"></a>

Namespace: [Vercel.AI.Xai](/api/Vercel.AI.Xai/)


```csharp
public sealed class XaiLanguageModelResponsesOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


xAI Responses options. Assign it to `ProviderOptions` as it is. Maps to `XaiLanguageModelResponsesOptions` and
the `xaiLanguageModelResponsesOptions` schema.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiResponsesOptions.cs#L79)

## Properties

<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_Entries_"></a>
<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiResponsesOptions.cs#L101)

<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_Include_"></a>
<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_Include"></a>

### Include


```csharp
public IReadOnlyList<XaiResponsesInclude>? Include { get; set; }
```


Additional output data to include.

**Value:** [IReadOnlyList&lt;XaiResponsesInclude&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiResponsesOptions.cs#L144)

<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_Logprobs_"></a>
<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_Logprobs"></a>

### Logprobs


```csharp
public bool? Logprobs { get; set; }
```


Whether to return log probabilities.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiResponsesOptions.cs#L111)

<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_MaxTurns_"></a>
<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_MaxTurns"></a>

### MaxTurns


```csharp
public int? MaxTurns { get; set; }
```


Maximum number of agentic tool-calling turns.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiResponsesOptions.cs#L120)

<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_MinP_"></a>
<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_MinP"></a>

### MinP


```csharp
public double? MinP { get; set; }
```


Min-p sampling threshold between 0 and 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiResponsesOptions.cs#L117)

<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_ParallelToolCalls_"></a>
<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_ParallelToolCalls"></a>

### ParallelToolCalls


```csharp
public bool? ParallelToolCalls { get; set; }
```


Whether the model may call tools in parallel.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiResponsesOptions.cs#L123)

<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_PreviousResponseId_"></a>
<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_PreviousResponseId"></a>

### PreviousResponseId


```csharp
public string? PreviousResponseId { get; set; }
```


ID of the previous response.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiResponsesOptions.cs#L138)

<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_PromptCacheKey_"></a>
<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_PromptCacheKey"></a>

### PromptCacheKey


```csharp
public string? PromptCacheKey { get; set; }
```


Cache key that routes requests with shared prompt prefixes.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiResponsesOptions.cs#L126)

<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_ReasoningEffort_"></a>
<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_ReasoningEffort"></a>

### ReasoningEffort


```csharp
public XaiResponsesReasoningEffort? ReasoningEffort { get; set; }
```


How hard a reasoning model thinks.

**Value:** `XaiResponsesReasoningEffort?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiResponsesOptions.cs#L105)

<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_ReasoningSummary_"></a>
<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_ReasoningSummary"></a>

### ReasoningSummary


```csharp
public XaiReasoningSummary? ReasoningSummary { get; set; }
```


Deprecated: xAI ignores it and always returns a detailed reasoning summary.

**Value:** `XaiReasoningSummary?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiResponsesOptions.cs#L108)

<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_SafetyIdentifier_"></a>
<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_SafetyIdentifier"></a>

### SafetyIdentifier


```csharp
public string? SafetyIdentifier { get; set; }
```


Stable identifier of the end user, used to attribute policy violations.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiResponsesOptions.cs#L129)

<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_ServiceTier_"></a>
<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_ServiceTier"></a>

### ServiceTier


```csharp
public XaiResponsesServiceTier? ServiceTier { get; set; }
```


Service tier.

**Value:** `XaiResponsesServiceTier?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiResponsesOptions.cs#L132)

<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_Store_"></a>
<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_Store"></a>

### Store


```csharp
public bool? Store { get; set; }
```


Whether to store the input and the response. Must be false for Zero Data Retention teams.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiResponsesOptions.cs#L135)

<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_TopLogprobs_"></a>
<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_TopLogprobs"></a>

### TopLogprobs


```csharp
public int? TopLogprobs { get; set; }
```


Number of top log probabilities, 0 to 8.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiResponsesOptions.cs#L114)

<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_User_"></a>
<a id="Vercel_AI_Xai_XaiLanguageModelResponsesOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


Identifier of the end user, used for abuse monitoring.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiResponsesOptions.cs#L141)
