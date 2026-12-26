---
title: "CerebrasLanguageModelChatOptions"
description: "The cerebras provider options of a chat call. Maps to CerebrasLanguageModelChatOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "CerebrasLanguageModelChatOptions"
  hidden: true
---

<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions"></a>

Namespace: [Vercel.AI.Cerebras](/api/Vercel.AI.Cerebras/)


```csharp
public sealed class CerebrasLanguageModelChatOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `cerebras` provider options of a chat call. Maps to `CerebrasLanguageModelChatOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasLanguageModelChatOptions.cs#L76)

## Properties

<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_Entries_"></a>
<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasLanguageModelChatOptions.cs#L79)

<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_LogitBias_"></a>
<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_LogitBias"></a>

### LogitBias


```csharp
public IReadOnlyDictionary<string, double>? LogitBias { get; set; }
```


Bias token selection by token ID (each bias from -100 to 100).

**Value:** [IReadOnlyDictionary&lt;string, double&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasLanguageModelChatOptions.cs#L97)

<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_Logprobs_"></a>
<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_Logprobs"></a>

### Logprobs


```csharp
public bool? Logprobs { get; set; }
```


Return token log probabilities.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasLanguageModelChatOptions.cs#L91)

<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_ParallelToolCalls_"></a>
<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_ParallelToolCalls"></a>

### ParallelToolCalls


```csharp
public bool? ParallelToolCalls { get; set; }
```


Allow parallel function calls.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasLanguageModelChatOptions.cs#L88)

<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_Prediction_"></a>
<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_Prediction"></a>

### Prediction


```csharp
public CerebrasPrediction? Prediction { get; set; }
```


Predicted output content.

**Value:** [CerebrasPrediction](/api/Vercel.AI.Cerebras/CerebrasPrediction/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasLanguageModelChatOptions.cs#L112)

<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_PromptCacheKey_"></a>
<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_PromptCacheKey"></a>

### PromptCacheKey


```csharp
public string? PromptCacheKey { get; set; }
```


Cache affinity key for shared prompts (at most 1024 characters).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasLanguageModelChatOptions.cs#L115)

<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_QueueThreshold_"></a>
<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_QueueThreshold"></a>

### QueueThreshold


```csharp
public int? QueueThreshold { get; set; }
```


Maximum queue time in milliseconds for flex/auto requests (50 to 20000).

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasLanguageModelChatOptions.cs#L103)

<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_ReasoningEffort_"></a>
<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_ReasoningEffort"></a>

### ReasoningEffort


```csharp
public CerebrasReasoningEffort? ReasoningEffort { get; set; }
```


Reasoning effort for configurable models.

**Value:** `CerebrasReasoningEffort?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasLanguageModelChatOptions.cs#L106)

<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_ReasoningFormat_"></a>
<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_ReasoningFormat"></a>

### ReasoningFormat


```csharp
public CerebrasReasoningFormat? ReasoningFormat { get; set; }
```


Format of the returned reasoning.

**Value:** `CerebrasReasoningFormat?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasLanguageModelChatOptions.cs#L109)

<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_ServiceTier_"></a>
<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_ServiceTier"></a>

### ServiceTier


```csharp
public CerebrasServiceTier? ServiceTier { get; set; }
```


Request processing tier.

**Value:** `CerebrasServiceTier?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasLanguageModelChatOptions.cs#L100)

<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_StrictJsonSchema_"></a>
<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_StrictJsonSchema"></a>

### StrictJsonSchema


```csharp
public bool? StrictJsonSchema { get; set; }
```


Use strict JSON schema validation.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasLanguageModelChatOptions.cs#L85)

<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_TopLogprobs_"></a>
<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_TopLogprobs"></a>

### TopLogprobs


```csharp
public int? TopLogprobs { get; set; }
```


Number of token log probabilities to return (0 to 20).

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasLanguageModelChatOptions.cs#L94)

<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_User_"></a>
<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


End-user identifier for abuse monitoring.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasLanguageModelChatOptions.cs#L82)

## Methods

<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Cerebras_CerebrasLanguageModelChatOptions_ToProviderOptions_System_String_"></a>

### ToProviderOptions(string)


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(string providerOptionsName = "cerebras")
```


Validates the options and returns them as call provider options under `providerOptionsName`
(`cerebras` by default), ready for `LanguageModelCallOptions.ProviderOptions`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptionsName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has the wrong value. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cerebras/CerebrasLanguageModelChatOptions.cs#L122)
